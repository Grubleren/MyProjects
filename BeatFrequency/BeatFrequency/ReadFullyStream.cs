using System;
using System.IO;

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
            this.sourceStream.ReadTimeout = 3000;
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
            int cnt = count;
            while (bytesRead < cnt)
            {
                try
                {
                    if (count <= readAheadLength)
                    {
                        Array.Copy(readAheadBuffer, readAheadOffset, buffer, offset, count);
                        readAheadLength -= count;
                        readAheadOffset += count;
                        bytesRead += count;
                    }
                    else
                    {
                        Array.Copy(readAheadBuffer, readAheadOffset, buffer, offset, readAheadLength);
                        offset += readAheadLength;
                        count -= readAheadLength;
                        bytesRead += readAheadLength;
                        readAheadLength = sourceStream.Read(readAheadBuffer, 0, readAheadBuffer.Length);
                        readAheadOffset = 0;
                    }
                }
                catch { }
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
