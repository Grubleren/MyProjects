using System;
using System.Runtime.InteropServices;

namespace BK.Platform.Hardware
{
	/// <summary>
	/// Number of channels
	/// </summary>
	public enum SoundCardMode
	{
		/// <summary>
		/// One channel
		/// </summary>
		Mono = 1, 
		/// <summary>
		/// Two channels
		/// </summary>
		Stereo = 2
	} // SoundCardMode

	/// <summary>
	/// Event argument in events from the <see cref="WaveOut"/> and <see cref="WaveIn"/>
	/// classes.
	/// </summary>
    public class SoundCardEventArgs : EventArgs
	{
		/// <summary>
		/// Contains information about released buffers from a sound card device
		/// </summary>
		/// <param name="released">Number of released samples per channel</param>
		/// <param name="received">Number of received samples per channel (only recording mode)</param>
		public SoundCardEventArgs(int released, int received)
		{
			this.released = released;
			this.received = received;
		}

		/// <summary>
		/// Number of released samples per channel
		/// </summary>
		public int Released
		{
			get { return released; }
		}

		/// <summary>
		/// Number of received samples in recording mode
		/// </summary>
		public int Received
		{
			get { return received; }
		}
		private int released;
		private int received;
	}

	/// <summary>
	/// Low level class for interfacing a sound card. Separate instances are required
	/// for recording and play-back of sound
	/// </summary>
	public class WaveInOut : IDisposable
	{
		/// <summary>
		/// Contains possible error codes from the underlying driver. The numbers
		/// are defined in MMSystem.h (Multi-media) from the platform SDK.
		/// </summary>
		private enum ReturnCode
		{							
			Ok = 0,
			BadDeviceId = 2,
			AlreadyAllocated = 4,
			InvalidHandle = 5,
			NoDriver = 6,
			NoMemory = 7,
			NotSupported = 8,
			FormatNotSupported = 32,
			StillPlaying = 33,
			HeaderNotPrepared = 34,
			Synchronous = 35
		}

		/// <summary>
		/// Tells whether a wave format is supported by the default sound card device
		/// </summary>
		/// <param name="asOutput">true for playback, false for recording</param>
		/// <param name="samplingFrequency">Wanted sampling frequency in Hz</param>
		/// <param name="channels">Number of channels (1=mono, 2=stereo)</param>
		/// <returns>true if format is supported</returns>
        public static bool IsFormatSupported(bool asOutput, int samplingFrequency, int channels, int bytesPerSample)
        {
            IntPtr tempHandle;
            try
            {
                // First query sound card
                if (Query(asOutput, samplingFrequency, channels, bytesPerSample) != ReturnCode.Ok)
                    return false;

                // Then try opening device to make sure it can be done!
                // (Some souncards returns ok in query even though they can't do the job)
                tempHandle = Open(asOutput, samplingFrequency, channels, bytesPerSample);
                if (tempHandle == IntPtr.Zero)
                    return false;
            }
            catch (Exception)
            {
                return false;
            }

            bool returnValue = true;
            if (asOutput)
                returnValue = CheckPlay(tempHandle);

            Close(tempHandle);

            return returnValue;    
        }


		/// <summary>
		/// Tells whether a wave format is supported by the indicated sound card device
		/// </summary>
		/// <param name="asOutput">true for playback, false for recording</param>
		/// <param name="samplingFrequency">Wanted sampling frequency in Hz</param>
		/// <param name="channels">Number of channels (1=mono, 2=stereo)</param>
		/// <param name="deviceId">Device ID number</param>
		/// <returns>true if format is supported</returns>
        public static bool IsFormatSupported(bool asOutput, int samplingFrequency, int channels, int deviceId, int bytesPerSample)
		{
            IntPtr tempHandle;
            try
            {
                if (QueryDevice(asOutput, samplingFrequency, channels, deviceId, bytesPerSample) != ReturnCode.Ok)
                    return false;

                // Try opening device to make sure it can be done!
                tempHandle = OpenDevice(asOutput, samplingFrequency, channels, deviceId);
                if (tempHandle == IntPtr.Zero)
                    return false;
            }
            catch (Exception)
            {
                return false;
            }

            bool returnValue = true;
            if (asOutput)
                returnValue = CheckPlay(tempHandle);

            Close(tempHandle);

            return returnValue;  
        }


