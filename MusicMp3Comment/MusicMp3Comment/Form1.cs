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
using System.Xml;

namespace MusicMp3Comment
{
    public partial class Form1 : Form
    {
        struct Entry
        {
            public string link;
            public string text;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string path = "F:/musik";

            SearchDir(path);

        }

        void SearchDir(string path)
        {
            if (path.Length > 9)
            {
                string s = path.Substring(9);
                if ((byte)s[0] < (byte)'P' || (byte)s[0] >= (byte)'p')
                    return;
            }
            IEnumerable<string> files = Directory.EnumerateFiles(path);

            foreach (string file in files)
                if (Path.GetFileName(file) == "index.htm")
                {
                    List<Entry> entries = FindMp3Files(file);

                    foreach (Entry entry in entries)
                        InsertInMp3(Path.GetDirectoryName(file), entry);
                }

            IEnumerable<string> dirs = Directory.EnumerateDirectories(path);
            if (dirs == null)
                return;


            foreach (string dir in dirs)
            {
                Console.WriteLine(dir);
                SearchDir(dir);
            }
        }

        private void InsertInMp3(string dir, Entry entry)
        {

            FileStream streamIn = new FileStream(dir + "/" + entry.link, FileMode.Open, FileAccess.Read);
            FileStream streamOut = new FileStream(dir + "/temp.mp3", FileMode.Create, FileAccess.ReadWrite);
            BinaryReader reader = new BinaryReader(streamIn);
            BinaryWriter writer = new BinaryWriter(streamOut);

            byte[] headerBytes = reader.ReadBytes(3);
            string header = Encoding.ASCII.GetString(headerBytes);
            short version;
            byte flags;
            int size = 0;
            if (header == "ID3")
            {
                version = reader.ReadInt16();

                flags = reader.ReadByte();

                size = 10 + (reader.ReadByte() << (24 - 3)) + (reader.ReadByte() << (16 - 2)) + (reader.ReadByte() << (8 - 1)) + reader.ReadByte();
            }

            reader.BaseStream.Seek(size, SeekOrigin.Begin);

            byte[] bytes;
            int N = 10000;
            while (reader.BaseStream.Position < reader.BaseStream.Length - N)
            {
                bytes = reader.ReadBytes(N);
                writer.Write(bytes);
            }
            N = (int)(reader.BaseStream.Length - reader.BaseStream.Position);
            bytes = reader.ReadBytes(N);
            writer.Write(bytes);

            reader.Close();
            reader = new BinaryReader(streamOut);

            reader.BaseStream.Seek(-128, SeekOrigin.End);
            bytes = reader.ReadBytes(3);
            string tagTag = Encoding.ASCII.GetString(bytes);
            if (tagTag == "TAG")
            {
                string s = entry.text;
                s=s.PadRight(30);
                if (s.Length > 30)
                    s = s.Substring(0, 30);
                bytes = Encoding.ASCII.GetBytes(s);
                writer.Write(bytes);
                bytes = new byte[95];
                writer.Write(bytes);
                writer.BaseStream.Close();
            }
            else
            {
                writer.BaseStream.Seek(0, SeekOrigin.End);
                tagTag = "TAG";
                bytes = Encoding.ASCII.GetBytes(tagTag);
                writer.Write(bytes);
                string s = entry.text;
                s = s.PadRight(30);
                if (s.Length > 30)
                    s = s.Substring(0, 30);
                bytes = Encoding.ASCII.GetBytes(s);
                writer.Write(bytes);
                bytes = new byte[95];
                writer.Write(bytes);
                writer.BaseStream.Close();
            }

            
            reader.Close();
            writer.Close();

            File.Delete(dir + "/" + entry.link);
            File.Move(dir + "/temp.mp3", dir + "/" + entry.link);


            //writer.Write(headerBytes);
            //version = 3;
            //writer.Write(version);
            //flags = 0;
            //writer.Write(flags);
            //size = 1000;
            //writer.Write((byte)(size >> 21));
            //writer.Write((byte)((size >> 14) & 0x7f));
            //writer.Write((byte)((size >> 7) & 0x7f));
            //writer.Write((byte)(size & 0x7f));

            //int index = 0;
            //string titleTag = "TPE1";
            //byte[] titleTagBytes = Encoding.ASCII.GetBytes(titleTag);
            //writer.Write(titleTagBytes);
            //index += titleTagBytes.Length;

            //string title = '\0'+entry.text;
            //int frameSize = title.Length;
            //writer.Write((byte)(frameSize >> 21));
            //writer.Write((byte)((frameSize >> 14) & 0x7f));
            //writer.Write((byte)((frameSize >> 7) & 0x7f));
            //writer.Write((byte)(frameSize & 0x7f));
            //index += 4;

            //short frameFlags = 0;
            //writer.Write(frameFlags);

            //index += 2;
            //byte[] titleBytes = Encoding.ASCII.GetBytes(title);
            //writer.Write(titleBytes);
            //index += titleBytes.Length;

            //byte[] bytes = new byte[size - index];
            //writer.Write(bytes);

        }

        private List<Entry> FindMp3Files(string file)
        {
            List<Entry> list = new List<Entry>();
            StreamReader reader = new StreamReader(file);
            while (!reader.EndOfStream)
            {
                string s = reader.ReadLine();

                if (s.Contains("<a ") && s.Contains("mp3"))
                {
                    while (!s.Contains("</a"))
                    {
                        s += reader.ReadLine();
                    }
                    s = s.Replace("\t", "");
                    s = s.Replace("%20", " ");

                    int pos = s.IndexOf("href");
                    pos += s.Substring(pos).IndexOf("\"") + 1;
                    string s1 = s.Substring(pos);
                    pos = s1.IndexOf("\"");
                    string link = s1.Substring(0, pos);
                    int pos1 = s1.IndexOf(">");
                    int pos2 = s1.IndexOf("<");
                    string text = s1.Substring(pos1 + 1, pos2 - pos1 - 1);
                    Entry entry = new Entry();
                    entry.link = link;
                    entry.text = text;
                    list.Add(entry);
                }
            }
            return list;
        }
    }
}
