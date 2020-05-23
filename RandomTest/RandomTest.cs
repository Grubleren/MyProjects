using System;

namespace RandomTest
{
    /// <summary>
    /// Summary description for Class1.
    /// </summary>
    class RandomTest
    {
        //{Spektral test af lineær kongruens generator, Knuth Vol. 2, s 98 }


        public ulong random(ulong a, ulong b, ulong m, ulong r)
        {
            return (a * r + b) % m;
        }

        public double merit(double vnSqr, double m, int n)
        {
            switch(n)
            {
                case 2:   
                    return Math.PI*vnSqr/m;
                case 3:   
                    return 4/3*Math.PI*Math.Exp(3*Math.Log(vnSqr)/2)/m;
                case 4:   
                    return 0.5*Math.Pow(Math.PI, 2)*Math.Exp(4*Math.Log(vnSqr)/2)/m;
                case 5:   
                    return 8/15*Math.Pow(Math.PI, 2)*Math.Exp(5*Math.Log(vnSqr)/2)/m;
                case 6:   
                    return 1/6*Math.Pow(Math.PI, 3)*Math.Exp(6*Math.Log(vnSqr)/2)/m;
                case 7:   
                    return 16/105*Math.Pow(Math.PI, 2)*Math.Exp(7*Math.Log(vnSqr)/2)/m;
                case 8:   
                    return 1/24*Math.Pow(Math.PI, 3)*Math.Exp(8*Math.Log(vnSqr)/2)/m;
                default:
                    return 0;
            }
        }

        public void checkSize(double x, string message)
        {

            if (x != 0)
            {
                double tmp = Math.Log(Math.Abs(x))/Math.Log(2.0);
                if (tmp > 110)
                    Console.WriteLine("Heltals overflow. " + message + "  {0}", tmp);
            }
        }

        public void Start()
        {
            int t, tmax, i1, k, j;
            ulong a, b, r, m;
            double h0, h1, p0, p1;
            double s, sqrSum, q, u, v;
            double [,] Um = new double[9, 9];
            double [,] Vm = new double[9, 9];
            double sqrSumjj, sumij;

            Console.Write("Indtast multiplikator, a  : ");
            a = ulong.Parse(Console.ReadLine());
            Console.Write("Indtast addend, b  : ");
            b = ulong.Parse(Console.ReadLine());
            Console.Write("Indtast modulo, m         : ");
            m = ulong.Parse(Console.ReadLine());
            Console.Write("Indtast største t         : ");
            tmax = int.Parse(Console.ReadLine());

            r = a;
            t = 2;
  
            //{ S1, Initialize }
            h0 = a;
            h1 = m;
            p0 = 1;
            p1 = 0;
            r = a;
            s = 1 + Math.Pow(a, 2);

            checkSize(s," S1, variabel s");
    
            //{ S2, Euclidian step }
            q = Math.Floor(h1 / h0);
            u = h1 - q * h0;
            v = p1 - q * p0;
            sqrSum = Math.Pow(u, 2) + Math.Pow(v, 2);

            i1 = 0;             
            while (sqrSum < s)
            {
                checkSize(sqrSum," S2, variabel sqrSum");
                checkSize(q * h0," S2, variabel q * h0.");
                checkSize(q * p0," S2, variabel q * p0.");
                i1 = i1 + 1; //{test tæller}
                s = sqrSum;
                h1 = h0;
                h0 = u;
                p1 = p0;
                p0 = v;
                q = Math.Floor(h1 / h0);
                u = h1 - q * h0;
                v = p1 - q * p0;
                sqrSum = Math.Pow(u, 2) + Math.Pow(v, 2);
            }

            Console.WriteLine(" v2² = {0}    µ{1} = {2}", s, t, merit(s, m, t));

            //{S3, set up matrices }
            Um[1,1] = -h0;
            Um[1,2] = p0;
            Um[2,1] = -h1; 
            Um[2,2] = p1;

            if (p1 > 0)
            {
                Vm[1,1] = -p1;
                Vm[1,2] = -h1;
                Vm[2,1] = p0; 
                Vm[2,2] = h0;
            }
            else
            {
                Vm[1,1] = p1;
                Vm[1,2] = h1;
                Vm[2,1] = -p0;
                Vm[2,2] = -h0;
            }
        
    
            //{S4, enlarge matrices }
            while(t < tmax)
            {
                t = t + 1;
                r = random(a, b, m, r);
                checkSize(a * r,"S4, variabel a * r.");
    
                Um[t,1] = -(double)r;  
                Um[t,t] = 1;
                for (int i = 2; i <= (t-1); i++)
                    Um[t,i] = 0;
                for (int i = 1; i <= (t-1); i++)
                    Um[i,t] = 0;
      
                Vm[t,t] = m;
                for (int i = 1; i <= (t-1); i++)
                    Vm[t,i] = 0;
                for (int i = 1; i <= (t-1); i++)
                {
                    q = Math.Round((double)r / m * Vm[i,1]); 
                    checkSize(Vm[i,1] * r," S4, variabel Vm[i,1] * r");
                    checkSize(q * m," S4, variabel q * m");
                    Vm[i,t] = Vm[i,1] * r - q * m;
                    for (int j1 = 1; j1 <= t; j1++)
                        Um[t,j1] = Um[t,j1] + q * Um[i,j1];
                }

                sqrSum = 0;
                for (int i = 1; i <= t; i++)
                    sqrSum = sqrSum + Math.Pow(Um[t,i], 2);
                if (sqrSum < s)
                    s = sqrSum;
                k = t;
                j = 1;

                //{S5, transform }                      
                do
                {
                    sqrSumjj = 0;
                    for (int i = 1; i <=t; i++)
                        sqrSumjj = sqrSumjj + Math.Pow(Vm[j,i], 2);

                    //{      checkSize(sqrSumjj,' S5, variabel sqrSumjj.');}

                    for (int i = 1; i <= t; i++)
                    {
                        if (i !=  j)
                        {
                            sumij = 0;
                            for (int c = 1; c <= t; c++)
                                sumij = sumij + Vm[i,c] * Vm[j,c];

                            ///{          checkSize(sumij,' S5, variabel sumij.');}

                            if (2 * Math.Abs(sumij) > sqrSumjj)
                            {
                                q = Math.Round(sumij / sqrSumjj);
                                for (int c = 1; c <= t; c++)
                                {
                                    checkSize(q * Vm[j,c],"S5, variabel q * Vm[j,c].");
                                    checkSize(q * Um[i,c],"S5, variabel q * Um[i,c].");
                                    Vm[i,c] = Vm[i,c] - q * Vm[j,c];
                                    Um[j,c] = Um[j,c] + q * Um[i,c];
                                    k = j;
                                }
                            }
                        }
                    }

                    //{ S6, examine new bound }
                    if (k == j)
                    {
                        sqrSum = 0;
                        for (int i = 1; i <= t; i++)
                            sqrSum = sqrSum + Math.Pow(Um[j,i], 2);
                        if (s > sqrSum)
                            s = sqrSum;
                    }

                    //{ S7, advance j }
                    if (j == t)
                        j = 1;
                    else 
                        j++;
                }
                while (j != k);
 
                Console.WriteLine(" v{0}² = {1}    µ{2} = {3}", t, s, t, merit(s, m, t));
            }
        }

        static void Main()
        {
            RandomTest test = new RandomTest();
            while(true)
                test.Start();
		}
	}
}
