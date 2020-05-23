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
using System.Collections;

namespace FEanalysis
{
    public partial class Form1 : Form
    {
        class Code
        {
            public int pc;
            public string opcode;
            public string s0;
            public string s1;
        }
        class Node
        {
            public Code code;
            public List<int> links;
        }
        static int CompareCode(Code x, Code y)
        {
            if (x.pc > y.pc)
                    return 1;
            if (x.pc == y.pc)
                return 0;
            else
                return -1;
 

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader stream = new StreamReader("c:/users/jhee/FE/testhellorun1.txt");
            StreamWriter streamOut = new StreamWriter("c:/users/jhee/FE/code.txt");
            TextWriter textWriter = streamOut;// Console.Out;
            List<int> totalList = new List<int>();
            List<Code> totalListCode = new List<Code>();

            while (!stream.EndOfStream)
            {
                string s = stream.ReadLine();
                
                    Code code = new Code();
                    string s1 = s.Substring(0, 5);
                    code.pc = int.Parse(s1);
                    s1 = s.Substring(7, 4);
                    code.opcode = s1;
                    s1 = s.Substring(11, s.Length-11);
                    code.s0 = s1;
                    if (code.opcode == "")
                    {
                        s1 = s.Substring(39, 9);
                        code.s1 = s1;
                    }
                    else
                    {
                        code.s1 = "";
                    }
                    totalList.Add(code.pc);
                    totalListCode.Add(code);
                    //                Console.WriteLine(pc);
                
            }

            List<int> totalListCopy = new List<int>();
            foreach (int x in totalList)
                totalListCopy.Add(x);
            totalListCode.Sort(CompareCode);

            List<Node> list = new List<Node>();

            int index = 0;
            while (index < totalListCode.Count)
            {
                Node node = new Node();
                node.code = new Code();
                node.code = totalListCode[index];
                node.links = new List<int>();

                list.Add(node);
                int element = totalListCode[index].pc;
                index++;

                while (index < totalListCode.Count && totalListCode[index].pc == element)
                {
                    index++;
                }
            }

            for (int i = 0; i < totalListCopy.Count - 1; i++)
            {
                int pc = totalListCopy[i];
                int pcNext = totalListCopy[i + 1];
                Node node = Find(pc, list);
                int len = node.links.Count;
                bool found = false;
                for (int j = 0; j < len;j++ )
                {
                    if (pcNext == node.links[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                    node.links.Add(pcNext);
            }

            foreach (Node node in list)
            {
                textWriter.Write("{0,5}  {1}  {2}  {3}              ", node.code.pc, node.code.opcode,node.code.s0,node.code.s1);
                bool found = false;
                foreach (int x in node.links)
                    if (x != node.code.pc + 4)
                        textWriter.Write("{0,5}    ", x);
                    else
                        found = true;
                if (!found)
                    textWriter.WriteLine();
                textWriter.WriteLine();
            }

            textWriter.Close();
        }

        private Node Find(int pc, List<Node> list)
        {
            foreach (Node node in list)
            {
                if (pc == node.code.pc)
                    return node;
            }
            return null;
        }
    }
}
    