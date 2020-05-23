/*  TAB P   VER 068  $Id: remez.c,v 1.3 1998/06/15 09:04:37 egil Exp $
 *
 *  Remez exchange algorithm
 *
 *  the core of this program is converted from
 *  an original Fortran source. see below for details.
 *
 *  adaption for the PC and addition of FFT by:
 *      egil kvaleberg
 *      husebybakken 14a
 *      0379 oslo, norway
 *  Email:
 *      egil@kvaleberg.no
 *  Web:
 *      http://www.kvaleberg.com/
 *
 *  Bugs:
 *  converted from Fortran, and no attempt has been made of hiding the fact
 *  the user interface is pretty dismal, the error handling horrible, but
 *  at least you should get your moneys worth   
 */

#include <stdio.h>
#include <string.h>
#include <math.h>

/*
 *-----------------------------------------------------------------------
 * MAIN PROGRAM: FIR LINEAR PHASE FILTER DESIGN PROGRAM
 *
 * AUTHORS: JAMES H. MCCLELLAN
 *
 *         DEPARTMENT OF ELECTRICAL ENGINEERING AND COMPUTER SCIENCE
 *         MASSACHUSETTS INSTITUTE OF TECHNOLOGY
 *         CAMBRIDGE, MASS. 02139
 *
 *         THOMAS W. PARKS
 *         DEPARTMENT OF ELECTRICAL ENGINEERING
 *         RICE UNIVERSITY
 *         HOUSTON, TEXAS 77001
 *
 *         LAWRENCE R. RABINER
 *         BELL LABORATORIES
 *         MURRAY HILL, NEW JERSEY 07974
 *
 * INPUT:
 * hz--    Sampling frequency (1.0 gives unity frequency operation)
 * nfilt-- FILTER LENGTH
 * jtype-- TYPE OF FILTER
 *         1 = MULTIPLE PASSBAND/STOPBAND FILTER
 *         2 = DIFFERENTIATOR
 *         3 = HILBERT TRANSFORM FILTER
 * nbands-- NUMBER OF BANDS
 * lgrid-- GRID DENSITY, WILL BE SET TO 16 UNLESS
 *         SPECIFIED OTHERWISE BY A POSITIVE CONSTANT.
 *
 * edge(2*nbands)-- BANDEDGE ARRAY, LOWER AND UPPER EDGES FOR EACH BAND
 *                  WITH A MAXIMUM OF 10 BANDS.
 *
 * fx(nbands)-- DESIRED FUNCTION ARRAY (OR DESIRED SLOPE IF A
 *              DIFFERENTIATOR) FOR EACH BAND.
 *
 * wtx(nbands)-- WEIGHT FUNCTION ARRAY IN EACH BAND.  FOR A
 *               DIFFERENTIATOR, THE WEIGHT FUNCTION IS INVERSELY
 *               PROPORTIONAL TO F.
 *
 * SAMPLE INPUT DATA SETUP:
 *      1
 *      32
 *      1
 *      3
 *      0
 *      0.0 0.1   0.2 0.35   0.425 0.5
 *      0.0       1.0        0.0
 *      10.0      1.0        10.0
 *
 *    THIS DATA SPECIFIES A LENGTH 32 BANDPASS FILTER WITH
 *    STOPBANDS 0 TO 0.1 AND 0.425 TO 0.5, AND PASSBAND FROM
 *    0.2 TO 0.35 WITH WEIGHTING OF 10 IN THE STOPBANDS AND 1
 *    IN THE PASSBAND.  THE GRID DENSITY DEFAULTS TO 16.
 *    THIS IS THE FILTER IN FIGURE 10.
 *
 *    THE FOLLOWING INPUT DATA SPECIFIES A LENGTH 32 FULLBAND
 *    DIFFERENTIATOR WITH SLOPE 1 AND WEIGHTING OF 1/F.
 *    THE GRID DENSITY WILL BE SET TO 20.
 *      1
 *      32 
 *      2 
 *      1 
 *      20
 *      0 0.5
 *      1.0
 *      1.0
 *
 *-----------------------------------------------------------------------
 */

/*
 *  program maximum values
 *  tune as required
 */
#ifndef MAXSIZE
#define MAXSIZE  25000  /* NOTE: max 128 on a 16-bit machine */
#endif
#define MAXBANDS 10
#define MINFFT   128
#define ITRMAX   25    /* maximum number of iterations */

/*
 *  keep these..
 */
#define goback goto
#define DOloop(a,from,to) for ( (a) = (from); (a) <= (to); ++(a))
#define PI 3.1415926536
#define TWOPI (PI+PI)

void remez(double *dev, double des[], double grid[], double edge[], 
	   double wt[], int ngrid, int nbands, int iext[], double alpha[],
	   int nfcns);
