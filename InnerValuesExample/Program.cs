using System;

namespace InnerValuesExample
{
    class Program
    {
        static void Main()
        {
            //create a variable of DateTime data type
            DateTime d;

            //set system date and time into the variable
            d = DateTime.Now;//today date purpose use this one.in sql GetDate() used .in c# use this DateTime.Now to get today date

            //get individual values values from todayDate
            int dy = d.Day;
            int m = d.Month;
            int y = d.Year;
            int h = d.Hour;
            int mi = d.Minute;
            int s = d.Second;
            int ms = d.Millisecond;

            //display values
            Console.WriteLine("Day: " + dy);
            Console.WriteLine("Month: " + m);
            Console.WriteLine("Year: " + y);
            Console.WriteLine();
            Console.WriteLine("Hour: " + h);
            Console.WriteLine("Minute:" + mi);
            Console.WriteLine("Second: " + s);
            Console.WriteLine();
            Console.WriteLine("Milli Second: " + ms);

            Console.ReadKey();
        }
    }
}


/*output:
 * ===========
 * Day: 9
Month: 3
Year: 2026

Hour: 9
Minute:20
Second: 25

Milli Second: 714
*/