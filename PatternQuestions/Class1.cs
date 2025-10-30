using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class LeapYear
{
    public static void Main()
    {
        Console.Write("Enter an year to check if it is leap year or not : ");
        int year = int.Parse(Console.ReadLine());

        if(year%4==0 && year % 100!= 0 || year%400==0)
        {
            Console.WriteLine($"{year} is a leap year");
        }
        else
        {
            Console.WriteLine($"{year} is not a leap year");
        }
       
    }
}
