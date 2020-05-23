using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StaticAnalysis
{
    public partial class Form1 : Form
    {

        class Branch
        {
            public int address;
            public int jmp;
            public bool failure;
            public EntryPoint entryPoint;
        }

        class EntryPoint : IComparable
        {
            public EntryPoint()
            {
                calls = new List<Branch>();
                jumps = new List<Branch>();
                code = new List<string>();
            }

            public int CompareTo(object obj)
            {
                EntryPoint entryPoint = (EntryPoint)obj;
                if (entryPoint.address > address)
                    return -1;
                if (entryPoint.address == address)
                    return 0;
                if (entryPoint.address < address)
                    return 1;
                return 0;
            }

            public int address;
            public int endAddress;
            public string name;
            public List<Branch> calls;
            public List<Branch> jumps;
            public List<string> code;

        }
        string[] program;
        int masterOffset;
        int memOffsetText;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            memOffsetText = 8192;

            masterOffset = 0x400000;

            StreamReader stream = new StreamReader("c:/users/jhee/FE/binexp2total.txt");
            StreamReader streamFunctions = new StreamReader("c:/users/jhee/FE/binexp2.all");
            StreamWriter streamOut = new StreamWriter("c:/users/jhee/FE/subanalysis.txt");
            TextWriter textWriter = streamOut;// Console.Out;
            List<EntryPoint> entryPoints = new List<EntryPoint>();
            List<Branch> callPoints = new List<Branch>();
            List<Branch> jmpPoints = new List<Branch>();
            List<EntryPoint> functionTable = new List<EntryPoint>();
            program = new string[10000000];
            EntryPoint startEntry = new EntryPoint();
            startEntry.address = 0;
            entryPoints.Add(startEntry);
            int index = 0;
            int nLines;
            int max = int.MinValue;
            int min = int.MaxValue;


            while (!stream.EndOfStream)
            {
                program[index] = stream.ReadLine();
                if (program[index].Substring(7, 3) == "ADI")
                {
                    int val = int.Parse(program[index].Substring(55, 9));
                    if (val > 4292000 && val < 5000000)
                    {
                        max = Math.Max(max, val);
                        min = Math.Min(min, val);
                    }
                }
                index++;
            }
            nLines = index;

            for (int i = 0; i < nLines; i++)
            {
                string s = program[i];
                string s1 = s.Substring(7);
                int pc = int.Parse(s.Substring(0, 5));
                if (s1.StartsWith("AD     r63 = r63 + r57"))
                {
                    int jmp = int.Parse(s.Substring(55, 9));
                    Branch branch = new Branch();
                    branch.address = pc + masterOffset + memOffsetText;
                    branch.jmp = jmp;
                    callPoints.Add(branch);
                    EntryPoint entryPoint = new EntryPoint();
                    entryPoint.address = jmp;
                    if (!InList(entryPoint, entryPoints))
                        entryPoints.Add(entryPoint);

                }
                else if (s1.StartsWith("AD     r63 = r00"))
                {
                    if (program[i - 1].Contains("r59"))
                    {
                        int jmp = int.Parse(s.Substring(55, 9));
                        Branch branch = new Branch();
                        branch.address = pc + masterOffset + memOffsetText;
                        branch.jmp = jmp;
                        callPoints.Add(branch);
                        EntryPoint entryPoint = new EntryPoint();
                        entryPoint.address = jmp;
                        if (!InList(entryPoint, entryPoints))
                            entryPoints.Add(entryPoint);
                    }
                    else
                    {
                        int jmp = int.Parse(s.Substring(55, 9)) - masterOffset - memOffsetText;
                        if (jmp >= 0 && jmp < 50000)
                        {
                            Branch branch = new Branch();
                            branch.address = pc + masterOffset + memOffsetText;
                            branch.jmp = jmp - pc + masterOffset + memOffsetText;
                            jmpPoints.Add(branch);
                        }

                    }
                }
            }

            EntryPoint epmain = new EntryPoint();
            epmain.address = 4204540;
            entryPoints.Add(epmain);
            entryPoints.Sort();

            for (int i = 0; i < entryPoints.Count; i++)
            {
                int endAddress;
                if (i == entryPoints.Count - 1)
                    endAddress = (nLines - 1) * 4;
                else
                    endAddress = entryPoints[i + 1].address - 4;
                entryPoints[i].endAddress = endAddress;
            }

            functionTable = FunctionTable(streamFunctions);

            functionTable.Sort();

            for (int i = 0; i < functionTable.Count; i++)
            {
                int endAddress;
                if (i == functionTable.Count - 1)
                    endAddress = (nLines - 1) * 4;
                else
                    endAddress = functionTable[i + 1].address - 4;
                functionTable[i].endAddress = endAddress;
            }



            foreach (Branch branch in callPoints)
            {
                EntryPoint ep = FindEntryForCallPoint(entryPoints, branch.address);
                if (ep != null)
                {
                    branch.entryPoint = ep;
                    ep.calls.Add(branch);
                }
                else
                    Thread.Sleep(0);
            }
            int startIndex = 0;
            while (entryPoints[startIndex].address <masterOffset+memOffsetText)
            {
                startIndex++;
            }

            List<EntryPoint> search = new List<EntryPoint>();

            EntryPoint ep1 = entryPoints[startIndex];

            textWriter.WriteLine(ep1.name + "  " + ep1.address.ToString() + " - " + ep1.endAddress.ToString());

            Search(textWriter, search, entryPoints, ep1.address, 12, masterOffset, memOffsetText);


            streamOut.Close();
        }

        void Search(TextWriter stream, List<EntryPoint> search, List<EntryPoint> functionTable, int address, int tab, int masterOffset, int memOffsetText)
        {
            EntryPoint ep = FindEntryPoint(functionTable, address);

            if (ep == null)
                return;

            if (InList(ep, search))
            {
                stream.WriteLine(ep.name);
                return;
            }
            search.Add(ep);

            tab += 4;
            for (int i = 0; i < tab; i++)
                stream.Write("-");
            stream.WriteLine(ep.name + "  " + ep.address.ToString() + " - " + ep.endAddress.ToString());

            foreach (Branch branch in ep.calls)
            {

                Search(stream, search, functionTable, branch.jmp, tab, masterOffset, memOffsetText);
            }
            tab -= 4;
        }

        EntryPoint FindEntryPoint(List<EntryPoint> entryPoints, int address)
        {
            foreach (EntryPoint entry in entryPoints)
            {
                if (entry.address == address)
                {
                    return entry;
                }
            }
            return null;
        }

        EntryPoint FindEntryForCallPoint(List<EntryPoint> entryPoints, int address)
        {
            foreach (EntryPoint entry in entryPoints)
            {
                if (entry.address < address && entry.endAddress >= address)
                {
                    return entry;
                }
            }
            return null;
        }

        bool InList(EntryPoint entryPoint, List<EntryPoint> entryPoints)
        {
            if (entryPoints.Count == 0)
                return false;

            foreach (EntryPoint element in entryPoints)
                if (element.address == entryPoint.address)
                    return true;

            return false;
        }

        bool InListBranch(Branch branch, List<Branch> branches)
        {
            if (branches.Count == 0)
                return false;

            foreach (Branch element in branches)
                if (element.address == branch.address)
                    return true;

            return false;
        }

        List<EntryPoint> FunctionTable(StreamReader streamFunctions)
        {
            List<EntryPoint> functionTable = new List<EntryPoint>();

            string s0 = streamFunctions.ReadLine();

            while (!s0.StartsWith("Symbol table"))
            {
                s0 = streamFunctions.ReadLine();
            }
            s0 = streamFunctions.ReadLine();
            s0 = streamFunctions.ReadLine();

            while (s0 != "")
            {
                string[] split = s0.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (!split[split.Length - 1].StartsWith("dummy")&&split[3].StartsWith("FUNC"))
                {
                    EntryPoint fa = new EntryPoint();
                    fa.name = split[split.Length - 1];
                    fa.address = int.Parse(split[1], System.Globalization.NumberStyles.AllowHexSpecifier);
                    if (fa.address !=0)
                        functionTable.Add(fa);
                }
                s0 = streamFunctions.ReadLine();
            }

            return functionTable;
        }

        string FindAddressName(List<EntryPoint> functionTable, int address)
        {
            string name = "";

            foreach (EntryPoint fa in functionTable)
            {
                if (fa.address - memOffsetText - masterOffset == address)
                {
                    name = fa.name;
                    break;
                }
            }

            return name;
        }

    }
}
