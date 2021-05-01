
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

#define SA struct sockaddr

FILE* fp;

int  TcpClient(char* ipAddr, int portno)
{
    int sockfd;
    struct sockaddr_in servaddr;

    // socket create and varification
    sockfd = socket(AF_INET, SOCK_STREAM, 0);
    if (sockfd == -1)
    {
        fprintf(fp, "Socket creation failed...\n");
        exit(0);
    }
    else
        fprintf(fp, "Socket successfully created...\n");

    bzero(&servaddr, sizeof(servaddr));
    servaddr.sin_family = AF_INET;
    servaddr.sin_addr.s_addr = inet_addr(ipAddr);
    servaddr.sin_port = htons(portno);

    // connect the client socket to server socket
    if (connect(sockfd, (SA*)&servaddr, sizeof(servaddr)) != 0)
    {
        fprintf(fp, "Connection with the server failed...\n");
        exit(0);
    }
    else
        fprintf(fp, "Connected to the server...\n");
    //*********************************************************************************

    return sockfd;
}

int TcpListener(int portno)
{
    int sockfd;
    struct sockaddr_in serv_addr, cli_addr;

    sockfd = socket(AF_INET, SOCK_STREAM, 0);
    if (sockfd == -1)
    {
        fprintf(fp, "Socket creation failed...\n");
        fflush(fp);
        exit(0);
    }
    else
        fprintf(fp, "Socket successfully created...\n");

    bzero(&serv_addr, sizeof(serv_addr));
    serv_addr.sin_family = AF_INET;
    serv_addr.sin_addr.s_addr = htonl(INADDR_ANY);
    serv_addr.sin_port = htons(portno);

    if (bind(sockfd, (struct sockaddr*)&serv_addr, sizeof(serv_addr)) < 0)
    {
        fprintf(fp, "ERROR on binding...\n");
        fflush(fp);
        exit(0);
    }
    else
        fprintf(fp, "Binding successful...\n");

    listen(sockfd, 5);

    return sockfd;
}

int main()
{
    int sockfd;
    struct sockaddr_in  cli_addr;
    socklen_t clilen;
    int newsockfd;

    fp = fopen("ps.log", "a");
    fprintf(fp,"STARTING\n");

    char buf[2];
    int result;
    sockfd = TcpListener(7911);

    while(1)
    {
        fprintf(fp,"Waiting for client\n");
        fflush(fp);

        clilen = sizeof(cli_addr);
        newsockfd = accept(sockfd, (struct sockaddr*)&cli_addr, &clilen);
        if (newsockfd < 0)
        {
            fprintf(fp, "ERROR on accept...\n");
            fflush(fp);
            exit(0);
        }
        else
            fprintf(fp, "Client accepted...\n");

        int running = 1;
        while (running)
        {
            result = read(newsockfd, buf, 2);
            fprintf(fp,"%c  %c\n", buf[0], buf[1]);
            fflush(fp);
            if (result > 0)
            {
                if (buf[0] == 'c' && buf[1] == 's')
                    system("/home/pi/cs &");
            }
	    else
		running = 0;
        }

        fprintf(fp, "Going down\n");
        fflush(fp);
        close(newsockfd);
    }
    return 0;
}