        private static bool CheckPlay(IntPtr tempHandle)
        {

            short[] tempBuffer = new short[100];
            try
            {
                unsafe
                {
                    fixed (short* ptr = tempBuffer)
                    {
                        // Try playing to make sure
                        int result = NewBuffer(tempHandle, new IntPtr(ptr), 50);
                        if (result >= 0)
                            return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

		/// <summary>
		/// Creates a instance to access the default sound card device
		/// </summary>
		/// <param name="asOutput">true for playback, false for recording</param>
		/// <param name="samplingFrequency">Wanted sampling frequency in Hz</param>
		/// <param name="channels">Number of channels (1=mono, 2=stereo)</param>
		/// <exception cref="InvalidOperationException">Device is already allocated or
		/// no driver can be found</exception>
		/// <exception cref="OutOfMemoryException">No memory for operation</exception>
        public WaveInOut(bool asOutput, int samplingFrequency, int channels, int bytesPerSample)
		{
            Exception exc = ProduceException(Query(asOutput, samplingFrequency, channels, bytesPerSample));
			if (exc != null)
				throw exc;

            handle = Open(asOutput, samplingFrequency, channels, bytesPerSample);
			if (handle == IntPtr.Zero)
				throw ProduceException(ReturnCode.InvalidHandle);
		}

		/// <summary>
		/// Creates a instance to access the default sound card device
		/// </summary>
		/// <param name="asOutput">true for playback, false for recording</param>
		/// <param name="samplingFrequency">Wanted sampling frequency in Hz</param>
		/// <param name="channels">Number of channels (1=mono, 2=stereo)</param>
		/// <param name="deviceId">Device ID number</param>
		/// <exception cref="InvalidOperationException">Device is already allocated or
		/// no driver can be found</exception>
		/// <exception cref="ArgumentOutOfRangeException">Bad device ID</exception>
		/// <exception cref="OutOfMemoryException">No memory for attempted operation</exception>
        public WaveInOut(bool asOutput, int samplingFrequency, int channels, int deviceId, int bytesPerSample)
		{
            Exception exc = ProduceException(QueryDevice(asOutput, samplingFrequency, channels, deviceId, bytesPerSample));
			if (exc != null)
				throw exc;

			handle = OpenDevice(asOutput, samplingFrequency, channels, deviceId);
			if (handle == IntPtr.Zero)
				throw ProduceException(ReturnCode.InvalidHandle);
		}

			/// <summary>
		/// Destructor
		/// </summary>
		~WaveInOut()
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
		/// <param name="disposing">If true ,
		/// cleanup (both managed and unmanaged) is done 
        /// explicitly, if false clean only unmanaged stuff</param>
		protected virtual void Dispose(bool disposing)
		{
			lock(this)
			{
				if(!disposed)
				{
                    if (handle != IntPtr.Zero)
                    {
                        Close(handle);
                        handle = IntPtr.Zero;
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
		/// Delivers the next buffer to the device.
		/// </summary>
		/// <param name="buffer">Start address of buffer</param>
		/// <param name="samples">Number of samples per channel</param>
        /// <returns>Number of samples currently "owned" by soundcard to be played/recorded</returns>
		/// <exception cref="InvalidOperationException">Invalid device handle</exception>
		/// <exception cref="OutOfMemoryException">No memory for attempted operation</exception>
		/// <remarks> In play-back mode, the buffer must
		/// contain the samples to play. In recording mode the buffer will be overwritten
		/// by recorded samples.
		/// <para>The buffer must stay fixed in memory while the device 
		/// operation takes place, either by allocating from an unmanaged heap or by pinning
		/// it in the managed heap. It must stay fixed until the buffer is released again.
		/// </para>
		/// <para>This call is not a blocking call and more buffers can be queued in the device</para>
		/// </remarks>
		public int NewBuffer(IntPtr buffer, int samples)
		{
			if (handle==IntPtr.Zero)
				throw ProduceException(ReturnCode.InvalidHandle);

            int result = NewBuffer(handle, buffer, samples);
            if (result > 0)
            {
                Exception exc = ProduceException((ReturnCode)result);
                if (exc != null)
                    throw exc;
            }

            return -result;
		}

		/// <summary>
		/// Stop recording/play-back and return buffers
		/// </summary>
		/// <exception cref="InvalidOperationException">Invalid device handle</exception>
		/// <exception cref="OutOfMemoryException">No memory for attempted operation</exception>
		/// <remarks>This call is not a blocking call</remarks>
		public void Stop()
		{
			if (handle==IntPtr.Zero)
				throw ProduceException(ReturnCode.InvalidHandle);

			Exception exc = ProduceException(Stop(handle));

			if (exc != null)
				throw exc;
		}

		/// <summary>
		/// Get buffers that have been released by device.
		/// </summary>
		/// <param name="wait">Set to true to wait for a ready buffer</param>
		/// <param name="receivedSamples">Number of received samples in recording mode</param>
		/// <returns>Number of released samples. Set to -1 if there is no valid device handle</returns>
		/// <remarks>This is a blocking call if the wait parameter is set</remarks>
		public int Released(bool wait, out int receivedSamples)
		{
            if (handle == IntPtr.Zero)
            {
                receivedSamples = 0;
                return -1;
            }

			return Released(handle, wait, out receivedSamples);
		}


		private Exception ProduceException(ReturnCode  returnCode)
		{
			switch (returnCode)
			{
				case ReturnCode.BadDeviceId:
					return new ArgumentOutOfRangeException("deviceId");

				case ReturnCode.AlreadyAllocated:
					return new InvalidOperationException("Device already allocated");

				case ReturnCode.InvalidHandle:
					return new InvalidOperationException("Invalid device handle");

				case ReturnCode.NoDriver:
					return new InvalidOperationException("No device driver present");

				case ReturnCode.NoMemory:
					return new OutOfMemoryException();

				case ReturnCode.NotSupported:
					return new NotSupportedException();

				case ReturnCode.FormatNotSupported:
					return new ArgumentException("Requested format is not supported");

				case ReturnCode.StillPlaying:
					return new InvalidOperationException("Device is still playing");

				case ReturnCode.HeaderNotPrepared:
					return new InvalidOperationException("Header not prepared");

				case ReturnCode.Synchronous:
					return new InvalidOperationException("Device is synchronous");

				default:
					return null;
			}
		}
	
		[DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern ReturnCode Query (bool asOutput, int samplingFrequency, int channels, int bytesPerSample);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern ReturnCode QueryDevice(bool asOutput, int samplingFrequency, int channels, int deviceId, int bytesPerSample);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr Open (bool asOutput, int samplingFrequency, int channels, int bytesPerSample);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr OpenDevice (bool asOutput, int samplingFrequency, int channels, int deviceId);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern int NewBuffer (IntPtr handle, IntPtr buffer, int samples);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern ReturnCode Stop (IntPtr handle);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern int Released (IntPtr handle, bool wait, out int receivedSamples);

        [DllImport(dllName, CallingConvention = CallingConvention.Cdecl)]
		private static extern void Close(IntPtr handle);

		private IntPtr handle;
		private const string dllName = "SoundCardWin32.dll";
	} // WaveInOut

} // BK.Platform.Hardware
