#define  C31   0.86602540
#define  C32   0.50000000
#define  C51   0.95105652
#define  C52   1.53884180
#define  C53   0.36327126
#define  C54   0.55901699
#define  C55  -1.25000000
#define  C71  -1.16666667
#define  C72   0.79015647
#define  C73   0.05585426
#define  C74   0.73430220
#define  C75   0.44095855
#define  C76   0.34087293
#define  C77   0.53396936
#define  C78   0.87484229
#define  C81   0.70710678
#define  C92   0.93969262
#define  C93  -0.17364818
#define  C94   0.76604444
#define  C96  -0.34202014
#define  C97  -0.98480775
#define  C98  -0.64278761
#define  C162  0.38268343
#define  C163  1.30656297
#define  C164  0.54119610
#define  C165  0.92387953
  
static int i[17], j[17];

static int *i1  = &i[1];
static int *i2  = &i[2];
static int *i3  = &i[3];
static int *i4  = &i[4];
static int *i5  = &i[5];
static int *i6  = &i[6];
static int *i7  = &i[7];
static int *i8  = &i[8];
static int *i9  = &i[9];
static int *i10 = &i[10];
static int *i11 = &i[11];
static int *i12 = &i[12];
static int *i13 = &i[13];
static int *i14 = &i[14];
static int *i15 = &i[15];
static int *i16 = &i[16];

static int *j1  = &j[1];
static int *j2  = &j[2];
static int *j3  = &j[3];
static int *j4  = &j[4];
static int *j5  = &j[5];
static int *j6  = &j[6];
static int *j7  = &j[7];
static int *j8  = &j[8];
static int *j9  = &j[9];
static int *j10 = &j[10];
static int *j11 = &j[11];
static int *j12 = &j[12];
static int *j13 = &j[13];
static int *j14 = &j[14];
static int *j15 = &j[15];
static int *j16 = &j[16];

static float R0,R1,R2,R3,R4,R5,R6,R7,R8,R9,R10,R11,R12,R13,R14,R15,R16;
static float S0,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,S16;
static float T0,T1,T2,T3,T4,T5,T6,T7,T8,T9,T10,T11;   
static float U0,U1,U2,U3,U4,U5,U6,U7,U8,U9,U10,U11;

typedef struct { float re,im; } cmplx;

