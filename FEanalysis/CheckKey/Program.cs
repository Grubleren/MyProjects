using System;
using System.IO;

namespace JH.Applications
{
    class Program
    {
        class PassKey
        {
            byte[] MEM;
            byte[] MEMCopy;
            byte[] PSK;

            byte[] key = new byte[7];
            int keyLength;

            const int phraseLength = 56;
            const int newPhraseAddr = 2404;
            const int phraseChryptoAddr = 2892;

            public PassKey()
            {
                MEM = new byte[1 << 20];
                MEMCopy = new byte[phraseLength];
                PSK = new byte[256];

                FileStream s = new FileStream("C:/users/jhee/fe/new_image.dat", FileMode.Open, FileAccess.Read);
                BinaryReader reader = new BinaryReader(s);

                for (int i = 0; i < 4096; i++)
                    MEM[i] = reader.ReadByte();
                s.Close();

                for (int i = 0; i < key.Length; i++)
                    key[i] = 255;
                keyLength = 1;

                MemStore();
            }

            public void NewPassKey()
            {

                int index = 0;
                bool remainder = true;

                while (remainder)
                {
                    key[index]++;
                    if (key[index] >= 26)
                    {
                        key[index] = 0;
                        remainder = true;
                        index++;
                    }
                    else
                    {
                        remainder = false;
                    }
                }

                if (index + 1 >= keyLength)
                    keyLength = index + 1;

                for (int i = 0; i < keyLength; i++)
                    PSK[keyLength - i - 1] = (byte)(key[i] + 97);

                PSK[keyLength] = 0;

                if (PSK[0] == 97 && PSK[1] == 103 && PSK[2] == 101 && PSK[3] == 110 && PSK[4] == 116)
                    key[6] = 255;

                MemLoad();
            }

            void MemStore()
            {
                for (int i = 0; i < MEMCopy.Length; i++)
                    MEMCopy[i] = MEM[newPhraseAddr + i];
            }

            void MemLoad()
            {
                for (int i = 0; i < MEMCopy.Length; i++)
                    MEM[newPhraseAddr + i] = MEMCopy[i];
            }

            public void Prepare()
            {
                int r12 = phraseChryptoAddr + 2;

                byte r20 = 0;
                byte r21;
                byte r22;
                
                do
                {
                    MEM[r12 + r20] = r20;
                    r20++;
                }
                while (r20 != 0);

                r20 = 0;
                r21 = 0;
                do
                {
                    r21 += MEM[r12 + r20];
                    r21 += PSK[r20 % keyLength];
                    r22 = MEM[r12 + r20];
                    MEM[r12 + r20] = MEM[r12 + r21];
                    MEM[r12 + r21] = r22;
                    r20++;
                }
                while (r20 != 0);

                return;
            }

            public bool Decode()
            {
                int r12 = phraseChryptoAddr + 2;

                byte r20 = 0;
                byte r21 = 0;
                byte r22 = 0;
                byte r23;
                byte r24;
                byte r25;

                while (r20 < phraseLength)
                {
                    r21++;
                    r23 = MEM[r12 + r21];
                    r22 += r23;
                    r24 = MEM[r12 + r22];
                    MEM[r12 + r21] = r24;
                    MEM[r12 + r22] = r23;
                    r23 += r24;
                    r25 = MEM[newPhraseAddr + r20];
                    r25 ^= MEM[r12 + r23];
                    MEM[newPhraseAddr + r20] = r25;
                    r20++;
                }

                bool found = true;
                for (int i = 0; i < phraseLength; i++)
                {
                    if (MEM[newPhraseAddr - phraseLength + i] != MEM[newPhraseAddr + i])
                    {
                        found = false;
                        break;
                    }
                }
                return found;
            }

            public void WritePasskey()
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.Write("Passkey: ");
                for (int i = 0; i < keyLength; i++)
                    Console.Write((char)PSK[i]);
                Console.WriteLine();
                Console.WriteLine();

                for (int i = 0; i < phraseLength; i++)
                {
                    Console.Write((char)MEM[newPhraseAddr - phraseLength + i]);
                }
                Console.WriteLine();
                Console.WriteLine();

                for (int i = 0; i < phraseLength; i++)
                {
                    Console.Write((char)MEM[newPhraseAddr + i]);
                }
                Console.WriteLine();

            }

        }

        static void Main(string[] args)
        {
            PassKey passKey = new PassKey();
            bool found = false;
            while (!found)
            {
                passKey.NewPassKey();

                passKey.Prepare();
                found = passKey.Decode();
            }

            passKey.WritePasskey();

        }
    }
}