using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using JH.Applications;
using System.Threading;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using NAudio.Wave;

namespace WindowsFormsApplication3
{
    public partial class Form1 : Form
    {
        AxgcxCtrl gcx;
        BKData[] bkData;
        int M;
        int N;
        int fs;
        int fsnew;
        int delta;
        double fsd;
        double bf;
        public Form1()
        {
            InitializeComponent();
            M = 12;
            N = 1 << M;
            fs = 48000;
            fsnew = 100;
            delta = fs / fsnew;
            fsd = (double)fs / delta;
            gcx = axgcxCtrl1;
            SetupGCX();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            FileStream stream = new FileStream(@"c:/users/jhee/desktop/march/sousa/s1/s01.mp3", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            FileStream streamOut = new FileStream(@"c:/users/jhee/desktop/s.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);

            Complex[] dataC = new Complex[N];
            float[] autospec = new float[N];
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            int count = 0;
            int i = 0;
            int n = 0;
            double[] Y = new double[100000];

            string ext = Path.GetExtension(stream.Name);
            int[] dat = new int[10000];
            MusicReader musicReader = null;
            if (ext == ".mp3")
                musicReader = new Mp3Reader(stream);
            else if (ext == ".wav")
                musicReader = new WavReader(reader);
            else
                throw new InvalidDataException();

            double[] input = new double[10000];
            Complex[] state = Init_Fft_JH(M);

            while (stream.Position < stream.Length)
            {
                int nInput = musicReader.ReadBuffer(dat);
                for (int i1 = 0; i1 < nInput; i1++)
                {
                    double x = dat[i1] * 1e-8;

                    if (count == delta - 1)
                    {
                        dataC[i].re = x;
                        dataC[i].im = 0;

                        if (i == N - 1)
                        {
                            FftFwd_JH(M, dataC, state);
                            for (int j = N / 2; j < N; j++)
                            {
                                dataC[j - N / 2].im *= -1;
                                dataC[j].re = 0;
                                dataC[j].im = 0;
                            }
                            FftFwd_JH(M, dataC, state);
                            for (int j = 0; j < N; j++)
                            {
                                dataC[j].re = Math.Sqrt(dataC[j].re * dataC[j].re + dataC[j].im * dataC[j].im);
                                dataC[j].im = 0;
                            }
                            FftFwd_JH(M, dataC, state);
                            for (int j = 0; j < N; j++)
                            {
                                autospec[j] = (float)(dataC[j].re * dataC[j].re + dataC[j].im * dataC[j].im);
                            }
                            double max = 0;
                            int maxi = 0;
                            for (int j = 65; j < 100; j++)
                            {
                                if (autospec[j] > max)
                                {
                                    max = autospec[j];
                                    maxi = j;
                                }
                            }
                            for (int j = 130; j < 200; j++)
                            {
                                if (autospec[j] > max)
                                {
                                    max = autospec[j];
                                    maxi = j;
                                }
                            }
                            bf = (double)maxi / N * 100 * 60;
                            if (maxi >= 130)
                                bf /= 2;
                            bkData[0].SetVector(DataDirectionType.DataDirectionZ, 1, autospec);
                            Thread.Sleep(1000000);
                            i = -1;
                        }
                        i++;
                        count = -1;
                    }
                    count++;
                }
            }

            reader.Close();
            writer.Close();

            //Invoke(new Action(() => Close()));
        }

        int BitReverse(int M, int num)
        {
            int result = 0;

            for (int i = 0; i < M; i++)
            {
                result = (result << 1) + (num & 1);
                num = num >> 1;
            }
            return result;
        } // BitReverse

        Complex[] Init_Fft_JH(int M)
        {
            double PI = 4 * Math.Atan(1.0);
            int N = 1 << M;
            Complex[] W = new Complex[N / 2 * 2];
            for (int i = 0; i < W.Length; i++)
                W[i] = new Complex();

            for (int i = 0; i < N / 2; i++)
            {
                W[i].re = Math.Cos(2 * PI / N * i);
                W[i].im = -Math.Sin(2 * PI / N * i);
            }

            return W;

        } // Init


        void FftFwd_JH(int M, Complex[] X, Complex[] W)
        {
            int N = 1 << M;
            Complex T = new Complex();

            for (int i = 0; i < N; i++)
            {
                int j = BitReverse(M, i);
                if (i < j)
                {
                    T.re = X[i].re;
                    T.im = X[i].im;
                    X[i].re = X[j].re;
                    X[i].im = X[j].im;
                    X[j].re = T.re;
                    X[j].im = T.im;
                }
            }

            int l1;
            int l2 = 1;

            Complex w;

            int phi = 0;
            int dphi = N >> 1;

            for (int l = 0; l < M; l++)
            {
                l1 = l2;
                l2 <<= 1;
                phi = 0;
                for (int j = 0; j < l1; j++)
                {
                    w = W[phi];
                    for (int i = j; i < N; i += l2)
                    {
                        int i1 = i + l1;

                        T.re = X[i1].re * w.re - X[i1].im * w.im;
                        T.im = X[i1].re * w.im + X[i1].im * w.re;

                        X[i1].re = X[i].re - T.re;
                        X[i1].im = X[i].im - T.im;
                        X[i].re += T.re;
                        X[i].im += T.im;
                    }
                    phi += dphi;
                }
                dphi >>= 1;
            }
        } // Fft
        double FindBeatFrequency(double[] Y, double startGuess)
        {
            double[] hlm;
            double ny = 2;
            double my;
            double tau = 1;
            double eps1 = 0;
            double eps2 = 0;
            double rho;
            bool found;
            int k = 0;

            SolveNbyN solve = new SolveNbyN();


            int N = 1000;
            int order = 4;

            double[] H = new double[N];
            double[] Hnew = new double[N];
            double[] f = new double[N];
            double[,] J = new double[N, order];
            double[,] matrix = new double[order, order];
            double[,] mtx = new double[order, order];
            double[] vector = new double[order];
            double[] vec = new double[order];
            double[] D = new double[N];
            for (int i = 0; i < N; i++)
                D[i] = Y[i];

            double[] x = new double[order];
            double[] xnew = new double[order];
            x[0] = 1727;
            x[1] = 1.0 / startGuess / 4;
            x[2] = 0;
            x[3] = 3322;

            CalcH(x, H);

            Console.WriteLine("Error:  {0}", ErrordB(H, D));

            CalcFunction(D, H, f);
            CalcJacobi(x, D, H, J);
            CalcMatrix(J, matrix);
            CalcVector(J, f, vector);
            found = AbsMax(vector) < eps1;
            my = tau * MaxDiagonal(matrix);
            while (!found && k < 500)
            {
                k++;
                Negate(vector, vec);
                CalcMtx(matrix, my, mtx);
                solve.Solve(mtx, vec, out hlm);
                VectorSum(x, hlm, xnew);
                foreach (double xn in xnew)
                    Console.WriteLine(xn);
                CalcH(xnew, Hnew);
                rho = (F(D, H) - F(D, Hnew)) / L(my, hlm, vector);
                if (rho > 0)
                {
                    CopyVector(xnew, x);
                    CopyVector(Hnew, H);
                    CalcFunction(D, Hnew, f);
                    CalcJacobi(x, D, Hnew, J);
                    CalcMatrix(J, matrix);
                    CalcVector(J, f, vector);
                    found = AbsMax(vector) <= eps1;
                    my *= Math.Max(0.33333, 1 - Math.Pow(2 * rho - 1, 3));
                    ny = 2;
                }
                else
                {
                    my *= ny;
                    ny *= 2;
                }
            }

            Console.WriteLine("Error:  {0}", ErrordB(Hnew, D));


            return x[1] * 100;

            //Console.WriteLine("Finito");

        }

        void CalcMatrix(double[,] J, double[,] matrix)
        {
            for (int i = 0; i < J.GetLength(1); i++)
                for (int k = 0; k < J.GetLength(1); k++)
                {
                    matrix[i, k] = 0;
                    for (int j = 0; j < J.GetLength(0); j++)
                        matrix[i, k] += J[j, i] * J[j, k];
                }
        }

        void CalcVector(double[,] J, double[] f, double[] vector)
        {
            for (int i = 0; i < J.GetLength(1); i++)
            {
                vector[i] = 0;
                for (int j = 0; j < J.GetLength(0); j++)
                    vector[i] += J[j, i] * f[j];
            }
        }

        double AbsMax(double[] v)
        {
            double max = 0;
            for (int i = 0; i < v.Length; i++)
                if (Math.Abs(v[i]) > max)
                    max = Math.Abs(v[i]);

            return max;
        }

        double MaxDiagonal(double[,] m)
        {
            double max = double.MinValue;

            for (int i = 0; i < m.GetLength(0); i++)
                if (m[i, i] > max)
                    max = m[i, i];

            return max;

        }

        void Negate(double[] v1, double[] v2)
        {
            for (int i = 0; i < v1.Length; i++)
                v2[i] = -v1[i];
        }

        void CalcMtx(double[,] matrix, double my, double[,] mtx)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
                for (int j = 0; j < matrix.GetLength(1); j++)
                    mtx[i, j] = matrix[i, j];

            for (int i = 0; i < mtx.GetLength(0); i++)
                mtx[i, i] += my;
        }

        void VectorSum(double[] x, double[] hlm, double[] xnew)
        {
            for (int i = 0; i < x.Length; i++)
                xnew[i] = x[i] + hlm[i];

        }

        double SumSqr(double[] f)
        {
            double sum = 0;
            for (int i = 0; i < f.Length; i++)
                sum += f[i] * f[i];

            return sum;
        }

        void CopyVector(double[] xnew, double[] x)
        {
            for (int i = 0; i < x.Length; i++)
                x[i] = xnew[i];
        }

        double L(double my, double[] hlm, double[] vector)
        {
            double l = 0;
            for (int i = 0; i < hlm.Length; i++)
                l += (hlm[i] * my - vector[i]) * hlm[i];

            return 0.5 * l;
        }

        double F(double[] D, double[] H)
        {
            double[] f = new double[D.Length];

            CalcFunction(D, H, f);

            return SumSqr(f);
        }

        void CalcFunction(double[] D, double[] H, double[] v)
        {
            for (int i = 0; i < D.Length; i++)
                v[i] = H[i] - D[i];
        }

        void CalcJacobi(double[] x, double[] D, double[] H, double[,] f)
        {
            int P = x.Length;

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < P; k++)
                {
                    if (k == 0)
                        f[j, k] = (H[j] - x[3]) / x[0];
                    else if (k == 1)
                        f[j, k] = 2 * Math.PI * j * x[0] * Math.Cos(2 * Math.PI * x[1] * j + x[2]);
                    else if (k == 2)
                        f[j, k] = x[0] * Math.Cos(2 * Math.PI * x[1] * j + x[2]);
                    else if (k == 3)
                        f[j, k] = 1;
                }
            }

        }