void getFactors( int N, int *M, int f[] )
{
  
#define SET(p,n1,n2,n3,n4) {*M=p;f[0]=n1;f[1]=n2;f[2]=n3;f[3]=n4;}

  switch( N ) {
    case 2    : SET(1,  2,  0,  0,  0 ) break; 
    case 3    : SET(1,  3,  0,  0,  0 ) break; 
    case 4    : SET(1,  4,  0,  0,  0 ) break; 
    case 5    : SET(1,  5,  0,  0,  0 ) break; 
    case 6    : SET(2,  2,  3,  0,  0 ) break; 
    case 7    : SET(1,  7,  0,  0,  0 ) break; 
    case 8    : SET(1,  8,  0,  0,  0 ) break; 
    case 9    : SET(1,  9,  0,  0,  0 ) break; 
    case 10   : SET(2,  2,  5,  0,  0 ) break; 
    case 12   : SET(2,  3,  4,  0,  0 ) break;  
    case 14   : SET(2,  2,  7,  0,  0 ) break; 
    case 15   : SET(2,  3,  5,  0,  0 ) break; 
    case 16   : SET(1, 16,  0,  0,  0 ) break; 
    case 18   : SET(2,  2,  9,  0,  0 ) break; 
    case 20   : SET(2,  4,  5,  0,  0 ) break; 
    case 21   : SET(2,  3,  7,  0,  0 ) break;  
    case 24   : SET(2,  3,  8,  0,  0 ) break; 
    case 28   : SET(2,  4,  7,  0,  0 ) break;
    case 30   : SET(3,  2,  3,  5,  0 ) break;
    case 35   : SET(2,  5,  7,  0,  0 ) break;
    case 36   : SET(2,  4,  9,  0,  0 ) break;
    case 40   : SET(2,  5,  8,  0,  0 ) break; 
    case 42   : SET(3,  2,  3,  7,  0 ) break;
    case 45   : SET(2,  5,  9,  0,  0 ) break;
    case 48   : SET(2,  3, 16,  0,  0 ) break; 
    case 56   : SET(2,  7,  8,  0,  0 ) break; 
    case 63   : SET(2,  7,  9,  0,  0 ) break;
    case 60   : SET(3,  3,  4,  5,  0 ) break;
    case 70   : SET(3,  2,  5,  7,  0 ) break;
    case 72   : SET(2,  8,  9,  0,  0 ) break; 
    case 80   : SET(2,  5, 16,  0,  0 ) break; 
    case 84   : SET(3,  3,  4,  7,  0 ) break;
    case 90   : SET(3,  2,  5,  9,  0 ) break;
    case 105  : SET(3,  3,  5,  7,  0 ) break;
    case 112  : SET(2,  7, 16,  0,  0 ) break; 
    case 120  : SET(3,  3,  5,  8,  0 ) break;
    case 126  : SET(3,  2,  7,  9,  0 ) break;
    case 140  : SET(3,  4,  5,  7,  0 ) break;
    case 144  : SET(2,  9, 16,  0,  0 ) break; 
    case 168  : SET(3,  3,  7,  8,  0 ) break;
    case 180  : SET(3,  4,  5,  9,  0 ) break;
    case 210  : SET(4,  2,  3,  5,  7 ) break; 
    case 240  : SET(3,  3,  5, 16,  0 ) break;
    case 252  : SET(3,  4,  7,  9,  0 ) break;
    case 280  : SET(3,  5,  7,  8,  0 ) break;
    case 315  : SET(3,  5,  7,  9,  0 ) break;
    case 336  : SET(3,  3,  7, 16,  0 ) break;
    case 360  : SET(3,  5,  8,  9,  0 ) break;
    case 420  : SET(4,  3,  4,  5,  7 ) break;  
    case 504  : SET(3,  7,  8,  9,  0 ) break;
    case 560  : SET(3,  5,  7, 16,  0 ) break;
    case 630  : SET(4,  2,  5,  7,  9 ) break; 
    case 720  : SET(3,  5,  9, 16,  0 ) break;
    case 840  : SET(4,  3,  5,  7,  8 ) break;  
    case 1008 : SET(3,  7,  9, 16,  0 ) break;
    case 1260 : SET(4,  4,  5,  7,  9 ) break; 
    case 2520 : SET(4,  5,  7,  8,  9 ) break; 
    case 1680 : SET(4,  3,  5,  7, 16 ) break;  
    case 5040 : SET(4,  5,  7,  9, 16 ) break; 
  }
}


static void WFTA2( cmplx X[] )
{
  T1          = X[*i1].re;
  X[*i1].re = T1 + X[*i2].re;
  X[*i2].re = T1 - X[*i2].re;
  T1          = X[*i1].im;
  X[*i1].im = T1 + X[*i2].im;
  X[*i2].im = T1 - X[*i2].im;
}
/** WFTA2 **/

   
static void WFTA3( cmplx X[] )
{
  T1 = (X[*i2].re - X[*i3].re) * C31;
  U1 = (X[*i2].im - X[*i3].im) * C31;
  R1 = X[*i2].re + X[*i3].re;
  S1 = X[*i2].im + X[*i3].im;
  T2 = X[*i1].re - R1 * C32;
  U2 = X[*i1].im - S1 * C32;
  X[*j1].re = X[*i1].re + R1;
  X[*j1].im = X[*i1].im + S1;
  X[*j2].re = T2 + U1;
  X[*j3].re = T2 - U1;
  X[*j2].im = U2 - T1;
  X[*j3].im = U2 + T1;
}
/** WFTA3 **/


