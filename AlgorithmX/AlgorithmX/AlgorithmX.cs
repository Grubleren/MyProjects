using System;
using System.Collections.Generic;
using System.Threading;

namespace JH.Applications
{
    public class Node
    {
        public Node(int row, int col)
        {
            this.ny = row;
            this.nx = col;
            if (row == -1 && col != -1)
                name = "hc";
            if (row != -1 && col == -1)
                name = "hr";
            if (row != -1 && col != -1)
                name = "node";
        }

        public Node u;
        public Node d;
        public Node r;
        public Node l;
        public Node nhr;
        public Node nhc;
        public string name;
        public int ny;
        public int nx;
    }

    public class AlgorithmX
    {
        public List<int> result;
        public Node head;
        public delegate void CallBack(int index, bool draw);
        public CallBack callBack;

        public void CreateHeaders(Node head, int nRow, int nCol)
        {
            this.head = head;
            Node n = head;

            for (int i = 0; i < nCol; i++)
            {
                Node p = new Node(-1, i);
                p.nhc = p;
                p.l = n;
                n.r = p;
                n = p;
            }
            n.r = head;
            head.l = n;

            n = head;

            for (int i = 0; i < nRow; i++)
            {
                Node p = new Node(i, -1);
                n.d = p;
                n = p;
            }
        }

        public void InsertNode(int row, int col)
        {
            Node hr = FindHeaderColAt(row);
            Node hc = FindHeaderRowAt(col);

            if (NodeExists(hr, row, col))
                return;

            Node node = new Node(row, col);
            node.nhr = hr;
            node.nhc = hc;

            InsertNodeInRow(hr, hc, node);
            InsertNodeInCol(hr, hc, node);
        }

        private bool NodeExists(Node hr, int row, int col)
        {
            if (hr.r == null)
                return false;

            Node p = hr.r;
            if (p.nx == col)
                return true;

            while (p.r != hr.r)
            {
                if (p.r.nx == col)
                    return true;
                p = p.r;
            }
            return false;
        }

        private Node FindHeaderColAt(int row)
        {
            Node n = head.d;
            for (int i = 0; i < row; i++)
                n = n.d;
            return n;
        }
        private Node FindHeaderRowAt(int col)
        {
            Node n = head.r;
            for (int i = 0; i < col; i++)
                n = n.r;
            return n;
        }
        private void InsertNodeInRow(Node hr, Node hc, Node node)
        {
            if (hr.r == null)
            {
                node.r = node;
                node.l = node;
                hr.r = node;
            }
            else
            {
                Node n = hr.r.l;
                node.r = hr.r;
                node.l = n;
                hr.r.l = node;
                n.r = node;
            }
        }

        private void InsertNodeInCol(Node hr, Node hc, Node node)
        {
            if (hc.d == null)
            {
                node.d = hc;
                node.u = hc;
                hc.d = node;
                hc.u = node;
            }
            else
            {
                Node n = hc.u;
                node.d = hc;
                node.u = n;
                hc.u = node;
                n.d = node;
            }
        }


        public void Init()
        {
            result = new List<int>();
        }

        public bool Search()
        {
            if (head.r == head)
                throw new Exception("There are no columns");

            if (head.r.d == head)
                throw new Exception("There are no rows");

            int min = int.MaxValue;
            Node minNode = head;
            MinCountHeadRow(head.r, ref min, ref minNode); // Start searching the column with the minimum number of rows.

            if (minNode == null)
                throw new Exception("Something is rotten");

            // Start with the first row, so we do not wrap around
            bool retval = Search(minNode.d); // True: solution found, we are happy, False: there is no solution. 
            // The result is found in result
            return retval;
        }