        void CalcH(double[] x, double[] H)
        {
            for (int i = 0; i < H.Length; i++)
            {
                H[i] = x[0] * Math.Sin(2 * Math.PI * x[1] * i + x[2]) + x[3];
            }
        }

        double ErrordB(double[] h, double[] D)
        {
            double max = 0;
            double diff = 0;
            for (int j = 0; j < h.Length; j++)
            {
                diff = Math.Abs(h[j] - D[j]);
                if (double.IsNaN(diff) || double.IsInfinity(diff))
                    diff = 0;

                if (diff > max)
                {
                    max = diff;
                }
            }
            return max;
        }

        void SetupGCX()
        {
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";
            bkData = new BKData[1];
            gcx.detachAllData();
            for (int i = 0; i < 1; i++)
            {
                bkData[i] = new BKData();
                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Window");

                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Window");
                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Window");


                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

                bkData[i].set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);


                bkData[i].Initialize(N, 1, NumericFormat.NumericFormatSingle);

                bkData[i].XAxis.InitializeAsLinear(N, 0, (double)fsd / N, "");


                bkData[i].set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                bkData[i].set_AttributeValue(function, functionAttributeGroup, "power", true);
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);
                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "spectralUnit", "PWR");

                bkData[i].set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);
                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "Jeppe", "Programmer");

                gcx.attachData(bkData[i]);
            }

            IGcxAxisX xaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("XAXIS") as IGcxAxisX;
            tagDouble2 rangex = new tagDouble2();
            xaxis.AxisType = GcxAxisType.AxisLinear;
            rangex.max = 5;
            rangex.min = 0;
            xaxis.SetRange(rangex);
            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisLinear;
            range.max = 25;
            range.min = 0;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

        private static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }

        abstract class MusicReader
        {
            public abstract int ReadBuffer(int[] data);
        }

        class Mp3Reader : MusicReader
        {
            IMp3FrameDecompressor decompressor;
            ReadFullyStream RFSt;
            Mp3Frame frame;
            byte[] buffer = new byte[1 << 16];

            public Mp3Reader(FileStream stream)
            {
                RFSt = new ReadFullyStream(stream);
                frame = Mp3Frame.LoadFromStream(RFSt);
                decompressor = CreateFrameDecompressor(frame);
                int nBytes = decompressor.DecompressFrame(frame, buffer, 0);
            }

            public override int ReadBuffer(int[] data)
            {
                int nInput = 0;
                frame = Mp3Frame.LoadFromStream(RFSt);
                if (frame != null)
                {
                    int nBytes = decompressor.DecompressFrame(frame, buffer, 0);

                    nInput = nBytes / 4;

                    for (int i = 0; i < nInput; i++)
                    {
                        data[i] = (short)((buffer[4 * i + 1] << 8) | buffer[4 * i]);
                    }
                    return nInput;
                }
                else
                    throw new InvalidDataException();

            }
        }

        class WavReader : MusicReader
        {
            BinaryReader reader;
            WaveIO waveIO;
            int[] buffer;

            public WavReader(BinaryReader reader)
            {
                this.reader = reader;
                waveIO = new WaveIO();
                waveIO.ReadWaveFileInfo(reader);
                reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                buffer = new int[1000];
            }

            public override int ReadBuffer(int[] data)
            {
                int nInput;
                int nLeftOver = (int)((waveIO.DataSize - (reader.BaseStream.Position - waveIO.DataStart)) / waveIO.BlockAlign);
                if (nLeftOver > 1000)
                    nInput = 1000;
                else
                    nInput = nLeftOver;

                if (waveIO.BlockAlign / waveIO.NumberOfChannels == 2)
                {
                    if (waveIO.NumberOfChannels == 1)
                    {
                        for (int i = 0; i < nInput; i++)
                            data[i] = reader.ReadInt16();
                    }
                    else
                    {
                        for (int i = 0; i < nInput; i++)
                        {
                            data[i] = reader.ReadInt16();
                            reader.ReadInt16();
                        }
                    }
                }
                else
                {
                    if (waveIO.NumberOfChannels == 1)
                    {
                        for (int i = 0; i < nInput; i++)
                            data[i] = reader.ReadInt32();
                    }
                    else
                    {
                        for (int i = 0; i < nInput; i++)
                        {
                            data[i] = reader.ReadInt32();
                            reader.ReadInt32();
                        }
                    }
                }

                return nInput;
            }
        }
    }
}


