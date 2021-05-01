
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>
#include <sys/types.h>
#include <sys/socket.h>
#include <netinet/in.h>
#include <arpa/inet.h>
#include <netdb.h>  
#include <time.h>

#include <fcntl.h>
#include <errno.h>
#include <sys/ioctl.h>
#include <sys/time.h>
#include <sys/mman.h>
#include <linux/videodev2.h>
#include "libv4l2.h"

#include "libavcodec/codec.h"
#include "libavcodec/avcodec.h"
#include "libavcodec/packet.h"
#include "libavformat/avformat.h"
#include "libswscale/swscale.h"
#include "libavutil/imgutils.h"

#define INBUF_SIZE 100000
#define SA struct sockaddr

#define CLEAR(x) memset(&(x), 0, sizeof(x))

FILE* fp;
FILE* fpdata;

static AVCodecContext* context = NULL;
static AVFormatContext* formatContext = NULL;
static AVIOContext* ioContext = NULL;
static struct SwsContext* scaleContext = NULL;
static AVDictionary* dict = NULL;
static AVInputFormat* inputFormat = NULL;
static AVPacket packet;
static AVCodec* codec = NULL;
static AVFrame frame;

static int mWidth;
static int mHeight;
static int mFrameNumber;
static int mTotalBytes;
static uint8_t* dst_data[4];
static int dst_linesize[4];
static int newsockfd1;
int framesis;

struct buffer {
    void* start;
    size_t length;
};

struct v4l2_buffer              buf;
struct v4l2_requestbuffers      req;
enum v4l2_buf_type              type;
struct buffer* buffers;
int								fd = -1;
fd_set                          fds;

void InitCamera();
void StartCamera();
void StopCamera();
void FreeCamera();

static int xioctl(int fh, int request, void* arg)
{
    int r;

    do
    {
        usleep(1000);
        r = v4l2_ioctl(fh, request, arg);
    } while (r == -1 && ((errno == EINTR) || (errno == EAGAIN)));

    return -(r < 0);
}

static void Enqueue()
{
    int err;

    err = xioctl(fd, VIDIOC_QBUF, &buf);
    if (err < 0)
        fprintf(fp,"Queueing buf failed\n");
}

static void Dequeue()
{
    int r;
    int count = 0;
    int maxCount = 50;

    usleep(3000);

    CLEAR(buf);
    buf.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
    buf.memory = V4L2_MEMORY_MMAP;
    do
    {
        count++;
        usleep(1000);
        r = v4l2_ioctl(fd, VIDIOC_DQBUF, &buf);
    } while (count < maxCount && r == -1 && ((errno == EINTR) || (errno == EAGAIN)));

    if (count >= maxCount)
    {
        fprintf(fp,"!!!!!!!!!!!!!!!!!!!! DEADLOCK !!!!!!!!!!!!!!!!!!!\n");

        StopCamera();

        for (int i = 0; i < req.count; ++i)
        {
            CLEAR(buf);
            buf.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
            buf.memory = V4L2_MEMORY_MMAP;
            buf.index = i;
            xioctl(fd, VIDIOC_QBUF, &buf);
        }

        StartCamera();
        sleep(2);
    }
}


int  TcpClient(char* ipAddr, int portno)
{
    int sockfd;
    struct sockaddr_in servaddr;

    // socket create and varification
    sockfd = socket(AF_INET, SOCK_STREAM, 0);
    if (sockfd == -1)
    {
        fprintf(fp,"Socket creation failed...\n");
        exit(0);
    }
    else
        fprintf(fp,"Socket successfully created...\n");

    bzero(&servaddr, sizeof(servaddr));
    servaddr.sin_family = AF_INET;
    servaddr.sin_addr.s_addr = inet_addr(ipAddr);
    servaddr.sin_port = htons(portno);

    // connect the client socket to server socket
    if (connect(sockfd, (SA*)&servaddr, sizeof(servaddr)) != 0)
    {
        fprintf(fp,"Connection with the server failed...\n");
        exit(0);
    }
    else
        fprintf(fp,"Connected to the server...\n");
    // *********************************************************************************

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
        fprintf(fp,"Socket creation failed...\n");
        fflush(fp);
        exit(0);
    }
    else
        fprintf(fp,"Socket successfully created...\n");

    bzero(&serv_addr, sizeof(serv_addr));
    serv_addr.sin_family = AF_INET;
    serv_addr.sin_addr.s_addr = htonl(INADDR_ANY);
    serv_addr.sin_port = htons(portno);

    if (bind(sockfd, (struct sockaddr*)&serv_addr, sizeof(serv_addr)) < 0)
    {
        fprintf(fp,"ERROR on binding...\n");
        fflush(fp);
        exit(0);
    }
    else
        fprintf(fp,"Binding successful...\n");

    listen(sockfd, 5);
    fprintf(fp," Waiting for client\n");
    fflush(fp);
    clilen = sizeof(cli_addr);
    newsockfd = accept(sockfd, (struct sockaddr*)&cli_addr, &clilen);
    if (newsockfd < 0)
    {
        fprintf(fp,"ERROR on accept...\n");
        fflush(fp);
        exit(0);
    }
    else
        fprintf(fp,"Client accepted...\n");

    return newsockfd;
}

