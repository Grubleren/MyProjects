#ifndef __ALGXSETUP__
#define __ALGXSETUP__

typedef struct Node
{
	struct Node* u;
	struct Node* d;
	struct Node* r;
	struct Node* l;
	struct Node* nhr;
	struct Node* nhc;
	char* name;
	int ny;
	int nx;
}*pNode;

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl


#ifdef __cplusplus
extern "C" {
#endif

	DLLEXPORT void DLLCALL CreateNodePool(int nRow, int nCol);
	DLLEXPORT void DLLCALL CreateHeaders();
	DLLEXPORT void DLLCALL InsertNode(int row, int col);
#ifdef __cplusplus
}
#endif
#endif