void error(void);
void toomuch(void);
void ouch(int niter);
double eff(double freq, double *fx, int lband, int jtype);
double wate(double freq, double *fx, double *wtx, int lband, int jtype);
double gee(int k, int n, double *grid, double *x, double *y, double *ad);
double d(int k, int n, int m, double *x);
double dofft(double h[], int nfcns, int nfilt, int neg, int nodd, double hz);
void plotparam(double edge[],double fx[],int nbands, double min_db, double hz);

#define DIMSIZE (MAXSIZE/2 + 2)
#define WRKSIZE (16 * DIMSIZE)
#define MINFILT   2 /* was 3, but 2 seems to work (although pretty useless) */

char file_coef[256];
char file_fft[256];
char file_param[256];

/*
 *
 */
main()
{
    int jtype = 1;
    int nbands = 0;
    int nfilt = 0;
    int lgrid = 16;
    int nz;          
    int neg, nodd, nm1;
    int j, jb, k, kup, l, lband;
    double delf, change, fup, temp;
    static double edge[MAXBANDS+MAXBANDS+1],fx[MAXBANDS+1],
		  wtx[MAXBANDS+1],deviat[MAXBANDS+1];

    /*
     * THE FOLLOWING PARAMETERS ARE PASSED TO REMEZ
     */
    int ngrid;
    double dev;
    static double h[DIMSIZE+1], des[WRKSIZE+1],
		  grid[WRKSIZE+1], wt[WRKSIZE+1];

    static int iext[DIMSIZE+1];
    int nfcns;
    static double alpha[DIMSIZE+1];

    char buf[256];
    double hz = 1.0;
    /*
     * THE PROGRAM IS SET UP FOR A MAXIMUM LENGTH OF 128, BUT
     * THIS UPPER LIMIT CAN BE CHANGED BY REDIMENSIONING THE
     * ARRAYS iext, ad, alpha, x, y, h TO BE MAXSIZE/2 + 2.
     * THE ARRAYS des, grid, AND wt MUST DIMENSIONED 16(MAXSIZE/2 + 2).
     */

    /*
     * PROGRAM INPUT SECTION
     */
    printf("sampling frequency (1 for unity frequency)\n");
    printf("Freq: ");  
    fgets(buf,sizeof(buf),stdin);
    sscanf(buf,"%lf",&hz);
    printf("\n");
    if (hz == 0.0) hz = 1.0;

    printf("number of sampling points (%d..%d)\n",MINFILT,MAXSIZE);
    printf("NFILT: "); 
    fgets(buf,sizeof(buf),stdin);
    sscanf(buf,"%d",&nfilt );
    printf("\n");
    if (nfilt < MINFILT) error();
    if (nfilt > MAXSIZE) toomuch();

    printf("filter type: 1=bandpass (etc.), 2=differentiator, 3=Hilbert\n");
    printf("JTYPE: ");    
    fgets(buf,sizeof(buf),stdin);
    sscanf(buf,"%d",&jtype );
    printf("\n");
    if (jtype <= 0 || jtype > 3) error();

    if (jtype==1) printf("filter bands, e.g. 2 for simple low/highpass, 3 for simple bandpass\n");
    else printf("filter bands, normally %d\n",nbands=1);
    printf("NBANDS: "); 
    fgets(buf,sizeof(buf),stdin);
    sscanf(buf,"%d", &nbands);
    printf("\n");
    if (nbands <= 0) error();
    if (nbands > MAXBANDS) error();

    /*
     * GRID DENSITY IS ASSUMED TO BE 16 UNLESS SPECIFIED
     */
    lgrid = 16;
    printf("grid interpolation (default %d)\n",lgrid);
    printf("LGRID: ");    
    fgets(buf,sizeof(buf),stdin);
    sscanf(buf,"%d", &lgrid );
    printf("\n");
    if (lgrid <= 0) error();

    jb = 2 * nbands;

    printf("%sfrequency band edges",hz==1.0 ? "relative ":"absolute ");
    if (jtype==1) printf(" (low and high) for each band");
    printf(", %s0.0 to %.1f%s\n",hz==1.0?"scale ":"",0.5*hz,hz==1.0?"":"Hz");
    printf("ENTER EDGES: ");
    DOloop(j,1,jb) {
	printf("band %d, %s: ",(j+1)/2,(j&1)?"low":"high");
	scanf("%lf",&edge[j]);
	edge[j] /= hz;
    }
    printf("\n");

    if (jtype==1) printf("desired gain for each band, scale 0.0 to 1.0 (or more)\n");
    else if (jtype==2) printf("desired slope for each band, normally 1\n");
    else printf("desired gain for each band, normally 1\n");
    printf("ENTER FX: ");
    DOloop(j,1,nbands) {
	printf("band %d gain: ",j);
	scanf("%lf",&fx[j]);
    }
    printf("\n");

    if (jtype==1) printf("desired ripple weight for each band (e.g. 1 for passband, 10 for stopband)\n");
    else printf("desired ripple weight for each band (normally 1)\n");
    printf("ENTER WTX: ");
    DOloop(j,1,nbands) {
	printf("band %d ripple weight: ",j);
	scanf("%lf",&wtx[j]);
    }
    printf("\n");

    {
	char *p;
	printf("\nresult file for filter coefficients: ");
	fgets(file_coef,sizeof(file_coef),stdin);
	if (file_coef[0]=='\n') /* hack, to flush previous scanf() */
	     fgets(file_coef,sizeof(file_coef),stdin);
	if (p = strchr(file_coef,'\n')) *p = '\0';

	printf("\nplot result file for FFT result: ");
	fgets(file_fft,sizeof(file_fft),stdin);
	if (p = strchr(file_fft,'\n')) *p = '\0';

	printf("\nplot result file for parameters: ");
	fgets(file_param,sizeof(file_param),stdin);
	if (p = strchr(file_param,'\n')) *p = '\0';
    }
    printf("\n");

    neg = 1;
    if (jtype == 1) neg = 0;
    nodd = nfilt % 2;
    nfcns = nfilt / 2;
    if (nodd == 1 && neg == 0) nfcns = nfcns + 1;

    /*
     * SET UP THE DENSE GRID. THE NUMBER OF POINTS IN THE GRID
     * IS (FILTER LENGTH + 1)*GRID DENSITY/2
     */
    grid[1] = edge[1];
    delf = lgrid * nfcns;
    delf = 0.5 / delf;
    if (neg != 0) {
	if (edge[1] < delf) grid[1] = delf;
    }
    j = 1;
    l = 1;
    lband = 1;

    /*
     * CALCULATE THE DESIRED MAGNITUDE RESPONSE AND THE WEIGHT
     * FUNCTION ON THE GRID
     */
    for (;;) {
	fup = edge[l + 1];
	do {
	    temp = grid[j];
	    des[j] = eff(temp,fx,lband,jtype);
	    wt[j] = wate(temp,fx,wtx,lband,jtype);
	    if (++j > WRKSIZE) toomuch(); /* too many points, or too dense grid */
	    grid[j] = temp + delf;
	} while (grid[j] <= fup);

	grid[j-1] = fup;
	des[j-1] = eff(fup,fx,lband,jtype);
	wt[j-1] = wate(fup,fx,wtx,lband,jtype);
	++lband;
	l += 2;
	if (lband > nbands) break;
	grid[j] = edge[l];
    }

    ngrid = j - 1;
    if (neg == nodd) {
	if (grid[ngrid] > (0.5-delf)) --ngrid;
    }

    /*
     * SET UP A NEW APPROXIMATION PROBLEM WHICH IS EQUIVALENT
     * TO THE ORIGINAL PROBLEM
     */
    if (neg <= 0) {
	if (nodd != 1) {
	    DOloop(j,1,ngrid) {
		change = cos(PI*grid[j]);
		des[j] = des[j] / change;
		wt[j]  = wt[j] * change;
	    }
	}
    } else {
	if (nodd != 1) {
	    DOloop(j,1,ngrid) {
		change = sin(PI*grid[j]);
		des[j] = des[j] / change;
		wt[j]  = wt[j]  * change;
	    }
	} else {
	    DOloop(j,1,ngrid) {
		change = sin(TWOPI * grid[j]);
		des[j] = des[j] / change;
		wt[j]  = wt[j]  * change;
	    }
	}
    }

    /*XX*/
    temp = (double)(ngrid-1) / (double)nfcns;
    DOloop(j,1,nfcns) {
	iext[j] = (int)((j-1)*temp) + 1; /* round? !! */
    }
    iext[nfcns+1] = ngrid;
    nm1 = nfcns - 1;
    nz  = nfcns + 1;

    /*
     * CALL THE REMEZ EXCHANGE ALGORITHM TO DO THE APPROXIMATION PROBLEM
     */
    remez(&dev, des, grid, edge, wt, ngrid, nbands, iext, alpha, nfcns);

    /*
     * CALCULATE THE IMPULSE RESPONSE.
     */
    if (neg <= 0) {

	if (nodd != 0) {
	    DOloop(j,1,nm1) {
		h[j] = 0.5 * alpha[nz-j];
	    }
	    h[nfcns] = alpha[1];
	} else {
	    h[1] = 0.25 * alpha[nfcns];
	    DOloop(j,2,nm1) {
		h[j] = 0.25 * (alpha[nz-j] + alpha[nfcns+2-j]);
	    }
	    h[nfcns] = 0.5*alpha[1] + 0.25*alpha[2];
	}
    } else {
	if (nodd != 0) {
	    h[1] = 0.25 * alpha[nfcns];
	    h[2] = 0.25 * alpha[nm1];
	    DOloop(j,3,nm1) {
		h[j] = 0.25 * (alpha[nz-j] - alpha[nfcns+3-j]);
	    }
	    h[nfcns] = 0.5 * alpha[1] - 0.25 * alpha[3];
	    h[nz] = 0.0;
	} else {
	    h[1] = 0.25 * alpha[nfcns];
	    DOloop(j,2,nm1) {
		h[j] = 0.25 * (alpha[nz-j] - alpha[nfcns+2-j]);
	    }
	    h[nfcns] = 0.5 * alpha[1] - 0.25 * alpha[2];
	}
    }

/*XX*/
    printf("\n**********************************************************\n");
    printf("               FINITE IMPULSE RESPONSE (FIR)\n");
    printf("             LINEAR PHASE DIGITAL FILTER DESIGN\n");
    printf("                  REMEZ EXCHANGE ALGORITHM\n");

    if (jtype == 1) printf("                      BANDPASS FILTER\n");
    if (jtype == 2) printf("                      DIFFERENTIATOR\n");
    if (jtype == 3) printf("                      HILBERT TRANSFORMER\n");
    printf("                    FILTER LENGTH = %3d\n",nfilt);
    printf("               ***** IMPULSE RESPONSE *****\n");

    DOloop(j,1,nfcns) {
	k = nfilt + 1 - j;
	if (neg == 0)
	    printf("             h(%2d) = %13lf =   h(%2d)\n",j,h[j],k);
	else
	    printf("             h(%2d) = %13lf = - h(%2d)\n",j,h[j],k);
    }
    if (neg == 1 && nodd == 1)
	printf("             h(%2d) = %13lf\n",nz,0.0);

    /* 
     *  print result to file
     */
    if (file_coef[0]) {
	FILE *f;

	if (f = fopen(file_coef,"w")) {
	    for (j=1; j <= nfcns; ++j) {
		fprintf(f,"%20.12f\n",h[j]);
	    }
	    if (neg == 1 && nodd == 1)
		fprintf(f,"%20.12f\n",0.0); /* corr. by Robert.Rossmair@t-online.de */
	    for (j=nfcns; j >= 1; --j) {
		fprintf(f,"%20.12f\n",neg == 0 ? h[j] : -h[j]);
	    }
	    fclose(f);
	}
    }

    for (k=1; k <= nbands; k += 4) {

	kup = k + 3;
	if (kup > nbands) kup = nbands;
	printf("\n                       ");
	DOloop(j,k,kup) printf("      BAND%3d ",j);

	printf("\nLOWER BAND EDGE         ");
	DOloop(j,k,kup) printf("%13lf%s ", edge[2*j-1]*hz,hz==1.0 ? "":"Hz");

	printf("\nUPPER BAND EDGE         ");
	DOloop(j,k,kup) printf("%13lf%s ", edge[2*j]*hz,hz==1.0 ? "":"Hz");

	if (jtype != 2) printf("\nDESIRED VALUE           ");
	else printf("\nDESIRED SLOPE           ");
	DOloop(j,k,kup) printf("%13lf ", fx[j]);

	printf("\nWEIGHTING               ");
	DOloop(j,k,kup) printf("%13lf ", wtx[j]);

	DOloop(j,k,kup) deviat[j] = dev / wtx[j];

	printf("\nDEVIATION               ");
	DOloop(j,k,kup) printf("%13lf ", deviat[j]);

	if (jtype == 1) {
	    printf("\nDEVIATION IN dB         ");
	    DOloop(j,k,kup) printf("%13lf ", 20.0 * log10(deviat[j]));
	}
    }

    DOloop(j,1,nz)      grid[j] = grid[iext[j]];
    printf("\n\nEXTREMAL FREQUENCIES (MAXIMA OF THE ERROR CURVE)\n");
    DOloop(j,1,nz) {
	printf("%13lf%s%c",grid[j]*hz,hz==1.0 ? "":"Hz",(j%5) ? ' ':'\n');
    }

    printf("\n************************************************************\n");

    temp = dofft(h,nfcns,nfilt,neg,nodd,hz);
    plotparam(edge,fx,nbands,temp,hz);
	
}