void  InitCamera()
{
    struct v4l2_format              fmt;
    struct v4l2_capability capability;
    const char* dev_name = "/dev/video0";

    fd = v4l2_open(dev_name, O_RDWR | O_NONBLOCK, 0);
    if (fd < 0)
    {
        perror("Cannot open device");
        exit(EXIT_FAILURE);
    }

    xioctl(fd, VIDIOC_QUERYCAP, &capability);
    if (!(capability.capabilities & V4L2_CAP_VIDEO_CAPTURE)
        || !(capability.capabilities & V4L2_CAP_STREAMING))
    {
        perror("This device cannot stream video");
        exit(1);
    }
    fprintf(fp,"%s\n", "This device has capabilities");
    fprintf(fp,"capabilities %d\n", capability.capabilities);


    CLEAR(fmt);
    fmt.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
    fmt.fmt.pix.width = 640;
    fmt.fmt.pix.height = 240;
    fmt.fmt.pix.pixelformat = V4L2_PIX_FMT_MJPEG;
    fmt.fmt.pix.field = V4L2_FIELD_INTERLACED;
    xioctl(fd, VIDIOC_S_FMT, &fmt);
    if (fmt.fmt.pix.pixelformat != V4L2_PIX_FMT_MJPEG)
    {
        fprintf(fp,"Libv4l didn't accept MJPEG format. Can't proceed.\n");
        exit(EXIT_FAILURE);
    }
    if ((fmt.fmt.pix.width != 640) || (fmt.fmt.pix.height != 240))
        fprintf(fp,"Warning: driver is sending image at %dx%d\n",
            fmt.fmt.pix.width, fmt.fmt.pix.height);

    CLEAR(req);
    req.count = 2;
    req.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
    req.memory = V4L2_MEMORY_MMAP;
    if (ioctl(fd, VIDIOC_REQBUFS, &req) == -1)
    {
        if (errno == EINVAL)
            fprintf(fp,"Video capturing or user mem map streaming is not supported\n");
        else
            perror("VIDIOC_REQBUFS");

        exit(EXIT_FAILURE);
    }

    buffers = calloc(req.count, sizeof(*buffers));
    for (int i = 0; i < req.count; i++)
    {
        CLEAR(buf);
        buf.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
        buf.memory = V4L2_MEMORY_MMAP;
        buf.index = i;
        xioctl(fd, VIDIOC_QUERYBUF, &buf);

        buffers[i].length = buf.length;
        buffers[i].start = v4l2_mmap(NULL, buf.length,
            PROT_READ | PROT_WRITE, MAP_SHARED,
            fd, buf.m.offset);

        if (MAP_FAILED == buffers[i].start)
        {
            perror("mmap");
            exit(EXIT_FAILURE);
        }
    }

    for (int i = 0; i < req.count; ++i)
    {
        CLEAR(buf);
        buf.type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
        buf.memory = V4L2_MEMORY_MMAP;
        buf.index = i;
        xioctl(fd, VIDIOC_QBUF, &buf);
    }
}

void StartCamera()
{
    type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
    xioctl(fd, VIDIOC_STREAMON, &type);
}

void StopCamera()
{
    type = V4L2_BUF_TYPE_VIDEO_CAPTURE;
    xioctl(fd, VIDIOC_STREAMOFF, &type);
}

void FreeCamera()
{
    for (int i = 0; i < req.count; ++i)
        v4l2_munmap(buffers[i].start, buffers[i].length);
    v4l2_close(fd);
    //av_free(queue.queueBuffer);

}


int read_packet(void* socket, uint8_t* buf1, int buf_size)
{
    memcpy(buf1, buffers[buf.index].start, framesis);

    return buf_size;
}