static void WFTA4( cmplx X[] )
{
  R1 = X[*i1].re + X[*i3].re;
  R2 = X[*i1].re - X[*i3].re;
  S1 = X[*i1].im + X[*i3].im;
  S2 = X[*i1].im - X[*i3].im;
  R3 = X[*i2].re + X[*i4].re;
  R4 = X[*i2].re - X[*i4].re;
  S3 = X[*i2].im + X[*i4].im;
  S4 = X[*i2].im - X[*i4].im;
  X[*j1].re = R1 + R3;
  X[*j3].re = R1 - R3;
  X[*j1].im = S1 + S3;
  X[*j3].im = S1 - S3;
  X[*j2].re = R2 + S4;
  X[*j4].re = R2 - S4;
  X[*j2].im = S2 - R4;
  X[*j4].im = S2 + R4;
}
/** WFTA4 **/

 
static void WFTA5( cmplx X[] )
{
  R1 = X[*i2].re + X[*i5].re;
  R2 = X[*i2].re - X[*i5].re;
  S1 = X[*i2].im + X[*i5].im;
  S2 = X[*i2].im - X[*i5].im;
  R3 = X[*i3].re + X[*i4].re;
  R4 = X[*i3].re - X[*i4].re;
  S3 = X[*i3].im + X[*i4].im;
  S4 = X[*i3].im - X[*i4].im;
  T1 = (R2 + R4) * C51;
  U1 = (S2 + S4) * C51;
  R2 = T1 - R2 * C52;
  S2 = U1 - S2 * C52;
  R4 = T1 - R4 * C53;
  S4 = U1 - S4 * C53;
  T1 = (R1 - R3) * C54;
  U1 = (S1 - S3) * C54;
  T2 = R1 + R3;
  U2 = S1 + S3;
  X[*j1].re = X[*i1].re + T2;
  X[*j1].im = X[*i1].im + U2;
  T2 = X[*i1].re + T2 * C55;
  U2 = X[*i1].im + U2 * C55;
  R1 = T2 + T1;
  R3 = T2 - T1;
  S1 = U2 + U1;
  S3 = U2 - U1;
  X[*j2].re = R1 + S4;
  X[*j5].re = R1 - S4;
  X[*j2].im = S1 - R4;
  X[*j5].im = S1 + R4;
  X[*j3].re = R3 - S2;
  X[*j4].re = R3 + S2;
  X[*j3].im = S3 + R2;
  X[*j4].im = S3 - R2;
}
/** WFTA5 **/


static void WFTA7( cmplx X[] )
{
  R1 = X[*i2].re + X[*i7].re;
  R2 = X[*i2].re - X[*i7].re;
  S1 = X[*i2].im + X[*i7].im;
  S2 = X[*i2].im - X[*i7].im;
  R3 = X[*i3].re + X[*i6].re;
  R4 = X[*i3].re - X[*i6].re;
  S3 = X[*i3].im + X[*i6].im;
  S4 = X[*i3].im - X[*i6].im;
  R5 = X[*i4].re + X[*i5].re;
  R6 = X[*i4].re - X[*i5].re;
  S5 = X[*i4].im + X[*i5].im;
  S6 = X[*i4].im - X[*i5].im;
  T1 = R1 + R3 + R5;
  U1 = S1 + S3 + S5;
  X[*j1].re = X[*i1].re + T1;
  X[*j1].im = X[*i1].im + U1;
  T1 = X[*i1].re + C71 * T1;
  U1 = X[*i1].im + C71 * U1;
  T2 = C72 * (R1 - R5);
  U2 = C72 * (S1 - S5);
  T3 = C73 * (R5 - R3);
  U3 = C73 * (S5 - S3);
  T4 = C74 * (R3 - R1);
  U4 = C74 * (S3 - S1);
  R1 = T1 + T2 + T3;
  R3 = T1 - T2 - T4;
  R5 = T1 - T3 + T4;
  S1 = U1 + U2 + U3;
  S3 = U1 - U2 - U4;
  S5 = U1 - U3 + U4;
  U1 = C75 * (S2 + S4 - S6);
  T1 = C75 * (R2 + R4 - R6);
  T2 = C76 * (R2 + R6);
  U2 = C76 * (S2 + S6);
  T3 = C77 * (R4 + R6);
  U3 = C77 * (S4 + S6);
  T4 = C78 * (R4 - R2);
  U4 = C78 * (S4 - S2);
  R2 = T1 + T2 + T3;
  R4 = T1 - T2 - T4;
  R6 = T1 - T3 + T4;
  S2 = U1 + U2 + U3;
  S4 = U1 - U2 - U4;
  S6 = U1 - U3 + U4;
  X[*j2].re = R1 + S2;
  X[*j7].re = R1 - S2;
  X[*j2].im = S1 - R2;
  X[*j7].im = S1 + R2;
  X[*j3].re = R3 + S4;
  X[*j6].re = R3 - S4;
  X[*j3].im = S3 - R4;
  X[*j6].im = S3 + R4;
  X[*j4].re = R5 - S6;
  X[*j5].re = R5 + S6;
  X[*j4].im = S5 + R6;
  X[*j5].im = S5 - R6;
} /** WFTA7 **/
   

