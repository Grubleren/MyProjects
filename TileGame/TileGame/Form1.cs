using System;
using System.Collections;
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

namespace TileGame
{
    public partial class Form1 : Form
    {
        Tile[] tiles;
        Rectangle[] initialTileRectangles;
        Tile tile;
        StreamWriter writer;


        double updateRate = 1;

        public Form1()
        {
            InitializeComponent();
            writer = new StreamWriter(@"C:\Users\Jens Hee\MyData\game1.txt");
            Init();
        }

        private void Init()
        {
            int numberOfTiles = 12;
            tiles = new Tile[numberOfTiles];
            initialTileRectangles = new Rectangle[numberOfTiles];


            initialTileRectangles[0] = new Rectangle(new Point(0, 0), new Size(1, 2));
            initialTileRectangles[1] = new Rectangle(new Point(1, 0), new Size(2, 2));
            initialTileRectangles[2] = new Rectangle(new Point(3, 0), new Size(1, 2));
            initialTileRectangles[3] = new Rectangle(new Point(0, 2), new Size(1, 2));
            initialTileRectangles[4] = new Rectangle(new Point(1, 2), new Size(2, 1));
            initialTileRectangles[5] = new Rectangle(new Point(3, 2), new Size(1, 2));
            initialTileRectangles[6] = new Rectangle(new Point(0, 4), new Size(1, 1));
            initialTileRectangles[7] = new Rectangle(new Point(1, 3), new Size(1, 1));
            initialTileRectangles[8] = new Rectangle(new Point(2, 3), new Size(1, 1));
            initialTileRectangles[9] = new Rectangle(new Point(3, 4), new Size(1, 1));
            initialTileRectangles[10] = new Rectangle(new Point(1, 4), new Size(1, 1));
            initialTileRectangles[11] = new Rectangle(new Point(2, 4), new Size(1, 1));

            for (int i = 0; i < tiles.Length - 2; i++)
                tiles[i] = new Tile(initialTileRectangles[i], false);

            tiles[10] = new Tile(initialTileRectangles[tiles.Length - 2], true);
            tiles[11] = new Tile(initialTileRectangles[tiles.Length - 1], true);

            for (int i = 0; i < tiles.Length - 2; i++)
                tiles[i].Click += new EventHandler(tile_Click);

            tiles[tiles.Length - 2].Click += new EventHandler(blankTile_Click);
            tiles[tiles.Length - 1].Click += new EventHandler(blankTile_Click);

            for (int i = 0; i < tiles.Length; i++)
                Controls.Add(tiles[i]);

            for (int i = 0; i < tiles.Length; i++)
                tiles[i].Name = "tile" + i;

        }

        private void Start()
        {
            updateRate = 100;
            for (int i = 0; i < tilesequence.sequence.Length; i++ )
               {
                   string s = tilesequence.sequence[i];
                    foreach (Tile tile in tiles)
                        if (tile.Name == s)
                        {
                            AutoClick(tile);
                            break;
                        }
                }
            updateRate = 1;
            Invoke(new Action(() => {
                tiles[1].TextAlign = ContentAlignment.MiddleCenter;
                tiles[1].Font = new Font(FontFamily.GenericSansSerif,20);
                tiles[1].Text = "Now\nyour\nturn";
            }));

        }

        private void Reset()
        {
            for (int i = 0; i < tiles.Length; i++)
                tiles[i].rectangle = initialTileRectangles[i];
        }

        void AutoClick(Tile tile)
        {
            if (tile.blank)
                Invoke(new Action(() => { blankTile_Click(tile, null); }));
            else
                Invoke(new Action(() => { tile_Click(tile, null); }));
            Thread.Sleep(1000);
        }


        public double UpdateRate
        {
            get { return updateRate; }
        }

        private void tile_Click(object sender, EventArgs e)
        {
            tile = (Tile)sender;
            writer.WriteLine("\""+tile.Name+"\",");
            writer.Flush();
        }

