using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JH.Applications
{
    public class Id32IO
    {
        short version;
        byte flags;
        int size;
        public bool ReadId3Info(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(3);
            string header = Encoding.ASCII.GetString(bytes);
            if (header != "ID3")
                return false;

            version = reader.ReadInt16();

            flags = reader.ReadByte();

            size = (reader.ReadByte() << (24 - 3)) + (reader.ReadByte() << (16 - 2)) + (reader.ReadByte() << (8 - 1)) + reader.ReadByte();

            while (reader.BaseStream.Position < size + 10)
            {
                bytes = reader.ReadBytes(4);

                string frameId = Encoding.ASCII.GetString(bytes);
                int frameSize = (reader.ReadByte() << (24 - 3)) + (reader.ReadByte() << (16 - 2)) + (reader.ReadByte() << (8 - 1)) + reader.ReadByte();
                short frameFlags = reader.ReadInt16();
                bytes =reader.ReadBytes(frameSize);
                string text = Encoding.ASCII.GetString(bytes);


            }

            return true;

        }
    }
}