        bool Search(Node n)
        {
            Node h = n.nhc;

            if (n == h)
                return false; //  There are no more rows to search and we could not find a solution in the column

            // Console.WriteLine("Add row\t\t\t{0}", n.x);
            // Console.WriteLine("Cover column\t{0}", h.name);

            result.Add(n.ny);

            if (callBack != null)
                callBack(n.ny, true);

            h.r.l = h.l; // Exclude head horizontally
            h.l.r = h.r;

            Hide(n.r, n); // Hide the row

            Cover(n.d, n); // Hide the rest of the rows in the column

            CoverRowColumns(n.r, n); // Cover the rest of the row and do it right

            if (head.r == head)
            {
                // Insert for all solutions
                // Backtrack
                //UnCoverRowColumns(n.r, n);

                //UnCover(n.d, n);

                //UnHide(n.r, n);

                //h.r.l = h;
                //h.l.r = h;
                //Console.WriteLine("Result begin");
                //foreach (int e in result)
                //    Console.WriteLine(e);
                //Console.WriteLine("Result end");
                
                //result.Remove(n.ny);

                //if (callBack != null)
                //    callBack(n.ny, false);

                //return Search(n.d);

                return true; // Header row is empty, solution found, we are happy
            }

            int min = int.MaxValue;
            Node minNode = head;
            MinCountHeadRow(head.r, ref min, ref minNode); // Continue searching the column with the minimum number of rows.

            bool retVal = Search(minNode.d); // Start with the first row, so we do not wrap around

            if (retVal)
            {
                return true; // Solution found, we are still happy 
            }
            // Could not find a solution in the column, try the next row in the previous column

            // Backtrack
            UnCoverRowColumns(n.r, n);

            UnCover(n.d, n);

            UnHide(n.r, n);

            h.r.l = h;
            h.l.r = h;

            result.Remove(n.ny);

            if (callBack != null)
                callBack(n.ny, false);

            // Console.WriteLine("Remove row\t\t{0}", n.x);
            // Console.WriteLine("Un cover column\t{0}", h.name);

            // Try the next row
            return Search(n.d);
        }

        void Cover(Node n, Node h)
        {
            if (n == h)
                return; // Threre are no more rows to hide

            if (n != n.nhc) // Skip the head row if we wrap around. We may very well not start at the top
                Hide(n.r, n); // Hide row

            Cover(n.d, h); // Cover the rest of the column
        }

        void Hide(Node n, Node h)
        {
            if (n == h)
                return; // There are no more nodes in the row to hide

            // Console.WriteLine("\t\t\t\t\t\tHide node\t\t{0}\t{1}", n.x, n.y);

            n.u.d = n.d; // Exclude the node vertically
            n.d.u = n.u;

            Hide(n.r, h); // Hide the rest of the row
        }

        void CoverRowColumns(Node n, Node h)
        {
            if (n == h)
                return; // We have reached the end of the row

            // Console.WriteLine("Covercolumn\t{0}", n.c.name);

            n.nhc.r.l = n.nhc.l; // Exclude head horizontally
            n.nhc.l.r = n.nhc.r;

            Cover(n.nhc.d, n.nhc); // Cover the rest of the rows i the column. Start from the top, the node (n) is already hidden and cannot be used to terminate

            CoverRowColumns(n.r, h); // Cover the rest of the row
        }

        void UnCover(Node n, Node h) // Unhide rows on the way back
        {
            if (n == h)
                return;

            UnCover(n.d, h);

            if (n != n.nhc)
                UnHide(n.r, n);
        }

        void UnHide(Node n, Node h) // Unhide nodes on the way back
        {
            if (n == h)
                return;

            UnHide(n.r, h);

            n.u.d = n;
            n.d.u = n;

            // Console.WriteLine("\t\t\t\t\t\tUn hide node\t{0}\t{1}", n.x, n.y);

        }

        void UnCoverRowColumns(Node n, Node h) // UnCover columns on the way back
        {
            if (n == h)
                return;

            UnCoverRowColumns(n.r, h);

            UnCover(n.nhc.d, n.nhc);

            n.nhc.r.l = n.nhc;
            n.nhc.l.r = n.nhc;

            // Console.WriteLine("Un cover column\t{0}", n.c.name);

        }

        void MinCountHeadRow(Node h, ref int min, ref Node minNode) // Find the column with the minimum number of rows
        {
            if (h == head)
                return;

            if (h.d == h)
            {
                min = 0;
                minNode = h;
                return;
            }
            else
            {
                int count = CountCol(h.d, h);

                if (count < min)
                {
                    min = count;
                    minNode = h;
                }
                MinCountHeadRow(h.r, ref min, ref minNode);
            }

        }

        int CountCol(Node n, Node h)
        {
            if (n == h)
                return 0;

            return CountCol(n.d, h) + 1;
        }

    }
}
