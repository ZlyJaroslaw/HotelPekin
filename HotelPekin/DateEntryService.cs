using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelPekin
{

    internal class DateEntryService
    {
        public List<int> Months { get; set; }
        public DateEntry TodayDate { get; set; }
        public DateEntryService() 
        {
            Months = new List<int>();
            TodayDate = new DateEntry();
        }

        public bool CheckDatesOrder (DateEntry earlier, DateEntry later)
        {
            if (earlier.Year == later.Year)
            {
                if (earlier.Month == later.Month)
                {
                    if (earlier.Day <= later.Day) { return true; }

                }
                else if (earlier.Month < later.Month) { return true; }
                
            }
            else if (earlier.Year < later.Year)
            {
                return true;
            }
            return false;

        }

        public bool checkDatesEqual (DateEntry e1, DateEntry e2)
        {
            if (e1.Year == e2.Year)
            {
                if (e1.Month == e2.Month)
                {
                    if (e1.Day == e2.Day)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool checkTimePeriodsOverlap(DateEntry date1In, DateEntry date1Out, DateEntry date2In, DateEntry date2Out)
        {
            bool checkInAndCheckOutDay1InPeriod2 = checkInAndCheckOutDayInPeriod(date1In, date1Out, date2In, date2Out);
            bool checkInAndCheckOutDay2InPeriod1 = checkInAndCheckOutDayInPeriod(date2In, date2Out, date1In, date1Out);

            if (checkInAndCheckOutDay1InPeriod2 || checkInAndCheckOutDay2InPeriod1) { return true; }

            return false;
        }
        public bool checkInAndCheckOutDayInPeriod (DateEntry date1In, DateEntry date1Out, DateEntry date2In, DateEntry date2Out)
        {
            //Checks if check in date (date1In) or check out date (date1Out) is between check in (date2In) and check out (date2Out) dates.
            int date1InYear = date1In.Year;
            int date1InDay = dayOfMonthToDayOfYear(date1In);
            int date1OutYear = date1Out.Year;
            int date1OutDay = dayOfMonthToDayOfYear(date1Out);
            
            int date2InYear = date2In.Year;
            int date2InDay = dayOfMonthToDayOfYear(date2In);
            int date2OutYear = date2Out.Year;
            int date2OutDay = dayOfMonthToDayOfYear(date2Out);
            int date2OutDay2ndCondition = date2OutDay;

            int difference1 = 0;
            int difference2 = 0;
            int difference3 = 0;
            int difference4 = 0;

            //condition1 - check out year in period
            bool condition1 = (date1OutYear >= date2InYear) && (date1OutYear <= date2OutYear);
            //condition2 - check in year in period
            bool condition2 = (date1InYear <= date2OutYear) && (date1InYear >= date2InYear);

            if (condition1)
            {
                for (int i = date2InYear; i < date1OutYear; i++)
                {
                    difference1 += daysOfYearCount(i);
                }

                
                for (int i = date2InYear; i < date2OutYear; i++) //błąd w poprzedniej wersji: ta różnica jest dużo mniejsza niż poprzednia, a zmienna jest jedna.
                {
                    difference2 += daysOfYearCount(i);
                }

                date1OutDay += difference1;
                date2OutDay += difference2;

                //Following WriteLine lines are written for manual tests:
                //Console.WriteLine("Check out day is " + date1OutDay + " days later than start of period's start of year");
                //Console.WriteLine("End of period is " + date2OutDay + " days later than check out day's start of year");

                if ((date1OutDay >= date2InDay) && (date1OutDay <= date2OutDay))
                {
                    //Console.WriteLine("Guest 1 out day: " + date1OutDay + "\nGuest 2 in day: " + date2InDay + "\nGuest 2 out day: " + date2OutDay);
                    //Console.WriteLine("Condition 1 true: Check out day in period");
                    
                    return true;
                }
            }

            if (condition2)
            {    
                for (int i = date2InYear; i < date2OutYear; i++)
                {
                    difference3 += daysOfYearCount(i);
                }

                
                for (int i = date2InYear; i < date1InYear; i++)
                {
                    difference4 += daysOfYearCount(i);
                }

                date2OutDay2ndCondition += difference3;
                date1InDay += difference4;

                //Console.WriteLine("End of period is " + date2OutDay2ndCondition + " days later than check in day's start of year");
                //Console.WriteLine("Check in day is " + date1InDay + " days later than start of period's start of year");

                if ((date1InDay <= date2OutDay2ndCondition) && (date1InDay >= date2InDay))
                {
                    //Console.WriteLine("Guest 1 in day: " + date1InDay + "\nGuest 2 in day: " + date2InDay + "\nGuest 2 out day: " + date2OutDay);
                    //Console.WriteLine("Condition 2 true: Check in day in period");
                    return true;
                }
            }

           
            return false;
        }

        public int daysOfYearCount (int year)
        {
            bool yearIsLeap = IsLeapYear(year);
            if (yearIsLeap)
            {
                return 366;
            }
            return 365;
        }

        public int dayOfMonthToDayOfYear (DateEntry date)
        {
            int dayOfYear = 0;

            int year = date.Year;
            int month = date.Month;
            int day = date.Day;

            bool leapYear = IsLeapYear (year);

            if ((month > 12)||(month < 1))
                {
                Console.WriteLine("Date Entry Service Error: Wrong month!");
                return 0;
                }

            for (int i = 2; i <= month; i++) 
            {

                if (i == 3)
                {
                    if (leapYear)
                    {
                        dayOfYear = dayOfYear + 29;
                    }
                    else 
                    {
                        dayOfYear = dayOfYear + 28;
                    }
                }
                else if (((i % 2 == 0) && (i <= 8)) || ((i % 2 == 1) && (i >= 9)))
                {
                    dayOfYear = dayOfYear + 31;
                }
                else if (((i % 2 == 1) && (i <= 8)) || ((i % 2 == 0) && (i >= 9)))
                {
                    dayOfYear = dayOfYear + 30;
                }
                else 
                {
                    Console.WriteLine("Date Entry Service internal error: Wrong month");
                    break;
                }
                
            }
            dayOfYear = dayOfYear + day;
            //Console.WriteLine("Day of year: " + dayOfYear);
            return dayOfYear;
        }
        public bool IsLeapYear(int year)
        {
            bool leapYear = false;

            if (year < -45)
            {
                leapYear = false;
            }
            else
            {
                if (year <= -9)
                {
                    if (year % 3 != 0)
                    {
                        leapYear = false;
                    }

                }
                else if (year < 1)
                {
                    if ((year != -5) || (year != -1))
                    {
                        leapYear = false;
                    }

                }
                else if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0))
                {
                    leapYear = true;
                }
                else
                {
                    leapYear = false;
                }

            }
            return leapYear;
        }

        public bool IsDateCorrect (DateEntry date)
        {
            bool leap = IsLeapYear(date.Year);

            int month = date.Month;
            int day = date.Day;


            if ((month < 1) || (month > 12))
            {
                return false;
            }

            if (day < 1)
            {
                return false;
            }

            if (day > 31)
            {
                return false;
            }

            if (month == 2)
            {
                if (leap)
                {
                    if (day <= 29)
                    {
                        return true;
                    }
                }
                else
                {
                    if (day <= 28)
                    {
                        return true;
                    }
                }
            }
            else if ((((month % 2 == 0) && (month < 7)) || ((month %2 == 1) && (month > 8))) && (day <= 30))
            {
                return true;
            }
            else if ((((month % 2 == 1) && (month < 8)) || ((month %2 == 0 ) && (month > 7))) && (day <= 31))
            {
                return true;
            }
            return false;
        }
    }
}
