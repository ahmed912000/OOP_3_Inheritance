using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3_Inheritance
{   //2
    internal class HiringDate
    {
        int day;
        int month;
        int year;

        public int Day { get; set; }
        public int Month { get;  set; }
        public int Year { get;  set; }
        public HiringDate()
        {
            Day =0; Month = 0; Year = 0;
        }
        public HiringDate(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        

    }
}
