using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkcOrganizingTheWorkWeek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Организация рабочей недели ===");
            Console.WriteLine();

            WeekOrganizer organizer = new WeekOrganizer(Days.Monday);
            Console.WriteLine(organizer.GetInfo());

            organizer.SetCurrentDay(Days.Wednesday);
            Console.WriteLine(organizer.GetInfo());

            organizer.SetCurrentDay(Days.Saturday);
            Console.WriteLine(organizer.GetInfo());

            organizer.SetCurrentDay(Days.Sunday);
            Console.WriteLine(organizer.GetInfo());

            organizer.SetCurrentDay(Days.Friday);
            Console.WriteLine(organizer.GetInfo());

            Console.WriteLine();
            Console.WriteLine("Проверка всех дней подряд:");

            Days[] allDays = new Days[]
            {
                Days.Monday,
                Days.Tuesday,
                Days.Wednesday,
                Days.Thursday,
                Days.Friday,
                Days.Saturday,
                Days.Sunday
            };

            for (int i = 0; i < allDays.Length; i = i + 1)
            {
                organizer.SetCurrentDay(allDays[i]);
                Console.WriteLine(organizer.GetInfo());
            }
        }
    }
}
