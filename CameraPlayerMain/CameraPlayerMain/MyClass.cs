using Android.App;
using Android.Graphics;
using Android.Opengl;
using Android.Runtime;
using Android.Util;
using Android.Views;
using Javax.Microedition.Khronos.Opengles;
using Renci.SshNet;
using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;

namespace JH.Applications
{
    public class MyClass : Java.Lang.Object, GLSurfaceView.IRenderer
    {
        static MyClass instance;
        Activity activity;
        GLSurfaceView surfaceView;
        int cameraWidth = 640;
        int cameraHeight = 240;

        public static MyClass Instance()
        {
            instance = new MyClass();
            return instance;
        }

        public void InitViews(Activity activity)
        {
            this.activity = activity;

            surfaceView = (GLSurfaceView)activity.FindViewById(Resource.Id.surfaceView);

            StartCameraStreamer();
            Initialize("192.168.0.8", 7912, cameraWidth, cameraHeight);
            // GLSurfaceView dimesions
            DisplayMetrics displayMetrics = activity.Resources.DisplayMetrics;
            int width = displayMetrics.WidthPixels;
            int height = displayMetrics.HeightPixels;
            double ar = (double)height / width;
            if (ar < (double)cameraHeight / cameraWidth)
                width = height * cameraWidth / cameraHeight;
            else
                height = width * cameraHeight / cameraWidth;
            ViewGroup.LayoutParams lp = surfaceView.LayoutParameters;
            lp.Width = width;
            lp.Height = height;
            surfaceView.LayoutParameters = lp;

            surfaceView.PreserveEGLContextOnPause = true;
            surfaceView.SetEGLContextClientVersion(2);
            surfaceView.SetRenderer(this);
            surfaceView.RenderMode = Rendermode.Continuously;
        }

        void StartCameraStreamer()
        {
            try
            {
                TcpClient client = new TcpClient();
                client.Connect("192.168.0.8", 7911);
                NetworkStream stream = client.GetStream();
                byte[] buf = new byte[2];
                buf[0] = (byte)'c';
                buf[1] = (byte)'s';
                stream.Write(buf, 0, 2);
                client.Close();
                Thread.Sleep(5000);
            }
            catch (Exception e)
            {
                string trace = e.StackTrace;
                Log.Verbose("jens", trace);
                Log.Verbose("jens", e.Message);
            }

        }

        public void OnDrawFrame(IGL10 gl)
        {
            OnDrawFrame();
        }

        public void OnSurfaceChanged(IGL10 gl, int width, int height)
        {
            OnSurfaceChanged(0, 0, width, height);
        }

        public void OnSurfaceCreated(IGL10 gl, Javax.Microedition.Khronos.Egl.EGLConfig config)
        {
            OnSurfaceCreated();
        }

        [DllImport("libCameraPlayer.so")]
        private static extern void OnDrawFrame();
        [DllImport("libCameraPlayer.so")]
        private static extern void OnSurfaceChanged(int x, int y, int width, int height);
        [DllImport("libCameraPlayer.so")]
        private static extern void OnSurfaceCreated();
        [DllImport("libCameraPlayer.so")]
        private static extern void Initialize(String ipAddr, int portno, int width, int height);

    }
}