/*
 *-----------------------------------------------------------------------
 * FUNCTION: eff
 *  FUNCTION TO CALCULATE THE DESIRED MAGNITUDE RESPONSE
 *  AS A FUNCTION OF FREQUENCY.
 *  AN ARBITRARY FUNCTION OF FREQUENCY CAN BE
 *  APPROXIMATED IF THE USER REPLACES THIS FUNCTION
 *  WITH THE APPROPRIATE CODE TO EVALUATE THE IDEAL
 *  MAGNITUDE.  NOTE THAT THE PARAMETER FREQ IS THE
 *  VALUE OF NORMALIZED FREQUENCY NEEDED FOR EVALUATION.
 *-----------------------------------------------------------------------
 */
double eff(double freq, double *fx, int lband, int jtype)
{
      if (jtype != 2) return fx[lband];
      else            return fx[lband] * freq;
}

/*
 *-----------------------------------------------------------------------
 * FUNCTION: wate
 *  FUNCTION TO CALCULATE THE WEIGHT FUNCTION AS A FUNCTION
 *  OF FREQUENCY.  SIMILAR TO THE FUNCTION eff, THIS FUNCTION CAN
 *  BE REPLACED BY A USER-WRITTEN ROUTINE TO CALCULATE ANY
 *  DESIRED WEIGHTING FUNCTION.
 *-----------------------------------------------------------------------
 */