namespace NAudio.Wave
{
    public class ReadFullyStream : Stream
    {
        private Stream sourceStream;
        private long pos; // psuedo-position 
        private byte[] readAheadBuffer;
        private int readAheadLength;
        private int readAheadOffset;


        public ReadFullyStream(Stream sourceStream)
        {
            this.sourceStream = sourceStream;
            this.readAheadBuffer = new byte[4096];
        }
        public override bool CanRead
        {
            get { return true; }
        }


        public override bool CanSeek
        {
            get { return false; }
        }


        public override bool CanWrite
        {
            get { return false; }
        }


        public override void Flush()
        {
            throw new InvalidOperationException();
        }


        public override long Length
        {
            get { return pos; }
        }


        public override long Position
        {
            get
            {
                return pos;
            }
            set
            {
                throw new InvalidOperationException();
            }
        }




        public override int Read(byte[] buffer, int offset, int count)
        {
            int bytesRead = 0;
            while (bytesRead < count)
            {
                int readAheadAvailableBytes = readAheadLength - readAheadOffset;
                int bytesRequired = count - bytesRead;
                if (readAheadAvailableBytes > 0)
                {
                    int toCopy = Math.Min(readAheadAvailableBytes, bytesRequired);
                    Array.Copy(readAheadBuffer, readAheadOffset, buffer, offset + bytesRead, toCopy);
                    bytesRead += toCopy;
                    readAheadOffset += toCopy;
                }
                else
                {
                    readAheadOffset = 0;
                    readAheadLength = sourceStream.Read(readAheadBuffer, 0, readAheadBuffer.Length);
                    //Debug.WriteLine(String.Format("Read {0} bytes (requested {1})", readAheadLength, readAheadBuffer.Length)); 
                    if (readAheadLength == 0)
                    {
                        break;
                    }
                }
            }
            this.pos += bytesRead;
            return bytesRead;
        }


        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new InvalidOperationException();
        }


        public override void SetLength(long value)
        {
            throw new InvalidOperationException();
        }


        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new InvalidOperationException();
        }


        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}

