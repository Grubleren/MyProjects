
#include <stdio.h>
#include <tchar.h>
#include <string.h>
#include <time.h>
#include <stdlib.h>

static char** tokens;

int containsT(char* c)
{
	while (*c != 0)
	{
		if (*c == 'T')
			return 1;
		c++;
	}
	return 0;
}
int containsHyphen(char* c)
{
	while (*c != 0)
	{
		if (*c == '-')
			return 1;
		c++;
	}
	return 0;
}

int val(char* c, int len)
{
	char* s = c;

	if (*c == '+' || *c == '-')
	{
		s++;
		len--;
	}

	int exp = 1;
	int res = 0;
	for (int i = 0; i < len; i++)
	{
		res += ((int)s[len - i - 1] - 48) * exp;
		exp *= 10;
	}
	if (*c == '-')
		res = -res;
	return res;
}

int valYear(char* c, int len)
{
	int year = 0;
	if (len == 3)
		year = val((c + 1), 2);
	else
		year = val(c, len);

	if (len == 2 || len == 3)
	{
		year += year < 70 ? 2000 : 1900;
	}
	return year;
}

int nBlank(char* c)
{
	char* s = c;
	int i = 0;
	while (s[i] == ' '&&s[i]!=0)
		i++;

	return i;
}
int isNum(char c)
{
	return c >= 48 && c < 58;
}

int isNumeric(char*c)
{
	while (isNum(*c) && *c != 0)
	{
		c++;
	}
	return (*c == 0);
}

int nNumeric(char* c)
{
	char* s = c;
	int i = 0;
	while (isNum(s[i])&&s[i]!=0)
		i++;

	return i;
}

int nNonBlank(char* c)
{
	char* s = c;
	int i = 0;
	while ((s[i] >32 && s[i] < 127) && s[i] != 0)
		i++;

	return i;
}

void cleanForNonAscii(char* c)
{
	int i = 0;
	while (c[i] != 0)
	{
		if (c[i] < 32 || c[i]>126)
			c[i] = ' ';
		i++;
	}
}

int toMonth(char* c)
{
	char c1 = c[3];
	c[3] = 0;
	int month = 0;

	if (strcmp(c, "Jan") == 0)
		month = 1;
	else if (strcmp(c, "Feb") == 0)
		month = 2;
	else if (strcmp(c, "Mar") == 0)
		month = 3;
	else if (strcmp(c, "Apr") == 0)
		month = 4;
	else if (strcmp(c, "May") == 0)
		month = 5;
	else if (strcmp(c, "Jun") == 0)
		month = 6;
	else if (strcmp(c, "Jul") == 0)
		month = 7;
	else if (strcmp(c, "Aug") == 0)
		month = 8;
	else if (strcmp(c, "Sep") == 0)
		month = 9;
	else if (strcmp(c, "Oct") == 0)
		month = 10;
	else if (strcmp(c, "Nov") == 0)
		month = 11;
	else if (strcmp(c, "Dec") == 0)
		month = 12;

	c[3] = c1;

	return month;
}

int startWithYear(char* c)
{
	return strlen(c) > 4 && isNum(c[0]) && isNum(c[1]) && isNum(c[2]) && isNum(c[3]);

}

int isYear(char*c)
{
	return (((strlen(c) == 4 && isNumeric(c) && val(c, 4)>1900 && val(c, 4)<2100) || (strlen(c) == 3 && c[0] == '\'' && isNumeric(c + 1))));
}

int toWeekDay(char* c)
{
	char c1 = c[3];
	c[3] = 0;
	int day = 0;

	if (strcmp(c, "Mon") == 0)
		day = 1;
	else if (strcmp(c, "Tue") == 0)
		day = 2;
	else if (strcmp(c, "Wed") == 0)
		day = 3;
	else if (strcmp(c, "Thu") == 0)
		day = 4;
	else if (strcmp(c, "Fri") == 0)
		day = 5;
	else if (strcmp(c, "Sat") == 0)
		day = 6;
	else if (strcmp(c, "Sun") == 0)
		day = 7;

	c[3] = c1;
	return day;
}


void cp2Token(char* token, char* s, int len)
{
	for (int i = 0; i < len; i++)
		token[i] = s[i];
	token[len] = 0;
}

