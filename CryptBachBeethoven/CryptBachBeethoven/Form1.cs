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
using rnd = JH.Applications;

namespace CryptBachBeethoven
{
    public partial class Form1 : Form
    {
        uint s;
        uint u = 73925;
        uint a = 123;
        uint b = 492275;
        uint lfsr()
        {
            for (int j = 0; j < 32; j++)
            {
                uint s1 = (s & 0x1) ^ ((s >> 2) & 0x1) ^ ((s >> 7) & 0x1) ^ ((s >> 16) & 0x1);
                s >>= 1;
                s |= s1 << 31;
            }
            return s;
        }

        uint lreg()
        {
            u = u * a + b;
            return u;
        }


        public Form1()
        {
            InitializeComponent();
            s = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream sb565 = new FileStream("../../b565.snd", FileMode.Open, FileAccess.Read);
            FileStream scrypt = new FileStream("c:/users/jhee/cryptlfsr.snd", FileMode.Create, FileAccess.Write);
            FileStream descrypt = new FileStream("c:/users/jhee/decryptlfsr.snd", FileMode.Create, FileAccess.Write);
            BinaryReader rb565 = new BinaryReader(sb565);
            BinaryWriter wcrypt = new BinaryWriter(scrypt);
            BinaryWriter dewcrypt = new BinaryWriter(descrypt);
            rnd.Random random = new rnd.Random(14567);
            for (int i = 0; i < 44100 * 60; i++)
            {
                int w0 = rb565.ReadInt32();
                int w1 = (int)lfsr();
                //int w1 = (int)lreg();
                int w2 = w0 ^ w1;
                int w3 = w2 ^ w1;
                wcrypt.Write(w2);
                dewcrypt.Write(w3);
            }
            sb565.Close();
            scrypt.Close();
            descrypt.Close();
            Close();
        }
    }
}