static void WFTA8( cmplx X[] )
{
  R1 = X[*i1].re + X[*i5].re;
  R2 = X[*i1].re - X[*i5].re;
  S1 = X[*i1].im + X[*i5].im;
  S2 = X[*i1].im - X[*i5].im;
  R3 = X[*i2].re + X[*i8].re;
  R4 = X[*i2].re - X[*i8].re;
  S3 = X[*i2].im + X[*i8].im;
  S4 = X[*i2].im - X[*i8].im;
  R5 = X[*i3].re + X[*i7].re;
  R6 = X[*i3].re - X[*i7].re;
  S5 = X[*i3].im + X[*i7].im;
  S6 = X[*i3].im - X[*i7].im;
  R7 = X[*i4].re + X[*i6].re;
  R8 = X[*i4].re - X[*i6].re;
  S7 = X[*i4].im + X[*i6].im;
  S8 = X[*i4].im - X[*i6].im;
  T1 = R1 + R5;
  T2 = R1 - R5;
  U1 = S1 + S5;
  U2 = S1 - S5;
  T3 =  R3 + R7;
  R3 = (R3 - R7) * C81;
  U3 =  S3 + S7;
  S3 = (S3 - S7) * C81;
  T4 =  R4 - R8;
  R4 = (R4 + R8) * C81;
  U4 =  S4 - S8;
  S4 = (S4 + S8) * C81;
  T5 = R2 + R3;
  T6 = R2 - R3;
  U5 = S2 + S3;
  U6 = S2 - S3;
  T7 = R4 + R6;
  T8 = R4 - R6;
  U7 = S4 + S6;
  U8 = S4 - S6;
  X[*j1].re = T1 + T3;
  X[*j5].re = U1 - U3;
  X[*j1].im = U1 + U3;
  X[*j5].im = U1 - U3;
  X[*j2].re = T5 + U7;
  X[*j8].re = T5 - U7;
  X[*j2].im = U5 - T7;
  X[*j8].im = U5 + T7;
  X[*j3].re = T2 + U4;
  X[*j7].re = T2 - U4;
  X[*j3].im = U2 - T4;
  X[*j7].im = U2 + T4;
  X[*j4].re = T6 + U8;
  X[*j6].re = T6 - U8;
  X[*j4].im = U6 - T8;
  X[*j6].im = U6 + T8;
} /** WFTA8 **/


