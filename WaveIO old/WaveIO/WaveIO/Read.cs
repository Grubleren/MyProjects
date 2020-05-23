using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Wave_IO
{
    public partial class WaveIO
    {
        public bool ReadSweepInfo(BinaryReader reader)
        {
            uint head;
            uint chunckName;

            try
            {
                reader.BaseStream.Seek(0, SeekOrigin.Begin);
                head = reader.ReadUInt32();
                if (head != 0x46464952) // "RIFF"
                    throw new InvalidOperationException();
                length = reader.ReadUInt32(); // not used but should be filelength - 8 bytes
                head = reader.ReadUInt32();
                if (head != 0x45564157) // "WAVE"
                    throw new InvalidOperationException();
                chunckName = reader.ReadUInt32();
                while (chunckName != 0x20746d66) // "fmt "
                {
                    size = reader.ReadUInt32();
                    reader.BaseStream.Seek(size, SeekOrigin.Current);
                    chunckName = reader.ReadUInt32();
                }
                size = reader.ReadUInt32();
                long nextChunk = reader.BaseStream.Position + size;
                format = reader.ReadInt16();
                numberOfChannels = reader.ReadUInt16();
                samplingFrequency = reader.ReadInt32();
                bytesPerSecond = reader.ReadUInt32();
                blockAlign = reader.ReadUInt16();
                bitsPerSample = reader.ReadUInt16();
                reader.BaseStream.Seek(nextChunk, SeekOrigin.Begin);
                chunckName = reader.ReadUInt32();
                while (chunckName != 0x61746164) // "data"
                {
                    size = reader.ReadUInt32();
                    reader.BaseStream.Seek(size, SeekOrigin.Current);
                    chunckName = reader.ReadUInt32();
                }
                size = reader.ReadUInt32();
                dataSize = size;
                dataStart = reader.BaseStream.Position;

                if (dataStart + dataSize > length)
                    return true;

                reader.BaseStream.Seek(size, SeekOrigin.Current);
                chunckName = reader.ReadUInt32();
                while (chunckName != 0x2077736c && chunckName != 0x20777365) // "lsw " or "esw "
                {
                    size = reader.ReadUInt32();
                    reader.BaseStream.Seek(size, SeekOrigin.Current);
                    chunckName = reader.ReadUInt32();
                }
                size = reader.ReadUInt32();
                sweepTime = reader.ReadDouble();
                sweepStart = reader.ReadDouble();
                switch (chunckName)
                {
                    case 0x2077736c:
                        linearSweepStop = reader.ReadDouble();
                        sweepType = SweepTypes.Linear;
                        break;
                    case 0x20777365:
                        beta = reader.ReadDouble();
                        sweepType = SweepTypes.Exponential;
                        break;
                    default:
                        throw new InvalidOperationException();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
