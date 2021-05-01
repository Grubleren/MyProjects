
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <sys/types.h>
#include <sys/socket.h>
#include <netinet/in.h>
#include <arpa/inet.h>
#include <pthread.h>

#include "libavcodec/codec.h"
#include "libavcodec/avcodec.h"
#include "libavcodec/packet.h"
#include "libavformat/avformat.h"
#include "libswscale/swscale.h"
#include "libavutil/imgutils.h"

#include "android/native_window_jni.h"
#include "android/log.h"
#include "jni.h"
#include "CameraPlayer.h"

#define INBUF_SIZE 75000

static int vPosition;
static int vTexturePosition;

static char POSITION[] = "vPosition";
static char TEXTURE_COORDINATE[] = "vTextureCoordinate";

static float POSITION_MATRIX[] = {
        -1,-1, 1,  // X1,Y1,Z1
        1,-1, 1,  // X2,Y2,Z2
        -1, 1, 1,  // X3,Y3,Z3
        1, 1, 1,  // X4,Y4,Z4
};
static float TEXTURE_COORDS[] = {
        0, 1, // X1,Y1
        1, 1, // X2,Y2
        0, 0, // X3,Y3
        1, 0, // X4,Y4
};
typedef struct CameraData
{
    int width;
    int height;
    unsigned int* image;
}*pCameraData;

static pthread_mutex_t monitorImage;
struct CameraData cameraData;

static AVCodecContext* context = NULL;
static AVFormatContext* formatContext = NULL;
static AVIOContext* ioContext = NULL;
static struct SwsContext* scaleContext = NULL;
static AVDictionary* dict = NULL;
static AVInputFormat* inputFormat = NULL;
static AVPacket packet;
static AVCodec* codec = NULL;
static AVFrame frame;

static int mFrameNumber;
static int mTotalBytes;
static uint8_t* dst_data[4];
static int dst_linesize[4];
static int newsockfd;

#define SA struct sockaddr
#define bzero(b,len) (memset((b), '\0', (len)), (void) 0)

int read_packet(void* socket, uint8_t* buf, int buf_size)
{
    int result = 0;

    result = read(*(int*)socket, buf, buf_size);
    if (result == 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "******************** End of file while receiving, errno: %d\n", errno);
        exit(1);
    }
    if (result < 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "******************** Error receiving, errno: %d\n", errno);
        exit(1);
    }

    return result;
}

int  TcpClient(char* ipAddr, int portno)
{
    int sockfd;
    struct sockaddr_in servaddr;

    // socket create and varification
    sockfd = socket(AF_INET, SOCK_STREAM, 0);
    if (sockfd == -1)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "Socket creation failed...\n");
        exit(0);
    }
    else
        __android_log_print(ANDROID_LOG_INFO, "jens", "Socket successfully created...\n");

    bzero(&servaddr, sizeof(servaddr));
    servaddr.sin_family = AF_INET;
    servaddr.sin_addr.s_addr = inet_addr(ipAddr);
    servaddr.sin_port = htons(portno);

    // connect the client socket to server socket
    if (connect(sockfd, (SA*)&servaddr, sizeof(servaddr)) != 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "Connection with the server failed... %d\n", errno);
        exit(0);
    }
    else
        __android_log_print(ANDROID_LOG_INFO, "jens", "Connected to the server...\n");
    //*********************************************************************************

    return sockfd;
}

int TcpListener(int portno)
{
    int sockfd, newsockfd;
    socklen_t clilen;
    struct sockaddr_in serv_addr, cli_addr;

    sockfd = socket(AF_INET, SOCK_STREAM, 0);
    if (sockfd == -1)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "Socket creation failed...\n");
        exit(0);
    }
    else
        __android_log_print(ANDROID_LOG_INFO, "jens", "Socket successfully created...\n");

    bzero(&serv_addr, sizeof(serv_addr));
    serv_addr.sin_family = AF_INET;
    serv_addr.sin_addr.s_addr = INADDR_ANY;
    serv_addr.sin_port = htons(portno);

    if (bind(sockfd, (struct sockaddr*)&serv_addr, sizeof(serv_addr)) < 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "ERROR on binding...");
        exit(0);
    }
    else
        __android_log_print(ANDROID_LOG_INFO, "jens", "Binding successful...");

    listen(sockfd, 5);
    clilen = sizeof(cli_addr);
    newsockfd = accept(sockfd, (struct sockaddr*)&cli_addr, &clilen);
    if (newsockfd < 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "ERROR on accept...");
        exit(0);
    }
    else
        __android_log_print(ANDROID_LOG_INFO, "jens", "Client accepted...");

    return newsockfd;
}

