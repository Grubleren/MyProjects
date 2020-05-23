using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Index_converter
{
    class Program
    {
        static void Convert(string path)
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            FileInfo[] fileInfo = dir.GetFiles();
            foreach (FileInfo info in fileInfo)
            {
                if (info.Name == "index.htm")
                {
                    Console.WriteLine(info.FullName);

                    StreamReader reader = new StreamReader(info.FullName, Encoding.Default);
                    StreamWriter writer = new StreamWriter(info.FullName + "tmp", false, Encoding.Default);

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (line.Contains(".wpl"))
                            line = line.Replace(".wpl", ".m3u");
                        writer.WriteLine(line);
                    }
                    reader.Close();
                    writer.Close();
                    File.Delete(info.FullName);
                    File.Move(info.FullName + "tmp", info.FullName);

                }
            }

            DirectoryInfo[] dirInfo = dir.GetDirectories();
            if (dirInfo.Length == 0)
                return;
            foreach (DirectoryInfo info in dirInfo)
            {
                if (info.Name != "_vti_cnf")
                    Convert(info.FullName);
            }
        }

        static void Main(string[] args)
        {
            string path = "E:/musik/";

            Convert(path);

        }
    }
}