int tokenType(char*c)
{
	if (isYear(c))
			return 1;

	if (startWithYear(c)&&((isNumeric(c) && strlen(c) > 10) || !isNumeric(c)))
		return 2;

 	if (strlen(c) == 8 && c[2] == '/' && c[5] == '/')
			return 3;

	if (strlen(c) <=10 && strlen(c) > 0&& isNumeric(c))
		return 4;

	if (strlen(c) == 3 && toWeekDay(c))
		return 5;

	if (strlen(c) == 4 && toWeekDay(c) && c[3]==',')
		return 6;

	if (toMonth(c))
		return 7;

	int len = nNumeric(c);
	if (strlen(c)>=3 && isNum(c[0]) && c[len] == 't'&&c[len + 1] == 'h')
		return 8;

	if (strlen(c) == 8 && c[2] == '-' && c[5] == '-')
		return 9;

	return 0;
}
void setTime(int nToken, int token, char** tokens, int* year, int* month, int* day, int* hour, int* minute, int* second)
{
	char* s = *(tokens + token);
	*hour = val(&s[0], 2);
	*minute = val(&s[3], 2);
	*second = val(&s[6], 2);

	if (token + 1 >= nToken)
		return;

	s = *(tokens + token + 1);
	int index = 0;
	if (strcmp(s, "PM") == 0 || strcmp(s, "AM") == 0)
	{
		if (strcmp(s, "PM") == 0)
		{
			*hour += 12;
			if (*hour == 24)
				*hour -= 12;
		}

		if (strcmp(s, "AM") == 0 && *hour == 12)
		{
			*hour -= 12;
		}
		index++;
	}

	if (token + 1 +index >= nToken)
		return;

	s = *(tokens + token + index+1);

	int nLen = nNumeric(s + 1);
	int len = strlen(s);

	if (s[0] == '+' || s[0] == '-' )
	{
		int tzh = val(&s[0], 1+nLen);
		int tzm = val(&s[1+nLen+1], len-1-nLen-1);
		*hour -= tzh;
		*minute -= tzm;
		if (*minute >= 60)
		{
			*minute -= 60;
			*hour += 1;
		}
		if (*minute < 0)
		{
			*minute += 60;
			*hour -= 1;
		}
		if (*hour >= 24)
		{
			*hour -= 24;
			*day += 1;
		}
		if (*hour < 0)
		{
			*hour += 24;
			*day -= 1;
		}
		if (*day == 0)
		{
			if (*month - 1 == 0 || *month - 1 == 1 || *month - 1 == 3 || *month - 1 == 5 || *month - 1 == 7 || *month - 1 == 8 || *month - 1 == 10 )
				*day = 31;
			else if (*month - 1 == 2)
			{
				if ((*year % 4 )== 0)
					*day = 29;
				else
					*day = 28;
			}
			else
				*day = 30;
			*month -= 1;
			if (*month == 0)
				*month = 12;
			if (*month == 12)
			{
				(*year)--;
			}
		}
	}
}

void setTimeWithSeparator(char* c, int*hour, int*minute, int* second)
{
	*hour = val(c, 2);
	*minute = val(&c[3], 2);
	*second = val(&c[6], 2);
}

void setTime1(char* c, int*hour, int*minute, int* second)
{
	*hour = val(c, 2);
	*minute = val(&c[2], 2);
	*second = val(&c[4], 2);
}

void setDayMonth(int digi, int year, int* day, int* month)
{
	int m[12];
	m[0] = 31;
	m[1] = 28;
	m[2] = 31;
	m[3] = 30;
	m[4] = 31;
	m[5] = 30;
	m[6] = 31;
	m[7] = 31;
	m[8] = 30;
	m[9] = 31;
	m[10] = 30;
	m[11] = 31;

	int l = year % 4;
	m[1] = l != 0 ? 28 : 29;

	int sum = 0;
	*month = 0;
	while (sum < digi)
	{
		sum += m[*month];
		(*month)++;
	}
	*day = digi - (sum - m[*month - 1]);
}
int CheckSolution(int found, int year, int  month, int day, int hour, int minute, int second)
{
	if (!found)
		return 0;

	if (year < 1900 || year > 2100)
		return 0;

	if (month < 1 || month >12)
		return 0;

	if (day < 1 || day>31)
		return 0;

	if (hour < 0 || hour >23)
		return 0;

	if (minute < 0 || minute>59)
		return 0;

	if (second < 0 || second>59)
		return 0;

	return 1;
}

