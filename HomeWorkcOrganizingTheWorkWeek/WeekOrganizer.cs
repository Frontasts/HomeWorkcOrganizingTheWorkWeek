using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWorkcOrganizingTheWorkWeek
{
    public class WeekOrganizer
    {
        private Days _currentDay;

        public WeekOrganizer(Days day)
        {
            _currentDay = day;
        }

        public void SetCurrentDay(Days day)
        {
            _currentDay = day;
        }

        public DayType GetDayType()
        {
            if (_currentDay == Days.Saturday || _currentDay == Days.Sunday)
            {
                return DayType.Weekend;
            }
            else
            {
                return DayType.Workday;
            }
        }

        public Days GetCurrentDay()
        {
            return _currentDay;
        }

        public string GetInfo()
        {
            return $"День: {_currentDay}, Тип: {GetDayType()}";
        }
    }
}
