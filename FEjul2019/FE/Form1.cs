using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using System.Text;
using System.Globalization;

namespace FE
{
    public partial class Form1 : Form
    {
        int[] REGS;
        byte[] MEM;
        byte[] DISK;
        int diskSize;
        int memSize;
        int memOffsetRoData;
        int memOffsetText;
        int memOffsetData;
        int memOffsetBss;
        bool totalProgList = false;
        bool enter;
        bool listing = false;
        bool programListing = true;
        bool singleStep = false;
        bool waiting = true;
        bool slowMotion = false;
        bool cjmpWait = false;
        bool sysWait = true;
        bool toggleCond = false;
        bool ending;
        string PC;
        int nReg;
        int valReg;
        int nAddr;
        int valAddr;
        bool updateGUI;

        TextWriter streamWriter = new StreamWriter("c:/users/jhee/FE/fe.txt");
        StreamWriter adiWriter = new StreamWriter("c:/users/jhee/FE/adiwrite.txt", true);
        int textCounter = 0;
        TextWriter textWriter = null;
        FileStream memStream = new FileStream("c:/users/jhee/FE/memStream", FileMode.Create, FileAccess.ReadWrite);
        FileStream regStream = new FileStream("c:/users/jhee/FE/regStream", FileMode.Create, FileAccess.ReadWrite);
        FileStream outputStream = new FileStream("c:/users/jhee/FE/outputStream", FileMode.Create, FileAccess.ReadWrite);
        FileStream programStream = new FileStream("c:/users/jhee/FE/programStream", FileMode.Create, FileAccess.ReadWrite);
        StreamWriter memWriter;
        StreamWriter regWriter;
        StreamWriter outputWriter;
        StreamWriter programWriter;

        public Form1()
        {
            InitializeComponent();
            textBox5.Text = "";
            textBox4.Text = "";
            textBox3.Text = "";
            textBox2.Text = "";
            memWriter = new StreamWriter(memStream);
            regWriter = new StreamWriter(regStream);
            outputWriter = new StreamWriter(outputStream);
            programWriter = new StreamWriter(programStream);
            if (!totalProgList)
            {
                timer1.Interval = 1000;
                timer1.Tick += new EventHandler(UpdateGUI);
                timer1.Start();
                timer2.Interval = 10;
                timer2.Tick += new EventHandler(UpdateLabel);
                timer2.Start();
            }
            if (totalProgList)
                textWriter = streamWriter;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();
        }

        private void textdown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
                enter = true;
            if (e.KeyValue == 117)
                listing = true;
            if (e.KeyValue == 116)
            {
                listing = false;
                programListing = false;
            }
            if (e.KeyValue == 118)
                programListing = true;
        }

        int PTR(int addr)
        {
            try
            {
                byte[] ch = new byte[4];

                for (int i = 0; i < 4; i++)
                    ch[i] = Mem(addr + 3 - i);
                int value = 0;
                for (int i = 0; i < 4; i++)
                    value |= ch[i] << (i * 8);

                return value;
            }
            catch
            {
                return 0;
            }
        }

        byte Mem(int addr)
        {
            try
            {
                byte b = MEM[addr];
                return b;
            }
            catch
            {
                return 0;
            }
        }

        int GetReg(uint reg)
        {
            if (reg == 0)
                return 0;

            return REGS[reg];
        }

        void SetReg(uint reg, int value)
        {
            REGS[reg] = value;
        }

        void UpdateLabel(object sender, EventArgs e)
        {
            label1.Text = PC;
        }

        void UpdateGUI(object sender, EventArgs e)
        {
            updateGUI = true;
        }

        void ShowList(StreamWriter writer, TextBox textBox, bool all)
        {
            Invoke(new Action(() => { writer.Flush(); }));
            Stream stream = writer.BaseStream;
            long len = Math.Min(stream.Length, 10000);
            if (all)
                len = stream.Length;
            byte[] b = new byte[len];
            stream.Seek(-len, SeekOrigin.End);
            stream.Read(b, 0, b.Length);
            string s = Encoding.ASCII.GetString(b);

            Invoke(new Action(() => { textBox.Text = s; }));

            Invoke(new Action(() =>
            {
                int pos = textBox.Lines.Length; SetScrollPos(textBox.Handle, 1, pos, true);
                IntPtr msgPosition = new IntPtr((pos << 16) + 4);
                int mg = 0x115;
                SendMessage(textBox.Handle, mg, msgPosition, IntPtr.Zero);
            }));
            writer.BaseStream.Seek(0, SeekOrigin.End);
        }