        private void blankTile_Click(object sender, EventArgs e)
        {
            Tile blankTile = (Tile)sender;

            if (tile != null)
            {
                writer.WriteLine("\"" + blankTile.Name + "\",");
                writer.Flush();
                TryMoveTile(tile, blankTile);
            }
            tile = null;
        }

        private void TryMoveTile(Tile tile, Tile clickedTile)
        {
            Tile blankTile = AddTiles(clickedTile, clickedTile == tiles[10] ? tiles[11] : tiles[10]);
            Rectangle tileEdge;
            int direction;
            Rectangle blankTileEdge;
            if (LegalMove(tile, blankTile, out tileEdge, out direction, out blankTileEdge))
                MoveTile(tile, blankTile, tileEdge, direction, blankTileEdge);
        }

        private bool LegalMove(Tile tile0, Tile tile1, out Rectangle tileEdge, out int direction, out Rectangle blankTileEdge)
        {
            Rectangle[] tileEdges = Edges(tile0);
            Rectangle[] blankTileEdges = Edges(tile1);
            tileEdge = new Rectangle(0, 0, 0, 0);
            blankTileEdge = new Rectangle(0, 0, 0, 0);
            direction = -1;

            for (int i = 0; i < 4; i++)
            {
                direction = i;
                tileEdge = tileEdges[i];
                for (int j = 0; j < 4; j++)
                {
                    blankTileEdge = blankTileEdges[j];
                    if (blankTileEdge.Contains(tileEdge))
                        return true;
                }
            }

            return false;
        }

        private void MoveTile(Tile tile, Tile blankTile, Rectangle tileEdge, int direction, Rectangle blankTileEdge)
        {
            Tile oldTile = new Tile(tile.rectangle, true);
            Tile temp = null;

            if (tile.rectangle.Size == new Size(1, 1))
                tile.rectangle = new Rectangle(blankTile.clickedTile.rectangle.Location, tile.rectangle.Size);
            else if (tileEdge.Width + tileEdge.Height == 2)
                temp = blankTile;
            else
                temp = blankTile.clickedTile;

            if (temp != null)
            {
                switch (direction)
                {
                    case 0:
                    case 3:
                        tile.rectangle = new Rectangle(temp.rectangle.Location, tile.rectangle.Size);
                        break;
                    case 1:
                        tile.rectangle = new Rectangle(temp.rectangle.Location.X - tile.rectangle.Size.Width + 1, temp.rectangle.Location.Y, tile.rectangle.Size.Width, tile.rectangle.Size.Height);
                        break;
                    case 2:
                        tile.rectangle = new Rectangle(temp.rectangle.Location.X, temp.rectangle.Location.Y - tile.rectangle.Size.Height + 1, tile.rectangle.Size.Width, tile.rectangle.Size.Height);
                        break;
                }
            }

            SubtractTiles(blankTile.clickedTile, oldTile, tile);
        }

        private Tile AddTiles(Tile tile0, Tile tile1)
        {
            Tile tile = null;
            Rectangle tile0Edge;
            int direction;
            Rectangle tile1Edge;

            if (LegalMove(tile0, tile1, out tile0Edge, out direction, out tile1Edge))
            {
                switch (direction)
                {
                    case 0:
                        tile = new Tile(new Rectangle(tile1.rectangle.Location, new Size(1, 2)), true);
                        break;
                    case 1:
                        tile = new Tile(new Rectangle(tile0.rectangle.Location, new Size(2, 1)), true);
                        break;
                    case 2:
                        tile = new Tile(new Rectangle(tile0.rectangle.Location, new Size(1, 2)), true);
                        break;
                    case 3:
                        tile = new Tile(new Rectangle(tile1.rectangle.Location, new Size(2, 1)), true);
                        break;
                }
                tile.clickedTile = tile0;
                return tile;
            }

            tile0.clickedTile = tile0;
            return tile0;
        }

