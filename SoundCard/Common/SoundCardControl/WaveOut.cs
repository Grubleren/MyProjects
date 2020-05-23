using System;
using System.Threading;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace BK.Platform.Hardware
{
	/// <summary>
	/// Play-back of sound on default sound card device.
	/// </summary>
	public class WaveOut : IDisposable
	{
        /// <summary>
        /// Check if the default output device exists and supports the requested sampling frequency and number
        /// of channels
        /// </summary>
        /// <param name="samplingFrequency">Sampling rate for playing sound</param>
        /// <param name="channels">Mono or Stereo</param>
        /// <returns>True if set-up is accepted otherwise false</returns>
        public static bool IsSupported(int samplingFrequency, SoundCardMode channels, int bytesPerSample)
        {
            return WaveInOut.IsFormatSupported(true, samplingFrequency, (int)channels, bytesPerSample);
        }

		/// <summary>
		/// Reserve the default sound card output for playback
		/// </summary>
		/// <param name="samplingFrequency">Sampling rate in Hz</param>
		/// <param name="channels">Number of channels (Mono=1, Stereo=2</param>
		/// <exception cref="InvalidOperationException">Device is already allocated or
		/// no driver can be found</exception>
		/// <exception cref="OutOfMemoryException">No memory for operation</exception>
		/// <exception cref="System.Security.SecurityException">The caller does not have the appropriate 
		/// security permission</exception>
        public WaveOut(int samplingFrequency, SoundCardMode channels, int bytesPerSample)
		{
            queueHandle = GCHandle.Alloc(gcHandles); // Prevent Queue from been collected before we want it
            mode = channels;
            myOutput = new WaveInOut(true, samplingFrequency, (int)channels, bytesPerSample);
			myThread = new Thread(new ThreadStart(FinishedThread));
			myThread.Name = "<WaveOut>";
			myThread.Start();
		}

		/// <summary>
		/// Destructor
		/// </summary>
		~WaveOut()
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
			lock(this)
			{
				if(!disposed)
				{
					if (disposing)
					{
						myOutput.Dispose();
					}
                    lock (gcHandles)
                    {
                        while (gcHandles.Count > 0)
                        {
                            GCHandleDescriptor desc = gcHandles.Dequeue();
                            if (!desc.GCHandle.Equals(queueHandle))
                                desc.GCHandle.Free();
                        }
                        queueHandle.Free();
                    }
					disposed = true;
				}
			}
		}

		/// <summary>
		/// Has disposed been called.
		/// </summary>
		protected bool disposed = false;


		/// <summary>
		/// Send an unmanaged buffer with sample data to the sound card for play-back. When played,
		/// the <see cref="Finished"/> event is notified.
		/// </summary>
		/// <param name="buffer">Start address of buffer to play</param>
		/// <param name="samples">Number of samples per channel in buffer</param>
        /// <returns>Number of samples now in queue for playing</returns>
		/// <remarks>Several buffers can be queued by a series of Play() calls.
		/// <para>The buffer must have been filled by a stream of samples in advance.</para> 
		/// <para>Data format:</para>
		/// <list type="bullet">
		/// <item>
		/// <term>Mono</term>
		/// <description>If <see cref="SoundCardMode"/> is set to Mono, each sample is 
		/// represented by a 16 bit signed integer. The same stream of samples 
		/// will be played in both output channels of the sound card in this case</description>
		/// </item>
		/// <item><term>Stereo</term>
		/// <description>If <see cref="SoundCardMode"/> is set to Stereo, each sample 
		/// consists of two values, a left channel value and a right channels value.
		/// A value is a 16 bit signed integer.</description>
		/// </item></list></remarks>
		public int Play (IntPtr buffer, int samples)
		{
            lock (gcHandles)
                gcHandles.Enqueue(new GCHandleDescriptor(queueHandle, samples));

			return myOutput.NewBuffer(buffer, samples);
		}

        /// <summary>
        /// Send samples from a managed array to the sound ouput device
        /// </summary>
        /// <param name="buffer">Array of samples (1 array entry per sample in Mono, 
        /// 2 array entries per sample in Stereo </param>
        /// <param name="samples">Number of samples</param>
        /// <returns>Number of samples now in queue for playing</returns>
        public int Play(short[] buffer, int samples)
        {
            return Play(buffer, samples, 0);
        }

        /// <summary>
        /// Send samples from a managed array to the sound ouput device
        /// </summary>
        /// <param name="buffer">Array of samples (1 array entry per sample in Mono, 
        /// 2 array entries per sample in Stereo </param>
        /// <returns>Number of samples now in queue for playing</returns>
        public int Play(short[] buffer)
        {
            if (mode == SoundCardMode.Mono)
                return Play(buffer, buffer.Length, 0);
            else
                return Play(buffer, buffer.Length/2, 0);
        }

        /// <summary>
        /// Send samples from a managed array to the sound output device.
        /// </summary>
        /// <param name="buffer">Contains array, offset and number of array entries.
        /// (Mone requires 1 array entry per sample, Stereo requires 2 array entries per sample</param>
        /// <returns>Number of samples now in queue for playing</returns>
        public int Play(ArraySegment<short> buffer)
        {
            if (mode == SoundCardMode.Mono)
                return Play(buffer.Array, buffer.Count, buffer.Offset);
            else 
                return Play(buffer.Array, buffer.Count/2, buffer.Offset);
        }

        /// <summary>
        /// Send samples from a managed array to the sound output device.
        /// </summary>
        /// <param name="buffer">Array of entries (1 per entry sample in Mono,
        /// 2 entries per sample in Stereo</param>
        /// <param name="samples">Number of samples to play</param>
        /// <param name="offset">Start offset in array</param>
        /// <returns>Number of samples now in queue for playing</returns>
        public int Play(short[] buffer, int samples, int offset)
        {
            GCHandle gcHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            lock(gcHandles)
                gcHandles.Enqueue(new GCHandleDescriptor(gcHandle, samples));

            IntPtr bufferPtr = new IntPtr (gcHandle.AddrOfPinnedObject().ToInt64() + offset*sizeof(short));
            return myOutput.NewBuffer(bufferPtr, samples);
        }

		/// <summary>
		/// Stop playing the current buffer and release all queued buffers
		/// </summary>
		public void StopPlaying()
		{
			myOutput.Stop();
		}

		/// <summary>
		/// Delegate to use with the <see cref="Finished"/> event. The parameter of type 
		/// <see cref="SoundCardEventArgs"/> contains information about the finished buffers
		/// </summary>
		public delegate void FinishedEventHandler (object sender, SoundCardEventArgs args);

		/// <summary>
		/// Finished event where clients can register a <see cref="FinishedEventHandler"/> to receive 
		/// information about released buffers. The <see cref="SoundCardEventArgs"/> 
		/// gives the number of samples released.
		/// </summary>
		public event FinishedEventHandler Finished;

		private void OnFinished (int released)
		{
            FinishedEventHandler tempFinished = Finished;
			if (tempFinished != null)
				tempFinished(this, new SoundCardEventArgs(released, 0));
		}

        private void FinishedThread()
        {
            int released;
            int received;

            do
            {
                released = myOutput.Released(true, out received);

                if (released > 0 && !disposed)
                {
                    int count = released;
                    lock (gcHandles)
                    {
                        while (gcHandles.Count > 0 && gcHandles.Peek().Count <= count)
                        {
                            GCHandleDescriptor desc = gcHandles.Dequeue();
                            if (!desc.GCHandle.Equals(queueHandle))
                                desc.GCHandle.Free();

                            count -= desc.Count;
                        }

                        if (gcHandles.Count > 0 && count > 0)
                        {
                            GCHandleDescriptor desc = gcHandles.Peek();
                            desc.Count -= count;
                        }
                    }
                    OnFinished(released);
                }
            } while (released > 0 && !disposed);
        }

		private WaveInOut myOutput;
		private Thread myThread;
        private SoundCardMode mode;
        private Queue<GCHandleDescriptor> gcHandles = new Queue<GCHandleDescriptor>();
        private GCHandle queueHandle; // Used to prevent queue from been collected and as a dummy GCHandle for unmanaged buffers


        private struct GCHandleDescriptor
        {
            public GCHandleDescriptor(GCHandle gcHandle, int count)
            {
                this.count = count;
                this.handle = gcHandle;
            }

            public GCHandle GCHandle
            {
                get { return handle; }
            }

            public int Count
            {
                get { return count; }
                set { count = value; }
            }

            private GCHandle handle;
            private int count;
        }
	} // WaveOut
} // BK.Platform.Hardware