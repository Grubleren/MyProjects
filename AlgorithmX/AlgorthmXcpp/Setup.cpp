// AlgorthmXcpp.nhcpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include"string.h"
#include"stdio.h"
#include "stdlib.h"
#include "Setup.h"

pNode* nodes;
int pn;
pNode* columns;
pNode* rows;
int nRow;
int nCol;
struct Node hd;
pNode head = &hd;
int resultIndex;
int* result;

bool NodeExists(pNode hr, int row, int col)
{
	if (hr->r == NULL)
		return false;

	pNode p = hr->r;
	if (p->nx == col)
		return true;

	while (p->r != hr->r)
	{
		if (p->r->nx == col)
			return true;
		p = p->r;
	}
	return false;
}

void InsertNodeInRow(pNode hr, pNode hc, pNode node)
{
	if (hr->r == NULL)
	{
		node->r = node;
		node->l = node;
		hr->r = node;
	}
	else
	{
		pNode n = hr->r->l;
		node->r = hr->r;
		node->l = n;
		hr->r->l = node;
		n->r = node;
	}
}

void InsertNodeInCol(pNode hr, pNode hc, pNode node)
{
	if (hc->d == NULL)
	{
		node->d = hc;
		node->u = hc;
		hc->d = node;
		hc->u = node;
	}
	else
	{
		pNode n = hc->u;
		node->d = hc;
		node->u = n;
		hc->u = node;
		n->d = node;
	}
}

pNode NewNode()
{
	pNode p = nodes[pn];
	memset(p, 0, sizeof(Node));
	pn++;
	
	return p;
}

DLLEXPORT void DLLCALL InsertNode(int row, int col)
{
	pNode hr = rows[row];
	pNode hc = columns[col];

	//if (NodeExists(hr, row, col))
	//	return;

	pNode node = NewNode();
	node->ny = row;
	node->nx = col;
	node->nhr = hr;
	node->nhc = hc;

	InsertNodeInRow(hr, hc, node);
	InsertNodeInCol(hr, hc, node);
}

DLLEXPORT void DLLCALL CreateHeaders()
{
	head->ny = -1;
	head->nx = -1;
	head->name = "Head";
	resultIndex = 0;

	pNode n = head;
	pn = 0;
	for (int i = 0; i < nCol; i++)
	{
		pNode p = NewNode();
		columns[i] = p;
		p->ny = -1;
		p->nx = i;
		p->nhc = p;
		p->l = n;
		n->r = p;
		n = p;
	}
	n->r = head;
	head->l = n;

	n = head;

	for (int i = 0; i < nRow; i++)
	{
		pNode p = NewNode();
		rows[i] = p;
		p->l = NULL;
		p->r = NULL;
		p->ny = i;
		p->nx = -1;
		n->d = p;
		n = p;
	}
}

DLLEXPORT void DLLCALL CreateNodePool(int nRows, int nCols)
{
	nRow = nRows;
	nCol = nCols;

	rows = (pNode*)malloc(sizeof(pNode) * nRow);
	columns = (pNode*)malloc(sizeof(pNode) * nCol);
	nodes = (pNode*)malloc(sizeof(pNode) * nRow * nCol);

	for (int i = 0; i < nRow * nCol; i++)
	{
		pNode p = (pNode)malloc(sizeof(Node));
		nodes[i] = p;
	}
	pn = 0;
}

