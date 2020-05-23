//// ConsoleApplication2.cpp : Defines the entry point for the console application.
////
//
//#include <stdio.h>
//#include <tchar.h>
//#include <string.h>
//#include <time.h>
//
//static const int sLen = 200;
//
//void findDayAndMonthFromDayInYear(int year, int digiVal, int* month, int*day)
//{
//	int m[12];
//	m[0] = 31;
//	m[1] = 28;
//	m[2] = 31;
//	m[3] = 30;
//	m[4] = 31;
//	m[5] = 30;
//	m[6] = 31;
//	m[7] = 31;
//	m[8] = 30;
//	m[9] = 31;
//	m[10] = 30;
//	m[11] = 31;
//
//	int l = year % 4;
//	m[1] = l != 0 ? 28 : 29;
//
//	int sum = 0;
//	*month = 0;
//	while (sum < digiVal)
//	{
//		sum += m[*month];
//		(*month)++;
//	}
//	*day = digiVal - (sum - m[*month - 1]);
//}
//
//int num(char c)
//{
//	return c >= 48 && c < 58;
//}
//
//int toWeekDay(char* c)
//{
//	char c1 = c[3];
//	c[3] = 0;
//	int day = 0;
//
//	if (strcmp(c, "Mon") == 0)
//		day = 1;
//	else if (strcmp(c, "Tue") == 0)
//		day = 2;
//	else if (strcmp(c, "Wed") == 0)
//		day = 3;
//	else if (strcmp(c, "Thu") == 0)
//		day = 4;
//	else if (strcmp(c, "Fri") == 0)
//		day = 5;
//	else if (strcmp(c, "Sat") == 0)
//		day = 6;
//	else if (strcmp(c, "Sun") == 0)
//		day = 7;
//
//	c[3] = c1;
//	return day;
//}
//
//int toMonth(char* c)
//{
//	char c1 = c[3];
//	c[3] = 0;
//	int month = 0;
//
//	if (strcmp(c, "Jan") == 0)
//		month = 1;
//	else if (strcmp(c, "Feb") == 0)
//		month = 2;
//	else if (strcmp(c, "Mar") == 0)
//		month = 3;
//	else if (strcmp(c, "Apr") == 0)
//		month = 4;
//	else if (strcmp(c, "May") == 0)
//		month = 5;
//	else if (strcmp(c, "Jun") == 0)
//		month = 6;
//	else if (strcmp(c, "Jul") == 0)
//		month = 7;
//	else if (strcmp(c, "Aug") == 0)
//		month = 8;
//	else if (strcmp(c, "Sep") == 0)
//		month = 9;
//	else if (strcmp(c, "Oct") == 0)
//		month = 10;
//	else if (strcmp(c, "Nov") == 0)
//		month = 11;
//	else if (strcmp(c, "Dec") == 0)
//		month = 12;
//
//	c[3] = c1;
//
//	return month;
//}
//
//int skip(char *c, int len)
//{
//	char* s = &c[len];
//	int i = 0;
//	while (s[i] != 0 && !(num(s[i]) || (toMonth(&s[i]) >= 1 && toMonth(&s[i]) <= 12)))
//	{
//		i++;
//	}
//
//	return i + len;
//}
//
//int val(char* c, int len)
//{
//	char* s = c;
//
//	if (*c == '+' || *c == '-')
//	{
//		s++;
//		len--;
//	}
//
//	int exp = 1;
//	int res = 0;
//	for (int i = 0; i < len; i++)
//	{
//		res += ((int)s[len - i - 1] - 48) * exp;
//		exp *= 10;
//	}
//	if (*c == '-')
//		res = -res;
//	return res;
//}
//
//int valYear(char* c, int len)
//{
//	int year = val(c, len);
//	if (len == 2)
//	{
//		year += year < 70 ? 2000 : 1900;
//	}
//	return year;
//}
//
//int numChar(char* c)
//{
//	char* s = c;
//	int i = 0;
//	while (s[i] != ' ' && s[i] != 10 && !(s[i] >= 48 && s[i] < 58))
//		i++;
//
//	return i;
//}
//
//int numBlank(char* c)
//{
//	char* s = c;
//	int i = 0;
//	while (s[i] == ' ')
//		i++;
//
//	return i;
//}
//
//int numLen(char* c)
//{
//	char* s = c;
//	int i = 0;
//	while (num(s[i]))
//		i++;
//
//	return i;
//}
//
//int Parse(char* c, char* s1)
//{
//	int year = 0;
//	int month = 0;
//	int day = 0;
//	int hour = 0;
//	int minute = 0;
//	int second = 0;
//	int time = 0;
//	int zone = 0;
//	int state = 0;
//	int i = 0;
//	int resetIndex = 0;
//	int found = 0;
//	char* s;
//	int len = 0;
//
//	s = c + numBlank(c);
//	int stringLen = strlen(s);
//
//	while (i < sLen && s[i] != 10)
//	{
//		len = numLen(&s[i]);
//		switch (state)
//		{
//		case 0:
//			if ((toWeekDay(&s[i]))) // just skip it
//			{
//				i += 3;
//				if (s[i] == ' ')
//				{
//					i += numBlank(&s[i]);
//					state = 21; // look for month, year at the end
//				}
//				else
//				{
//					i += numChar(&s[i]);
//					i += numBlank(&s[i]);
//					state = 0; // start again
//				}
//			}
//			else if ((month = toMonth(&s[i]))) // start with a month as char
//			{
//				resetIndex = i + 1;
//				i += numChar(&s[i]);
//				i += numBlank(&s[i]);
//				state = 22; // looking for day followed by year
//			}
//			else if (s[i] == '\'') // start of short year
//			{
//				i++;
//				int ly = numLen(&s[i]);
//				year = valYear(&s[i], ly);
//				resetIndex = i + 1;
//				i += ly;
//				i += numBlank(&s[i]);
//				state = 23; // looking for month as char followed by day;
//			}
//			else
//			{
//				if (len == 4) // start of long year
//				{
//					year = valYear(&s[i], len);
//					resetIndex = i + 1;
//					i += len;
//					i += numBlank(&s[i]);
//					if (s[i] != 'd')
//					{
//						state = 23; // look for month as num or char followed by day
//					}
//					else
//					{
//						i += numChar(&s[i]);
//						i += numBlank(&s[i]);
//						int ld = numLen(&s[i]);
//						if (ld > 0)
//						{
//							int digiVal = val(&s[i], ld);
//							findDayAndMonthFromDayInYear(year, digiVal, &month, &day);
//							i += ld;
//							i += numBlank(&s[i]);
//							state = 30;
//						}
//					}
//				}
//				else if (len == 14) // yyyymmddhhmmss in one go 
//				{
//					year = val(&s[i], 4);
//					i += 4;
//					month = val(&s[i], 2);
//					i += 2;
//					day = val(&s[i], 2);
//					i += 2;
//					hour = val(&s[i], 2);
//					i += 2;
//					minute = val(&s[i], 2);
//					i += 2;
//					second = val(&s[i], 2);
//
//					state = 10; // found datetime
//				}
//				else if (len == 8 && s[i + 8] == 'T') // yyyymmddThhmmss
//				{
//					year = val(&s[i], 4);
//					i += 4;
//					month = val(&s[i], 2);
//					i += 2;
//					day = val(&s[i], 2);
//					i += 2 + 1; // contains a T
//					hour = val(&s[i], 2);
//					i += 2;
//					minute = val(&s[i], 2);
//					i += 2;
//					second = val(&s[i], 2);
//
//					state = 10; // found datetime
//				}
//				else if (len == 8 || len == 9 || len == 10) // unix time
//				{
//					time_t time = val(&s[i], len);
//					struct tm ts = *localtime(&time);
//
//					year = ts.tm_year + 1900;
//					month = ts.tm_mon + 1;
//					day = ts.tm_mday;
//					hour = ts.tm_hour;
//					minute = ts.tm_min;
//					second = ts.tm_sec;
//
//					state = 10; // found datetime
//				}
//				else if (len > 0)
//				{
//					resetIndex = i + 1;
//					if (s[i + len + 3] == 'd')  // start with n'th day of year
//					{
//						resetIndex = i + 1;
//						int  digiVal = val(&s[i], len);
//						i += len + 10;
//						if (s[i] == '\'')
//							i++;
//						int ly = numLen(&s[i]);
//						year = valYear(&s[i], ly);
//
//						findDayAndMonthFromDayInYear(year, digiVal, &month, &day);
//						i += ly;
//						i += numBlank(&s[i]);
//						state = 30; // looking for time
//					}
//					else if (s[i + len] == '-' || s[i + len] == '/') // date containing separator
//					{
//						if (len == 2) // mm-dd-yy
//						{
//
//							month = val(&s[i], len);
//							i += len + 1;
//							day = val(&s[i], 2);
//							i += 2 + 1;
//							year = valYear(&s[i], 2);
//							if (month >= 1 & month <= 12 && day >= 1 && day <= 31 && year >= 1950 & year < 2100)
//							{
//								i += 2 + 1;
//								state = 30;// look for time
//							}
//							else
//							{
//								i = resetIndex;
//								state = 0;
//							}
//						}
//						else if (len == 4) // yyyy-mm-dd
//						{
//							year = valYear(&s[i], len);
//							i += len + 1;
//							month = val(&s[i], 2);
//							i += 2 + 1;
//							day = val(&s[i], 2);
//							i += 2 + 1;
//							state = 30; // looking for time
//						}
//						else
//						{
//							i++;
//							state = 0;
//						}
//					}
//					else if (s[i + len] == 't')
//					{
//						day = val(&s[i], len);  // start with nth day of month
//						i += len;
//						i += numChar(&s[i]);
//						i += numBlank(&s[i]);
//						i += numChar(&s[i]);
//						i += numBlank(&s[i]);
//						month = toMonth(&s[i]);
//						if (month != 0)
//						{
//							i += numChar(&s[i]);
//							i += numBlank(&s[i]);
//							state = 24; // looking for year
//						}
//						else
//						{
//							i=resetIndex;
//							state = 0; // look again
//						}
//					}
//					else if (len == 2) // found day
//					{
//						day = val(&s[i], len);
//
//						i += len;
//						i += numBlank(&s[i]);
//
//						if ((month = toMonth(&s[i])))
//						{
//							i += numChar(&s[i]);
//							i += numBlank(&s[i]);
//							state = 24;
//						}
//						else
//						{
//							i++;
//							state = 0;
//						}
//					}
//					else
//					{
//						i++;
//						state = 0;
//					}
//				}
//				else
//				{
//					i++;
//					state = 0; // look again
//				}
//			}
//			break;
//		case 21: // looking for month as char, year at the end
//			if (len == 0) // found month
//			{
//				if ((month = toMonth(&s[i])))
//				{
//					i += numChar(&s[i]);
//					i += numBlank(&s[i]);
//					state = 25; // look for day, year at the end
//				}
//				else
//				{
//					i = resetIndex;
//					state = 0;
//				}
//			}
//			else
//			{
//				i = resetIndex;
//				state = 0;
//			}
//			break;
//		case 22: // looking for day , year
//			if (len == 2) // found month
//			{
//				day = val(&s[i], len);
//				i += len;
//				i += numBlank(&s[i]);
//				state = 26; // look for year
//			}
//			else
//			{
//				i = resetIndex;
//				state = 0;
//			}
//			break;
//		case 23: // looking month
//			if (len == 2) // found month
//			{
//				month = val(&s[i], len);
//				i += len;
//				i += numChar(&s[i]);
//				i += numBlank(&s[i]);
//				state = 27; // looking for day
//			}
//			else
//			{
//				if ((month = toMonth(&s[i])))
//				{
//
//					i += numChar(&s[i]);
//					i += numBlank(&s[i]);
//					state = 27; // looking for day
//				}
//				else
//				{
//					i = resetIndex;
//					state = 0;
//				}
//			}
//			break;
//		case 24: // looking for year
//			if (s[i] == '\'') // found year
//				i++;
//
//			len = numLen(&s[i]);
//			year = valYear(&s[i], len);
//			i += len;
//			i += numBlank(&s[i]);
//			state = 30;
//			break;
//		case 25: // looking for day, year at the end
//			if (len == 2) // found day
//			{
//				day = val(&s[i], len);
//				i += len;
//				i += numBlank(&s[i]);
//				state = 28; // look for time, yar at end
//			}
//			else
//			{
//				i = resetIndex;
//				state = 0;
//			}
//			break;
//		case 26: // looking for year
//		{
//			if (s[i] == '\'')
//				i++;
//
//			int ly1 = numLen(&s[i]);
//			year = valYear(&s[i], ly1);
//			i += ly1;
//			i += numBlank(&s[i]);
//			state = 30; // look for time
//		}
//		break;
//		case 27: // looking day
//			if (len == 2) // found day
//			{
//				day = val(&s[i], len);
//				i += len;
//				i += numChar(&s[i]);
//				i += numBlank(&s[i]);
//				state = 30; // looking for time
//			}
//			else
//			{
//				i = resetIndex;
//				state = 0;
//			}
//			break;
//		case 28: // look for time followed by year
//			hour = val(&s[i], len);
//			i += skip(&s[i], len);
//			len = numLen(&s[i]);
//			minute = val(&s[i], len);
//			i += skip(&s[i], len);
//			len = numLen(&s[i]);
//			second = val(&s[i], len);
//			i += skip(&s[i], len);
//			len = numLen(&s[i]);
//
//			state = 29;  // look for year
//			break;
//		case 29:
//			if (len == 4) // found year at last
//			{
//				year = val(&s[i], len);
//
//				state = 10;
//			}
//			else
//			{
//				i = resetIndex;
//				state = 0;
//			}
//
//			break;
//		case 30: // look for time
//			hour = val(&s[i], 2);
//			i += 3;
//			minute = val(&s[i], 2);
//			i += 3;
//			second = val(&s[i], 2);
//			i += 3;
//			if (stringLen > i + 1)
//			{
//				char ch[3];
//				ch[0] = s[i];
//				ch[1] = s[i + 1];
//				ch[2] = 0;
//
//				if (strcmp(ch, "PM") == 0 || strcmp(ch, "AM") == 0)
//				{
//					if (strcmp(ch, "PM") == 0)
//					{
//						hour += 12;
//						if (hour == 24)
//							hour -= 12;
//					}
//
//					if (strcmp(ch, "AM") == 0 && hour == 12)
//					{
//						hour -= 12;
//					}
//
//					i += 3;
//				}
//				if (stringLen >= i + 2)
//				{
//					if (stringLen > i + 6)
//					{
//						if (s[i] == '+' || s[i] == '-' || (s[i] >= 48 && s[i] < 58))
//						{
//							int tzh = val(&s[i], 3);
//							i += 4;
//							int tzm = val(&s[i], 2);
//							hour -= tzh;
//							minute -= tzm;
//							if (minute >= 60)
//							{
//								minute -= 60;
//								hour += 1;
//							}
//							if (minute < 0)
//							{
//								minute += 60;
//								hour -= 1;
//							}
//							if (hour >= 24)
//							{
//								hour -= 24;
//								day += 1;
//							}
//							if (hour < 0)
//							{
//								hour += 24;
//								day -= 1;
//							}
//							if (day <= 0)
//							{
//								if (month - 1 == 1 || month - 1 == 3 || month - 1 == 5 || month - 1 == 7 || month - 1 == 8 || month - 1 == 10 || month - 1 == 12)
//									day += 31;
//								else if (month - 1 == 2)
//									day += 28;
//								else
//									day += 30;
//								month -= 1;
//							}
//						}
//						else
//							i -= 3;
//					}
//					else
//						i -= 3;
//				}
//				else i -= 3;
//			}
//			else
//				i -= 3;
//			state = 10;
//			break;
//		case 10: // print
//			sprintf(s1, "%4d-%02d-%02d %02d:%02d:%02d UTC\n", year, month, day, hour, minute, second);
//			i = sLen;
//			found = 1;
//			break;
//		}
//	}
//	return found;
//}