void Init()
{
    int result;
    fprintf(fp, "Init started\n");
    fflush(fp);
    unsigned char* buffer = (unsigned char*)av_malloc(INBUF_SIZE);
    fprintf(fp, "av_maloc\n");
    fflush(fp);

    result = av_dict_set(&dict, "video_size", "640x240", 0);
    fprintf(fp, "av_dict_set\n");
    fflush(fp);

    formatContext = avformat_alloc_context();
    fprintf(fp, "avformat_alloc_context\n");
    fflush(fp);
    ioContext = avio_alloc_context(buffer, INBUF_SIZE, 0, &newsockfd1, &read_packet, NULL, NULL);
    fprintf(fp, "avio_alloc_context\n");
    fflush(fp);

    formatContext->pb = ioContext;
    inputFormat = av_find_input_format("v4l2");
    avformat_open_input(&formatContext, NULL, inputFormat, &dict);

    codec = avcodec_find_decoder_by_name("mjpeg");
    context = avcodec_alloc_context3(codec);
    result = avcodec_open2(context, codec, NULL);

    fprintf(fp, "Init done\n");
    fflush(fp);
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
        //	__android_log_print(ANDROID_LOG_INFO,"jens", "In while loop");

        result = avcodec_receive_frame(context, &frame);
        src_width = frame.width;
        src_height = frame.height;
        if (result == AVERROR(EAGAIN) || result == AVERROR_EOF)
        {
            return;
        }
        else if (result < 0)
        {
            printf("Error during decoding\n");
            Free();
            exit(1);
        }
        //		__android_log_print(ANDROID_LOG_INFO,"jens", "checking frame number =1");
        // htc 10: My x 4, Indent = 501120, fair running, distance between pictures a little too small.
        // Edge: x3.2, Indent = 1500010, size OK, OK running, A small delay.
        double scaling = 1;
        int w = (int)(src_width * scaling);
        int h = (int)(src_height * scaling);

        if (context->frame_number == 1)
        {
            //		__android_log_print(ANDROID_LOG_INFO,"jens", "frame number = 1");
            scaleContext = sws_getContext(src_width, src_height, context->pix_fmt, w, h, dst_pix_fmt, SWS_BILINEAR, NULL, NULL, NULL);
            size = av_image_alloc(dst_data, dst_linesize, w, h, dst_pix_fmt, 32);
        }

        sws_scale(scaleContext, (const uint8_t* const*)frame.data, frame.linesize, 0, src_height, dst_data, dst_linesize);
        for (int k = 0; k < 640*240; k++)
        {
            fwrite(dst_data[0] + 4 * k, 1, 3, fpdata);
        }
    }

}

int Decode()
{
    fprintf(fp, "Decode\n");
    fflush(fp);

    int result;
    //	__android_log_print(ANDROID_LOG_INFO,"jens", "av_read_frame");
    result = av_read_frame(formatContext, &packet);
    fprintf(fp, "av_read_frame\n");
    fflush(fp);
    mTotalBytes += packet.size;
    mFrameNumber++;
    if ((mFrameNumber % 20) == 0)
        fprintf(fp,"Frame size: %d  Frame number: %d  Total bytes: %d  result: %d\n", packet.size, mFrameNumber, mTotalBytes, result);

        if (result == 0)
        {
            //		printf("avcodec_send_packet");
            result = avcodec_send_packet(context, &packet);
        }

        if (result < 0)
        {
            printf("!!!!!!!!!!!!!!!!!!!!!!!!!!Frame number: %d  result:%d\n", mFrameNumber, result);

            return 1;
        }

        //__android_log_print(ANDROID_LOG_INFO,"jens", "ProcessPacket");
        ProcessPacket(result);

        return 0;
}



int main()
{
    int result;
    struct timeval tv;
    int r;
    fp = fopen("/home/pi/cs.log", "w");
    fprintf(fp,"STARTING\n");
    fflush(fp);
    fpdata = fopen("/home/pi/image.raw", "w");
    int newsockfd = TcpListener(7912);

    InitCamera();
    StartCamera();
    sleep(2);

    fprintf(fp,"Here we go\n");
    fflush(fp);

    int nSentFrame = 0;
    int nFrame = 0;
    time_t sRef, s;
    int totalBytes = 0;

    sRef = time(NULL);
    int cnt = 0;
    while (1)
    {
        s = time(NULL);

        do
        {
            FD_ZERO(&fds);
            FD_SET(fd, &fds);

            /* Timeout. */
            tv.tv_sec = 2;
            tv.tv_usec = 0;

            r = select(fd + 1, &fds, NULL, NULL, &tv);
        } while ((r == -1 && (errno = EINTR)));
        if (r == -1)
        {
            perror("select");
            return errno;
        }
        Dequeue();
        int frameSize = buf.bytesused;
        framesis = frameSize;
        if (cnt == 0)
        {
            Init();
            cnt = 1;
        }
        else
            if ((nSentFrame % 20) == 0)
                Decode();
        //		fprintf(fp,"Frame size: %d\n", frameSize);
        nFrame++;
        if (frameSize > 0)
        {
            if ((nFrame & 1) == 0) // skip every second Frame
            {
                result = write(newsockfd, buffers[buf.index].start, frameSize);
                //			fprintf(fp,"write socket result: %d\n", result);
                if (result != frameSize)
                {
                    fprintf(fp,"************************** Error writing to socket: %d\n", errno);
                    break;
                }
                totalBytes += frameSize;
                nSentFrame++;
                if ((nSentFrame % 20) == 0)
                {
                    fprintf(fp,"Frame size: %d  Frame number: %d  Elapsed time: %ld  Frames per second: %f  Total bytes: %d\n", frameSize, nSentFrame, s - sRef, (float)nSentFrame / (s - sRef), totalBytes);
		    fflush(fp);
                }
            }
        }
        Enqueue();
    }

    close(newsockfd);

    StopCamera(fd);
    FreeCamera(fd);
    fflush(fp);
    return 0;
}
