using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.IO;
using System.Security.AccessControl;

namespace WPL_converter
{
    class Program
    {
        static void Convert(string path)
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            FileInfo[] fileInfo = dir.GetFiles();
            foreach (FileInfo info in fileInfo)
            {
                if (info.Extension == ".wpl")
                {
                    Console.WriteLine(info.FullName);

                    StreamWriter writer = new StreamWriter(info.FullName + "tmp");

                    XmlDataDocument doc = new XmlDataDocument();
                    doc.Load(info.FullName);
                    XmlNodeList list = doc.ChildNodes[1].ChildNodes[1].ChildNodes[0].ChildNodes;
                    for (int i = 0; i < list.Count; i++)
                    {
                        string trackName = list[i].Attributes[0].Value;
                        Console.WriteLine(trackName);
                        writer.WriteLine(trackName);
                    }
                    writer.Close();
                    File.Delete(info.FullName);
                    File.Move(info.FullName + "tmp", info.FullName.Substring(0,info.FullName.Length - 3) + "m3u");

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
