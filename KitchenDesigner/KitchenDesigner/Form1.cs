using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        class Kitchen : Room
        {
            List<Dimensions>[] units;

            public Kitchen()
            {

                elements = new List<Element>();
                units = new List<Dimensions>[8];
                for (int i = 0; i < units.Length; i++)
                    units[i] = new List<Dimensions>();
            }

            public void Init()
            {
                StreamReader stream = new StreamReader("../../../KitchenUnits.txt");
                stream.ReadLine();
                string s;
                while (!stream.EndOfStream)
                {
                    s = stream.ReadLine();
                    string[] split = s.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    int group = split[0][0] - 97;
                    int index = int.Parse(split[0].Substring(1)) - 1;
                    Dimensions x = new Dimensions(int.Parse(split[1]), int.Parse(split[2]), int.Parse(split[3]));
                    units[group].Add(x);
                }
                stream.Close();
                stream = new StreamReader("../../../KitchenElements.txt");
                stream.ReadLine();
                int count = 0;
                while (!stream.EndOfStream)
                {
                    s = stream.ReadLine();
                    string[] split = s.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    int group = split[0][0] - 97;
                    int index = int.Parse(split[0].Substring(1)) - 1;
                    Element element = new Element(units[group][index]);
                    Location location = new Location(int.Parse(split[1]), int.Parse(split[2]), int.Parse(split[3]), int.Parse(split[4]));
                    element.MakeCorners(location);
                    element.RotateBox(count);
                    elements.Add(element);
                    count++;

                }
                stream.Close();
            }

            public void Sort()
            {
                List<Element> l1 = new List<Element>();
                List<Element> l2 = new List<Element>();
                foreach (Element element in elements)
                {
                    if (element.location.X > 100 && element.location.Y < 50)
                    {
                        l2.Add(element);
                    }
                    else
                        l1.Add(element);
                    Console.WriteLine(element.Id);
                }
                elements.Clear();
                l1.Sort();
                foreach (Element element in l1)
                    elements.Add(element);
                l2.Sort();
                foreach (Element element in l2)
                    elements.Add(element);
            }
        }

        Kitchen kitchen;

        public Form1()
        {
            kitchen = new Kitchen();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            Invoke(new Action(() => { comboBox1.SelectedIndex = 0; button3_Click(null, new EventArgs()); }));
            kitchen.Init();
            kitchen.Sort();
            kitchen.Draw(pictureBox1);
            kitchen.Print();
        }

        public void OnPaint(object sender, PaintEventArgs e)
        {
            kitchen.OnPaint(sender, e);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            kitchen.Ox = ((TrackBar)sender).Value;
            label1.Text = kitchen.Ox.ToString();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            kitchen.Oy = ((TrackBar)sender).Value;
            label2.Text = kitchen.Oy.ToString();
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            kitchen.Oz = ((TrackBar)sender).Value;
            label3.Text = kitchen.Oz.ToString();
        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            kitchen.Bx = ((TrackBar)sender).Value;
            label4.Text = kitchen.Bx.ToString();
        }

        private void trackBar5_Scroll(object sender, EventArgs e)
        {
            kitchen.By = ((TrackBar)sender).Value;
            label5.Text = kitchen.By.ToString();
        }

        private void trackBar6_Scroll(object sender, EventArgs e)
        {
            kitchen.Bz = ((TrackBar)sender).Value;
            label6.Text = kitchen.Bz.ToString();
        }

        private void trackBar7_Scroll(object sender, EventArgs e)
        {
            kitchen.H = ((TrackBar)sender).Value;
            label7.Text = kitchen.H.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName = (string)comboBox1.SelectedItem;
            StreamWriter writer = new StreamWriter("../../../" + fileName + ".txt");
            writer.WriteLine(kitchen.Ox);
            writer.WriteLine(kitchen.Oy);
            writer.WriteLine(kitchen.Oz);
            writer.WriteLine(kitchen.Bx);
            writer.WriteLine(kitchen.By);
            writer.WriteLine(kitchen.Bz);
            writer.WriteLine(kitchen.H);
            writer.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string fileName = (string)comboBox1.SelectedItem;
            StreamReader reader = new StreamReader("../../../"+fileName + ".txt");
            kitchen.Ox = int.Parse(reader.ReadLine());
            kitchen.Oy = int.Parse(reader.ReadLine());
            kitchen.Oz = int.Parse(reader.ReadLine());
            kitchen.Bx = int.Parse(reader.ReadLine());
            kitchen.By = int.Parse(reader.ReadLine());
            kitchen.Bz = int.Parse(reader.ReadLine());
            kitchen.H = int.Parse(reader.ReadLine());
            label1.Text = kitchen.Ox.ToString();
            label2.Text = kitchen.Oy.ToString();
            label3.Text = kitchen.Oz.ToString();
            label4.Text = kitchen.Bx.ToString();
            label5.Text = kitchen.By.ToString();
            label6.Text = kitchen.Bz.ToString();
            label7.Text = kitchen.H.ToString();
            reader.Close();
            trackBar1.Value = (int)kitchen.Ox;
            trackBar2.Value = (int)kitchen.Oy;
            trackBar3.Value = (int)kitchen.Oz;
            trackBar4.Value = (int)kitchen.Bx;
            trackBar5.Value = (int)kitchen.By;
            trackBar6.Value = (int)kitchen.Bz;
            trackBar7.Value = (int)kitchen.H;
        }
    }
}
