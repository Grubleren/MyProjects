using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tilegamesolution
{
    public partial class Form1 : Form
    {

        public class Vertex
        {
            public Vertex()
            { 
            }
            public Vertex(int index)
            {
                this.index = index;
                adj = new List<Vertex>();
            }

            public int index;
            public Color color;
            public int distance;
            public Vertex parent;
            public List<Vertex> adj;
            public List<int[]> moves = new List<int[]>();
        }

        StreamReader reader;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            reader = new StreamReader("c:/tile.txt");
           FirstTry();
        }

        void FirstTry()
        {
            List<Vertex> vertices = new List<Vertex>();
            Vertex vertex;

            string s;
            string[] split;
            List<string> splitted = new List<string>();
            
            for (int i = 0; i < 25956; i++)
            {
                vertex = new Vertex(i);
                vertices.Add(vertex);
            }

            while (!reader.EndOfStream)
            {
                s = reader.ReadLine();
                split = s.Split(new char[] { ' ' });
                for (int i = 0; i < split.Length; i++)
                    if (split[i] != "")
                        splitted.Add(split[i]);
                Vertex ver1 = vertices[int.Parse(splitted[8])];
                Vertex ver2 = vertices[int.Parse(splitted[9])];
                int[] move = new int[6];
                move[0] = int.Parse(splitted[1]);
                move[1] = int.Parse(splitted[2]);
                move[2] = int.Parse(splitted[3]);
                move[3] = int.Parse(splitted[4]);
                move[4] = int.Parse(splitted[5]);
                move[5] = int.Parse(splitted[6]);
                ver1.moves.Add(move);
                ver2.moves.Add(move);
                ver1.adj.Add(ver2);
                ver2.adj.Add(ver1);

                splitted.Clear();
            }

            reader.Close();

            Queue<Vertex> Q = new Queue<Vertex>();
            foreach (Vertex u1 in vertices)
            {
                u1.color = Color.White;
                u1.distance = 1000000000;
                u1.parent = null;
            }

            Vertex v = vertices[0];
            Vertex u = new Vertex();
            v.color = Color.Gray;
            v.distance = 0;
            v.parent = null;

            Q.Enqueue(v);

            while (Q.Count != 0)
            {
                u = Q.Dequeue();

                foreach (Vertex adj in u.adj)
                {
                    if (adj.color == Color.White)
                    {
                        adj.color = Color.Gray;
                        adj.distance = u.distance + 1;



                        adj.parent = u;

                        Q.Enqueue(adj);
                    }
                }
                u.color = Color.Black;
            }

            Console.WriteLine("Max vertices");
            int max = int.MinValue;
            foreach(Vertex ver in vertices)
            {
                if (ver.distance >= max)
                {
                    max = ver.distance;
                    Console.WriteLine(ver.index +"   "+max);
                }
            }

            Console.WriteLine();
            Console.WriteLine("Solution");

            Vertex vert = vertices[16220];
            Vertex parent = vert.parent;

                while (parent != null)
                {
                    for (int i = 0; i < vert.adj.Count; i++)
                    {
                        if (vert.adj[i] == parent)
                        {
                            string tile = "";
                            switch (vert.moves[i][0])
                            {
                                case 0:
                                case 2:
                                case 3:
                                case 5:
                                    tile = "1x2";
                                    break;
                                case 1:
                                    tile = "2x2";
                                    break;
                                case 4:
                                    tile = "2x1";
                                    break;
                                case 6:
                                case 7:
                                case 8:
                                case 9:
                                    tile = "1x1";
                                    break;
                            }

                            Console.WriteLine("{0,12}{1,4}{2,4}{3,4}{4,4}", vert.index, vert.distance, tile, Math.Abs(vert.moves[i][2] - vert.moves[i][4]), Math.Abs(vert.moves[i][3] - vert.moves[i][5]));
                            break;
                        }
                    }
                    vert = vert.parent;
                    parent = vert.parent;
                }
        }
    }
}
