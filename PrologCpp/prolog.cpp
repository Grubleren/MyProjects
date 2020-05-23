#include "prolog.h"
#include "solve.h"
#include "time.h"

/*
  Dette er hovedprogrammet til prologfortolkeren
*/

void main() {
	char DummyCh;
	int DummyCutLevel;
	int Goal;
	char DataFileName[80];
	int i;
	time_t CpuStart;
	time_t CpuEnd;
	int MarkNodeStack;
	FILE *InputFile;
	SolveClass Prolog;
	bool Solution;
	bool OpenFlag;

	do {
		InputFile = fopen("predef.txt", "r");
		if (!InputFile) {
			printf("Can't find predef.txt\n Fix the problem and press Enter\n");
			DummyCh = getchar();
		}
	} while (!InputFile);
	fclose(InputFile);

	printf("Enter the name of your prolog program file\n\n");
	do {
		scanf("%s",DataFileName);
		InputFile = fopen(DataFileName, "r");
		if (!InputFile)
			printf("Can't find the file, try again\n\n");
	} while (!InputFile);
	fclose(InputFile);
	
	try {
	Prolog.ProgramStart = Prolog.MakeProgram("predef.txt");
	Prolog.ProgramStart = Prolog.LinkNext(Prolog.ProgramStart, Prolog.MakeProgram(DataFileName));
	Prolog.LeftAssign(Prolog.ProgramStart);

	printf("\n");
	printf("Size of program %d (including predef)\n\n", Prolog.NodeStackFree);

	printf("Press Enter for output on the screen, otherwise press N\n");
	fflush(stdin);
	DummyCh = getchar();
	Prolog.OutputFile = stdout;
	if (DummyCh != 10) {
		do {
			printf("\nEnter the name of your output file\n\n");
			scanf("%s",DataFileName);
			printf("\n");
			Prolog.OutputFile = fopen(DataFileName, "r");
			if (Prolog.OutputFile) {
				fclose(Prolog.OutputFile);
				printf("File exists overwrite? Y\n");
				fflush(stdin);
				DummyCh = getchar();
				if (DummyCh != 10) {
					Prolog.OutputFile = fopen(DataFileName, "w");
					if (!Prolog.OutputFile) {
						printf("Can't open file\n");
						OpenFlag = false;
					}
					else {
						OpenFlag = true;
					}
				}
				else {
					OpenFlag = false;
				}
			}
			else {
				Prolog.OutputFile = fopen(DataFileName, "w");
				if (!Prolog.OutputFile) {
					printf("Can't open file\n");
					OpenFlag = false;
				}
				else {
					OpenFlag = true;
				}
			}
		} while (!OpenFlag);
	}

	while (true) {
		MarkNodeStack = Prolog.NodeStackFree;

		for (i = Prolog.NodeStackFree; i < NodeStackSize; i++)
			Prolog.NodeStack[i].Name = 999999;

		printf("Enter your goal (remember the .)\n\n");
		
		Goal = Prolog.MakeGoal();

		if (Goal) {
			printf("\n");

			Solution = false;
			Prolog.CountUni = 0;
			Prolog.CountGoal = 0;
			Prolog.CountRecur = 0;
			for (i = 0; i < EnvSize; i++)
				Prolog.EnvTable[i].Free = 0;

			CpuStart = time(NULL);
			DummyCutLevel = Prolog.Solve(Goal, 0, 1, Solution);
			CpuEnd = time(NULL);

			if (Solution)
				printf("\nYes\n");
			else
				printf("\nNo\n");
			printf("\n");

			i = MarkNodeStack;
			while (Prolog.NodeStack[i].Name != 999999)
				i++;

			printf("Execution time (sec):       %10.0f\n", difftime(CpuEnd, CpuStart));
			printf("Stack used:                 %10d\n",i - MarkNodeStack);
			printf("Number of calls to Unify:   %10d\n", Prolog.CountUni);
			printf("Number of calls to Solve:   %10d\n", Prolog.CountGoal);
			printf("Max level of recursion:     %10d\n", Prolog.CountRecur);
			printf("\n");
			fflush(Prolog.OutputFile);
			Prolog.Collect(MarkNodeStack);
		}
	}
	}
	catch (int Error) {
		if (Error == SymTabError)
			printf("Symbol table overflow\n");
		if (Error == StackError)
			printf("Stack overflow\n");
		if (Error == EnvError)
			printf("Env stack overflow\n");
	}
}
