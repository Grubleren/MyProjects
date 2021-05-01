#pragma once

#include <jni.h>
#include"dll_export.h"
#include "GLES2/gl2.h"

#ifdef __cplusplus
extern "C" {
#endif

    void Initialize(char*, int, int, int);

    int read_packet(void* socket, uint8_t* buf, int buf_size);

    void Init(char* ipAddr, int portno, int width, int height);
    void* ProcessJpegImage(void* vargp);
    int Decode();
    void ProcessPacket(int result);
    void Free();

    void OnDrawFrame();
    void OnSurfaceChanged(jint x, jint y, jint width, jint height);
    void OnSurfaceCreated();

    int createFBOTexture(int width, int height);
    int createTexture(int width, int height);
    int loadShader(GLuint shader_N, GLint* shader_L, const char* const* shaderSource, int iType);


#ifdef __cplusplus
}
#endif
