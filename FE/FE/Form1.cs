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
using System.Threading;

namespace FE
{
    public partial class Form1 : Form
    {
        int[] REGS;
        byte[] MEM;
        byte[] DISK;
        int diskSize;
        int memSize;
        bool enter;
        bool listing = false;
        bool programListing = false;
        TextWriter streamWriter = new StreamWriter("c:/users/jhee/FE/fe.txt");
        string text = "";
        char xx = (char)0;
        int textCounter = 0;
        TextWriter textWriter;
        bool ending;
        public Form1()
        {
            InitializeComponent();
            textBox2.Text = "";
            textWriter =          Console.Out;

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

            byte[] ch = new byte[4];

            for (int i = 0; i < 4; i++)
                ch[i] = MEM[addr + 3 - i];
            int value = 0;
            for (int i = 0; i < 4; i++)
                value += ch[i] << (i * 8);

            return value;
        }

        void STOW(int addr, int value)
        {
            for (int i = 0; i < 4; i++)
                MEM[addr + 3 - i] = (byte)((value >> (i * 8)) & 0xff);
        }

        void STOH(int addr, int value)
        {
            for (int i = 0; i < 2; i++)
                MEM[addr + 1 - i] = (byte)((value >> (i * 8)) & 0xff);
        }

        void STOB(int addr, int value)
        {
            MEM[addr] = (byte)(value & 0xff);
        }