        void UpdateProgramStream(string progLine)
        {
            programWriter.WriteLine(progLine);
        }

        void UpdateOutputStream(char msg)
        {
            if (msg == 0)
                return;
            if (msg == 10)
                outputWriter.WriteLine();
            else
                outputWriter.Write(msg);
        }

        void UpdateRegStream()
        {
            regStream.Seek(0, SeekOrigin.Begin);
            regStream.SetLength(0);
            for (int i = 0; i < 64; i++)
                regWriter.WriteLine(i.ToString() + ": " + REGS[i].ToString());
        }

        void UpdateMemStream(int addr, int value, bool rw)
        {
            memWriter.WriteLine("{0,2}{1,-9}{2,7}  {3,1}", (rw ? "<-" : "->"), addr, value, (value >= 32 && value < 127) ? (char)value : ' ');
        }


        void STOW(int addr, int value)
        {
            if (totalProgList)
                return;
            UpdateMemStream(addr, value, false);

            try
            {
                for (int i = 0; i < 4; i++)
                    MEM[addr + 3 - i] = (byte)((value >> (i * 8)) & 0xff);
            }
            catch
            {

            }
        }

        void STOH(int addr, int value)
        {
            if (totalProgList)
                return;
            UpdateMemStream(addr, value, false);

            try
            {
                for (int i = 0; i < 2; i++)
                    MEM[addr + 1 - i] = (byte)((value >> (i * 8)) & 0xff);
            }
            catch
            {

            }
        }

        void STOB(int addr, int value)
        {
            if (totalProgList)
                return;
            UpdateMemStream(addr, value, false);

            try
            {
                MEM[addr] = (byte)(value & 0xff);
            }
            catch
            {

            }
        }

