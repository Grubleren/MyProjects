using System;
using System.Runtime.InteropServices;

namespace suffolk
{
    public unsafe class TcpServer
    {
        [DllImport("tcpserver.dll", EntryPoint = "TcpServerInit", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Init(ref int sock, ref int conn, int port);

        public static void Read(int conn, byte[] buffer, int length)
        {
            fixed (byte* pBuffer = buffer)
                ReadA(conn, pBuffer, length);
        }

        [DllImport("tcpserver.dll", EntryPoint = "TcpServerRead", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ReadA(int conn, byte* pBuffer, int length);

        public static void Send(int conn, byte[] buffer, int length)
        {
            fixed (byte* pBuffer = buffer)
                SendA(conn, pBuffer, length);
        }

        [DllImport("tcpserver.dll", EntryPoint = "TcpServerSend", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SendA(int conn, byte* pBuffer, int length);

        [DllImport("tcpserver.dll", EntryPoint = "TcpServerClose", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Close(int sock, int conn);

    }
}
