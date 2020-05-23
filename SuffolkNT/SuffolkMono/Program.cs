using System;
using System.Threading;
using System.Collections.Generic;

namespace suffolk
{
    public class SuffolkII
    {
        static void Main(String[] args)
        {
            new SuffolkII();
        }

        public SuffolkII()
        {
            Thread thread = new Thread(new ThreadStart(MachineStart));
            thread.Start();
        }

        private void MachineStart()
        {
            ILANCom lanCom = new LANCom();
            int fs = 48000;
            int recordLength = 200;
            int length = fs * recordLength / 1000;

            ISoundCard soundCard = new SoundCard(fs, length);
            new Machine(lanCom, soundCard, fs, recordLength, length).run();
        }
    }
}