double wate(double freq, double *fx, double *wtx, int lband, int jtype)
{
      if (jtype != 2)          return wtx[lband];
      if (fx[lband] >= 0.0001) return wtx[lband] / freq;
      return                          wtx[lband];
}

/*
 *-----------------------------------------------------------------------
 * SUBROUTINE: error
 *  THIS ROUTINE WRITES AN ERROR MESSAGE IF AN
 *  ERROR HAS BEEN DETECTED IN THE INPUT DATA.
 *-----------------------------------------------------------------------
 */
void error(void)
{
    printf("Error in input data.\n");
    exit(2);
}

/*
 *-----------------------------------------------------------------------
 * SUBROUTINE: toomuch
 *  THIS ROUTINE WRITES AN ERROR MESSAGE IF TOO
 *  MANY SAMPLE POINTS OR TOO DENSE GRID IS ENTERED.
 *-----------------------------------------------------------------------
 */
void toomuch(void)
{
    printf("Too many sample points or too dense grid.\n");
    exit(2);
}

/*
 *-----------------------------------------------------------------------
 * SUBROUTINE: remez
 *  THIS SUBROUTINE IMPLEMENTS THE REMEZ EXCHANGE ALGORITHM
 *  FOR THE WEIGHTED CHEBYSHEV APPROXIMATION OF A CONTINUOUS
 *  FUNCTION WITH A SUM OF COSINES.  INPUTS TO THE SUBROUTINE
 *  ARE A DENSE GRID WHICH REPLACES THE FREQUENCY AXIS, THE
 *  DESIRED FUNCTION ON THIS GRID, THE WEIGHT FUNCTION ON THE
 *  GRID, THE NUMBER OF COSINES, AND AN INITIAL GUESS OF THE
 *  EXTREMAL FREQUENCIES.  THE PROGRAM MINIMIZES THE CHEBYSHEV
 *  ERROR BY DETERMINING THE BEST LOCATION OF THE EXTREMAL
 *  FREQUENCIES (POINTS OF MAXIMUM ERROR) AND THEN CALCULATES
 *  THE COEFFICIENTS OF THE BEST APPROXIMATION.
 *-----------------------------------------------------------------------
 */
