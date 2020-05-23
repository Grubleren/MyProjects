// AlgorthmXcpp.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include"string.h"
#include"stdio.h"
#include "stdlib.h"
#include "AlgorithmXcpp.h"

struct Node hd;
pNode head =&hd;
pNode tableau;
pNode* headerRow;
int resultIndex = 0;
int* result;

void Hide(pNode n, pNode h)
{
	if (n == h)
		return; // There are no more nodes in the row to hide

	// Console.WriteLine("\t\t\t\t\t\tHide node\t\t{0}\t{1}", n.x, n.y);

	n->u->d = n->d; // Exclude the node vertically
	n->d->u = n->u;

	Hide(n->r, h); // Hide the rest of the row
}

void Cover(pNode n, pNode h)
{
	if (n == h)
		return; // Threre are no more rows to hide

	if (n != n->c) // Skip the head row if we wrap around. We may very well not start at the top
		Hide(n->r, n); // Hide row

	Cover(n->d, h); // Cover the rest of the column
}

void CoverRowColumns(pNode n, pNode h)
{
	if (n == h)
		return; // We have reached the end of the row

	// Console.WriteLine("Covercolumn\t{0}", n.c.name);

	n->c->r->l = n->c->l; // Exclude head horizontally
	n->c->l->r = n->c->r;

	Cover(n->c->d, n->c); // Cover the rest of the rows i the column. Start from the top, the node (n) is already hidden and cannot be used to terminate

	CoverRowColumns(n->r, h); // Cover the rest of the row
}

void UnHide(pNode n, pNode h) // Unhide nodes on the way back
{
	if (n == h)
		return;

	UnHide(n->r, h);

	n->u->d = n;
	n->d->u = n;

	// Console.WriteLine("\t\t\t\t\t\tUn hide node\t{0}\t{1}", n.x, n.y);

}

void UnCover(pNode n, pNode h) // Unhide rows on the way back
{
	if (n == h)
		return;

	UnCover(n->d, h);

	if (n != n->c)
		UnHide(n->r, n);
}

void UnCoverRowColumns(pNode n, pNode h) // UnCover columns on the way back
{
	if (n == h)
		return;

	UnCoverRowColumns(n->r, h);

	UnCover(n->c->d, n->c);

	n->c->r->l = n->c;
	n->c->l->r = n->c;

	// Console.WriteLine("Un cover column\t{0}", n.c.name);

}

int CountCol(pNode n, pNode h)
{
	if (n == h)
		return 0;

	return CountCol(n->d, h) + 1;
}

void MinCountHeadRow(pNode h, int *min, pNode* minNode) // Find the column with the minimum number of rows
{
	if (h == head)
		return;

	if (h->d == h)
	{
		*min = 0;
		*minNode = h;
		return;
	}
	else
	{
		int count = CountCol(h->d, h);

		if (count < *min)
		{
			*min = count;
			*minNode = h;
		}
		MinCountHeadRow(h->r, min, minNode);
	}

}


void SetCRowLinks(int l1)
{
	pNode p = headerRow[0];
	p->c = p;
	pNode b = p;
	for (int i = 1; i < l1; i++)
	{
		pNode n = headerRow[i];
		n->c = n;
		n->l = p;
		p->r = n;
		p = n;
	}
	b->l = p;
	p->r = b;

	head->r = headerRow[0];
	head->l = headerRow[0]->l;
	head->d = head;
	head->u = head;
	head->c = head;
	headerRow[0]->l->r = head;
	headerRow[0]->l = head;
}

void SetCLinks(int column, pNode h, int l0, int l1)
{
	pNode p = h;

	for (int i = 0; i < l0; i++)
	{
		pNode n = &tableau[i*l1 + column];
		if (n->x != -1 && n->y!=-1)
		{
			n->u = p;
			p->d = n;
			n->c = h;
			p = n;
		}
	}
	h->u = p;
	p->d = h;
}

void SetAllCLinks(int l0, int l1)
{
	pNode n;
	for (int i = 0; i < l1; i++)
	{
		n = headerRow[i];

		SetCLinks(i, n, l0, l1);
	}

}

