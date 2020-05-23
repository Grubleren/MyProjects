using System;

namespace JH.Apllications
{
    /// <summary>
    /// Conversion methods to and from dB100.
    /// </summary>
    public class DB100
    {
        private const short log10_2 = 301;
        private const short bias = 1023;
        //---------------------------- Mantissa table ----------------------------------
        // Note: Bit 14 is implicitly set to 1
        //static short Tm[log10_2]={
        private static short[] Tm = new short[log10_2] {
                    16384,16422,16460,16498,16536,16574,16612,16650,16689,16727,
                    16766,16804,16843,16882,16921,16960,16999,17038,17077,17117,
                    17156,17196,17235,17275,17315,17355,17395,17435,17475,17515,
                    17556,17596,17637,17677,17718,17759,17800,17841,17882,17923,
                    17965,18006,18048,18089,18131,18173,18215,18257,18299,18341,
                    18383,18426,18468,18511,18553,18596,18639,18682,18725,18768,
                    18811,18855,18898,18942,18985,19029,19073,19117,19161,19205,
                    19250,19294,19338,19383,19428,19472,19517,19562,19607,19653,
                    19698,19743,19789,19834,19880,19926,19972,20018,20064,20110,
                    20157,20203,20250,20296,20343,20390,20437,20484,20531,20579,
                    20626,20674,20721,20769,20817,20865,20913,20961,21010,21058,
                    21107,21155,21204,21253,21302,21351,21400,21450,21499,21549,
                    21598,21648,21698,21748,21798,21848,21899,21949,22000,22051,
                    22101,22152,22203,22255,22306,22357,22409,22461,22512,22564,
                    22616,22668,22721,22773,22825,22878,22931,22984,23037,23090,
                    23143,23196,23250,23303,23357,23411,23465,23519,23573,23628,
                    23682,23737,23791,23846,23901,23956,24012,24067,24122,24178,
                    24234,24290,24346,24402,24458,24514,24571,24627,24684,24741,
                    24798,24855,24913,24970,25028,25085,25143,25201,25259,25317,
                    25376,25434,25493,25552,25611,25670,25729,25788,25848,25907,
                    25967,26027,26087,26147,26207,26268,26328,26389,26450,26511,
                    26572,26633,26694,26756,26818,26879,26941,27003,27066,27128,
                    27191,27253,27316,27379,27442,27506,27569,27632,27696,27760,
                    27824,27888,27952,28017,28081,28146,28211,28276,28341,28407,
                    28472,28538,28604,28669,28736,28802,28868,28935,29001,29068,
                    29135,29202,29270,29337,29405,29473,29541,29609,29677,29745,
                    29814,29883,29952,30021,30090,30159,30229,30298,30368,30438,
                    30508,30579,30649,30720,30791,30862,30933,31004,31076,31147,
                    31219,31291,31363,31435,31508,31581,31653,31726,31799,31873,
                    31946,32020,32094,32168,32242,32316,32391,32465,32540,32615,
                    32690};

        //--------------------- FromdB100 ------------------------------------------------

        /// <summary>
        /// Converts xrin and xein to a IEEE floating number with double precision
        /// The lower 22 bits of the fraction is not used (set to 0)
        /// </summary>
        /// <param name="xrin"></param>
        /// <param name="xein"></param>
        /// <returns></returns>
        private static double pack(short xrin, short xein)
        {
            long lr = xrin;
            long le = xein;
            long l;
            double d;
            long sign = xrin & 0x8000;
            long exponent = xein & 0x07ff;
            long fraction = xrin & 0x3fff;
            l = (sign << 48) | // l.bit_63    = xrin.bit_15    sign (1 bit)
                (exponent << 52) | // l.bit_52_62 = xein_0_10      exponent (11 bit)
                (fraction << 38); // l.bit_38_51 = xrin.bit_0_13  fraction (14 bit)

            unsafe
            {
                double* dp = (double*)&l;
                double* dpd = &d;// JSJ
                *dpd = *dp;      // JSJ
            };
            return d;
        } // pack

