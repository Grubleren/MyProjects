#include "stdio.h"

void main() {
	int s,e,n,d,m,o,r,y;
	int r1,r2,r3,r4;
	int e1,n1,o1;
	bool found;
	enum st {ds, es, ns, rs, os, ss, ms} state;
	char start;
	int i;
	
	printf("Press Enter\n");
	scanf(&start);
	printf("Running...\n\n");
	for (i = 0; i < 1000; i++) {
		d = -1;
		state = ds;
		found = false;
		while (!found) {
			switch (state) {
			case ds:
				d++;
				e = -1;
				state = es;
				break;
			case es:
				e++;
				if (e > 9) {
					state = ds;
					break;
				}
				if (e == d) {
					state = es;
					break;
				}
				y = (d + e) % 10;
				r1 = (d + e) / 10;
				if ((y == d) || (y == e)) {
					state = es;
					break;
				}
				n = -1;
				state = ns;
				break;
			case ns:
				n++;
				if (n > 9) {
					state = es;
					break;
				}
				if ((n == d) || (n == e) || (n == y)) {
					state = ns;
					break;
				}
				r = -1;
				state = rs;
				break;
			case rs:
				r++;
				if (r > 9) {
					state = ns;
					break;
				}
				if ((r == d) || (r == e) || (r == y) || (r == n)) {
					state = rs;
					break;
				}
				e1 = (r1 + n + r) % 10;
				r2 = (r1 + n + r) / 10;
				if (!(e1 == e)) { 
					state = rs;
					break;
				}
				o = -1;
				state = os;
				break;
			case os:
				o++;
				if (o > 9) {
					state = rs;
					break;
				}
				if ((o == d) || (o == e) || (o == y) || (o == n) || (o == r)) {
					state = os;
					break;
				}
				n1 = (r2 + e + o) % 10;
				r3 = (r2 + e + o) / 10;
				if (!(n1 == n)) {
					state = os;
					break;
				}
				s = -1;
				state = ss;
				break;
			case ss:
				s++;
				if (s > 9) {
					state = os;
					break;
				}
				if ((s == d) || (s == e) || (s == y) || (s == n) || (s == r) || (s == o)) {
	  				state = ss;
					break;
				}
				if (s == 0) {
					state = ss;
					break;
				}
				m = -1;
				state = ms;
				break;
			case ms:
				m++;
				if (m > 9) {
					state = ss;
					break;
				}
				if ((m == d) || (m == e) || (m == y) || (m == n) || (m == r) || (m == o) || (m == s)) {
	  				state = ms;
				break;
				}
				o1 = (r3 + s + m) % 10;
				r4 = (r3 + s + m) / 10;
				if (!(o1 == o) || !(r4 == m)) {
					state = ms;
					break;
				}
				if (m == 0) {
					state = ms;
					break;
				}
				found = true;
				break;
			}
		}
	}
	printf("SEND MORE MONEY\n");
	printf("%d%d%d%d %d%d%d%d %d%d%d%d%d\n",s,e,n,d,m,o,r,e,m,o,n,e,y);
}


