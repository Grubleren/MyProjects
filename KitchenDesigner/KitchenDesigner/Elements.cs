using System;

namespace JH.Applications
{
    public class Dimensions
    {
        public int width;
        public int height;
        public int depth;

        public Dimensions(int width, int height, int depth)
        {
            this.width = width;
            this.height = height;
            this.depth = depth;
        }
    }

    public class Location
    {
        public int X;
        public int Y;
        public int Z;
        public int rotation;

        public Location(int X, int Y, int Z, int rotation)
        {
            this.X = X;
            this.Y = Y;
            this.Z = Z;
            this.rotation = rotation;
        }
    }

    public class Element : IComparable
    {
        public Dimensions dimension;
        public Location location;
        public int[, , ,] corners;
        public int[, , ,] mCorners;
        double minX;
        double maxX;
        double minY;
        double maxY;
        double minZ;
        double maxZ;
        public int Id;

        public Element(Dimensions dimension)
        {
            this.dimension = dimension;
        }

        public void MakeCorners(Location location)
        {
            this.location = location;
            corners = new int[2, 2, 2, 3];

            corners[0, 0, 0, 0] = location.X;
            corners[0, 0, 0, 1] = location.Y;
            corners[0, 0, 0, 2] = location.Z;
            corners[1, 0, 0, 0] = location.X + dimension.width;
            corners[1, 0, 0, 1] = location.Y;
            corners[1, 0, 0, 2] = location.Z;
            corners[1, 1, 0, 0] = location.X + dimension.width;
            corners[1, 1, 0, 1] = location.Y + dimension.depth;
            corners[1, 1, 0, 2] = location.Z;
            corners[0, 1, 0, 0] = location.X;
            corners[0, 1, 0, 1] = location.Y + dimension.depth;
            corners[0, 1, 0, 2] = location.Z;
            corners[0, 0, 1, 0] = location.X;
            corners[0, 0, 1, 1] = location.Y;
            corners[0, 0, 1, 2] = location.Z + dimension.height;
            corners[1, 0, 1, 0] = location.X + dimension.width;
            corners[1, 0, 1, 1] = location.Y;
            corners[1, 0, 1, 2] = location.Z + dimension.height;
            corners[1, 1, 1, 0] = location.X + dimension.width;
            corners[1, 1, 1, 1] = location.Y + dimension.depth;
            corners[1, 1, 1, 2] = location.Z + dimension.height;
            corners[0, 1, 1, 0] = location.X;
            corners[0, 1, 1, 1] = location.Y + dimension.depth;
            corners[0, 1, 1, 2] = location.Z + dimension.height;

        }

        public void RotateBox(int count)
        {
            mCorners = new int[2, 2, 2, 3];

            double phi = Math.PI / 2 * location.rotation;

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        double x0 = corners[i, j, k, 0];
                        double y0 = corners[i, j, k, 1];
                        double z0 = corners[i, j, k, 2];
                        double xr = corners[0, 0, k, 0];
                        double yr = corners[0, 0, k, 1];
                        double zr = corners[0, 0, k, 2];
                        corners[i, j, k, 0] = (int)Math.Round((x0 - xr) * Math.Cos(phi) - (y0 - yr) * Math.Sin(phi) + xr);
                        corners[i, j, k, 1] = (int)Math.Round((x0 - xr) * Math.Sin(phi) + (y0 - yr) * Math.Cos(phi) + yr);
                    }
            Extrema();
            Id = count;
        }