        private void SubtractTiles(Tile clickedTile, Tile tile, Tile movedTile)
        {
            List<Rectangle> subSquares = new List<Rectangle>();
            foreach (Rectangle temp in tile.squares)
            {
                if (!movedTile.rectangle.Contains(temp))
                {
                    subSquares.Add(temp);
                }
            }

            clickedTile.rectangle = new Rectangle(((Rectangle)subSquares[0]).Location, clickedTile.rectangle.Size);
            if (subSquares.Count == 2)
            {
                Tile otherTile = clickedTile == tiles[10] ? tiles[11] : tiles[10];
                otherTile.rectangle = new Rectangle(((Rectangle)subSquares[1]).Location, otherTile.rectangle.Size);
            }
        }

        private Rectangle[] Edges(Tile tile)
        {
            Rectangle[] edges = new Rectangle[4];

            if (tile != null)
            {
                edges[0] = new Rectangle(tile.rectangle.X, tile.rectangle.Y, tile.rectangle.Width, 0);
                edges[1] = new Rectangle(tile.rectangle.X + tile.rectangle.Width, tile.rectangle.Y, 0, tile.rectangle.Height);
                edges[2] = new Rectangle(tile.rectangle.X, tile.rectangle.Y + tile.rectangle.Height, tile.rectangle.Width, 0);
                edges[3] = new Rectangle(tile.rectangle.X, tile.rectangle.Y, 0, tile.rectangle.Height);
            }

            return edges;
        }

        public Rectangle tileEdge { get; set; }

        private void button1_Click(object sender, EventArgs e)
        {
            button2_Click(null, null);
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tiles[1].Text = "";
            Reset();
        }

        protected override void OnPaint(PaintEventArgs e)
        { }

    }

    public class Tile : Label
    {
        const int anchorX = 60;
        const int anchorY = 60;
        const int basicSquareSize = 60;
        public Tile clickedTile;
        public bool blank = true;
        private Rectangle rect;
        public List<Rectangle> squares = new List<Rectangle>();

        public Tile()
        {
        }

        public Tile(Rectangle rct, bool blank)
            : base()
        {
            this.blank = blank;
            rect = rct;
            rectangle = rect;
            Size = new Size(rect.Size.Width * basicSquareSize, rect.Size.Height * basicSquareSize);
            for (int i = 0; i < rect.Width; i++)
            {
                for (int j = 0; j < rect.Height; j++)
                {
                   Rectangle r = new Rectangle(new Point(i + rect.X, j + rect.Y), new Size(1, 1));
                    squares.Add(r);
                }
            }
            if (!blank)
            {
                if (rect.Size == new Size(2,2))
                    BackColor = Color.FromArgb(234, 164, 0);
                else
                    BackColor = Color.FromArgb(192, 64, 0);
            }
            else
                BackColor = Color.FromArgb(240, 240, 240);
        }

        public Rectangle rectangle
        {
            get { return rect; }
            set
            {
                Rectangle oldRect = rect;
                rect = value;
                double N = 1;
                if (Parent !=null)
                    N = ((Form1)Parent).UpdateRate;
                double deltaX = (rect.X - oldRect.X) / N;
                double deltaY = (rect.Y - oldRect.Y) / N;
                if (!blank)
                {
                    for (int i = 0; i < N; i++)
                    {
                        Location = new Point((int)((oldRect.X + deltaX * i) * basicSquareSize) + anchorX, (int)((oldRect.Y + deltaY * i) * basicSquareSize) + anchorY);
                        Thread.Sleep(10);
                    }
                }
                Location = new Point(rect.X * basicSquareSize + anchorX, rect.Y * basicSquareSize + anchorY);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!blank)
            {
                Graphics graphics = e.Graphics;
                graphics.DrawRectangle(new Pen(Color.Black), ClientRectangle);
            }
        }
    }
}