        /// <summary>
        /// Calculates the value of 10^(x/1000.0).
        /// All values of x are legal: -32768 to 32767
        /// The result is returned as a floating point number
        /// in IEEE format with double precision (64 bits).
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static double FromdB100(short x)
        {
            short xr, xe;
            short rem, quot;

            quot = (short)(x / log10_2);
            rem = (short)(x - (quot * log10_2));

            if (rem < 0)
            {
                rem += log10_2;
                quot -= 1;
            }

            xr = Tm[rem];
            xe = (short)(quot + bias);

            return pack(xr, xe);                 // Return IEEE float value
        } // FromdB100

        //--------------------------- TodB100 ---------------------------------------------


        /// <summary>
        /// Extracts the mantissa part of the IEEE floating point number x
        /// The result is returned as a signed integer with the sign set to
        /// 0 (a positive number)
        /// As the MSD of the input number x is given implicitly, it is restored
        /// in the result by setting bit 14 to 1
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private static short mantissa(double x)
        {
            long l;
            short s;
            unsafe
            {
                long* lp = (long*)&x;
                l = *lp;
            }
            s = (short)(
                              0x4000 | // sign cleared, fraction MSD set to 1
                ((l >> 38) & 0x3fff)); // s.bit_0_13 = l.bit_38_51 Fraction 14 bit

            return s;
        } // mantissa

        /// <summary>
        /// Extracts the exponent part of the IEEE floating point number x
        /// The result is returned as a signed integer with IEEE bias removed
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private static short exponent(double x)
        {
            long l;
            short s;
            unsafe
            {
                long* lp = (long*)&x;
                l = *lp;
            }
            s = (short)((l >> 52) & 0x07ff); // s.bit_0_10 = l.bit_52_62 exponent 11 bit

            return (short)(s - bias);          // Return exponent with bias removed       
        } // exponent


        /// <summary>
        /// Calculates the value of 1000.0*log10(x)
        /// The argument x must be positive.
        /// The result is returned as an rounded integer.
        /// The result is saturated to be within [-32508 ; 32508] 
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static short TodB100(double x)
        {
            short xe, yi, yn;
            int min, max, n;

            yi = mantissa(x);
            xe = exponent(x);

            min = 0;
            max = log10_2 - 1;                         // Tabel spænder over [0 .. log10_2-1]
            n = max >> 1;                            // Quick division by 2
            while (min <= max)
            {
                //		        Debug.Assert(n>=0 && n<=log10_2-1); //??
                yn = Tm[n];
                if (yi < yn)
                    max = n - 1;
                else
                {
                    if (yi > yn)
                        min = n + 1;
                    else
                    {
                        max = n - 1;
                        min = n + 1;
                    }
                }
                n = (min + max) >> 1;                      // Quick division by 2
            }
            // Resultat af søgning: 0<= n <= log10_2-1.
            if (n < log10_2 - 1)
            {
                //				Debug.Assert(n>=0 && n+1<=log10_2-1);   //??
                if (yi - Tm[n] >= Tm[n + 1] - yi)
                    n++;
            }
            else
            {
                //				Debug.Assert(n>=0);                     //??
                if (yi - Tm[n] >= Tm[0] + Tm[0] - yi)
                {       // Overflow in calculations is OK !!
                    xe++;
                    n = 0;
                }
            }

            if (xe < -108)
            {
                xe = -108;                               // Downward saturation at -32508
                n = 0;
            }
            else
            {
                if (xe >= 108)
                {
                    xe = 108;                            // Upward saturation at 32508
                    n = 0;
                }
            }

            return (short)(log10_2 * xe + n);
        } // TodB100

        //
        // Saturation     |                 >=================== | ==================<
        // ---------------------------------------------------------------------------------------
        // xe             |    -109   -109   -108   -108   -108  |    107   107   108   108   108
        // n              |      41    300      0      1    300  |      0   300     0     1   259
        // log10_2*xe + n |  -32768 -32509 -32508 -32507 -32208  |  32207 32507 32508 32509 32767

    }
}

