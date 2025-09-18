using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 * I have a text document called calendar-data-examples next to where the calendar-data fill
 * will be saved, if you want to load some example entries for the calendar just change
 * the name back to calendar-data.txt
 */

namespace Calendar_with_GUI
{
    
    public class Item//There really isn't any better names for an item in a calendar
    {
        //any public values here must be public because they are used throughout the application
        
        public string name = " N/A ";           //the user cannot enter names with spaces at the beginning or end,
                                                //so now the code can tell between N/A and the user entering N/A.
                                                //If you're wondering why I haven't just used null is
                                                //because the " N/A "
                                                //is saved as a string and although that could still work
                                                //simply putting " N/A " would be easier and quicker
                                                //(also I'd still have to change it from null to
                                                //something like " N/A " when saving).

        //If the user ends up at year 0000 on the calendar
        //then they are intentionally not using the program as intended
        public int startYear = 0; 
        public int startMonth = 0;
        public int startDay = 0;

        public int endYear = 0;
        public int endMonth = 0;
        public int endDay = 0;

        public string startTime = "0";
        public string endTime = "0";

        public bool allDay = false;


        public bool oneDay = true; // basically if this is false, then the entry lasts mulitple days.
                                   // This could be things like holidays for example.


        public string location = " N/A ";
        public int scheduleFrequency = 0;
        public int entryPriority = -1;
        public bool forgetEntry = false;
        public Item(string name, int startYear, int startMonth, int startDay, int endYear, int endMonth, int endDay, string startTime, string endTime, bool allDayQuery, bool oneDay, string location, int scheduleFrequency)
        {
            this.name = name;
            this.startYear = startYear;
            this.startMonth = startMonth;
            this.startDay = startDay;
            this.endYear = endYear;
            this.endMonth = endMonth;
            this.endDay = endDay;
            this.startTime = startTime;
            this.endTime = endTime;
            this.allDay = allDayQuery;
            this.oneDay = oneDay;
            this.location = location;
            this.scheduleFrequency = scheduleFrequency;


        }
        public Item()
        {
        }
        public string SaveItem()
        {
            string data = $"{name}|{startYear}|{startMonth}|{startDay}|{endYear}|{endMonth}|{endDay}|{startTime}|{endTime}|{allDay}|{oneDay}|{location}|{scheduleFrequency}\n";
            return data;
        }
        public void AdjustItemInfo()
        {
            if (startYear == endYear && startMonth == endMonth && startDay == endDay)
            {
                oneDay = true;
            }
            if (startTime == "00:00" && endTime == "23:59")
            {
                allDay = true;
            }
            
        }

        
    }
}