void remez(double *dev, double des[], double grid[], double edge[],  
	   double wt[], int ngrid, int nbands, int iext[], double alpha[],
	   int nfcns)
		/* dev, iext, alpha                         are output types */
		/* des, grid, edge, wt, ngrid, nbands, nfcns are input types */
{
    int k, k1, kkk, kn, knz, klow, kup, nz, nzz, nm1;
    int cn;
    int j, jchnge, jet, jm1, jp1;
    int l, luck, nu, nut, nut1, niter;

    double ynz, comp, devl, gtemp, fsh, y1, err, dtemp, delf, dnum, dden;
    double aa, bb, ft, xe, xt;

    static double a[DIMSIZE+1], p[DIMSIZE+1], q[DIMSIZE+1];
    static double ad[DIMSIZE+1], x[DIMSIZE+1], y[DIMSIZE+1];

    devl = -1.0;
    nz  = nfcns+1;
    nzz = nfcns+2;
    niter = 0;

    do {
    L100:
	iext[nzz] = ngrid + 1;
	++niter;

	if (niter > ITRMAX) break;

	printf("ITERATION %2d: ",niter);

	DOloop(j,1,nz) {
	    x[j] = cos(grid[iext[j]]*TWOPI);
	}
	jet = (nfcns-1) / 15 + 1;

	DOloop(j,1,nz) {
	    ad[j] = d(j,nz,jet,x);
	}

	dnum = 0.0;
	dden = 0.0;
	k = 1;

	DOloop(j,1,nz) {
	    l = iext[j];
	    dnum += ad[j] * des[l];
	    dden += (double)k * ad[j] / wt[l];
	    k = -k;
	}
	*dev = dnum / dden;

	printf("DEVIATION = %lg\n",*dev);

	nu = 1;
	if ( (*dev) > 0.0 ) nu = -1;
	(*dev) = -(double)nu * (*dev);
	k = nu;
	DOloop(j,1,nz) {
	    l = iext[j];
	    y[j] = des[l] + (double)k * (*dev) / wt[l];
	    k = -k;
	}
	if ( (*dev) <= devl ) {
	    /* finished */
	    ouch(niter);
	    break;
	}
	devl = (*dev);
	jchnge = 0;
	k1 = iext[1];
	knz = iext[nz];
	klow = 0;
	nut = -nu;
	j = 1;

    /*
     * SEARCH FOR THE EXTREMAL FREQUENCIES OF THE BEST APPROXIMATION
     */

    L200:
	if (j == nzz) ynz = comp;
	if (j >= nzz) goto L300;
	kup = iext[j+1];
	l = iext[j]+1;
	nut = -nut;
	if (j == 2) y1 = comp;
	comp = (*dev);
	if (l >= kup) goto L220;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goto L220;
	comp = (double)nut * err;
    L210:
	if (++l >= kup) goto L215;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goto L215;
	comp = (double)nut * err;
	goback L210;

    L215:
	iext[j++] = l - 1;
	klow = l - 1;
	++jchnge;
	goback L200;

    L220:
	--l;
    L225:
	if (--l <= klow) goto L250;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) > 0.0) goto L230;
	if (jchnge <= 0) goto L225;
	goto L260;

    L230:
	comp = (double)nut * err;
    L235:
	if (--l <= klow) goto L240;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goto L240;
	comp = (double)nut * err;
	goback L235;
    L240:
	klow = iext[j];
	iext[j] = l+1;
	++j;
	++jchnge;
	goback L200;

    L250:
	l = iext[j]+1;
	if (jchnge > 0) goback L215;

    L255:
	if (++l >= kup) goto L260;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goback L255;
	comp = (double)nut * err;

	goback L210;
    L260:
	klow = iext[j++];
	goback L200;

    L300:
	if (j > nzz) goto L320;
	if (k1 > iext[1] ) k1 = iext[1];
	if (knz < iext[nz]) knz = iext[nz];
	nut1 = nut;
	nut = -nu;
	l = 0;
	kup = k1;
	comp = ynz*(1.00001);
	luck = 1;
    L310:
	if (++l >= kup) goto L315;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goback L310;
	comp = (double) nut * err;
	j = nzz;
	goback L210;

    L315:
	luck = 6;
	goto L325;

    L320:
	if (luck > 9) goto L350;
	if (comp > y1) y1 = comp;
	k1 = iext[nzz];
    L325:
	l = ngrid+1;
	klow = knz;
	nut = -nut1;
	comp = y1*(1.00001);
    L330:
	if (--l <= klow) goto L340;
	err = (gee(l,nz,grid,x,y,ad)-des[l]) * wt[l];
	if (((double)nut*err-comp) <= 0.0) goback L330;
	j = nzz;
	comp = (double) nut * err;
	luck = luck + 10;
	goback L235;
    L340:
	if (luck == 6) goto L370;
	DOloop(j,1,nfcns) {
	    iext[nzz-j] = iext[nz-j];
	}
	iext[1] = k1;
	goback L100;
    L350:
	kn = iext[nzz];
	DOloop(j,1,nfcns) iext[j] = iext[j+1];
	iext[nz] = kn;

	goback L100;
    L370:
	;
    } while (jchnge > 0);