static void WFTA9( cmplx X[] )
{
  R1 = X[*i2].re + X[*i9].re;
  R2 = X[*i2].re - X[*i9].re;
  S1 = X[*i2].im + X[*i9].im;
  S2 = X[*i2].im - X[*i9].im;
  R3 = X[*i3].re + X[*i8].re;
  R4 = X[*i3].re - X[*i8].re;
  S3 = X[*i3].im + X[*i8].im;
  S4 = X[*i3].im - X[*i8].im;
  R5 =  + X[*i4].re + X[*i7].re;
  T0 = - (X[*i4].re - X[*i7].re) * C31;
  S5 =  + X[*i4].im + X[*i7].im;
  U0 = - (X[*i4].im - X[*i7].im) * C31;
  R7 = X[*i5].re + X[*i6].re;
  R8 = X[*i5].re - X[*i6].re;
  S7 = X[*i5].im + X[*i6].im;
  S8 = X[*i5].im - X[*i6].im;
  R9 = X[*i1].re + R5;
  S9 = X[*i1].im + S5;
  T1 = X[*i1].re - R5 * C32;
  U1 = X[*i1].im - S5 * C32;
  T2 = C92 * (R3 - R7);
  U2 = C92 * (S3 - S7);
  T3 = C93 * (R1 - R7);
  U3 = C93 * (S1 - S7);
  T4 = C94 * (R1 - R3);
  U4 = C94 * (S1 - S3);
  R10 = R1 + R3 + R7;
  S10 = S1 + S3 + S7;
  R1 = T1 + T2 + T4;
  R3 = T1 - T2 - T3;
  R7 = T1 + T3 - T4;
  S1 = U1 + U2 + U4;
  S3 = U1 - U2 - U3;
  S7 = U1 + U3 - U4;
  X[*j1].re = R9 + R10;
  X[*j1].im = S9 + S10;
  R5 = R9 - R10 * C32;
  S5 = S9 - S10 * C32;
  R6 = - (R2 - R4 + R8) * C31;
  S6 = - (S2 - S4 + S8) * C31;
  T2 = (R4 + R8) * C96;
  U2 = (S4 + S8) * C96;
  T3 = (R2 - R8) * C97;
  U3 = (S2 - S8) * C97;
  T4 = (R2 + R4) * C98;
  U4 = (S2 + S4) * C98;
  R2 = T0 + T2 + T4;
  R4 = T0 - T2 - T3;
  R8 = T0 + T3 - T4;
  S2 = U0 + U2 + U4;
  S4 = U0 - U2 - U3;
  S8 = U0 + U3 - U4;
  X[*j2].re = R1 - S2;
  X[*j9].re = R1 + S2;
  X[*j2].im = S1 + R2;
  X[*j9].im = S1 - R2;
  X[*j3].re = R3 + S4;
  X[*j8].re = R3 - S4;
  X[*j3].im = S3 - R4;
  X[*j8].im = S3 + R4;
  X[*j4].re = R5 - S6;
  X[*j7].re = R5 + S6;
  X[*j4].im = S5 + R6;
  X[*j7].im = S5 - R6;
  X[*j5].re = R7 - S8;
  X[*j6].re = R7 + S8;
  X[*j5].im = S7 + R8;
  X[*j6].im = S7 - R8;
}
/** WFTA9 **/

   
static void WFTA16( cmplx X[] )
{
  R1 = X[*i1].re + X[*i9].re;
  R2 = X[*i1].re - X[*i9].re;
  S1 = X[*i1].im + X[*i9].im;
  S2 = X[*i1].im - X[*i9].im;
  
  R3 = X[*i2].re + X[*i10].re;
  R4 = X[*i2].re - X[*i10].re;
  S3 = X[*i2].im + X[*i10].im;
  S4 = X[*i2].im - X[*i10].im;
  
  R5 = X[*i3].re + X[*i11].re;
  R6 = X[*i3].re - X[*i11].re;
  S5 = X[*i3].im + X[*i11].im;
  S6 = X[*i3].im - X[*i11].im;
  
  R7 = X[*i4].re + X[*i12].re;
  R8 = X[*i4].re - X[*i12].re;
  S7 = X[*i4].im + X[*i12].im;
  S8 = X[*i4].im - X[*i12].im;

  R9  = X[*i5].re + X[*i13].re;
  R10 = X[*i5].re - X[*i13].re;
  S9  = X[*i5].im + X[*i13].im;
  S10 = X[*i5].im - X[*i13].im;

  R11 = X[*i6].re + X[*i14].re;
  R12 = X[*i6].re - X[*i14].re;
  S11 = X[*i6].im + X[*i14].im;
  S12 = X[*i6].im - X[*i14].im;

  R13 = X[*i7].re + X[*i15].re;
  R14 = X[*i7].re - X[*i15].re;
  S13 = X[*i7].im + X[*i15].im;
  S14 = X[*i7].im - X[*i15].im;

  R15 = X[*i8].re + X[*i16].re;
  R16 = X[*i8].re - X[*i16].re;
  S15 = X[*i8].im + X[*i16].im;
  S16 = X[*i8].im - X[*i16].im;

  T1 = R1 + R9;
  T2 = R1 - R9;
  U1 = S1 + S9;
  U2 = S1 - S9;

  T3 = R3 + R11;
  T4 = R3 - R11;
  U3 = S3 + S11;
  U4 = S3 - S11;

  T5 = R5 + R13;
  T6 = R5 - R13;
  U5 = S5 + S13;
  U6 = S5 - S13;

  T7 = R7 + R15;
  T8 = R7 - R15;
  U7 = S7 + S15;
  U8 = S7 - S15;

  T9  = C81 * (T4 + T8);
  T10 = C81 * (T4 - T8);
  U9  = C81 * (U4 + U8);
  U10 = C81 * (U4 - U8);

  R1 = T1 + T5;
  R3 = T1 - T5;
  S1 = U1 + U5;
  S3 = U1 - U5;
  
  R5 = T3 + T7;
  R7 = T3 - T7;
  S5 = U3 + U7;
  S7 = U3 - U7;

  R9  = T2 + T10;
  R11 = T2 - T10;
  S9  = U2 + U10;
  S11 = U2 - U10;

  R13 = T6 + T9;
  R15 = T6 - T9;
  S13 = U6 + U9;
  S15 = U6 - U9;

  T1 = R4 + R16;
  T2 = R4 - R16;
  U1 = S4 + S16;
  U2 = S4 - S16;
  
  T3  = C81 * (R6 + R14);
  T4  = C81 * (R6 - R14);
  U3  = C81 * (S6 + S14);
  U4  = C81 * (S6 - S14);
  
  T5 = R8 + R12;
  T6 = R8 - R12;
  U5 = S8 + S12;
  U6 = S8 - S12;
  
  T7 = C162 * (T2 - T6);
  T8 = C163 * T2 - T7;
  T9 = C164 * T6 - T7;

  T10 = R2 + T4;
  T11 = R2 - T4;
  R2 = T10 + T8;
  R4 = T10 - T8;
  R6 = T11 + T9;
  R8 = T11 - T9;
  
  U7 = C162 * (U2 - U6);
  U8 = C163 * U2 - U7;
  U9 = C164 * U6 - U7;
  
  U10 = S2 + U4;
  U11 = S2 - U4;
  S2 = U10 + U8;
  S4 = U10 - U8;
  S6 = U11 + U9;
  S8 = U11 - U9;

  T7 = C165 * (T1 + T5);
  T8 = T7 - C164 * T1;
  T9 = T7 - C163 * T5;

  T10 = R10 + T3;
  T11 = R10 - T3;
  R10 = T10 + T8;
  R12 = T10 - T8;
  R14 = T11 + T9;
  R16 = T11 - T9;

  U7 = C165 * (U1 + U5);
  U8 = U7 - C164 * U1;
  U9 = U7 - C163 * U5;
  
  U10 = S10 + U3;
  U11 = S10 - U3;
  S10 = U10 + U8;
  S12 = U10 - U8;
  S14 = U11 + U9;
  S16 = U11 - U9;

  X[*j1].re = R1 + R5;
  X[*j9].re = R1 - R5;
  X[*j1].im = S1 + S5;
  X[*j9].im = S1 - S5;
  
  X[*j2 ].re = R2 + S10;
  X[*j16].re = R2 - S10;
  X[*j2 ].im = S2 - R10;
  X[*j16].im = S2 + R10;

  X[*j3 ].re = R9 + S13;
  X[*j15].re = R9 - S13;
  X[*j3 ].im = S9 - R13;
  X[*j15].im = S9 + R13;
  
  X[*j4 ].re = R8 - S16;
  X[*j14].re = R8 + S16;
  X[*j4 ].im = S8 + R16;
  X[*j14].im = S8 - R16;

  X[*j5 ].re = R3 + S7;
  X[*j13].re = R3 - S7;
  X[*j5 ].im = S3 - R7;
  X[*j13].im = S3 + R7;

  X[*j6 ].re = R6 + S14;
  X[*j12].re = R6 - S14;
  X[*j6 ].im = S6 - R14;
  X[*j12].im = S6 + R14;

  X[*j7 ].re = R11 - S15;
  X[*j11].re = R11 + S15;
  X[*j7 ].im = S11 + R15;
  X[*j11].im = S11 - R15;
 
  X[*j8 ].re = R4 - S12;
  X[*j10].re = R4 + S12;
  X[*j8 ].im = S4 + R12;
  X[*j10].im = S4 - R12;
}
/** WFTA16 **/



/*
 ** primeFactorFFT
*/

void primeFactorFFT( int N, cmplx X[] )
{
  int  factors[17], q[17];
  int  p,k,s,l,il,N1,N2,M;

  getFactors( N, &M, factors );

  for (k=0; k<M; k++)
    {
      N1 = factors[k];
      N2 = N/N1;
      for (p=0, s=1; s<=N1; s++)
        {
          q[s] = (p % N1) + 1;
          p += N2;
        }
      for (i[1]=0, s=1; s<=N2; s++)
	{
          for (j[1]=i[1], l=2; l<=N1; l++)
            {
              il = i[l-1] + N2;
              if (il >= N) il -= N;
              j[q[l]] = i[l] = il;
            }
          switch( N1 ) {
            case 2  : WFTA2( X ); break;
            case 3  : WFTA3( X ); break;
            case 4  : WFTA4( X ); break;
            case 5  : WFTA5( X ); break;
            case 7  : WFTA7( X ); break;
            case 8  : WFTA8( X ); break;
            case 9  : WFTA9( X ); break;
            case 16 : WFTA16( X );
	  }
          i[1] += N1;
        }
    }
}
/** primeFactorFFT **/



