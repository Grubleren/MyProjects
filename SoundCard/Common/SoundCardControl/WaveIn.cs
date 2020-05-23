using System;
using System.Threading;

namespace BK.Platform.Hardware
{
	/// <summary>
	/// Recording of sound from default sound card device.
	/// </summary>
	public class WaveIn : IDisposable
	{
		/// <summary>
		/// Reserve the default sound card output for recording
		/// </summary>
		/// <param name="samplingFrequency">Sampling rate in Hz</param>
		/// <param name="channels">Number of channels (Mono=1, Stereo=2</param>
		/// <exception cref="InvalidOperationException">Device is already allocated or
		/// no driver can be found</exception>
		/// <exception cref="OutOfMemoryException">No memory for operation</exception>
		/// <exception cref="System.Security.SecurityException">The caller does not have the appropriate 
		/// security permission</exception>
        public WaveIn(int samplingFrequency, SoundCardMode channels, int bytesPerSample)
		{
            exitThread = false;
            endThread = false;
			myInput = new WaveInOut(false, samplingFrequency, (int)channels, bytesPerSample);
			myThread = new Thread(new ThreadStart(ReceiveThread));
			myThread.Name = "<WaveIn>";
			myThread.Start();
		}

		/// <summary>
		/// Destructor
		/// </summary>
		~WaveIn()
		{
			Dispose(false);
		}

		/// <summary>
		/// Release device. Subsequent calls of methods in this object will then
		/// throw an InvalidOperationException.
		/// </summary>
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			Dispose(true);
		}

		/// <summary>
		/// Finalize and dispose calls this common method,
		/// which does the actual cleanup. In a base class 
		/// this method is declared protected virtual;
		/// otherwise it could be private.
		/// </summary>
		/// <param name="disposing"></param>If true ,
		/// cleanup (both nmanaged and unmanaged) is done 
		/// explicitly, if false clean only unmanaged stuff.
		protected virtual void Dispose(bool disposing)
		{
				if(!disposed)
				{
                    endThread = true;
                    if (disposing)
					{
                        myInput.Dispose();
					}
                    if (myThread != null)
                    {
                        while (!exitThread)
                            Thread.Sleep(500);
                    }
                    disposed = true;
				}
		}

		/// <summary>
		/// Has disposed been called.
		/// </summary>
		protected bool disposed = false;

		/// <summary>
		/// Start recording a buffer with sample data from the sound card. When filled,
		/// the <see cref="Receive"/> event will be notified.
		/// </summary>
		/// <param name="buffer">Start address of buffer to record in</param>
		/// <param name="samples">Number of samples in buffer</param>
        /// <returns>Number of samples now in buffer queue for recording</returns>
        /// <remarks>Several buffers can be queued by a series of Record() calls.
		/// <para>Data format:</para>
		/// <list type="bullet">
		/// <item>
		/// <term>Mono</term>
		/// <description>If <see cref="SoundCardMode"/> is set to Mono, each sample is 
		/// represented by a 16 bit unsigned integer. The same stream of samples 
		/// will be played in both output channels of the sound card in this case</description>
		/// </item>
		/// <item><term>Stereo</term>
		/// <description>If <see cref="SoundCardMode"/> is set to Stereo, each sample 
		/// consists of two values, a left channel value and a right channels value.
		/// A value is a 16 bit unsigned integer.</description>
		/// </item></list></remarks>
		public int Record (IntPtr buffer, int samples)
		{
			return myInput.NewBuffer(buffer, samples);
		}

		/// <summary>
		/// Abort recording and release all queued buffers
		/// </summary>
		public void StopRecording()
		{
			myInput.Stop();
		}

		/// <summary>
		/// Delegate to use with the <see cref="Receive"/> event. The parameter of type 
		/// <see cref="SoundCardEventArgs"/> contains information about the finished buffers
		/// </summary>
		public delegate void ReceiveEventHandler (object sender, SoundCardEventArgs args);

		/// <summary>
		/// Finished event where clients can register a <see cref="ReceiveEventHandler"/> to receive 
		/// information about released buffers. The <see cref="SoundCardEventArgs"/> 
		/// gives the number of samples released and the number of samples recorded.
		/// </summary>
		public event ReceiveEventHandler Receive;

		private void OnReceived (int released, int received)
		{
			if (Receive != null)
				Receive(this, new SoundCardEventArgs(released, received));
		}

		/// <summary>
		/// Delegate to use with the <see cref="Error"/> event. 
		/// </summary>
		public delegate void ErrorEventHandler (object sender, Exception e);

		/// <summary>
		/// Error event
		/// </summary>
		public event ErrorEventHandler Error;

		private void OnError (Exception e)
		{
			if (Error != null)
				Error(this, e);
		}

        private void ReceiveThread()
        {
            int released = 0;
            int received;

            while ((released >= 0) && !endThread)
            {
                released = myInput.Released(true, out received);

                if (released < 0)
                    OnError(new InvalidOperationException("Invalid device handle"));

                if (released > 0)
                    OnReceived(released, received);
            }
            exitThread = true;
        }

		private WaveInOut myInput;
		private Thread myThread;
        private bool exitThread;
        private bool endThread;
	} // WaveIn
} // BK.Platform.Hardware