        void Start()
        {
            for (; ; )
            {
                ending = false;
                textCounter = 0;
                string[] opcodes = new string[32];
                opcodes[0] = "LB";
                opcodes[1] = "LH";
                opcodes[2] = "LW";
                opcodes[3] = "00";
                opcodes[4] = "SB";
                opcodes[5] = "SH";
                opcodes[6] = "SW";
                opcodes[7] = "00";
                opcodes[8] = "AD";
                opcodes[9] = "ML";
                opcodes[10] = "DV";
                opcodes[11] = "NO";
                opcodes[12] = "00";
                opcodes[13] = "00";
                opcodes[14] = "00";
                opcodes[15] = "00";
                opcodes[16] = "MI";
                opcodes[17] = "00";
                opcodes[18] = "CM";
                opcodes[19] = "00";
                opcodes[20] = "00";
                opcodes[21] = "00";
                opcodes[22] = "00";
                opcodes[23] = "00";
                opcodes[24] = "IN";
                opcodes[25] = "OU";
                opcodes[26] = "RE";
                opcodes[27] = "WR";
                opcodes[28] = "00";
                opcodes[29] = "00";
                opcodes[30] = "00";
                opcodes[31] = "HT";

                REGS = new int[64];
                for (int i = 0; i < 64; i++)
                    REGS[i] = 0;

                FileStream fp = new FileStream("C:/users/jhee/downloads/disk.img", FileMode.Open, FileAccess.Read);
                BinaryReader reader = new BinaryReader(fp);

                diskSize = (int)fp.Length;
                DISK = new byte[diskSize+512];
                for (int i = 0; i < diskSize; i++)
                    DISK[i] = 0xff;

                for (int i = 0; i < diskSize; i++)
                    DISK[i] = reader.ReadByte();
                reader.Close();

                memSize = 1048576;
                MEM = new byte[memSize];
                for (int i = 0; i < MEM.Length; i++)
                    MEM[i] = 0x00;

                int nnr = 0;
                int instr = 0;
                int r0 = 0;
                int r1 = 0;
                int r2 = 0;
                int opcode = 0;
                int gpr0 = 0;
                int gpr1 = 0;
                int gpr2 = 0;
                int pc = 0;
                int count = 0;
                long tmp;

                //US_LE:
                for (int i = 0; i < 0x200; i++)
                    MEM[i] = DISK[i];
                for (; ; )
                {
                    if (listing)
                        textWriter.WriteLine("PC                        {4,9:d8}  {3:d2}      {6,9:d8}  {5:d2}      {8,9:d8}  {7:d2}      {10,9:d8}  {9,9:d8}      {12,9:d8}  {11:d2}      {14,9:d8}  {13:d2}      {16,9:d8}  {15:d2}      {18,9:d8}  {17:d2}", REGS[63], pc, opcodes[opcode], r0, REGS[r0], r1, REGS[r1], r2, REGS[r2], (instr >> 5) & 0xffff, (instr & 0x1f), 20, REGS[20], 21, REGS[21], 22, REGS[22], 23, REGS[23]);

                    gpr0 = REGS[63];
                    instr = PTR(gpr0);
                    pc = REGS[63];
                    tmp = (long)REGS[63] + 4;
                    if (tmp > int.MaxValue || tmp < int.MinValue)
                        Console.WriteLine("Overflow reg 63");
                    REGS[63] = (int)tmp;
                    REGS[0] = (int)((uint)REGS[0] & 0xffff0000);
                    r0 = instr;
                    r0 >>= 21;
                    r0 &= 0x3f;
                    r1 = instr;
                    r1 >>= 15;
                    r1 &= 0x3f;
                    r2 = instr;
                    r2 >>= 9;
                    r2 &= 0x3f;
                    opcode = instr;
                    opcode >>= 27;
                    opcode &= 0x1f;
                        count++;
                    if (listing)
                        textWriter.WriteLine("PC {0:d6}  {1:d6}  {2}     {4,9:d8}  {3:d2}      {6,9:d8}  {5:d2}      {8,9:d8}  {7:d2}      {10,9:d8}  {9,9:d8}      {12,9:d8}  {11:d2}      {14,9:d8}  {13:d2}      {16,9:d8}  {15:d2}      {18,9:d8}  {17:d2}", REGS[63], pc, opcodes[opcode], r0, REGS[r0], r1, REGS[r1], r2, REGS[r2], (instr >> 5) & 0xffff, (instr & 0x1f), 20, REGS[20], 21, REGS[21], 22, REGS[22], 23, REGS[23]);

                    switch (opcodes[opcode])
                    {
                        case "LB":  //OP_LOAD_B:
                            REGS[r0] = MEM[REGS[r1] + REGS[r2]];
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = [r{1:00} + r{2:00}]           {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "LH":  //OP_LOAD_H;
                            REGS[r0] = (MEM[REGS[r1] + REGS[r2]] << 8) | MEM[REGS[r1] + REGS[r2] + 1] ;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = [r{1:00} ++ r{2:00}]          {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "LW":  //OP_LOAD_W;
                            REGS[r0] = PTR(REGS[r1] + REGS[r2]);
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = [r{1:00} ++++ r{2:00}]        {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "SB":  //OP_STORE_B;
                            STOB(REGS[r1] + REGS[r2], REGS[r0]);
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  [r{1:00} + r{2:00}] = r{0:00}           {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "SH":  //OP_STORE_H;
                            STOH(REGS[r1] + REGS[r2], REGS[r0]);
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  [r{1:00} ++ r{2:00}] = r{0:00}          {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "SW":  //OP_STORE_W;
                            STOW(REGS[r1] + REGS[r2], REGS[r0]);
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  [r{1:00} ++++ r{2:00}] = r{0:00}        {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "AD":  //OP_ADD;
                            REGS[r0] = REGS[r1] + REGS[r2];
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = r{1:00} + r{2:00}             {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "ML":  //OP_MUL;
                            REGS[r0] = REGS[r1] * REGS[r2];
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = r{1:00} * r{2:00}             {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "DV":  //OP_DIV;
                            if (REGS[r2] != 0)
                            {
                                int res = (int)((uint)REGS[r1] / (uint)REGS[r2]);
                                REGS[r0] = res;
                            }
                            else
                                REGS[0] = 0x10000;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = r{1:00} / r{2:00}             {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "NO":  //OP_NOR;
                            REGS[r0] = ~(REGS[r1] | REGS[r2]);
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} = ~(r{1:00} | r{2:00})          {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "MI":  //OP_MOVI;
                            gpr0 = instr;
                            gpr1 = instr;
                            gpr0 >>= 5;
                            gpr0 &= 0xffff;
                            gpr1 &= 0x1f;
                            gpr0 <<= gpr1;
                            REGS[r0] = gpr0;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} =                       {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "CM":  //OP_CMOV;
                            gpr0 = REGS[r2];
                            if (gpr0 != 0)  //	test gpr0, gpr0
                            {
                                REGS[r0] = REGS[r1];
                            }
                            else
                            {
                            }
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  if r{2:00} != 0: r{0:00} = r{1:00}      {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "IN":  //OP_IN;
                            if (textCounter == 0)
                                while (!enter)
                                    Thread.Sleep(100);
                            int len = textBox1.Text.Length;
                            if (textCounter < len)
                            {
                                REGS[r0] = textBox1.Text[textCounter];

                            }
                            else
                            {
                                REGS[r0] = 10;
                                Invoke(new Action(() =>
                                {
                                    textBox2.Text += textBox1.Text + "\r\n\r\n"; textBox1.Text = "";}));
                                textCounter = -1;
                                }

                            enter = false;
                            textCounter++;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  r{0:00} =                       {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);

                            //while (!enter)
                            //    Thread.Sleep(100);

                            //REGS[r0] = text[textCounter];
                            //Invoke(new Action(() => { label2.Text += text[textCounter]; }));

                            //textCounter++;
                            //Console.WriteLine("Input data = r{0}", r0);
                            break;
                        case "OU":  //OP_OUT;
                            //            text += (char)REGS[r0];
                            ////            Invoke(new Action(() => label1.Text = text));
                            //            textCounter++;
                            //            if (textCounter >= 60)
                            //            {
                            //                text += "";
                            //                textCounter = 0;
                            ////                Console.WriteLine();
                            //            }
                            //if (REGS[r0] == 107)
                            //    listing = true;
                            char c1 = (char)REGS[r0];
                            string s1 = "" + c1;
                            Invoke(new Action(() => textBox2.Text += REGS[r0]==10?"\r\n":s1));
                            //            Console.Write("{0:c}", (char)REGS[r0]);
                            nnr += 4;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  Print r{0:00}                   {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "RE":  //OP_READ;
                            /*	mov ecx, 0x200
                                mov esi, REG(esi)
                                shl esi, 9
                                lea esi, [DISK + esi]
                                mov edi, REG(ebp)
                                lea edi, PTR(edi)
                                rep movsb
                                */

                            gpr1 = REGS[r1];
                            gpr1 <<= 9;
                            gpr2 = REGS[r0];

                            for (int i = 0; i < 0x200; i++)
                                MEM[gpr2 + i] = DISK[gpr1 + i];

                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  Read from DISK: r{1:00}  r{0:00}    {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "WR":  //OP_WRITE;
                            gpr1 = REGS[r1];
                            gpr1 <<= 9;
                            gpr2 = REGS[r0];

                            for (int i = 0; i < 0x200; i++)
                                DISK[gpr1 + i]= MEM[gpr2 + i];

                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  Write to DISK: r{1:00}  r{0:00}    {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            break;
                        case "HT":  //OP_HALT;
                            Invoke(new Action(() => textBox2.Text += "HALT" + "\r\n"));
                            FileStream s = new FileStream("c:/users/jhee/FE/feresult.dat", FileMode.Create, FileAccess.Write);
                            BinaryWriter w = new BinaryWriter(s);
                            for (int i = 0; i < memSize; i++)
                                w.Write(MEM[i]);
                            s.Close();
                            ending = true;
                            if (programListing) textWriter.WriteLine("{6:00000}  {7}  Halt:                               {3,9:00000000}  {4,9:00000000}  {5,9:00000000}", r0, r1, r2, REGS[r0], REGS[r1], REGS[r2], pc, opcodes[opcode]);
                            textWriter.Close();
                            break;
                        default:
                            ending = true;
                            break;
                    }
                    if (ending)
                        break;
                }
            }
        }
    }
}