        public void MapCorners(int width, int height, double Ox, double Oy, double Oz, double Px, double Py, double Pz, double Rx, double Ry, double Rz, double R1x, double R1y, double R1z, double R2x, double R2y, double R2z)
        {
            mCorners = new int[2, 2, 2, 2];

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        double x0 = corners[i, j, k, 0];
                        double y0 = corners[i, j, k, 1];
                        double z0 = corners[i, j, k, 2];
                        //double x0 = Bx;// box.corners[i, j, k, 0];
                        //double y0 = By;// box.corners[i, j, k, 1];
                        //double z0 = Bz;//;box.corners[i, j, k, 2];
                        //
                        // (x0,y0,z0) + v(x0-Ox,y0-Oy, z0-Oz) ; Rx(x1-Px)+Ry(y1-Py) +Rz(z1-Pz) =0 
                        //
                        //Rx(x0+v(x0-Ox)-Px)+Ry(y0+v(y0-Oy)-Py)+Rz(z0+v(z0-Oz)-Pz)=0
                        //
                        //v=(-(x0-Px)Rx-(y0-Py)Ry-(z0-Pz)Rz)/(Rx*(x0-Ox) +Ry*(y0-Oy)+Rz*(z0-Oz))
                        //
                        //

                        double v = (-(x0 - Px) * Rx - (y0 - Py) * Ry - (z0 - Pz) * Rz) / (Rx * (x0 - Ox) + Ry * (y0 - Oy) + Rz * (z0 - Oz));
                        double x1 = (x0 + v * (x0 - Ox));
                        double y1 = (y0 + v * (y0 - Oy));
                        double z1 = (z0 + v * (z0 - Oz));
                        double s = (x1 - Px) * R1x + (y1 - Py) * R1y + (z1 - Pz) * R1z;
                        double t = (x1 - Px) * R2x + (y1 - Py) * R2y + (z1 - Pz) * R2z;

                        mCorners[i, j, k, 0] = (int)Math.Round(width/2 + s);
                        mCorners[i, j, k, 1] = (int)Math.Round(height - (height/2 + t));
                    }
        }

         void Extrema()
        {
            minX = double.MaxValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 0] < minX)
                            minX = corners[i, j, k, 0];
                    }
            maxX = double.MinValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 0] > maxX)
                            maxX = corners[i, j, k, 0];
                    }
            minY = double.MaxValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 1] < minY)
                            minY = corners[i, j, k, 1];
                    }
            maxY = double.MinValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 1] > maxY)
                            maxY = corners[i, j, k, 1];
                    }
            minZ = double.MaxValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 2] < minZ)
                            minZ = corners[i, j, k, 2];
                    }
            maxZ = double.MinValue;
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        if (corners[i, j, k, 2] > maxZ)
                            maxZ = corners[i, j, k, 2];
                    }
        }

        public int CompareTo(object obj)
        {
            Element element = (Element)obj;
//            Console.WriteLine("{14,3}  {15,3}  |  {0,3}  {1,3}  {2,3}  {3,3}  {4,3}  {5,3}  |  {6,3}  {7,3}  {8,3}  {9,3}  {10,3}  {11,3}  {12,3}  {13,3}", corners[0, 0, 0, 0], corners[0, 0, 0, 1], corners[0, 0, 0, 2], element.corners[0, 0, 0, 0], element.corners[0, 0, 0, 1], element.corners[0, 0, 0, 2], minX, maxX, minY, maxY, element.minX, element.maxX, element.minY, element.maxY, Id, element.Id);

            int ret = 0;

            if (!(element.minZ >= maxZ || minZ >= element.maxZ))
            {
                if (element.minY >= maxY)
                    ret = 1;
                else if (minY >= element.maxY)
                    ret = -1;
                else if (element.minX >= maxX)
                    ret = -1;
                else if (minX >= element.maxX)
                    ret = 1;
            }
            else if (element.minZ >= maxZ)
            {
                if (element.minY >= maxY)
                    ret = -1;
                else if (minX >= element.maxX)
                    ret = -1;
                else
                    ret = -1;
            }
            else
            {
                if (minY >= element.maxY)
                    ret = 1;
                else if (element.minX >= maxX)
                    ret = 1;
                else
                    ret = 1;
            }

            Console.WriteLine(ret);
            return ret;
        }
    }

}
