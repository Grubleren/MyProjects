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

        public Form1()
        {
            InitializeComponent();
            s = 1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream sb565 = new FileStream("c:/users/jhee/b565.snd", FileMode.Open, FileAccess.Read);
            FileStream sb9 = new FileStream("c:/users/jhee/b9.snd", FileMode.Open, FileAccess.Read);
            FileStream scrypt = new FileStream("c:/users/jhee/cryptlfsr.snd", FileMode.Create, FileAccess.Write);
            BinaryReader rb565 = new BinaryReader(sb565);
            BinaryReader rb9 = new BinaryReader(sb9);
            BinaryWriter wcrypt = new BinaryWriter(scrypt);
            rnd.Random random = new rnd.Random(14567);

            for (int i = 0; i < 44100 * 60; i++)
            {
                int w0 = rb565.ReadInt32();
                int w1 = (int)lfsr();
                int w2 = w0 ^ w1;
                wcrypt.Write(w2);
            }
            sb565.Close();
            sb9.Close();
            scrypt.Close();
            Close();
        }
    }
}