/*
 *    CALCULATION OF THE COEFFICIENTS OF THE BEST APPROXIMATION
 *    USING THE INVERSE DISCRETE FOURIER TRANSFORM
 */
    nm1 = nfcns - 1;
    fsh = 1.0e-06;
    gtemp = grid[1];
    x[nzz] = -2.0;
    cn  = 2*nfcns - 1;
    delf = 1.0/cn;
    l = 1;
    kkk = 0;
/*XX*/
#if 0
    if (grid[1] < 0.01 && grid[ngrid] > 0.49) kkk = 1;
#else
    if (edge[1] == 0.0 && edge[2*nbands] == 0.5) kkk = 1;
#endif
    if (nfcns <= 3) kkk = 1;
    if (kkk !=     1) {
	dtemp = cos(TWOPI*grid[1]);
	dnum  = cos(TWOPI*grid[ngrid]);
	aa    = 2.0/(dtemp-dnum);
	bb    = -(dtemp+dnum)/(dtemp-dnum);
    }

    DOloop(j,1,nfcns) {
	ft = (j - 1) * delf;
	xt = cos(TWOPI*ft);
	if (kkk != 1) {
	    xt = (xt-bb)/aa;
#if 0
	    /*XX* ckeck up !! */
	    xt1 = sqrt(1.0-xt*xt);
	    ft = atan2(xt1,xt)/TWOPI;
#else
	    ft = acos(xt)/TWOPI;
#endif
	}
L410:
	xe = x[l];
	if (xt > xe) goto L420;
	if ((xe-xt) < fsh) goto L415;
	++l;
	goback L410;
L415:
	a[j] = y[l];
	goto L425;
L420:
	if ((xt-xe) < fsh) goback L415;
	grid[1] = ft;
	a[j] = gee(1,nz,grid,x,y,ad);
L425:
	if (l > 1) l = l-1;
    }

    grid[1] = gtemp;
    dden = TWOPI / cn;
    DOloop (j,1,nfcns) {
	dtemp = 0.0;
	dnum = (j-1) * dden;
	if (nm1 >= 1) {
	    DOloop(k,1,nm1) {
		dtemp += a[k+1] * cos(dnum*k);
	    }
	}
	alpha[j] = 2.0 * dtemp + a[1];
    }

    DOloop(j,2,nfcns) alpha[j] *= 2.0 / cn;
    alpha[1] /= cn;

    if (kkk != 1) {
	p[1] = 2.0*alpha[nfcns]*bb+alpha[nm1];
	p[2] = 2.0*aa*alpha[nfcns];
	q[1] = alpha[nfcns-2]-alpha[nfcns];
	DOloop(j,2,nm1) {
	    if (j >= nm1) {
		aa *= 0.5;
		bb *= 0.5;
	    }
	    p[j+1] = 0.0;
	    DOloop(k,1,j) {
		a[k] = p[k];
		p[k] = 2.0 * bb * a[k];
	    }
	    p[2] += a[1] * 2.0 *aa;
	    jm1 = j - 1;
	    DOloop(k,1,jm1) p[k] += q[k] + aa * a[k+1];
	    jp1 = j + 1;
	    DOloop(k,3,jp1) p[k] += aa * a[k-1];

	    if (j != nm1) {
		DOloop(k,1,j) q[k] = -a[k];
		q[1] += alpha[nfcns - 1 - j];
	    }
	}
	DOloop(j,1,nfcns) alpha[j] = p[j];
    }

    if (nfcns <= 3) {
	  alpha[nfcns+1] = alpha[nfcns+2] = 0.0;
    }
}

