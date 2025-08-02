using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass3OOP
{
    internal class HireDate
    {

        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HireDate(int day, int month, int year)
        {
            if (day < 1 || day > 31) 
                Console.WriteLine("Invalid day");
            if (month < 1 || month > 12)
                Console.WriteLine("Invalid month");

            Day = day;      
            Month = month;
            Year = year;
        }



    }
}
        