void Init(char* ipAddr, int portno, int width, int height)
{
    int result;
    unsigned char* buffer = (unsigned char*)av_malloc(INBUF_SIZE);
    cameraData.width = width;
    cameraData.height = height;
    cameraData.image = (unsigned int*)av_malloc(width * height * 4);

    newsockfd = TcpClient(ipAddr, portno);
    char s[25];
    sprintf(s, "%dx%d", width, height);
    result = av_dict_set(&dict, "video_size", s, 0);

    formatContext = avformat_alloc_context();
    ioContext = avio_alloc_context(buffer, INBUF_SIZE, 0, &newsockfd, &read_packet, NULL, NULL);
    formatContext->pb = ioContext;
    inputFormat = av_find_input_format("v4l2");
    avformat_open_input(&formatContext, NULL, inputFormat, &dict);

    codec = avcodec_find_decoder_by_name("mjpeg");
    context = avcodec_alloc_context3(codec);
    result = avcodec_open2(context, codec, NULL);
}

void Initialize(char* ipAddr, int portno, int width, int height) {

    // ("******************** HELLO NATIVE WINDOW *******************");

    mFrameNumber = 0;
    mTotalBytes = 0;

    Init(ipAddr, portno, width, height);
    __android_log_print(ANDROID_LOG_INFO, "jens", "Init was called cameraData.width %d  cameraData.height %d", cameraData.width, cameraData.height);
    pthread_t threadId;
    pthread_create(&threadId, NULL, ProcessJpegImage, NULL);

}

void* ProcessJpegImage(void* vargp)
{
    int result;

    __android_log_print(ANDROID_LOG_INFO, "jens", "Start Decode");

    while (1)
    {
        result = Decode();
        if (result < 0)
            __android_log_print(ANDROID_LOG_INFO, "jens", "Decode result %d", result);
    }
}


int Decode()
{
    int result;
    //	__android_log_print(ANDROID_LOG_INFO,"jens", "av_read_frame");
    result = av_read_frame(formatContext, &packet);
    mTotalBytes += packet.size;
    mFrameNumber++;
    if ((mFrameNumber % 100) == 0)
        __android_log_print(ANDROID_LOG_INFO, "jens", "Frame size: %d  Frame number: %d  Total bytes: %d  result: %d\n", packet.size, mFrameNumber, mTotalBytes, result);

    if (result == 0)
    {
        //		__android_log_print(ANDROID_LOG_INFO,"jens", "avcodec_send_packet");
        result = avcodec_send_packet(context, &packet);
    }

    if (result < 0)
    {
        __android_log_print(ANDROID_LOG_INFO, "jens", "!!!!!!!!!!!!!!!!!!!!!!!!!!Frame number: %d  result:%d\n", mFrameNumber, result);

        return 1;
    }

    //__android_log_print(ANDROID_LOG_INFO,"jens", "ProcessPacket");
    ProcessPacket(result);

    return 0;
}

void Free()
{
    avformat_close_input(&formatContext);
    avcodec_free_context(&context);
}


