#ifndef __ALGX__
#define __ALGX__

typedef struct Node
{
	struct Node* u;
	struct Node* d;
	struct Node* r;
	struct Node* l;
	struct Node* c;
	char* name;
	int x;
	int y;
}*pNode;

#define DLLEXPORT __declspec(dllexport)
#define DLLCALL __cdecl


#ifdef __cplusplus
extern "C" {
#endif

DLLEXPORT void DLLCALL Init(pNode tableau1, int l0, int l1);
DLLEXPORT bool DLLCALL Search(int* result);

#ifdef __cplusplus
}
#endif
#endif