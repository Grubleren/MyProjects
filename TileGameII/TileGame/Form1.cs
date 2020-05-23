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
        StreamWriter writer;
        List<State> history = new List<State>();
        State startState;
        List<int[]> startMoves;
        Tile tileToMove;
        public int updateRate = 1;

        public Form1()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            Console.WriteLine("Start");

            writer = new StreamWriter("newSolution.txt");

            startState = new State(State.initialRects);
            startMoves = StartMoves();
            history.Clear();
            history.Add(startState);

            for (int i = 0; i < State.numberOfTiles; i++)
                Controls.Add(startState.tiles[i].brick);

            for (int i = 0; i < State.numberOfTiles - 2; i++)
                startState .tiles[i].brick.Click += new EventHandler(tile_Click);

            startState.tiles[State.numberOfTiles - 2].brick.Click += new EventHandler(blankTile_Click);
            startState.tiles[State.numberOfTiles - 1].brick.Click += new EventHandler(blankTile_Click);


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < State.numberOfTiles; i++)
                startState.tiles[i].brick.Update();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Solution));
            thread.Start();
        }

        private void Solution()
        {
           updateRate = 30;
           string[] sequence = tilesequence.sequence2;
            for (int i = 0; i < sequence.Length; i++)
            {
                string s = sequence[i];
                foreach (Tile tile in startState.tiles)
                    if (tile.name == s)
                    {
                        AutoClick(tile);
                        break;
                    }
            }
            updateRate = 1;
            Invoke(new Action(() =>
            {
                startState.tiles[1].brick.TextAlign = ContentAlignment.MiddleCenter;
                startState.tiles[1].brick.Font = new Font(FontFamily.GenericSansSerif, 20);
                startState.tiles[1].brick.Text = "Now\nyour\nturn";
            }));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            startState.tiles[1].brick.Text = "";
            startState.Copy(new State(State.initialRects));
            for (int i = 0; i < State.numberOfTiles; i++)
            {
                startState.tiles[i].brick.Update();

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Start), 20000000);
            thread.Start();
        }

        private void tile_Click(object sender, EventArgs e)
        {
            tileToMove = ((Tile.Brick)sender).tile;
            writer.WriteLine("\"" + tileToMove.name + "\",");
            writer.Flush();
        }

        private void blankTile_Click(object sender, EventArgs e)
        {
            Tile blankTile = ((Tile.Brick)sender).tile;

            if (tileToMove != null)
            {
                writer.WriteLine("\"" + blankTile.name + "\",");
                writer.Flush();
                Tile otherBlankTile = blankTile == startState.tiles[10]? startState.tiles[11]:startState.tiles[10];
                State newState =tileToMove.Move(blankTile, otherBlankTile, startState);
                if (newState == null)
                    return;

                startState.Copy(newState);
                startState.tiles[tileToMove.index].brick.Update();
                startState.tiles[blankTile.index].brick.Update();
                startState.tiles[otherBlankTile.index].brick.Update();

            }
            tileToMove = null;
        }

        private void AutoClick(Tile tile)
        {
            if (tile.index == 10 || tile.index == 11)
                blankTile_Click(tile.brick, null);
            else
                tile_Click(tile.brick, null);
        }
        
        private List<int[]> StartMoves()
        {
            int[] move;
            List<int[]> startMoves = new List<int[]>();

            for (int i = 0; i < State.numberOfTiles - 2; i++)
            {
                move = new int[3];
                move[0] = i;
                move[1] = 10;
                move[2] = 11;
                startMoves.Add(move);
                move = new int[3];
                move[0] = i;
                move[1] = 11;
                move[2] = 10;
                startMoves.Add(move);
            }

            return startMoves;
        }

        private void Start()
        {
            Solution(startMoves, startState, 0);

            Invoke(new Action(() => { Close(); }));
        }
        
        private bool Solution(List<int[]> moveCollection, State state, int level)
        {
            String text;
            int hc = -1;

            while (moveCollection.Count != 0)
            {
                int[] move = moveCollection.Last<int[]>();
                Tile tile = state.tiles[move[0]];
                Tile clickedTile = state.tiles[move[1]];
                Tile otherBlankTile = state.tiles[move[2]];

                State newState = tile.Move(clickedTile, otherBlankTile, state);

                if (newState != null)
                {
                    newState.distance = state.distance + 1;

                    if ((hc = newState.InHistory(history)) < 0)
                    {
                        text = "move  ";
                        if (newState.tiles[1].Rect == new Rectangle(1, 3, 2, 2))
                            text = "gotcha";

                        for (int i = 0; i < State.numberOfTiles; i++)
                        {
                            startState.tiles[i].Rect = newState.tiles[i].Rect;
                            startState.tiles[i].brick.Update();
                        }

                        newState.stateNumber = history.Count;
                        history.Add(newState);
                        Console.WriteLine(text + "{0,8}{1,8}{2,8}{3,8}{4,8}{5,8}{6,8}{7,8}{8,8}{9,8}{10,8}", move[0], move[1], state.tiles[move[0]].Rect.X, state.tiles[move[0]].Rect.Y, newState.tiles[move[0]].Rect.X, newState.tiles[move[0]].Rect.Y, moveCollection.Count, state.stateNumber, newState.stateNumber, state.distance, newState.distance);
                        Solution(StartMoves(), newState, level + 1);

                    }
                    else
                    {
                        text = "been  ";
                        Console.WriteLine(text + "{0,8}{1,8}{2,8}{3,8}{4,8}{5,8}{6,8}{7,8}{8,8}{9,8}{10,8}", move[0], move[1], state.tiles[move[0]].Rect.X, state.tiles[move[0]].Rect.Y, newState.tiles[move[0]].Rect.X, newState.tiles[move[0]].Rect.Y, moveCollection.Count, state.stateNumber, history[hc].stateNumber, state.distance, history[hc].distance);
                    }

                }
                moveCollection.RemoveAt(moveCollection.Count - 1);
            }

            return false;

        }
        
        public class State : ICloneable
        {
            public const int numberOfTiles = 12;
            public int distance;
            public int stateNumber;
            public Tile[] tiles;
            public static readonly Rectangle[] initialRects = new Rectangle[] {
                new Rectangle(new Point(0, 0), new Size(1, 2)),
                new Rectangle(new Point(1, 0), new Size(2, 2)),
                new Rectangle(new Point(3, 0), new Size(1, 2)),
                new Rectangle(new Point(0, 2), new Size(1, 2)),
                new Rectangle(new Point(1, 2), new Size(2, 1)),
                new Rectangle(new Point(3, 2), new Size(1, 2)),
                new Rectangle(new Point(0, 4), new Size(1, 1)),
                new Rectangle(new Point(1, 3), new Size(1, 1)),
                new Rectangle(new Point(2, 3), new Size(1, 1)),
                new Rectangle(new Point(3, 4), new Size(1, 1)),
                new Rectangle(new Point(1, 4), new Size(1, 1)),
                new Rectangle(new Point(2, 4), new Size(1, 1))
            };

            public State(Rectangle[] rects)
            {
                tiles = new Tile[numberOfTiles];
                for (int i = 0; i < numberOfTiles; i++)
                    tiles[i] = new Tile(rects[i], i);
                distance = 0;
                stateNumber = 0;
            }

            public object Clone()
            {
                Rectangle[] rects = new Rectangle[numberOfTiles];
                for (int i = 0; i < numberOfTiles; i++)
                    rects[i] = tiles[i].Rect;

                State newState = new State(rects);

                return newState;
            }

            public void Copy(State state)
            {
                for (int i = 0; i < numberOfTiles; i++)
                    tiles[i].Rect = state.tiles[i].Rect;
            }

            public int InHistory(List<State> history)
            {
                int numberOfTiles = tiles.Length;
                int[] list = new int[tiles.Length];

                for (int count = history.Count - 1; count >= 0; count--)
                {
                    State stat = history[count];
                    for (int k = 0; k < tiles.Length; k++)
                    {
                        list[k] = 0;
                    }
                    int sum = 0;
                    for (int i = 0; i < numberOfTiles - 2; i++)
                    {
                        for (int j = 0; j < numberOfTiles - 2; j++)
                        {
                            if (list[j] == 0 && stat.tiles[i].Rect.Equals(tiles[j].Rect))
                            {
                                list[j] = -1;
                                sum++;
                                break;
                            }
                        }
                        if (sum != i + 1)
                            break;
                    }

                    if (sum == numberOfTiles - 2)
                        return count;
                }
                return -1;
            }

        }

        public class Tile: ICloneable
        {
            public enum TileType
            {
                none,
                onebyone,
                onebytwo,
                twobyone,
                twobytwo
            }

            Rectangle rect;
            Tile clicked;
            TileType type;
            Rectangle[] edges = new Rectangle[4];
            public int index;
            public string name;
            public Brick brick;

            public Tile(Rectangle rect, int index)
            {
                Rect = rect;
                this.index = index;

                if (rect.Width == 0 && rect.Height == 0)
                    type = TileType.none;
                if (rect.Width == 1 && rect.Height == 1)
                    type = TileType.onebyone;
                if (rect.Width == 1 && rect.Height == 2)
                    type = TileType.onebytwo;
                if (rect.Width == 2 && rect.Height == 1)
                    type = TileType.twobyone;
                if (rect.Width == 2 && rect.Height == 2)
                    type = TileType.twobytwo;

                clicked = this;
                name = "tile" + index;
                brick = new Brick(this);
            }
            public object Clone()
            {
                Tile newTile = new Tile(rect, index);
                newTile.brick = brick;
                newTile.index = index;

                return newTile;
            }

            public Rectangle Rect
            {
                get
                {
                    return rect;
                }
                set
                {
                    rect = value;
                    edges[0] = new Rectangle(rect.X, rect.Y, rect.Width, 0);
                    edges[1] = new Rectangle(rect.X + rect.Width, rect.Y, 0, rect.Height);
                    edges[2] = new Rectangle(rect.X, rect.Y + rect.Height, rect.Width, 0);
                    edges[3] = new Rectangle(rect.X, rect.Y, 0, rect.Height);
                }
            }
            public Tile Merge(Tile tile)
            {
                int edgeIndex;

                if (type != TileType.onebyone || tile.type != TileType.onebyone)
                    return null;

                if (!Moveable(tile, out edgeIndex))
                    return this;

                Rectangle r = new Rectangle();

                switch (edgeIndex)
                {
                    case 0:
                        r.X = tile.rect.X;
                        r.Y = tile.rect.Y;
                        r.Width = 1;
                        r.Height = 2;
                        break;
                    case 1:
                        r.X = rect.X;
                        r.Y = rect.Y;
                        r.Width = 2;
                        r.Height = 1;
                        break;
                    case 2:
                        r.X = rect.X;
                        r.Y = rect.Y;
                        r.Width = 1;
                        r.Height = 2;
                        break;
                    case 3:
                        r.X = tile.rect.X;
                        r.Y = tile.rect.Y;
                        r.Width = 2;
                        r.Height = 1;
                        break;
                }

                Tile mergedTile = new Tile(r, -1);
                mergedTile.clicked = this;

                return mergedTile;
            }

            private bool Moveable(Tile tile, out int edgeIndex)
            {
                if (tile != null)
                {
                    for (int i = 0; i < 4; i++)
                        for (int j = 0; j < 4; j++)
                            if (tile.edges[j].Contains(edges[i]))
                            {
                                if (type != TileType.onebyone && tile.edges[j] != edges[i] && !Moveable(tile.clicked, out edgeIndex))
                                {
                                    edgeIndex = -1;
                                    return false;
                                }
                                edgeIndex = i;
                                return true;
                            }
                }
                edgeIndex = -1;
                return false;
            }

            public State Move(Tile clickedTile, Tile otherBlankTile, State state)
            {
                int edgeIndex;
                Tile blankTile = clickedTile.Merge(otherBlankTile);

                if (!Moveable(blankTile, out edgeIndex))
                    return null;

                State newState = (State)state.Clone();

                if (type == TileType.onebyone)
                {
                    newState.tiles[index] = new Tile(clickedTile.rect, index);
                    newState.tiles[clickedTile.index] = new Tile(rect, clickedTile.index);
                    return newState;
                }
                switch (edgeIndex)
                {
                    case 0:
                        newState.tiles[index] = new Tile(new Rectangle(rect.X, clickedTile.rect.Top, rect.Width, rect.Height), index);
                        newState.tiles[clickedTile.index] = new Tile(new Rectangle(clickedTile.rect.X, clickedTile.rect.Top + rect.Height, 1, 1), clickedTile.index);
                        if (otherBlankTile.rect.IntersectsWith(newState.tiles[index].rect))
                            newState.tiles[otherBlankTile.index] = new Tile(new Rectangle(otherBlankTile.rect.X, otherBlankTile.rect.Top + rect.Height, 1, 1), otherBlankTile.index);
                        break;
                    case 1:
                        newState.tiles[index] = new Tile(new Rectangle(clickedTile.rect.Right - rect.Width, rect.Y, rect.Width, rect.Height), index);
                        newState.tiles[clickedTile.index] = new Tile(new Rectangle(clickedTile.rect.Left - rect.Width, clickedTile.rect.Y, 1, 1), clickedTile.index);
                        if (otherBlankTile.rect.IntersectsWith(newState.tiles[index].rect))
                            newState.tiles[otherBlankTile.index] = new Tile(new Rectangle(otherBlankTile.rect.Left - rect.Width, otherBlankTile.rect.Y, 1, 1), otherBlankTile.index);
                        break;
                    case 2:
                        newState.tiles[index] = new Tile(new Rectangle(rect.X, clickedTile.rect.Bottom - rect.Height, rect.Width, rect.Height), index);
                        newState.tiles[clickedTile.index] = new Tile(new Rectangle(clickedTile.rect.X, clickedTile.rect.Top - rect.Height, 1, 1), clickedTile.index);
                        if (otherBlankTile.rect.IntersectsWith(newState.tiles[index].rect))
                            newState.tiles[otherBlankTile.index] = new Tile(new Rectangle(otherBlankTile.rect.X, otherBlankTile.rect.Y - rect.Height, 1, 1), otherBlankTile.index);
                        break;
                    case 3:
                        newState.tiles[index] = new Tile(new Rectangle(clickedTile.rect.Left, rect.Y, rect.Width, rect.Height), index);
                        newState.tiles[clickedTile.index] = new Tile(new Rectangle(clickedTile.rect.Left + rect.Width, clickedTile.rect.Y, 1, 1), clickedTile.index);
                        if (otherBlankTile.rect.IntersectsWith(newState.tiles[index].rect))
                            newState.tiles[otherBlankTile.index] = new Tile(new Rectangle(otherBlankTile.rect.Left + rect.Width, otherBlankTile.rect.Y, 1, 1), otherBlankTile.index);
                        break;
                }



                return newState;

            }

            public class Brick : Label
            {
                public Tile tile;
                public Brick(Tile tile) :base()
                {
                    this.tile = tile;
                    if (tile.index == 1)
                        BackColor = Color.FromArgb(234, 164, 0);
                    else if (tile.index < 10)
                        BackColor = Color.FromArgb(192, 64, 0);
                    else
                        BackColor = Color.FromArgb(240, 240, 240);
                }

                public new void Update()
                {
                    int updateRate = ((Form1)Parent).updateRate;
                    Size = new Size(tile.rect.Width * 100, tile.rect.Height * 100);
                    Point oldLocation = Location;
                    Point newLocation = new Point(tile.rect.X * 100 + 60, tile.rect.Y * 100 + 60);
                    double deltaX = (newLocation.X - oldLocation.X) / updateRate;
                    double deltaY = (newLocation.Y - oldLocation.Y) / updateRate;
                    if (tile.index != 10 && tile.index !=11)
                    {
                        for (int i = 0; i < updateRate; i++)
                        {
                            Invoke(new Action(() =>
                            {
                                Location = new Point((int)(oldLocation.X + deltaX * i), (int)(oldLocation.Y + deltaY * i));
                            }));
                            Thread.Sleep(10);
                        }
                    }
                    Invoke(new Action(() =>
                    {
                        Location = newLocation;
                    }));
                }

                protected override void OnPaint(PaintEventArgs e)
                {
                    base.OnPaint(e);
                    if (tile.index < 10)
                    {
                        Graphics graphics = e.Graphics;
                        graphics.DrawRectangle(new Pen(Color.Black), ClientRectangle);
                    }
                }
            }
        }
    }
}