void ProcessPacket(int result)
{
    enum AVPixelFormat dst_pix_fmt = AV_PIX_FMT_BGR32;
    int src_width;
    int src_height;
    int size;

    while (result >= 0)
    {
        //      	__android_log_print(ANDROID_LOG_INFO,"jens", "In while loop");

        result = avcodec_receive_frame(context, &frame);
        src_width = frame.width;
        src_height = frame.height;
        if (result == AVERROR(EAGAIN) || result == AVERROR_EOF)
        {
            return;
        }
        else if (result < 0)
        {
            __android_log_print(ANDROID_LOG_INFO, "jens", "Error during decoding\n");
            Free();
            exit(1);
        }
        //		__android_log_print(ANDROID_LOG_INFO,"jens", "checking frame number =1");

        if (context->frame_number == 1)
        {
            __android_log_print(ANDROID_LOG_INFO, "jens", "frame number = 1, src_width %d  src_height %d", src_width, src_height);
            scaleContext = sws_getContext(src_width, src_height, context->pix_fmt, src_width, src_height, dst_pix_fmt, SWS_BILINEAR, NULL, NULL, NULL);
            size = av_image_alloc(dst_data, dst_linesize, src_width, src_height, dst_pix_fmt, 32);
        }

        sws_scale(scaleContext, (const uint8_t* const*)frame.data, frame.linesize, 0, src_height, dst_data, dst_linesize);

        pthread_mutex_lock(&monitorImage);
        //    __android_log_print(ANDROID_LOG_INFO,"jens", "Copy imageBuffer");
        unsigned int* temp = (unsigned int*)dst_data[0];

        int addr = 0;
        for (int i = 0; i < src_height; i++)
        {
            for (int j = 0; j < src_width; j++)
            {
                cameraData.image[addr + j] = temp[addr + j];
            }
            addr += src_width;
        }

        pthread_mutex_unlock(&monitorImage);

    }
}

void OnDrawFrame()
{
    pthread_mutex_lock(&monitorImage);
    //    __android_log_print(ANDROID_LOG_INFO, "jens", "OnDrawFrame imageBuffer[0] %d  cameraData.width %d cameraData.height %d", imageBuffer[0], cameraData.width, cameraData.height);
    glClear(GL_COLOR_BUFFER_BIT | GL_DEPTH_BUFFER_BIT);
    glTexImage2D(GL_TEXTURE_2D, 0, GL_RGBA, cameraData.width, cameraData.height, 0, GL_RGBA, GL_UNSIGNED_BYTE, cameraData.image);

    glVertexAttribPointer(vPosition, 3, GL_FLOAT, 0, 0, POSITION_MATRIX);
    glEnableVertexAttribArray(vPosition);

    glVertexAttribPointer(vTexturePosition, 2, GL_FLOAT, 0, 0, TEXTURE_COORDS);
    glEnableVertexAttribArray(vTexturePosition);

    glDrawArrays(GL_TRIANGLE_STRIP, 0, 4);

    glDisableVertexAttribArray(vPosition);
    glDisableVertexAttribArray(vTexturePosition);

    pthread_mutex_unlock(&monitorImage);

}

void OnSurfaceChanged(jint x, jint y, jint width, jint height)
{
    __android_log_print(ANDROID_LOG_INFO, "jens", "OnSurfaceChanged  width %d height %d", width, height);
    int texture = createFBOTexture(width, height);
    glBindTexture(GL_TEXTURE_2D, texture);
    glViewport(x, y, width, height);
}