/*
 *-----------------------------------------------------------------------
 * FUNCTION: d
 *  FUNCTION TO CALCULATE THE LAGRANGE INTERPOLATION
 *  COEFFICIENTS FOR USE IN THE FUNCTION gee.
 *-----------------------------------------------------------------------
 */
double d(int k, int n, int m, double *x)
{
    int j, l;
    double q, retval;

    retval = 1.0;
    q = x[k];
    DOloop(l,1,m) {
	for (j = l; j <= n; j += m) {
	    if (j != k)
		retval *= 2.0 * (q - x[j]);
	}
    }
    return 1.0 / retval;
}

/*
 *-----------------------------------------------------------------------
 * FUNCTION: gee
 *  FUNCTION TO EVALUATE THE FREQUENCY RESPONSE USING THE
 *  LAGRANGE INTERPOLATION FORMULA IN THE BARYCENTRIC FORM
 *-----------------------------------------------------------------------
 */
double gee(int k, int n, double *grid, double *x, double *y, double *ad)
{
    int j;
    double p,c,d,xf;

    d = 0.0;
    p = 0.0;
    xf = cos(TWOPI * grid[k]);

    DOloop(j,1,n) {
	c = ad[j] / (xf - x[j]);
	d += c;
	p += c * y[j];
    }

    return p/d;
}

/*
 *-----------------------------------------------------------------------
 * SUBROUTINE: ouch
 *  WRITES AN ERROR MESSAGE WHEN THE ALGORITHM FAILS TO
 *  CONVERGE.  THERE SEEM TO BE TWO CONDITIONS UNDER WHICH
 *  THE ALGORITHM FAILS TO CONVERGE: (1) THE INITIAL
 *  GUESS FOR THE EXTREMAL FREQUENCIES IS SO POOR THAT
 *  THE EXCHANGE ITERATION CANNOT GET STARTED, OR
 *  (2) NEAR THE TERMINATION OF A CORRECT DESIGN,
 *  THE DEVIATION DECREASES DUE TO ROUNDING ERRORS
 *  AND THE PROGRAM STOPS.  IN THIS LATTER CASE THE
 *  FILTER DESIGN IS PROBABLY ACCEPTABLE, BUT SHOULD
 *  BE CHECKED BY COMPUTING A FREQUENCY RESPONSE.
 *-----------------------------------------------------------------------
 */
void ouch(int niter)
{
    printf("Failure to converge after %d iterations.\n", niter);
    printf("Design maybe correct anyways, but verify with FFT.\n");
}

/*************************************************************************/
/*
 *  FFT section
 */

struct cmplx { double r; double i; } ;

static struct cmplx a[MAXSIZE+1];

void fft(int m);

/*
 *  prepare for FFT
 *  return minimum dB for plotting
 */ 
