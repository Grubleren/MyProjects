using System;
using System.IO;

namespace Audio
{
	// --------------------------------------------------------------------------------------------------------
	// WavHeader - access to .wav file header information when organized as byte array
	// Assuming the following format:
	//
	// byte [4] riff;
	// int nChunkSize;
	// byte [8] wavf;
	// int pcmSize;
	// ushort wFormatTag;
	// ushort nChannels;
	// uint nSamplesPerSec;
	// uint nAvgBytesPerSec;
	// ushort nBlockAlign;
	// ushort wBitsPerSample;
	// ushort cbSize; // Only applicable to none PCM formats
	// byte [4] data;
	// int noOfSamples;

	public class WavHeader
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="reader"></param>
		public WavHeader(BinaryReader reader)
		{
			this.reader = reader;
		}

		public bool Read()
		{
			try
			{
				uint head;
				uint length;
				uint chunckName;
				uint size;
					
				reader.BaseStream.Seek(0, SeekOrigin.Begin);
				head = reader.ReadUInt32();
				if (head != 0x46464952) // "RIFF"
					return false;
				length = reader.ReadUInt32(); // not used but should be filelength - 8 bytes
				head = reader.ReadUInt32();
				if (head != 0x45564157) // "WAVE"
					return false;
				chunckName = reader.ReadUInt32();
				while (chunckName != 0x20746d66) // "fmt "
				{
					size = reader.ReadUInt32();
					reader.BaseStream.Seek(size, SeekOrigin.Current);
					chunckName = reader.ReadUInt32();
				}
				size = reader.ReadUInt32();
				format = reader.ReadInt16();
				numberOfChannels = reader.ReadUInt16();
				samplingFrequency = reader.ReadUInt32();
				bytesPerSecond = reader.ReadUInt32();
				blockAlign = reader.ReadUInt16();
				bitsPerSample = reader.ReadUInt16();

				chunckName = reader.ReadUInt32();
				while (chunckName != 0x61746164) // "data"
				{
					size = reader.ReadUInt32();
					reader.BaseStream.Seek(size, SeekOrigin.Current);
					chunckName = reader.ReadUInt32();
				}
				size = reader.ReadUInt32();
				startPositionOfData = reader.BaseStream.Position;
				if (size == 0)
				{
					size = (uint)(reader.BaseStream.Length - startPositionOfData);
				}
				samplesPerChannel = size / blockAlign;

				return true;
			}
			catch
			{
				return false;
			}
		}

		public short Format
		{
			get
			{
				return format;
			}
		}
			
		public ushort NumberOfChannels
		{
			get
			{
				return numberOfChannels;
			}
		}
			
		public uint SamplingFrequency
		{
			get
			{
				return samplingFrequency;
			}
		}
			
		public uint BytesPerSecond
		{
			get
			{
				return bytesPerSecond;
			}
		}
			
		public ushort BlockAlign
		{
			get
			{
				return blockAlign;
			}
		}
			
		public ushort BitsPerSample
		{
			get
			{
				return bitsPerSample;
			}
		}
			
		public uint SamplesPerChannel
		{
			get
			{
				return samplesPerChannel;
			}
		}
			
		public long StartPositionOfData
		{
			get
			{
				return startPositionOfData;
			}
		}

		private BinaryReader reader;
		private short format;
		private ushort numberOfChannels;
		private uint samplingFrequency;
		private uint bytesPerSecond;
		private ushort blockAlign;
		private ushort bitsPerSample;
		private uint samplesPerChannel;
		private long startPositionOfData;

	} // wavHeader
}