int Parse(char*c, char*s1)
{
	int year = 0;
	int month = 0;
	int day = 0;
	int hour = 0;
	int minute = 0;
	int second = 0;
	int i;
	cleanForNonAscii(c);
	int cLen = strlen(c);
	c[cLen - 1] = 0;
	cLen = strlen(c);
	char*s = c + nBlank(c);
	int sLen = strlen(s);
	i = 0;
	int nToken = 0;
	int blank = 0;
	int found = 0;

	do
	{
		int j = nNonBlank(s);
		cp2Token(tokens[nToken], s, j);
		nToken++;
		s += j;
		blank = nBlank(s);
		s += blank;
		i += j + blank;
	} while (i < sLen);

	int firstToken = -1;

	while (firstToken < nToken)
	{
		firstToken++;
		found = 0;

		if (!tokenType(tokens[firstToken]))
			continue;

		switch (tokenType(tokens[firstToken]))
		{
		case 1: // year in one token
			s = tokens[firstToken];
			i = 0;
			year = valYear(&s[i], strlen(s));

			if (tokens[firstToken + 1][0] == 'd')
			{
				int digi = val(tokens[firstToken + 2], strlen(tokens[firstToken + 2]));
				setDayMonth(digi, year, &day, &month);
				setTime(nToken, firstToken + 3, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			}
			else
			{
				month = toMonth(tokens[firstToken + 1]);
				day = val(tokens[firstToken + 2], 2);

				setTime(nToken, firstToken + 3, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			}
			found = 1;
			break;
		case 2:
			s = tokens[firstToken];
			i = 0;
			year = valYear(&s[i], 4);

			if (containsT(s))
			{
				if (containsHyphen(c))
				{
					month = val(&s[5], 2);
					day = val(&s[8], 2);

					setTimeWithSeparator(&s[11], &hour, &minute, &second);
				}
				else
				{
					month = val(&s[4], 2);
					day = val(&s[6], 2);

					setTime1(&s[9], &hour, &minute, &second);
				}
			}
			else if (strlen(s) == 14)
			{
				month = val(&s[4], 2);
				day = val(&s[6], 2);

				setTime1(&s[8], &hour, &minute, &second);
			}
			else
			{
				if (containsHyphen(c))
				{
					month = val(&s[5], 2);
					day = val(&s[8], 2);

					setTime(nToken, firstToken + 1, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
				}
				else
				{
					month = toMonth(tokens[firstToken + 1]);
					day = val(tokens[firstToken + 2], 2);

					setTime(nToken, firstToken + 3, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
				}
			}
			found = 1;
			break;
		case 3: // 09/09/09
			s = tokens[firstToken];
			i = 0;

			month = val(&s[i], 2);
			i += 3;
			day = val(&s[i], 2);
			i += 3;
			year = valYear(&s[i], 2);

			setTime(nToken, firstToken + 1, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			found = 1;
			break;
		case 4: // 1 token med rent tal
		{
			s = tokens[firstToken];
			i = 0;

			time_t time = val(&s[i], strlen(s));
			struct tm ts = *localtime(&time);

			year = ts.tm_year + 1900;
			month = ts.tm_mon + 1;
			day = ts.tm_mday;
			hour = ts.tm_hour;
			minute = ts.tm_min;
			second = ts.tm_sec;
			found = 1;
		}
		break;
		case 5: // starter med ugedag som char
			s = tokens[firstToken];
			i = 0;

			month = toMonth(tokens[firstToken + 1]);
			day = val(tokens[firstToken + 2], 2);
			year = valYear(tokens[nToken - 1], strlen(tokens[nToken - 1]));
			setTime(nToken, firstToken + 3, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			found = 1;
			break;
		case 6: // starter med ugedag som char med komma
			s = tokens[firstToken];
			i = 0;

			day = val(tokens[firstToken + 1], 2);
			month = toMonth(tokens[firstToken + 2]);
			year = valYear(tokens[firstToken + 3], strlen(tokens[firstToken + 3]));
			setTime(nToken, firstToken + 4, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			found = 1;
			break;
		case 7: // starter med måned som char
			s = tokens[firstToken];
			i = 0;

			month = toMonth(s);
			day = val(tokens[firstToken + 1], 2);
			year = valYear(tokens[firstToken + 2], strlen(tokens[firstToken + 2]));
			setTime(nToken, firstToken + 3, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			found = 1;
			break;
		case 8: // starter med 234th
		{
			s = tokens[firstToken];
			i = 0;

			int len = nNumeric(s);
			int digi = val(s, len);
			if (tokens[firstToken + 2][0] == 'o')
			{
				year = valYear(tokens[firstToken + 3], strlen(tokens[firstToken + 3]));
				setDayMonth(digi, year, &day, &month);
				setTime(nToken, firstToken + 4, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			}
			else
			{
				day = digi;
				month = toMonth(tokens[firstToken + 2]);
				year = valYear(tokens[firstToken + 3], strlen(tokens[firstToken + 3]));
				setTime(nToken, firstToken + 4, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			}
		}
		found = 1;
		break;
		case 9: // 23-09-15
			s = tokens[firstToken];
			i = 0;

			year = valYear(&s[i], 2);
			i += 3;
			month = val(&s[i], 2);
			i += 3;
			day = val(&s[i], 2);

			setTime(nToken, firstToken + 1, (char**)tokens, &year, &month, &day, &hour, &minute, &second);
			found = 1;
			break;
		}
		if (CheckSolution(found, year, month, day, hour, minute, second))
			break;

	}
	sprintf(s1, "%4d-%02d-%02d %02d:%02d:%02d UTC\n", year, month, day, hour, minute, second);


	return found;

}


int _tmain(int argc, _TCHAR* argv[])
{
	const int sLen = 200;
	char s[sLen];
	char s1[sLen];
	FILE*fp;

	tokens = (char**)malloc(4*10);
	for (int i = 0; i < 50; i++)
	{
		tokens[i] = (char*)malloc(50);
	}

	fp = fopen("c:/users/jhee/fe-jul-2019/itsadate-dates.txt", "r");

	int j = 0;
	int count = 0;
	while (j < 130)
	{
		fgets(s, sLen, fp);

		bool found = Parse(s, s1);

		if (found)
		{
			printf("%s", s1);
			count++;
		}
		else
			printf("NOT FOUND\n");

		s1[0] = 0;
		j++;
	}

		return 0;
}