double dofft(double h[], int nfcns, int nfilt, int neg, int nodd, double hz)
{
    int j;
    int n,m;
    int k;
    double d;
    double db;
    double min_db;
    double fq;
    double deg;
    FILE *f;

    for (j = 1; j <= nfcns; ++j) {
	k = nfilt + 1 - j;
	a[j].r = h[j];
	a[j].i = 0.0;
	if (neg == 0) {
	    a[k].r = h[j];
	} else {
	    a[k].r = -h[j];
	}
	a[k].i = 0.0;
    }
    if (neg == 1 && nodd == 1) {
	a[nfcns+1].r = 0.0;
	a[nfcns+1].i = 0.0;
    }

    /* select fourier size */
    m = 1;
    for (;;) {
	n = 2 << (m-1);
	if (n >= MAXSIZE) break;
	if (n >= MINFFT && n >= nfilt) break;
	++m;
    }

    /* pad with zeros */
    for (j = nfilt+1; j <= n; ++j) {
	a[j].r = 0.0;
	a[j].i = 0.0;
    }

#if 0
    printf("\n\ndeBUG: h[n]\n");
    for (j = 1; j <= n; ++j) {
	printf("%13lf%c",a[j].r,(j%5) ? ' ':'\n');
    }
#endif

    fft(m);

    /* 
     *  print result to screen
     */

    printf("\nRESULTING FREQUENCY RESPONSE\n");
    printf("%12s%s   %12s %8s    %8s    \n",
	   "FREQ.", hz==1.0 ? "":"  ", 
	   "MAGNITUDE","","PHASE");
    min_db = 0.0;
    for (j = 1; j <= (n/2 + 1); ++j) {
	/* frequency */ 
	fq = (1.0*(j-1))/n;

	/* magnitude */
	d = sqrt(a[j].r*a[j].r + a[j].i*a[j].i);
	if (d == 0.0) {
	    db = -999.0;
	    deg = 0.0;
	} else {
	    db = 20.0 * log10(d);
	    if (db < min_db) min_db = db;

	    /* phase, subtracting fixed delay through filter */
	    deg = atan2(a[j].i,a[j].r) * 360.0 / TWOPI;
	    deg -= (360.0 * (nfilt-1) / 2.0) * fq;
	    while (deg <= -180.0) deg += 360.0;
	}

	printf("%12.4lf%s   %12.8lf %8.3lf dB %8.3lf deg\n",
			fq*hz, hz==1.0 ? "":"Hz",
			d, db, deg);
    }

    printf("\n************************************************************\n");

    /* make min_db suitable for plot scaling */
    min_db = (double)(10 * ((((int)min_db) / 10) - 1));

    /* 
     *  print result to file
     *  suitable for gnuplot
     */
    if (file_fft[0]) {
	if (f = fopen(file_fft,"w")) {
	
	    for (j = 1; j <= (n/2 + 1); ++j) {
		/* frequency */
		fq = (1.0*(j-1))/n;
	
		/* magnitude */
		d = sqrt(a[j].r*a[j].r + a[j].i*a[j].i);
		if (d == 0.0) {
		    db = min_db;
		} else {
		    db = 20.0 * log10(d);
		}
		fprintf(f,"%12.4lf, %8.3lf\n", fq*hz, db);
	    }
	    fclose(f);
	}
    }
    return min_db;
}

/*
 *  output input parameters for bandpass filter
 */
void plotparam(double edge[],double fx[],int nbands,double min_db,double hz)
{
    int j;
    double d;
    double db;
    double fq;
    FILE *f;

    /* 
     *  print result to file
     *  suitable for gnuplot
     */
    if (file_param[0]) {
	if (f = fopen(file_param,"w")) {
	    for (j = 1; j <= 2*nbands; ++j) {
		/* frequency */
		fq = edge[j];
	
		/* magnitude */
		d = fx[(j+1)/2];
		if (d == 0.0) {
		    db = min_db;
		} else {
		    db = 20.0 * log10(d);
		}
		fprintf(f,"%12.4lf, %8.3lf\n", fq*hz, db);
	    }
	    fclose(f);
	}
    }
}

/*
 *  fast fourier, 2^m
 *  decimation in time, radix 2, in place
 *  n = 2**m, e.g. 4 -> 16 
 */
void fft(int m)
{
    struct cmplx u,w,t;
    int n;
    int nv2;
    int i,j,k;
    int l,le,le1;
    int ip;

    n = 2 << (m-1);
    nv2 = n/2;
    j = 1;

    /* swap input values */
    for (i = 1; i < n; ++i) {
	if (i < j) {
	    t.r = a[j].r;
	    t.i = a[j].i;
	    a[j].r = a[i].r;
	    a[j].i = a[i].i;
	    a[i].r = t.r;
	    a[i].i = t.i;
	}
	k = nv2;
	while (k < j) {
	    j -= k;
	    k >>= 1;
	}
	j += k;
    }

    /* loop all m-stages */
    for (l = 1; l <= m; ++l) {
	le = 2 << (l-1);
	le1 = le/2;
	u.r = 1.0;
	u.i = 0.0;
	w.r = cos(PI/le1);
	w.i = sin(PI/le1); /* inverse fft: -sin */

	/* loop all butterflies within stage */
	for (j = 1; j <= le1; ++j) {

	    /* inner loop */
	    for (i = j; i <= n; i += le) {
		ip = i + le1;
		t.r = a[ip].r * u.r - a[ip].i * u.i;
		t.i = a[ip].r * u.i + a[ip].i * u.r;
		a[ip].r = a[i].r - t.r;
		a[ip].i = a[i].i - t.i;
		a[i].r = a[i].r + t.r;
		a[i].i = a[i].i + t.i;
	    }
	    t.r = u.r * w.r - u.i * w.i;
	    t.i = u.r * w.i + u.i * w.r;
	    u.r = t.r;
	    u.i = t.i;
	}
    }
    /* inverse fft: multiply result by 1/n? */
}