pNode FindFirstRNode(int row, int l0, int l1)
{
	for (int i = 0; i < l1; i++)
	{
		pNode n = &tableau[row*l1+ i];
		if (n->x != -1 && n->y != -1)
			return n;
	}

	pNode xx = (pNode)malloc(sizeof(Node));
	xx->x = row;
	xx->y = 0;
	return xx;
}

void SetRLinks(int row, pNode h, int l0, int l1)
{
	pNode p = h;

	for (int i = 0; i < l1; i++)
	{
		pNode n = &tableau[row*l1 +i];
		if (n != h && (n->x != -1 && n->y != -1))
		{
			n->l = p;
			p->r = n;
			p = n;
		}
		h->l = p;
		p->r = h;
	}
}
void SetAllRLinks(int l0, int l1)
{
	for (int i = 0; i < l0; i++)
	{
		pNode n;
		n = FindFirstRNode(i, l0, l1);

		SetRLinks(i, n,l0,l1);
	}

}


void Init(pNode tableau1, int l0, int l1)
{
	tableau = tableau1;
	head->x = -1;
	head->y = -1;
	head->name = "Head";
	headerRow = (pNode*)malloc(4*l1);
	for (int i = 0; i < l1; i++)
	{
		headerRow[i] = (pNode)malloc(sizeof(Node));
		headerRow[i]->x = -1;
		headerRow[i]->y = i;
		char*xx=(char*)malloc(20);
		sprintf(xx, "%d", i);
		headerRow[i]->name = xx;
	}

	SetCRowLinks(l1);
	SetAllCLinks(l0, l1);
	SetAllRLinks(l0, l1);
}

bool Search(pNode n)
{
	pNode h = n->c;

	if (n == h)
		return false; //  There are no more rows to search and we could not find a solution in the column

	// Console.WriteLine("Add row\t\t\t{0}", n.x);
	// Console.WriteLine("Cover column\t{0}", h.name);

	result[resultIndex]=n->x;
	resultIndex++;

	h->r->l = h->l; // Exclude head horizontally
	h->l->r = h->r;

	Hide(n->r, n); // Hide the row

	Cover(n->d, n); // Hide the rest of the rows in the column

	CoverRowColumns(n->r, n); // Cover the rest of the row and do it right

	if (head->r == head)
	{
		// Insert for all solutions
		// Backtrack
		//UnCoverRowColumns(n->r, n);

		//UnCover(n->d, n);

		//UnHide(n.r, n);

		//h.r.l = h;
		//h.l.r = h;

		//result.Remove(n.x);

		//if (callBack != null)
		//    callBack(n.x, false);

		//bool retval = false;

		bool retval = true;

		return retval; // Header row is empty, solution found, we are happy
	}

	int min = MAXINT32;
	pNode minNode = head;
	MinCountHeadRow(head->r, &min, &minNode); // Continue searching the column with the minimum number of rows->

	bool retVal = Search(minNode->d); // Start with the first row, so we do not wrap around

	if (retVal)
	{
		return true; // Solution found, we are still happy 
	}
	// Could not find a solution in the column, try the next row in the previous column

	// Backtrack
	UnCoverRowColumns(n->r, n);

	UnCover(n->d, n);

	UnHide(n->r, n);

	h->r->l = h;
	h->l->r = h;

	resultIndex--;
	result[resultIndex]=0;


	// Console->WriteLine("Remove row\t\t{0}", n->x);
	// Console->WriteLine("Un cover column\t{0}", h->name);

	// Try the next row
	return Search(n->d);
}

bool Search(int* result1)
{
	result = result1;
	resultIndex = 0;
	int min = MAXINT32;
	pNode minNode = head;
	MinCountHeadRow(head->r, &min, &minNode); // Start searching the column with the minimum number of rows.


	// Start with the first row, so we do not wrap around
	return Search(minNode->d); // True: solution found, we are happy, False: there is no solution. 
	// The result is found in result
}
