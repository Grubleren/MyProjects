using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rugsack
{
    public partial class Form1 : Form
    {
        class Tile : Button
        {
            public int index;
            public int size;
            public int value;
            public bool selected;

            public Tile(int index, int size, int value)
            {
                this.index = index;
                this.size = size;
                this.value = value;
                Size = new Size(Form1.tilewidth * size, Form1.tileHeight);
                BackColor = Color.White;
                Text = size.ToString() + "\r\n\r\n" + value.ToString();
                ForeColor = Color.Black;
                selected = false;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics graphics = e.Graphics;

                graphics.DrawLine(new Pen(Color.Black), 10, Height / 2, Width-10, Height / 2);
            }

            static public int CompareTile(Tile x, Tile y)
            {
                if (x.size > y.size)
                    return 1;
                if (x.size == y.size)
                    return Math.Sign(x.value - y.value);
                else
                    return -1;
            }
        }
        class Game
        {
            public List<Tile> tiles;
            public List<Tile> optimalSelecton;
            public List<Tile> selection;
            public int maxSize;
            public int optimalValue;
            int[,] t;

            public Game()
            {
                tiles = new List<Tile>();
                optimalSelecton = new List<Tile>();
                selection = new List<Tile>();

            }

            public int TotalSize(List<Tile> list)
            {
                int total = 0;
                foreach (Tile tile in list)
                    total += tile.size;

                return total;
            }

            public int TotalValue(List<Tile> list)
            {
                int total = 0;
                foreach (Tile tile in list)
                    total += tile.value;

                return total;
            }

            public void Solve()
            {
                int n = tiles.Count;
                int max = 0;
                for (int i = 1; i < n; i++)
                    max += tiles[i].size;
                max = maxSize;
                t = new int[tiles.Count, max + 1];

                Console.Write("{0,5}", "");
                for (int j = 0; j < t.GetLength(1); j++)
                    Console.Write("{0,5:d}", j);
                Console.WriteLine();

                for (int i = 1; i < tiles.Count; i++)
                {
                    Console.Write("{0,5:d}", tiles[i].size);
                    Console.Write("{0,5:d}", 0);
                    for (int j = 1; j < t.GetLength(1); j++)
                    {
                        if (tiles[i].size > j)
                            t[i, j] = t[i - 1, j];
                        else
                            t[i, j] = Math.Max(t[i - 1, j], tiles[i].value + t[i - 1, j - tiles[i].size]);
                        Console.Write("{0,5:d}", t[i, j]);

                    }
                    Console.WriteLine("{0,5:d}", tiles[i].value);
                }

                Console.WriteLine();
                Console.WriteLine("    W    V");

                int i1 = tiles.Count - 1;
                int j1 = maxSize;
                int val = t[i1, j1];
                FindTileHorizontal(val, i1, j1 - 1);


                optimalValue = TotalValue(optimalSelecton);
            }

            private void FindTileHorizontal(int val, int i, int j)
            {
                if (j < 0)
                    return;

                if (t[i, j] < val)
                {
                    FindTileVertical(val, i - 1, j + 1);
                    return;
                }
                else
                    FindTileHorizontal(val, i, j - 1);
            }
            private void FindTileVertical(int val, int i, int j)
            {
                if (t[i, j] < val)
                {
                    Console.WriteLine("{0,5:d}{1,5:d}", tiles[i + 1].size, tiles[i + 1].value);
                    optimalSelecton.Add(tiles[i + 1]);
                    FindTileHorizontal(val - tiles[i + 1].value, i, j - 1);
                }
                else
                    FindTileVertical(val, i - 1, j);
            }
        }

        Game game = null;
        Game[] games = new Game[3];
        int gameIndex = 0;
        int bottomLine = 200;
        static public int tilewidth = 18;
        static public int tileHeight = 75;
        static public int topMargin = 100;
        static public int leftMargin = 20;

        public Form1()
        {
            InitializeComponent();
            Games();
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void NewGame(object sender, EventArgs e)
        {
            if (game != null)
            {
                for (int i = 0; i < game.tiles.Count; i++)
                {
                    game.tiles[i].Click -= new EventHandler(TileClick);
                    Controls.Remove(game.tiles[i]);
                }
                for (int i = 0; i < game.selection.Count; i++)
                {
                    game.selection[i].Click -= new EventHandler(TileClick);
                    Controls.Remove(game.selection[i]);
                    game.tiles.Add(game.selection[i]);
                    game.selection[i].selected = false;
                }

                game.selection.Clear();
                game.optimalSelecton.Clear();
            }
            game = games[gameIndex];
            gameIndex++;
            gameIndex = gameIndex >= games.Length ? 0 : gameIndex;
            for (int i = 1; i < game.tiles.Count; i++)
            {
                game.tiles[i].Click += new EventHandler(TileClick);
                Controls.Add(game.tiles[i]);
            }
            DrawTiles(topMargin, game.tiles);
            game.Solve();
            Console.WriteLine("Optimal value:{0}", game.optimalValue);
            label10.Size = new Size(4 * tilewidth, tileHeight);
            label10.Location = new Point(game.maxSize * tilewidth + leftMargin, bottomLine);
            label10.BackColor = Color.Red;
            label10.Text = game.maxSize.ToString();
            label10.TextAlign = ContentAlignment.MiddleCenter;
            label1.Location = new Point(game.maxSize * tilewidth + leftMargin + label10.Width + 5, bottomLine);
            label2.Location = new Point(game.maxSize * tilewidth + leftMargin + label10.Width + 55, bottomLine);
            label3.Location = new Point(game.maxSize * tilewidth + leftMargin + label10.Width + 5, bottomLine + label10.Height - label3.Height);
            label4.Location = new Point(game.maxSize * tilewidth + leftMargin + label10.Width + 55, bottomLine + label10.Height - label3.Height);
            label2.Text = "0";
            label4.Text = "0";
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
        }

        private void TileClick(object sender, EventArgs e)
        {
            Tile tile = (Tile)sender;
            if (!tile.selected)
            {
                int totalSize = game.TotalSize(game.selection);
                if (totalSize + tile.size <= game.maxSize)
                {
                    tile.selected = true;
                    game.selection.Add(tile);
                    DrawSelected(bottomLine, game.selection);
                    DrawTiles(topMargin, game.tiles);
                    UpdateLabels();
                }
            }
            else
            {
                tile.selected = false;
                game.selection.Remove(tile);
                DrawSelected(bottomLine, game.selection);
                DrawTiles(topMargin, game.tiles);
                UpdateLabels();
            }
        }

        private void DrawTiles(int baseLine, List<Tile> list)
        {
            if (list.Count > 0)
            {
                int left = leftMargin;
                for (int i = 1; i < list.Count; i++)
                {
                    left += list[i-1].size * tilewidth;
                    if (!list[i].selected)
                        list[i].Location = new Point(left, baseLine);
                }
            }
        }

        private void DrawSelected(int baseLine, List<Tile> list)
        {
            if (list.Count > 0)
            {
                list.Sort(Tile.CompareTile);
                int left = leftMargin;
                list[0].Location = new Point(left, baseLine);
                for (int i = 1; i < list.Count; i++)
                {
                    left += list[i - 1].Width;
                    list[i].Location = new Point(left, baseLine);
                    list[i].Visible = true;
                }
            }
        }

        private void UpdateLabels()
        {
            label2.Text = game.TotalSize(game.selection).ToString();
            label4.Text = game.TotalValue(game.selection).ToString();
            if (game.optimalValue == game.TotalValue(game.selection))
                label10.BackColor = Color.Green;
            else
                label10.BackColor = Color.Red;


        }

        private void Games()
        {
            Game game = games[0] = new Game();
            game.tiles.Add(new Tile(0, 0, 0));
            game.tiles.Add(new Tile(1, 2, 1));
            game.tiles.Add(new Tile(2, 4, 2));
            game.tiles.Add(new Tile(3, 5, 3));
            game.tiles.Sort(Tile.CompareTile);
            game.maxSize = 10;

            game = games[1] = new Game();
            game.tiles.Add(new Tile(0, 0, 0));
            game.tiles.Add(new Tile(1, 2, 1));
            game.tiles.Add(new Tile(2, 6, 5));
            game.tiles.Add(new Tile(3, 7, 5));
            game.tiles.Add(new Tile(4, 5, 4));
            game.tiles.Sort(Tile.CompareTile);
            game.maxSize = 14;

            game = games[2] = new Game();
            game.tiles.Add(new Tile(0, 0, 0));
            game.tiles.Add(new Tile(1, 2, 1));
            game.tiles.Add(new Tile(2, 6, 5));
            game.tiles.Add(new Tile(3, 7, 5));
            game.tiles.Add(new Tile(4, 5, 4));
            game.tiles.Add(new Tile(5, 7, 4));
            game.tiles.Add(new Tile(6, 5, 2));
            game.tiles.Add(new Tile(7, 5, 3));
            game.tiles.Add(new Tile(8, 9, 5));
            game.tiles.Sort(Tile.CompareTile);
            game.maxSize = 33;
        }
    }

}