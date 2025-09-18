using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendar_with_GUI
{

    public class CellData
    {
        public string cellName = "cell";
        public string dayOfWeek = "";
        public string shownDayOfMonth = "";
        public string displayedEntry1 = "";
        public string displayedEntry2 = "";
        public string displayedEntry3OrMore = "";

        private int year;
        private int month;
        private int day;

        public DateTime cellDate; //this is used once, for setting the data when adding an entry from a cell.
                                  //I decided to make it the same as cellDate used in AssignEnteries,
                                  //this is efficency not lazyness

        public List<Item> cellEntries = new List<Item>();
        public void AssignToCell(int cellNumber, int dayOfMonth)
        {
            cellName += Convert.ToString(cellNumber);
            shownDayOfMonth = Convert.ToString(dayOfMonth);
            day = dayOfMonth;
        }
        public void AssignDate(int selectedYear, int selectedMonth)
        {
            year = selectedYear;
            month = selectedMonth;
            cellDate = new DateTime(year, month, day);
        }
        public void AssignEntries(List<Item> calendar)
        {
            foreach (Item entry in calendar)
            {
                if (entry.name != " N/A ")
                {
                    DateTime entryStart = new DateTime(entry.startYear, entry.startMonth, entry.startDay);
                    DateTime entryEnd = new DateTime(entry.endYear, entry.endMonth, entry.endDay);
                    if (entryStart <= cellDate && entryEnd >= cellDate)
                    {
                        cellEntries.Add(entry);
                    }
                    if (entry.scheduleFrequency > 0)
                    {
                        DateTime startFrequency = entryStart;
                        DateTime endFrequency = entryEnd;

                        while (true)
                        {

                            startFrequency = startFrequency.AddDays(entry.scheduleFrequency);
                            endFrequency = endFrequency.AddDays(entry.scheduleFrequency);
                            if (startFrequency <= cellDate && endFrequency >= cellDate)
                            {
                                cellEntries.Add(entry);
                                break;
                            }
                            else if (startFrequency > cellDate)
                            {
                                break;
                            }
                        }
                    }
                    else if (entry.scheduleFrequency < 0)
                    {
                        DateTime startFrequency = entryStart;
                        DateTime endFrequency = entryEnd;
                        int frequency = entry.scheduleFrequency * -1;
                        while (true)
                        {
                            startFrequency = startFrequency.AddMonths(frequency);
                            endFrequency = endFrequency.AddMonths(frequency);
                            if (startFrequency <= cellDate && endFrequency >= cellDate)
                            {
                                cellEntries.Add(entry);
                                break;
                            }
                            else if (startFrequency > cellDate)
                            {
                                break;
                            }
                        }
                    }
                }
            }

            foreach (Item item1 in cellEntries)
            {
                foreach(Item item2 in cellEntries)
                {
                    if (item1.scheduleFrequency > item2.scheduleFrequency)
                    {
                        item1.entryPriority++;
                    }
                    else if(item1.scheduleFrequency == item2.scheduleFrequency)
                    {
                        if (!item1.oneDay && item2.oneDay)
                        {
                            item1.entryPriority++;
                        }
                    }
                }
            }
            bool adjustPriority = true;
            while (adjustPriority && cellEntries.Count>0)
            {
                foreach(Item item1 in cellEntries)
                {
                    foreach (Item item2 in cellEntries)
                    {
                        if(item1.entryPriority == item2.entryPriority && item1.name != item2.name)
                        {
                            int firstItem = SortAphabetically(item1, item2);
                            if (firstItem == 1)
                            {
                                item2.entryPriority++;
                            }
                            else
                            {
                                item1.entryPriority++;
                            }
                        }
                    }
                }
                foreach(Item item1 in cellEntries)
                {
                    foreach (Item item2 in cellEntries)
                    {
                        adjustPriority = true;
                        if(item1.entryPriority == item2.entryPriority && item1.name!=item2.name)
                        {
                            break;
                        }
                        adjustPriority = false;
                    }
                }
            }
            List<Item> SortingByPriority = new List<Item>();
            cellEntries.Sort((item1, item2) => item1.entryPriority.CompareTo(item2.entryPriority));
            if (cellEntries.Count > 0) { cellEntries[0].entryPriority = 1; }
            if (cellEntries.Count > 1) { cellEntries[1].entryPriority = 2; }
            if (cellEntries.Count > 2) { cellEntries[2].entryPriority = 3; }
           


            foreach (Item entry in cellEntries)
            {
                if (entry.entryPriority == 1)
                {
                    displayedEntry1 = entry.name;
                }
                else if (entry.entryPriority == 2)
                {
                    displayedEntry2 = entry.name;
                }
                else if (entry.entryPriority == 3)
                {
                    displayedEntry3OrMore = entry.name;
                }
            }

        }
        
        public void SortItems()
        {
            bool acceptableOrder = false;
            while (!acceptableOrder)
            {
                acceptableOrder = true;

                foreach (Item item1 in cellEntries)

                {


                    foreach (Item item2 in cellEntries)
                    {
                        if (item1.entryPriority == item2.entryPriority && item1.name != item2.name)
                        {
                            int itemPriority = SortAphabetically(item1, item2);
                            if (itemPriority == 1)
                            {
                                item2.entryPriority++;
                            }
                            else
                            {
                                item1.entryPriority++;
                            }
                        }

                    }
                }
                foreach (Item item1 in cellEntries)
                {
                    foreach (Item item2 in cellEntries)
                    {
                        if (item1.entryPriority == item2.entryPriority && item1.name != item2.name)
                        {
                            acceptableOrder = false;
                        }
                    }
                }
            }

        }
        public int SortAphabetically(Item item1, Item item2)
        {
            List<Item> alphabicList = new List<Item>();
            alphabicList.Add(item1);
            alphabicList.Add(item2);
            alphabicList.Sort((item1, item2) => string.Compare(item1.name, item2.name));
            int itemPriority = 0;
            if (alphabicList[0] == item1)
            {
                itemPriority = 1;
            }
            else
            {
                itemPriority = 2;
            }

            return itemPriority;
        }


        
    }
}
