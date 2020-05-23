#include "math.h"
#include "stdio.h"
#include "stdlib.h"

class RandomTest
{
	//{Spektral test af lineær kongruens generator, Knuth Vol. 2, s 98 }

private:
    __int64 random(__int64 a, __int64 b, __int64 m, __int64 r)
	{
		return (a * r + b) % m;
	}

        double merit(double vnSqr, double m, int n)
        {
			const double PI = 4 * atan(1);
            switch(n)
            {
                case 2:   
                    return PI*vnSqr/m;
                case 3:   
                    return 4/3*PI*exp(3*log(vnSqr)/2)/m;
                case 4:   
                    return 0.5*pow(PI, 2)*exp(4*log(vnSqr)/2)/m;
                case 5:   
                    return 8/15*pow(PI, 2)*exp(5*log(vnSqr)/2)/m;
                case 6:   
                    return 1/6*pow(PI, 3)*exp(6*log(vnSqr)/2)/m;
                case 7:   
                    return 16/105*pow(PI, 2)*exp(7*log(vnSqr)/2)/m;
                case 8:   
                    return 1/24*pow(PI, 3)*exp(8*log(vnSqr)/2)/m;
                default:
                    return 0;
            }
        }

        void checkSize(double x, char* message)
        {
            if (x != 0)
            {
                double tmp = log(fabs(x)) / log(2.0);
                if (tmp > 110)
                    printf("Heltals overflow. %s  %f\n", message, tmp);
            }
        }

public:
        void Start()
        {
			char string[100];
            int t, tmax, i1, k, j;
            __int64 a, b, r, m;
            double h0, h1, p0, p1;
            double s, sqrSum, q, u, v;
            double Um[9][9];
            double Vm[9][9];
           double sqrSumjj, sumij;

            printf("Indtast multiplikator, a:");
            scanf("%s", string);
			a = _atoi64(string);
            printf("Indtast addend,        b:");
            scanf("%s",string);
			b = _atoi64(string);
            printf("Indtast modulo,        m:");
            scanf("%s", string);
			m = _atoi64(string);
            printf("Indtast største     tmax:");
            scanf("%d", &tmax);

            r = a;
            t = 2;
  
            //{ S1, Initialize }
            h0 = a;
            h1 = m;
            p0 = 1;
            p1 = 0;
            r = a;
            s = 1 + pow(a, 2);

            checkSize(s," S1, variabel s");
    
            //{ S2, Euclidian step }
            q = floor(h1 / h0);
            u = h1 - q * h0;
            v = p1 - q * p0;
            sqrSum = pow(u, 2) + pow(v, 2);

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
                q = floor(h1 / h0);
                u = h1 - q * h0;
                v = p1 - q * p0;
                sqrSum = pow(u, 2) + pow(v, 2);
            }

            printf(" v2^2 = %20f    my%d = %20f\n", s, t, merit(s, m, t));

            //{S3, set up matrices }
            Um[1][1] = -h0;
            Um[1][2] = p0;
            Um[2][1] = -h1; 
            Um[2][2] = p1;

            if (p1 > 0)
            {
                Vm[1][1] = -p1;
                Vm[1][2] = -h1;
                Vm[2][1] = p0; 
                Vm[2][2] = h0;
            }
            else
            {
                Vm[1][1] = p1;
                Vm[1][2] = h1;
                Vm[2][1] = -p0;
                Vm[2][2] = -h0;
            }
        
    
            //{S4, enlarge matrices }
            while(t < tmax)
            {
                t = t + 1;
                r = random(a, b, m, r);
                checkSize(a * r,"S4, variabel a * r.");
    
                Um[t][1] = -(double)r;  
                Um[t][t] = 1;
                for (int i = 2; i <= (t-1); i++)
                    Um[t][i] = 0;
                for (i = 1; i <= (t-1); i++)
                    Um[i][t] = 0;
      
                Vm[t][t] = m;
                for (i = 1; i <= (t-1); i++)
                    Vm[t][i] = 0;
                for (i = 1; i <= (t-1); i++)
                {
                    q = floor((double)r / m * Vm[i][1] + 0.5); 
                    checkSize(Vm[i][1] * r," S4, variabel Vm[i][1] * r");
                    checkSize(q * m," S4, variabel q * m");
                    Vm[i][t] = Vm[i][1] * r - q * m;
                    for (int j1 = 1; j1 <= t; j1++)
                        Um[t][j1] = Um[t][j1] + q * Um[i][j1];
                }

                sqrSum = 0;
                for (i = 1; i <= t; i++)
                    sqrSum = sqrSum + pow(Um[t][i], 2);
                if (sqrSum < s)
                    s = sqrSum;
                k = t;
                j = 1;

                //{S5, transform }                      
                do
                {
                    sqrSumjj = 0;
                    for (i = 1; i <=t; i++)
                        sqrSumjj = sqrSumjj + pow(Vm[j][i], 2);

                    //{      checkSize(sqrSumjj,' S5, variabel sqrSumjj.');}

                    for (i = 1; i <= t; i++)
                    {
                        if (i !=  j)
                        {
                            sumij = 0;
                            for (int c = 1; c <= t; c++)
                                sumij = sumij + Vm[i][c] * Vm[j][c];

                            ///{          checkSize(sumij,' S5, variabel sumij.');}

                            if (2 * fabs(sumij) > sqrSumjj)
                            {
                                q = floor(sumij / sqrSumjj + 0.5);
                                for (int c = 1; c <= t; c++)
                                {
                                    checkSize(q * Vm[j][c],"S5, variabel q * Vm[j][c].");
                                    checkSize(q * Um[i][c],"S5, variabel q * Um[i][c].");
                                    Vm[i][c] = Vm[i][c] - q * Vm[j][c];
                                    Um[j][c] = Um[j][c] + q * Um[i][c];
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
                            sqrSum = sqrSum + pow(Um[j][i], 2);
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
 
                printf(" v%d^2 = %20f    my%d = %20f\n", t, s, t, merit(s, m, t));
            }
        }

	};

void main()
{
	RandomTest test = RandomTest();
    while(true)
		test.Start();
}
