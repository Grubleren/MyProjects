using System;
using System.IO;
using System.Threading;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Audio
{
    /// <summary>
    /// Summary description for SoundPlayer class.
    /// </summary>
    public class SoundPlayer : IDisposable
    {
        /// <summary>
        /// In the constructor we make a thread so we can return immediately from Play 
        /// </summary>
        public SoundPlayer()
        {
            playThread = new Thread(new ThreadStart(DoPlayThread));
            playThread.Name = "SoundPlay";
            playThread.Start();

            invalidSamplingFrequency = "Sound player: Invalid sampling frequency: ";
            invalidFileFormat = "Sound player: Invalid file format or trying to read past end of sound data";
            problemStarting = "Sound player: Problem starting playing sound";
            problemFinishing = "Sound player: Problem finishing playing sound";
        }

        /// <summary>
        /// Delegate to use with the <see cref="PlayingError"/> event. 
        /// </summary>
        public delegate void PlayingErrorEventHandler(string error);

        /// <summary>
        /// Playing error event where clients can register a <see cref="PlayingErrorEventHandler"/>
        /// in order to notify the user about the problem.
        /// </summary>
        public event PlayingErrorEventHandler PlayingError;

        /// <summary>
        /// Delegate to use with the <see cref="Finished"/> event. 
        /// </summary>
        public delegate void FinishedEventHandler(object sender, EventArgs args);

        /// <summary>
        /// Finished event where clients can register a <see cref="FinishedEventHandler"/> 
        /// in order to execute some actions.
        /// </summary>
        public event FinishedEventHandler Finished;

        /// <summary>
        /// Delegate to use with the <see cref="StartPlayingEvent"/> event. 
        /// </summary>
        public delegate void StartPlayingEventHandler(object sender, EventArgs args);

        /// <summary>
        /// Finished event where clients can register a <see cref="StartPlayingEventHandler"/> 
        /// in order to execute some actions.
        /// </summary>
        public event StartPlayingEventHandler StartPlayingEvent;

        /// <summary>
        /// Delegate to use with the <see cref="BufferPlayedEvent"/> event. 
        /// </summary>
        public delegate void BufferPlayedEventHandler(object sender, EventArgs args);

        /// <summary>
        /// Finished event where clients can register a <see cref="BufferPlayedEventHandler"/> 
        /// in order to execute some actions.
        /// </summary>
        public event BufferPlayedEventHandler BufferPlayedEvent;

        /// <summary>
        /// Plays the whole file from start to end
        /// </summary>
        /// <param name="file">File name of the wav file</param>
        /// <param name="finishedEventHandler">Fired when the play back is finished</param>
        /// <param name="playingErrorHandler">Fired when an error is detected</param>
        /// <param name="repeat">If true the player repeats playing the file</param>
        /// <returns>Returns false if already playing, true if able to play</returns>
        public bool Play(string[] myFiles, FinishedEventHandler finishedEventHandler, PlayingErrorEventHandler playingErrorHandler, bool repeat)
        {
            if (playingSound)
                return false;
            playingSound = true;
            this.myFiles = myFiles;
            if (myFiles == null)
                return false;
            numberOfFiles = myFiles.Length;
            currentFileNumber = 0;
            this.finishedEventHandler = finishedEventHandler;
            this.playingErrorHandler = playingErrorHandler;
            this.repeat = repeat;
            startTime = -1;
            stopTime = -1;
            selection = false;
            playEvent.Set();
            return true;
        }

        /// <summary>
        /// Plays the file from start to stop
        /// </summary>
        /// <param name="file">File name of the wav file</param>
        /// <param name="finishedEventHandler">Fired when the play back is finished</param>
        /// <param name="playingErrorHandler">Fired when an error is detected</param>
        /// <param name="startTime">Start of play back in seconds from the start of the file</param>
        /// <param name="stopTime">Stop of play back in seconds from the start of the file</param>
        /// <param name="repeat">If true the player repeats playing the file from start to stop</param>
        /// <returns>Returns false if already playing, true if able to play</returns>
        public bool Play(string[] myFiles, FinishedEventHandler finishedEventHandler, PlayingErrorEventHandler playingErrorHandler, double startTime, double stopTime, bool repeat)
        {
            if (playingSound)
                return false;
            playingSound = true;
            this.myFiles = myFiles;
            if (myFiles == null)
                return false;
            numberOfFiles = myFiles.Length;
            currentFileNumber = 0;
            this.finishedEventHandler = finishedEventHandler;
            this.playingErrorHandler = playingErrorHandler;
            this.startTime = startTime;
            this.stopTime = stopTime;
            selection = true;
            this.repeat = repeat;
            playEvent.Set();
            return true;
        }

        /// <summary>
        /// Start playing the file and fill the buffer to the underlying player
        /// </summary>
        private void StartPlaying()
        {
            string fileName = null;

            noOfSamples = 0;
            totalReleasedSamples = 0;
            samplingFrequency = 0;

            lock (this)
            {
                OnStartPlaying();
                // Somebody may just have stopped the sound player
                if (!playingSound)
                    return;

                // We only wish to add the eventhandler once in case more than one file is to be played
                Finished -= finishedEventHandler;
                Finished += finishedEventHandler;
                PlayingError -= playingErrorHandler;
                PlayingError += playingErrorHandler;

                fileName = myFiles[currentFileNumber];
                fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                r = new BinaryReader(fs);

                // Read the header, and extract necessary information
                WavHeader wavHeader = new WavHeader(r);
                if (!wavHeader.Read())
                {
                    if (PlayingError != null)
                        PlayingError(invalidFileFormat);
                    LocalStopPlaying();
                    OnFinished();
                    return;
                }

                channels = (SoundCardMode)wavHeader.NumberOfChannels;
                samplingFrequency = (int)wavHeader.SamplingFrequency;
                blockAlign = wavHeader.BlockAlign;
                int bytesPerSamplePerChannel = blockAlign / (int)channels;

                if (bytesPerSamplePerChannel != 2)
                {
                    if (PlayingError != null)
                        PlayingError(invalidFileFormat);
                    LocalStopPlaying();
                    OnFinished();
                    return;
                }

                if (samplingFrequency <= 0)
                {
                    if (PlayingError != null)
                        PlayingError(invalidSamplingFrequency + samplingFrequency.ToString() + " Hz");
                    LocalStopPlaying();
                    OnFinished();
                    return;
                }

                // Whenever we use samples it is samples per channel
                // Remember whenever we read from the binary reader we read bytes
                // Number of bytes = samples per channel * blockAlign

                int totalNumberOfSamples = (int)wavHeader.SamplesPerChannel;

                if (selection)
                {
                    if (numberOfFiles == 1)
                    {
                        if (stopTime * samplingFrequency > totalNumberOfSamples)
                        {
                            noOfSamples = (int)(totalNumberOfSamples - startTime * samplingFrequency);
                        }
                        else
                        {
                            noOfSamples = (int )((stopTime - startTime) * samplingFrequency);
                        }

                        if (startTime * samplingFrequency > totalNumberOfSamples || noOfSamples <= 0)
                        {
                            if (PlayingError != null)
                                PlayingError(invalidFileFormat);
                            LocalStopPlaying();
                            OnFinished();
                            return;
                        }

                        r.BaseStream.Seek((int )(startTime * samplingFrequency * blockAlign), SeekOrigin.Current);
                    }
                    else if (currentFileNumber == 0)
                    {
                        noOfSamples = (int)(totalNumberOfSamples - startTime * samplingFrequency);

                        if (noOfSamples <= 0)
                        {
                            if (PlayingError != null)
                                PlayingError(invalidFileFormat);
                            LocalStopPlaying();
                            OnFinished();
                            return;
                        }

                        r.BaseStream.Seek((int)(startTime * samplingFrequency * blockAlign), SeekOrigin.Current);
                    }
                    else if (currentFileNumber == numberOfFiles - 1)
                    {
                        noOfSamples = (int)(stopTime * samplingFrequency);

                        if (noOfSamples <= 0)
                        {
                            if (PlayingError != null)
                                PlayingError(invalidFileFormat);
                            LocalStopPlaying();
                            OnFinished();
                            return;
                        }

                        r.BaseStream.Seek(wavHeader.StartPositionOfData, SeekOrigin.Begin);
                    }
                    else
                    {
                        noOfSamples = totalNumberOfSamples;

                        r.BaseStream.Seek(wavHeader.StartPositionOfData, SeekOrigin.Begin);
                    }

                }
                else
                {
                    noOfSamples = totalNumberOfSamples;

                    r.BaseStream.Seek(wavHeader.StartPositionOfData, SeekOrigin.Begin);
                }

                baseStreamPosition = r.BaseStream.Position;

                // bufferLength is one second samples
                bufferSampleLength = samplingFrequency;

                buffers = new IntPtr[maxNoOfBuffers];
                
                for (int i = 0; i < buffers.Length; i++)
                {
                    buffers[i] = GlobalAlloc(GMEM_FIXED, bufferSampleLength * blockAlign);
                }
                freeBuffers = maxNoOfBuffers;
                firstFreeBuffer = 0;
                samplesRemainingToBePlayed = noOfSamples;
                try
                {
                    mySoundOut = new WaveOut(samplingFrequency, channels);
                    mySoundOut.Finished += new WaveOut.FinishedEventHandler(mySoundOut_Finished);
                    ReadAndPlay();
                }
                catch
                {
                    if (PlayingError != null)
                        PlayingError(problemStarting);
                    LocalStopPlaying();
                    OnFinished();
                    return;
                }
            }
        } // StartPlaying

        /// <summary>
        /// After StartPlaying the underlying player takes over and fills up
        /// the buffer when some samples are released
        /// When all samples have been played the player continues from the start
        /// if repeat is true othterwise the player stops
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args">Tells how many samples have been released</param>
        private void mySoundOut_Finished(object sender, SoundCardEventArgs args)
        {
            lock (this)
            {
                try
                {
                    int released;
                    released = args.Released;
                    totalReleasedSamples += released;

                    if (BufferPlayedEvent != null)
                        BufferPlayedEvent(this, null);

                    freeBuffers += released / bufferSampleLength;
                    freeBuffers += released % bufferSampleLength != 0 ? 1 : 0;

                    if (totalReleasedSamples != noOfSamples && playingSound)
                    {
                        if (samplesRemainingToBePlayed > 0)
                        {
                            ReadAndPlay();
                        }
                    }
                    else if (playingSound)
                    {
                        LocalStopPlaying();
                        currentFileNumber++;
                        if (currentFileNumber < numberOfFiles)
                        {
                            playingSound = true;
                            playEvent.Set();
                        }
                        else if (repeat)
                        {
                            currentFileNumber = 0;
                            playingSound = true;
                            playEvent.Set();
                        }
                        else
                        {
                            OnFinished();
                        }
                    }
                }
                catch
                {
                    if (PlayingError != null)
                        PlayingError(problemFinishing);
                    LocalStopPlaying();
                    OnFinished();
                    return;
                }
            }
        }

        /// <summary>
        /// Reads form the file and fills up the buffer
        /// </summary>
        private void ReadAndPlay()
        {
            int samplesInBuffer;

            while (freeBuffers > 0 && samplesRemainingToBePlayed > 0)
            {
                if (samplesRemainingToBePlayed >= bufferSampleLength)
                    samplesInBuffer = bufferSampleLength;
                else
                    samplesInBuffer = samplesRemainingToBePlayed;

                byte[] buf = r.ReadBytes(samplesInBuffer * blockAlign);

                Marshal.Copy(buf, 0, buffers[firstFreeBuffer], samplesInBuffer * blockAlign);

                mySoundOut.Play(buffers[firstFreeBuffer], samplesInBuffer);

                firstFreeBuffer = (firstFreeBuffer + 1) % maxNoOfBuffers;
                freeBuffers--;
                samplesRemainingToBePlayed -= samplesInBuffer;
            }
        }

        /// <summary>
        /// Cleans up when all data has been played
        /// </summary>
        private void LocalStopPlaying()
        {
            if (mySoundOut != null)
            {
                mySoundOut.Finished -= new WaveOut.FinishedEventHandler(mySoundOut_Finished);
                mySoundOut.StopPlaying();
                mySoundOut.Dispose();
                mySoundOut = null;
            }

            FreeGlobalMemory();

            // Close binary reader
            if (r != null)
            {
                r.Close();
                r = null;
            }

            playingSound = false;
        } // StopPlaying

        /// <summary>
        /// Free global memory
        /// </summary>
        private void FreeGlobalMemory()
        {
            if (buffers != null)
            {
                for (int i = 0; i < buffers.Length; i++)
                {
                    GlobalFree(buffers[i]);
                }
            }
        } // FreeGlobalMemory

        /// <summary>
        /// Fires the finished event and removes all event handlers
        /// </summary>
        private void OnFinished()
        {
            if (myFiles != null)
            {
                for (int i = 0; i < myFiles.Length; i++)
                    myFiles[i] = null;
            }

            if (Finished != null)
            {
                Finished(this, null);
                Finished -= finishedEventHandler;
            }
            if (PlayingError != null)
            {
                PlayingError -= playingErrorHandler;
            }
        }

        #region Dispose pattern methods
        ~SoundPlayer()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Dispose(true);
        }

        protected void Dispose(bool disposing)
        {
            lock (this)
            {
                if (!disposed)
                {
                    disposed = true;
                    if (disposing)
                    {
                        runPlayThread = false;
                        playEvent.Set();
                        if (playingSound)
                        {
                            LocalStopPlaying();
                            OnFinished();
                        }
                    }
                    else
                    {
                        // LocalStopPlaying free the global memory
                        // Must done here when called by GC
                        FreeGlobalMemory();
                    }
                    // Dispose more unmanaged types
                    // None in this case
                }
            }
        }
        #endregion Dispose pattern methods

        /// <summary>
        /// Fires the start playing event
        /// </summary>
        private void OnStartPlaying()
        {
            if (StartPlayingEvent != null)
                StartPlayingEvent(this, null);
        }

        /// <summary>
        /// Stops the sound player synchronously, any thread can stop the player
        /// </summary>
        public void StopPlaying()
        {
            lock (this)
            {
                if (playingSound)
                {
                    LocalStopPlaying();
                    OnFinished();
                }
            }
        }

        /// <summary>
        /// Returns true if playing otherwise false
        /// </summary>
        public bool PlayingSound
        {
            get
            {
                return playingSound;
            }
        }

        /// <summary>
        /// Elapsed time in seconds
        /// </summary>
        public int ElapsedTime
        {
            get
            {
                if (samplingFrequency == 0 || noOfSamples <= 0)
                    return 0;
                return (totalReleasedSamples % noOfSamples) / samplingFrequency;
            }
        }

        /// <summary>
        /// Returns the file number in the myFile currently being played 
        /// </summary>
        public int CurrentFileNumber
        {
            get
            {
                return currentFileNumber;
            }
        }

        /// <summary>
        /// Loop waiting for the player to be started
        /// </summary>
        private void DoPlayThread()
        {
            while (runPlayThread)
            {
#if TRACETHREADS
                        BKWin32.Kernel.NKDbgPrintfW("r");
#endif
                playEvent.WaitOne();
#if TRACETHREADS
                        BKWin32.Kernel.NKDbgPrintfW("R");
#endif
                if (runPlayThread)
                {
                    StartPlaying();
                }
            }
        }

        public const int GMEM_FIXED = 0x0000;

        [DllImport("kernel32.dll", SetLastError=true, EntryPoint="LocalAlloc")]
        public static extern IntPtr GlobalAlloc(int uFlags, int uBytes);

        [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "LocalFree")]
        public static extern IntPtr GlobalFree(IntPtr hMem);

        // If only a selecton is played this is the start and stop times
        private double startTime;
        private double stopTime;
        private bool selection;

        // Callback to caller when playing back is finished
        private FinishedEventHandler finishedEventHandler = null;

        // Callback to caller when playing back reports na error
        private PlayingErrorEventHandler playingErrorHandler;

        // True when playing back is repeated
        private bool repeat;

        private int samplingFrequency = 0;

        private ushort blockAlign;
        private FileStream fs;
        private BinaryReader r = null;
        private string[] myFiles = null;
        private WaveOut mySoundOut = null;
        private SoundCardMode channels;
        private long baseStreamPosition;

        // Tests have shown that this is a sufficient number of buffers
        private int maxNoOfBuffers = 5;
        private IntPtr[] buffers = null;
        private int bufferSampleLength = 0;
        private int firstFreeBuffer = 0;
        private int freeBuffers = 0;
        private int samplesRemainingToBePlayed = 0;
        private int totalReleasedSamples = 0;

        // Total number of samples to be played (or repeated)
        private int noOfSamples = 0;

        // True while playing
        private bool playingSound = false;

        private Thread playThread = null;
        private bool runPlayThread = true;
        private AutoResetEvent playEvent = new AutoResetEvent(false);


        private bool disposed = false;

        // Error message texts
        private string invalidSamplingFrequency;
        private string invalidFileFormat;
        private string problemStarting;
        private string problemFinishing;

        // File count
        private int currentFileNumber;
        private int numberOfFiles;

    } // SoundPlayer
}