        void Start()
        {
            ending = false;
            textCounter = 0;
            string[] opcodes = new string[32];
            opcodes[0] = "LB";
            opcodes[1] = "LH";
            opcodes[2] = "LW";
            opcodes[3] = "NP";
            opcodes[4] = "SB";
            opcodes[5] = "SH";
            opcodes[6] = "SW";
            opcodes[7] = "NP";
            opcodes[8] = "AD";
            opcodes[9] = "ML";
            opcodes[10] = "DV";
            opcodes[11] = "NO";
            opcodes[12] = "MSK";
            opcodes[13] = "NP";
            opcodes[14] = "NP";
            opcodes[15] = "NP";
            opcodes[16] = "MI";
            opcodes[17] = "ADI";
            opcodes[18] = "CM";
            opcodes[19] = "CMP";
            opcodes[20] = "NP";
            opcodes[21] = "NP";
            opcodes[22] = "NP";
            opcodes[23] = "CJMP";
            opcodes[24] = "IN";
            opcodes[25] = "OU";
            opcodes[26] = "RE";
            opcodes[27] = "WR";
            opcodes[28] = "NP";
            opcodes[29] = "SYS";
            opcodes[30] = "IRET";
            opcodes[31] = "HT";

            REGS = new int[64];
            for (int i = 0; i < 64; i++)
                REGS[i] = 0;

            string image;
            int diskOffsetRoData = -1;
            int diskOffsetText = -1;
            int diskOffsetData = -1;
            int diskOffsetBss = -1;
            int sizeRoData = -1;
            int sizeText = -1;
            int sizeData = -1;
            int sizeBss = -1;
            int stackOffset;
            int masterOffset;

            int testNumber = 2;
            switch (testNumber)
            {
                case 0:
                    image = "C:/users/jhee/fe/testhello";
                    diskOffsetRoData = 224;
                    sizeRoData = 3180;
                    diskOffsetText = 4096;
                    sizeText = 81968;
                    diskOffsetData = 90112;
                    sizeData = 308;
                    diskOffsetBss = 90420;
                    sizeBss = 3444;
                    masterOffset = 4194304;
                    memOffsetRoData = diskOffsetRoData + masterOffset;
                    memOffsetText = diskOffsetText + masterOffset;
                    memOffsetData = diskOffsetData + masterOffset;
                    memOffsetBss = diskOffsetBss + masterOffset;
                    stackOffset = 200000;
                    break;
                case 1:
                    image = "C:/users/jhee/fe/test";
                    diskOffsetRoData = 0x0;
                    sizeRoData = 0;
                    diskOffsetText = 0x1000;
                    sizeText = 5080;
                    diskOffsetData = 0x0;
                    sizeData = 0;
                    diskOffsetBss = 0x0;
                    sizeBss = 0;
                    masterOffset = 4194304;
                    memOffsetRoData = diskOffsetRoData + masterOffset;
                    memOffsetText = diskOffsetText + masterOffset;
                    memOffsetData = diskOffsetData + masterOffset;
                    memOffsetBss = diskOffsetBss + masterOffset;
                    stackOffset = 200000;
                    break;
                case 2:
                    image = "C:/users/jhee/fe/binexp2";
                    diskOffsetRoData = 0xe0;
                    sizeRoData = 4016;
                    diskOffsetText = 0x2000;
                    sizeText = 89596;
                    diskOffsetData = 0x18000;
                    sizeData = 316;
                    diskOffsetBss = 0x1813c;
                    sizeBss = 3532;
                    masterOffset = 4194304;
                    memOffsetRoData = 224 + masterOffset;
                    memOffsetText = 8192 + masterOffset;
                    memOffsetData = 98304 + masterOffset;
                    memOffsetBss = 98620 + masterOffset;
                    stackOffset = 200000;
                    break;
                default:
                    image = "C:/users/jhee/fe/img.dat";
                    diskOffsetRoData = 0xe0;
                    diskOffsetText = 0x2000;
                    diskOffsetData = 0x18000;
                    sizeRoData = 4016;
                    sizeText = 89596;
                    sizeData = 316;
                    sizeBss = 3532;
                    masterOffset = 4194304;
                    memOffsetRoData = 224;
                    memOffsetText = 8192;
                    memOffsetData = 98304;
                    memOffsetBss = 98620;
                    stackOffset = 200000;
                    break;
            }

            FileStream fp = new FileStream(image, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fp);
            long fileLength = fp.Length;

            diskSize = (int)fp.Length;
            DISK = new byte[diskSize + 512];
            for (int i = 0; i < diskSize; i++)
                DISK[i] = 0xff;

            for (int i = 0; i < diskSize; i++)
                DISK[i] = reader.ReadByte();
            reader.Close();

            memSize = 6000000;
            MEM = new byte[memSize];

            for (int i = 0; i < MEM.Length; i++)
                MEM[i] = 0x00;

            uint instr = 0;
            uint opcode = 0;
            int pc = 0;
            uint r0 = 0;
            uint r1 = 0;
            uint r2 = 0;
            int reg0;
            int reg1;
            int reg2;
            int reg63;
            int last63 = memOffsetText;
            uint extension = 0;
            int offset = 0;
            int resultAddress;
            int cJumpLength;
            int signNegationMode;
            ushort imediateParam1;
            ushort imediateParem2;
            int imediateValueLow;
            int imediateValueHigh;
            int blendMode;
            int shiftMode;
            int shiftVal;
            int reserved;
            string actionString = "";
            int instructionResult = 0;

            for (int i = 0; i < sizeRoData; i++)
                MEM[i + memOffsetRoData] = DISK[i + diskOffsetRoData];

            for (int i = 0; i < sizeText; i++)
                MEM[i + memOffsetText] = DISK[i + diskOffsetText];

            for (int i = 0; i < sizeData; i++)
                MEM[i + memOffsetData] = DISK[i + diskOffsetData];

            for (int i = 0; i < sizeBss; i++)
                MEM[i + memOffsetBss] = 0x0;

            //STOW(200000, 1);
            //STOW(200004, 200136);
            //REGS[1] = 0xfab;
            //REGS[2] = 0x64006272;
            //REGS[9] = 0x1fd38de0;
            //REGS[13] = 0x1fd53190;
            //REGS[14] = 0x1fd53250;
            //REGS[17] = 0x1fd38de0;
            //REGS[18] = 0x20;
            //REGS[20] = 0x1;
            //REGS[21] = 0x596a6c;
            //REGS[22] = -1;
            //REGS[23] = -1;
            //REGS[24] = 0x1fd3dcb0;
            //REGS[25] = 0x596fc8;
            //REGS[26] = 0x414de0;
            //REGS[28] = 0x5955d8;
            //REGS[36] = 0x30604;
            //REGS[38] = -1;
            //REGS[40] = 1;
            //REGS[44] = 0x16;
            //REGS[53] = 0x0058e554;
            //REGS[54] = 0x00595278;
            //REGS[55] = 0x00596a64;
            //REGS[56] = 0x00596a70;
            REGS[60] = stackOffset;
            REGS[62] = stackOffset;
            REGS[63] = memOffsetText;

            for (; ; )
            {
                if (listing)
                    textWriter.WriteLine("PC                        {4,9:d8}  {3:d2}      {6,9:d8}  {5:d2}      {8,9:d8}  {7:d2}      {10,9:d8}  {9,9:d8}      {12,9:d8}  {11:d2}      {14,9:d8}  {13:d2}      {16,9:d8}  {15:d2}      {18,9:d8}  {17:d2}", REGS[63], pc, opcodes[opcode], r0, REGS[r0], r1, REGS[r1], r2, REGS[r2], (instr >> 5) & 0xffff, (instr & 0x1f), 20, REGS[20], 21, REGS[21], 22, REGS[22], 23, REGS[23]);

                if (totalProgList)
                    SetReg(63, last63);
                int rg = GetReg(63);

                pc = rg - memOffsetText;
                PC = pc.ToString();

                instr = (uint)PTR(rg);
                SetReg(63, GetReg(63) + 4);
                last63 = GetReg(63);

                opcode = (instr >> 27) & 0x1f;

                r0 = (instr >> 21) & 0x3f;
                r1 = (instr >> 15) & 0x3f;
                r2 = (instr >> 9) & 0x3f;

                reg0 = GetReg(r0);
                reg1 = GetReg(r1);
                reg2 = GetReg(r2);
                reg63 = GetReg(63);

                extension = (instr >> 8) & 1;
                offset = ((int)(instr & 0xff) << 24) >> 24;
                resultAddress = reg1 + reg2 + offset;

                imediateParam1 = (ushort)((instr >> 5) & 0xffff);
                imediateParem2 = (ushort)(instr & 0x1f);
                int imediateValue = imediateParam1 << imediateParem2;
                imediateValueLow = imediateValue;
                imediateValueHigh = (reg0 & 0x0000ffff) | imediateValue;

                signNegationMode = (int)(instr & 0xf);
                //if (pc == 1876)
                //    signNegationMode = 3;
                cJumpLength = (int)((instr >> 5) & 0x3ff);
                cJumpLength = ((cJumpLength << 22) >> 22) * 4;
                bool cond = false;

                blendMode = (int)((instr >> 7) & 3);
                shiftMode = (int)((instr >> 5) & 3);
                shiftVal = (int)(instr & 0x1f);

                reserved = (int)((instr >> 4) & 1);

                if (listing)
                    textWriter.WriteLine("PC {0:d6}  {1:d6}  {2}     {4,9:d8}  {3:d2}      {6,9:d8}  {5:d2}      {8,9:d8}  {7:d2}      {10,9:d8}  {9,9:d8}      {12,9:d8}  {11:d2}      {14,9:d8}  {13:d2}      {16,9:d8}  {15:d2}      {18,9:d8}  {17:d2}", reg63, pc, opcodes[opcode], r0, reg0, r1, reg1, r2, reg2, (instr >> 5) & 0xffff, (instr & 0x1f), 20, REGS[20], 21, REGS[21], 22, REGS[22], 23, REGS[23]);

                switch (opcodes[opcode])
                {
                    case "LB":  //OP_LOAD_B:
                        SetReg(r0, Mem(reg1 + reg2 + offset));
                        if (extension == 1)
                            SetReg(r0, (GetReg(r0) << 24) >> 24);

                        UpdateMemStream(reg1 + reg2 + offset, REGS[r0], true);

                        actionString = string.Format(" r{0:00} = [r{1:00} + r{2:00} + {3,6}]", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "LH":  //OP_LOAD_H;
                        SetReg(r0, (Mem(reg1 + reg2 + offset) << 8) | Mem(reg1 + reg2 + offset + 1));
                        if (extension == 1)
                            SetReg(r0, (GetReg(r0) << 16) >> 16);

                        UpdateMemStream(reg1 + reg2 + offset, REGS[r0], true);

                        actionString = string.Format(" r{0:00} = [r{1:00} ++ r{2:00} + {3,6}]", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "LW":  //OP_LOAD_W;
                        int it = PTR(reg1 + reg2 + offset);
                        SetReg(r0, it);

                        UpdateMemStream(reg1 + reg2 + offset, it, true);

                        actionString = string.Format(" r{0:00} = [r{1:00} ++++ r{2:00} + {3,6}]", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "SB":  //OP_STORE_B;
                        STOB(reg1 + reg2 + offset, reg0);

                        actionString = string.Format("[r{0:00} + r{1:00} +{2,6}] = r{3:00}", new object[] { r1, r2, offset, r0 });
                        instructionResult = GetReg(r0);
                        break;
                    case "SH":  //OP_STORE_H;
                        STOH(reg1 + reg2 + offset, reg0);

                        actionString = string.Format("[r{0:00} ++ r{1:00} + {2,6}] = r{3:00}", new object[] { r1, r2, offset, r0 });
                        instructionResult = GetReg(r0);
                        break;
                    case "SW":  //OP_STORE_W;
                        STOW(reg1 + reg2 + offset, reg0);

                        actionString = string.Format("[r{0:00} ++++ r{1:00} + {2,6}] = r{3:00}", new object[] { r1, r2, offset, r0 });
                        instructionResult = GetReg(r0);
                        break;
                    case "AD":  //OP_ADD;

                        SetReg(r0, reg1 + reg2 + offset);

                        actionString = string.Format(" r{0:00} = r{1:00} + r{2:00} +     {3,6}", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "ML":  //OP_MUL;
                        SetReg(r0, reg1 * (reg2 + offset));
                        
                        actionString = string.Format(" r{0:00} = r{1:00} * (r{2:00} +     {3,6})", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "DV":  //OP_DIV;
                        try
                        {
                            int denominator = reg2 + offset;
                            if (denominator != 0)
                            {
                                int div = reg1 / denominator;
                                if (reg1 > 0 && denominator < 0 || reg1 < 0 && denominator > 0)
                                    div--;
                                SetReg(r0, div);

                            }
                            else
                                throw new DivideByZeroException();
                        }
                        catch
                        {

                        }
                        actionString = string.Format(" r{0:00} = r{1:00} / (r{2:00} + {3,6})", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "NO":  //OP_NOR;
                        SetReg(r0, ~(reg1 | reg2 | offset));

                        actionString = string.Format(" r{0:00} = ~(r{1:00} | r{2:00} |   {3,6})", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "MI":  //OP_MOVI;
                        SetReg(r0, imediateValueLow);

                        actionString = string.Format(" r{0:00}            {1,9:0}  {2,2:0}  {3,9:0}", new object[] { r0, imediateParam1, imediateParem2, imediateValue });
                        instructionResult = GetReg(r0);
                        break;
                    case "ADI":
                        SetReg(r0, imediateValueHigh);

                        actionString = string.Format(" r{0:00}            {1,9:0}  {2,2:0}  {3,9:0}", new object[] { r0, imediateParam1, imediateParem2, imediateValue });
                        instructionResult = GetReg(r0);
                        break;
                    case "CM":  //OP_CMOV;
                        {
                            string condString;
                            cond = Cond(signNegationMode, r1, r2, reg1, reg2, out condString);

                            if (cond)
                                SetReg(r0, reg1);

                            actionString = string.Format(" r{0:00}  r{1:00}  r{2:00}  {3,-3:00}", new object[] { r0, r1, r2, condString });
                            instructionResult = GetReg(r0);
                        }
                        break;
                    case "CMP":
                        {
                            string condString;

                            cond = Cond(signNegationMode, r1, r2, reg1, reg2, out condString);

                            if (cond)
                                SetReg(r0, 1);
                            else
                                SetReg(r0, 0);

                            actionString = string.Format(" r{0:00}  r{1:00}  r{2:00}  {3,-3:00}", new object[] { r0, r1, r2, condString });
                            instructionResult = GetReg(r0);
                        }
                        break;
                    case "CJMP":
                        {
                            string condString;

                            cond = Cond(signNegationMode, r0, r1, reg0, reg1, out condString);

                            if (cond)
                                SetReg(63, GetReg(63) + cJumpLength - 4);

                            actionString = string.Format(" r{0:00}   r{1:00}      {2,-3:00}     {3,9:0}", new object[] { r0, r1, condString, cJumpLength });
                            instructionResult = GetReg(r0);

                            if (cjmpWait)
                                waiting = true;
                        }
                        break;
                    case "MSK":
                        uint mask;
                        SetReg(r0, Mask(blendMode, shiftMode, shiftVal, reg0, reg1, reg2, out mask));

                        actionString = string.Format(" r{0:00}   r{1:00}   r{2:00} {3,2:0} {4,2:0}  {5,2:0}  0x{6,7:x8}  ", new object[] { r0, r1, r2, blendMode, shiftMode, shiftVal, mask });
                        instructionResult = GetReg(r0);
                        break;
                    case "SYS":
                    case "IRET":
                            if (testNumber == 0)
                            {
                                if (GetReg(3) == 4054)
                                {
                                    for (int i = 0; i < GetReg(30); i++)
                                        UpdateOutputStream((char)Mem(GetReg(31) + i));
                                }
                                else if (GetReg(3) == 4146)
                                {
                                    int idx = 0;
                                    char c = (char)Mem(PTR(GetReg(5)) + idx);
                                    while (c != 0)
                                    {
                                        UpdateOutputStream((char)c);
                                        idx++;
                                        c = (char)Mem(PTR(GetReg(5)) + idx);
                                    }
                                }
                                else if (GetReg(3) == 4003)
                                {
                                    int addr = GetReg(5);
                                    STOW(addr, 0x31353038);
                                    STOB(addr + 4, 0x0a);
                                    STOB(addr + 5, 0x00);
                                }
                            }

                            if (testNumber == 1 || testNumber == 2)
                            {
                                int sysType = GetReg(3);
                                switch (sysType)
                                {
                                    case 4252:
                                        break;
                                    case 4049:
                                        break;
                                    case 4195:
                                        break;
                                    case 4070:
                                        break;
                                    case 4140:
                                        SetReg(3, 4094);
                                        break;
                                    case 4004:
                                        for (int i = 0; i < GetReg(6); i++)
                                            UpdateOutputStream((char)Mem(GetReg(5) + i));
                                        break;
                                    case 4054:
                                        for (int i = 0; i < GetReg(30); i++)
                                            UpdateOutputStream((char)Mem(GetReg(31) + i));
                                        break;
                                    case 4146:
                                        int idx = 0;
                                        char c = (char)Mem(PTR(GetReg(5)) + idx);
                                        while (idx < GetReg(15))
                                        {
                                            UpdateOutputStream((char)c);
                                            idx++;
                                            c = (char)Mem(PTR(GetReg(5)) + idx);
                                        }
                                        if (idx == 0)
                                            idx = GetReg(10);
                                        SetReg(3, idx);
                                        break;
                                    case 4003:
                                        int addr = GetReg(5);
                                        STOB(addr, '1');
                                        STOB(addr+1, 10);
                                        STOB(addr+2, 0);
                                        SetReg(3, 2);
                                        break;
                                    default:
                                        break;
                                }
                            }
            
                        if (sysWait)
                            waiting = true;

                        actionString = string.Format(" r{0:00}   r{1:00}   r{2:00}       {3,6}", new object[] { r0, r1, r2, offset });
                        instructionResult = GetReg(r0);
                        break;
                    case "NP":
                        MessageBox.Show("NP");
                        if (textWriter != null)
                            textWriter.Flush();
                        ending = true;
                        break;
                    case "HT":  //OP_HALT;
                        MessageBox.Show("HALT");
                        if (textWriter != null)
                            textWriter.Flush();
                        ending = true;
                        break;
                    case "IN":  //OP_IN;
                        if (textCounter == 0)
                            while (!enter)
                                Thread.Sleep(100);

                        if (textCounter < textBox1.Text.Length)
                        {
                            REGS[r0] = textBox1.Text[textCounter];

                        }
                        else
                        {
                            REGS[r0] = 10;
                          //  UpdateOutputStream(textBox1.Text + '\n' + '\n');
                        }

                        enter = false;
                        textCounter++;
                        if (programListing) textWriter.WriteLine("{6:00000}  {7,-4}  r{0:00} =                       {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);

                        //while (!enter)
                        //    Thread.Sleep(100);

                        //REGS[r0] = text[textCounter];
                        //Invoke(new Action(() => { label2.Text += text[textCounter]; }));

                        //textCounter++;
                        //Console.WriteLine("Input data = r{0}", r0);
                        throw new NotImplementedException();
                    case "OU":  //OP_OUT;
                        //            text += (char)REGS[r0];
                        ////            Invoke(new Action(() => textBox4.Text = text));
                        //            textCounter++;
                        //            if (textCounter >= 60)
                        //            {
                        //                text += "";
                        //                textCounter = 0;
                        ////                Console.WriteLine();
                        //            }
                        //if (REGS[r0] == 107)
                        //    listing = true;

                  //      UpdateOutputStream(((char)REGS[r0]).ToString());
                        //            Console.Write("{0:c}", (char)REGS[r0]);
                        if (programListing) textWriter.WriteLine("{6:00000}  {7,-4}  Print r{0:00}                   {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                        throw new NotImplementedException();
                    case "RE":  //OP_READ;
                        /*	mov ecx, 0x200
                            mov esi, REG(esi)
                            shl esi, 9
                            lea esi, [DISK + esi]
                            mov edi, REG(ebp)
                            lea edi, PTR(edi)
                            rep movsb
                            */

                        signNegationMode = REGS[r1];
                        signNegationMode <<= 9;
                        int gpr2 = REGS[r0];

                        for (int i = 0; i < 0x200; i++)
                            MEM[gpr2 + i] = DISK[signNegationMode + i];

                        if (programListing) textWriter.WriteLine("{6:00000}  {7,-4}  Read from DISK: r{1:00}  r{0:00}    {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                        throw new NotImplementedException();
                    case "WR":  //OP_WRITE;
                        signNegationMode = REGS[r1];
                        signNegationMode <<= 9;
                        gpr2 = REGS[r0];

                        for (int i = 0; i < 0x200; i++)
                            DISK[signNegationMode + i] = Mem(gpr2 + i);

                        if (programListing) textWriter.WriteLine("{6:00000}  {7,-4}  Write to DISK: r{1:00}  r{0:00}    {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                        throw new NotImplementedException();
                    default:
                        ending = true;
                        break;
                }
                if (ending)
                    break;

                ProgramListing(pc, opcodes[opcode], actionString, instructionResult, resultAddress, reg0, reg1, reg2);

                UpdateRegStream();

                if (updateGUI || waiting & !totalProgList)
                {
                    updateGUI = false;
                    ShowList(programWriter, textBox5, false);
                    ShowList(outputWriter, textBox4,true);
                    ShowList(regWriter, textBox3,true);
                    ShowList(memWriter, textBox2, false);
                }

                while (waiting && !totalProgList)
                {
                    Thread.Sleep(100);
                }

                if (opcodes[opcode] == "CJMP")
                {
                    if (toggleCond)
                    {
                        if (cond)
                            SetReg(63, GetReg(63) - cJumpLength + 4);
                        else
                            SetReg(63, GetReg(63) + cJumpLength - 4);
                        toggleCond = false;
                    }
                }

                if (singleStep)
                    waiting = true;

                if (slowMotion)
                    Thread.Sleep(100);
            }
        }

        bool Cond(int signNegationMode, uint r1, uint r2, int reg1, int reg2, out string condString)
        {
            bool cond = false;
            condString = "";

            switch (signNegationMode)
            {
                case 0:
                    cond = reg2 != 0;
                    condString = "NZ";
                    break;
                case 1:
                    cond = Math.Abs(reg1) <= Math.Abs(reg2);
                    condString = "LE";
                    break;
                case 2:
                    cond = Math.Abs(reg1) < Math.Abs(reg2);
                    condString = "LT";
                    break;
                case 3:
                    cond = (reg1 == reg2);
                    condString = "EQ";
                    break;
                case 4:
                    cond = reg2 == 0;
                    condString = "EZ";
                    break;
                case 5:
                    cond = Math.Abs(reg1) > Math.Abs(reg2);
                    condString = "GT";
                    break;
                case 6:
                    cond = Math.Abs(reg1) >= Math.Abs(reg2);
                    condString = "GE";
                    break;
                case 7:
                    cond = (reg1 != reg2);
                    condString = "NE";
                    break;
                case 8:
                    throw new InvalidProgramException();
                case 9:
                    cond = reg1 <= reg2;
                    condString = "SLE";
                    break;
                case 10:
                    cond = reg1 < reg2;
                    condString = "SLT";
                    break;
                case 11:
                    throw new InvalidProgramException();
                case 12:
                    throw new InvalidProgramException();
                case 13:
                    cond = reg1 > reg2;
                    condString = "SGT";
                    break;
                case 14:
                    cond = reg1 >= reg2;
                    condString = "SGE";
                    break;
                case 15:
                    throw new InvalidProgramException();
            }
            return cond;
        }
        int Mask(int blendMode, int shiftMode, int shiftVal, int reg0, int reg1, int reg2, out uint umask)
        {
            int result = 0;
            int mask = 0;

            shiftVal += reg2;

            switch (shiftMode)
            {
                case 0:
                    mask = reg1 << shiftVal;
                    break;
                case 1:
                    mask = (int)((uint)reg1 >> shiftVal);
                    break;
                case 2:
                    mask = reg1 >> shiftVal;
                    break;
                case 3:
                    throw new InvalidProgramException();
            }
            switch (blendMode)
            {
                case 0:
                    result = mask;
                    break;
                case 1:
                    result = reg0 & mask;
                    break;
                case 2:
                    result = reg0 | mask;
                    break;
                case 3:
                    result = reg0 ^ mask;
                    break;
            }
            umask = (uint)mask;
            return result;
        }

        void ProgramListing(int pc, string opcodeString, string actionString, int result, int resultAddress, int reg0, int reg1, int reg2)
        {
            string s = string.Format("{0:00000}  {1,-4}  {2,-40}  {3,9:0}  {4,9:00000000}  {5,9:00000000}  {6,9:00000000}  {7,9:00000000}", pc, opcodeString, actionString, result, resultAddress, reg0, reg1, reg2);

            UpdateProgramStream(s);

            if (programListing)
            {
                if (textWriter != null)
                    textWriter.WriteLine(s);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            waiting = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            singleStep = !singleStep;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            slowMotion = !slowMotion;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            cjmpWait = !cjmpWait;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            toggleCond = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sysWait = !sysWait;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ShowList(memWriter, textBox2, true);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            long len = programStream.Length;
            int buflen = 10000;
            byte[] buf = new byte[buflen];
            long n = len / buflen;
            int m = (int)(len - n * buflen);

            FileStream totalProgramStream = new FileStream("c:/users/jhee/FE/programCopy.txt", FileMode.Create, FileAccess.Write);
            programStream.Position = 0;
            programStream.CopyTo(totalProgramStream);
            totalProgramStream.Close();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            try
            {
                nReg = int.Parse(((TextBox)sender).Text);
                textBox7.Text = REGS[nReg].ToString();
            }
            catch
            {

            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            try
            {
                valReg = int.Parse(((TextBox)sender).Text);
                REGS[nReg] = valReg;
                UpdateRegStream();
                ShowList(regWriter, textBox3, false);
            }
            catch
            {

            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            try
            {
                nAddr = int.Parse(((TextBox)sender).Text);
                textBox9.Text = PTR(nAddr).ToString();
                textBox10.Text = PTR(nAddr).ToString("x");
            }
            catch
            {

            }

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            try
            {
                valAddr = int.Parse(((TextBox)sender).Text);
                STOW(nAddr, valAddr);
            }
            catch
            {

            }

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        [DllImport("user32.dll")]
        static extern int SetScrollPos(IntPtr hWnd, int nBar, int nPos, bool bRedraw);

        [DllImport("user32.dll")]
        internal static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr lParam);

        void CheckRegisters(int pc)
        {
           int[] registers = ParseRegisterValues(pc);
           CompareRegisters(REGS, registers);
        }

        int[] ParseRegisterValues(int pc)
        {
            int[] registers = new int[64];

            StreamReader reader = new StreamReader("c:/users/jhee/fe/" + pc.ToString());

            while (!reader.EndOfStream)
            {
                string s = reader.ReadLine();
                if (s.StartsWith("      ______"))
                    break;

            }
            reader.ReadLine();
            reader.ReadLine();
            reader.ReadLine();
            reader.ReadLine();

            for (int i = 0; i < 10; i++)
            {
                string s = reader.ReadLine();
                string[] split = s.Split(new char[]{' ','|'});
                int count = 0;
                for(int j= 0; j< split.Length;j++)
                {
                    string s1 = split[j];
                    if (s1 == "")
                        continue;
                    try
                    {
                        if ((count % 2) == 1)
                        {
                            int r = (int)long.Parse(s1, NumberStyles.AllowHexSpecifier);
                            if (r == -1)
                                r = 0;
                            if (r > 0xfefe000&&r < 0x1f000000)
                                r = 200000 - (0xfeff000 - r);
                            registers[(count - 1) / 2 * 10 + i] = r;
                        }
                    }
                    catch
                    {

                    }
                    count++;

                }
            }

                return registers;
        }

        void CompareRegisters(int[] regs, int[] registers)
        {
            for (int i = 3; i < 64; i++)
                if (regs[i] != registers[i] && registers[i] !=0)
                    Console.WriteLine("{2}   {0,9:x}    {1,9:x}", regs[i], registers[i],i);
        }


    }
}
