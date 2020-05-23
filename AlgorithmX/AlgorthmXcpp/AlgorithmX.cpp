
#include "stdafx.h"
#include"string.h"
#include"stdio.h"
#include "stdlib.h"
#include "AlgorithmX.h"

extern pNode head;
extern int* result;
extern int resultIndex;


void Hide(pNode n, pNode h)
{
	if (n == h)
		return; // There are no more nodes in the row to hide

	n->u->d = n->d; // Exclude the node vertically
	n->d->u = n->u;

	Hide(n->r, h); // Hide the rest of the row
}

void Cover(pNode n, pNode h)
{
	if (n == h)
		return; // Threre are no more rows to hide

	if (n != n->nhc) // Skip the head row if we wrap around. We may very well not start at the top
		Hide(n->r, n); // Hide row

	Cover(n->d, h); // Cover the rest of the column
}

void CoverRowColumns(pNode n, pNode h)
{
	if (n == h)
		return; // We have reached the end of the row

	n->nhc->r->l = n->nhc->l; // Exclude head horizontally
	n->nhc->l->r = n->nhc->r;

	Cover(n->nhc->d, n->nhc); // Cover the rest of the rows i the column. Start from the top, the node (n) is already hidden and cannot be used to terminate

	CoverRowColumns(n->r, h); // Cover the rest of the row
}

void UnHide(pNode n, pNode h) // Unhide nodes on the way back
{
	if (n == h)
		return;

	UnHide(n->r, h);

	n->u->d = n;
	n->d->u = n;

}

void UnCover(pNode n, pNode h) // Unhide rows on the way back
{
	if (n == h)
		return;

	UnCover(n->d, h);

	if (n != n->nhc)
		UnHide(n->r, n);
}

void UnCoverRowColumns(pNode n, pNode h) // UnCover columns on the way back
{
	if (n == h)
		return;

	UnCoverRowColumns(n->r, h);

	UnCover(n->nhc->d, n->nhc);

	n->nhc->r->l = n->nhc;
	n->nhc->l->r = n->nhc;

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

DLLEXPORT bool DLLCALL Search(pNode n)
{
	pNode h = n->nhc;

	if (n == h)
		return false; //  There are no more rows to search and we could not find a solution in the column

	result[resultIndex] = n->ny;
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

		//result.Remove(n.ny);

		//if (callBack != null)
		//    callBack(n.ny, false);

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
	result[resultIndex] = 0;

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