void OnSurfaceCreated()
{
    __android_log_print(ANDROID_LOG_INFO, "jens", "OnSurfaceCreated");

    glClearColor(0.0f, 0.0f, 0.0f, 0.0f);

    const char* VERTEX_SHADER_E[] = { "precision mediump float;", "attribute vec4 vPosition;", "attribute vec4 vTextureCoordinate;", "varying vec2 position;", "void main(){ gl_Position =  vPosition;position = vTextureCoordinate.xy;}" };
    const char* FRAGMENT_SHADER_E[] = { "precision mediump float;", "uniform sampler2D uTexture;", "varying vec2 position;", "void main() {    gl_FragColor = texture2D(uTexture, position);}" };

    GLuint VERTEX_SHADER_N = 5;
    GLuint FRAGMENT_SHADER_N = 4;
    GLint VERTEX_SHADER_L[VERTEX_SHADER_N];
    GLint FRAGMENT_SHADER_L[FRAGMENT_SHADER_N];
    GLuint VERTEX_SHADER_T = 0;
    for (int i = 0; i < VERTEX_SHADER_N; i++)
    {
        VERTEX_SHADER_L[i] = strlen(VERTEX_SHADER_E[i]);
        VERTEX_SHADER_T += VERTEX_SHADER_L[i];
    }

    GLuint FRAGMENT_SHADER_T = 0;
    for (int i = 0; i < FRAGMENT_SHADER_N; i++)
    {
        FRAGMENT_SHADER_L[i] = strlen(FRAGMENT_SHADER_E[i]);
        FRAGMENT_SHADER_T += FRAGMENT_SHADER_L[i];
    }
    GLuint len = 0;
    char VERTEX_SHADER[VERTEX_SHADER_T];
    for (int i = 0; i < VERTEX_SHADER_N; i++)
        for (int j = 0; j < VERTEX_SHADER_L[i]; j++)
        {
            VERTEX_SHADER[len * i + j] = VERTEX_SHADER_E[i][j];
            len = VERTEX_SHADER_L[i];
        }
    len = 0;
    char FRAGMENT_SHADER[FRAGMENT_SHADER_T];
    for (int i = 0; i < FRAGMENT_SHADER_N; i++)
        for (int j = 0; j < FRAGMENT_SHADER_L[i]; j++)
        {
            FRAGMENT_SHADER[len * i + j] = FRAGMENT_SHADER_E[i][j];
            len = FRAGMENT_SHADER_L[i];
        }

    int iVShader, iFShader, iProgId;
    int link[] = { 0 };
    iVShader = loadShader(VERTEX_SHADER_N, VERTEX_SHADER_L, VERTEX_SHADER_E, GL_VERTEX_SHADER);
    iFShader = loadShader(FRAGMENT_SHADER_N, FRAGMENT_SHADER_L, FRAGMENT_SHADER_E, GL_FRAGMENT_SHADER);

    iProgId = glCreateProgram();
    glAttachShader(iProgId, iVShader);
    glAttachShader(iProgId, iFShader);
    glLinkProgram(iProgId);

    glGetProgramiv(iProgId, GL_LINK_STATUS, link);
    if (link[0] <= 0) {
        __android_log_print(ANDROID_LOG_INFO, "jens", "Program couldn't be loaded");
        exit(1);
    }
    glDeleteShader(iVShader);
    glDeleteShader(iFShader);
    glUseProgram(iProgId);

    vPosition = glGetAttribLocation(iProgId, POSITION);
    vTexturePosition = glGetAttribLocation(iProgId, TEXTURE_COORDINATE);
}

int createFBOTexture(int width, int height) {
    GLuint temp[] = { 0 };
    glGenFramebuffers(1, temp);
    int handleID = temp[0];
    glBindFramebuffer(GL_FRAMEBUFFER, handleID);

    int fboTex = createTexture(width, height);
    glFramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, fboTex, 0);

    if (glCheckFramebufferStatus(GL_FRAMEBUFFER) != GL_FRAMEBUFFER_COMPLETE) {
        __android_log_print(ANDROID_LOG_INFO, "jens", "IllegalStateException: GL_FRAMEBUFFER status incomplete, width %d  height %d", width, height);
        exit(1);
    }

    glBindTexture(GL_TEXTURE_2D, 0);
    glBindFramebuffer(GL_FRAMEBUFFER, 0);
    return handleID;
}

int createTexture(int width, int height) {
    GLuint mTextureHandles[] = { 0 };
    glGenTextures(1, mTextureHandles);
    int textureID = mTextureHandles[0];
    glBindTexture(GL_TEXTURE_2D, textureID);
    glTexImage2D(GL_TEXTURE_2D, 0, GL_RGBA, width, height, 0, GL_RGBA, GL_UNSIGNED_BYTE, NULL);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, GL_CLAMP_TO_EDGE);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, GL_CLAMP_TO_EDGE);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_LINEAR);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_LINEAR);
    return textureID;
}

int loadShader(GLuint shader_N, GLint* shader_L, const char* const* shaderSource, int iType) {
    GLint compiled[] = { 0 };
    GLuint iShader = glCreateShader(iType);
    GLint length = 0;
    glShaderSource(iShader, shader_N, (const GLchar* const*)shaderSource, shader_L);
    glCompileShader(iShader);
    glGetShaderiv(iShader, GL_COMPILE_STATUS, compiled);
    if (compiled[0] == 0) {
        char info[100];
        glGetShaderInfoLog(iShader, 1, &length, info);
        __android_log_print(ANDROID_LOG_INFO, "jens", "iShader %d,  length %d  RuntimeException: Compilation failed : %s", iShader, length, info);
        exit(1);
    }
    return iShader;
}




