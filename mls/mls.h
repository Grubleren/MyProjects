#ifndef MLS_H
#define MLS_H

void GenerateMls(bool *buf, long L);

void GenerateOutput(bool *mls, double *output, long L);

void FastHadamard(double *x, long N);

void PermuteOutput(double *perm, double *resp, long *tagR, long L);

void PermuteOutput(double *out, long *tagC, double *perm, long L);

void GenerateTagR(bool *mls, long *tagR, long L);

void GenerateTagC(bool *mls, long *tagC, long L);

#endif