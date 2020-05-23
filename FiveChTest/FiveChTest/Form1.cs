using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.IO;

namespace FiveChTest
{
    public partial class Form1 : Form
    {
        enum PictureType
        {
            Time,
            Auto,
            Cross
        }

        TcpClient client;

        PictureType pictureType;

        int noLines;
        int noChannels;
        int[] data;

        private MyPictureBox[] pictureBoxes = new MyPictureBox[8];

        public Form1()
        {
            data = new int[1024];
            noChannels = 6;
            pictureType = PictureType.Cross;

            switch (pictureType)
            {
                case PictureType.Time:
                    noLines = 1024;
                    break;
                case PictureType.Auto:
                    noLines = 401;
                    break;
                case PictureType.Cross:
                    noLines = 401;
                    break;

            }

            Initialize();
            InitializeComponent();

            ClientSize = new System.Drawing.Size(noLines + 20, 1100);
            IPAddress ipAddr = IPAddress.Any;
            client = new TcpClient();
            client.Connect("192.168.2.5", 7913);
           // client.Connect("127.0.0.1", 7913);
            Thread thread = new Thread(new ThreadStart(Communicate));
            thread.Name = "Communicate";
            thread.Start();
        }

        private void Initialize()
        {
            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                pictureBoxes[i] = new MyPictureBox();
                pictureBoxes[i].Initialize(new Point(10, 130 * i), new Size(noLines + 2, 130));
                this.Controls.Add(pictureBoxes[i]);
            }

        }

        private void Communicate()
        {
                NetworkStream stream = client.GetStream();
                BinaryReader reader = new BinaryReader(stream);

                while (true)
                {
                    try
                    {
                        lock (this)
                        {
                            for (int i = 0; i < noChannels; i++)
                            {
                                for (int j = 0; j < 1024; j++)
                                    data[j] = reader.ReadInt32();

                                if (pictureType == PictureType.Time)
                                {
                                    for (int j = 0; j < 1024; j++)
                                        pictureBoxes[i].data[j] = data[j];
                                    pictureBoxes[i].Invalidate();
                                }
                            }

                            for (int i = 0; i < noChannels; i++)
                            {
                                for (int j = 0; j < 401; j++)
                                {
                                    long dat = reader.ReadInt64();
                                    data[j] = (int)(100 * 10 * Math.Log10((double)dat));
                                }

                                if (pictureType == PictureType.Auto)
                                {
                                    for (int j = 0; j < 401; j++)
                                        pictureBoxes[i].data[j] = data[j];
                                    pictureBoxes[i].Invalidate();
                                }
                            }

                            for (int i = 0; i < noChannels - 1; i++)
                            {
                                for (int j = 0; j < 401; j++)
                                {
                                    long datare = reader.ReadInt64();
                                    long dataim = reader.ReadInt64();
                                    data[j] = (int)(1000 * Math.Atan2((double)dataim, (double)datare));
                                }

                                if (pictureType == PictureType.Cross)
                                {
                                    for (int j = 0; j < 401; j++)
                                        pictureBoxes[i].data[j] = data[j];
                                    pictureBoxes[i].Invalidate();
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {

                        Console.WriteLine(e.Message);
                        Console.WriteLine(DateTime.Now);
                    }
                }
            }
        }
    }

