using Microsoft.VisualBasic;
using System.Security.Cryptography.X509Certificates;
namespace Calendar_with_GUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //List<displayedCell> displayedCells = new List<displayedCell>();
            //List<Item> calendar = new List<Item>();//I really don't know what else to call an item in a calendar (entry is already in use)
            //if (File.Exists("calendar-data.txt"))
            //{
            //    List<string> fileData = File.ReadAllLines("calendar-data.txt").ToList();
            //    foreach (string line in fileData)
            //    {
            //        List<string> lineData = line.Split("|").ToList();
            //        Item entry = new Item(lineData[0], Convert.ToBoolean(lineData[1]), Convert.ToInt32(lineData[2]),
            //            Convert.ToInt32(lineData[3]),
            //            Convert.ToInt32(lineData[4]), Convert.ToInt32(lineData[5]), Convert.ToInt32(lineData[6]), Convert.ToInt32(lineData[7]),
            //            Convert.ToInt32(lineData[8]), lineData[9], lineData[10], Convert.ToBoolean(lineData[11]), Convert.ToBoolean(lineData[12]),
            //            Convert.ToBoolean(lineData[13]), Convert.ToInt32(lineData[14]), Convert.ToBoolean(lineData[15]),
            //            Convert.ToBoolean(lineData[16]), Convert.ToBoolean(lineData[17]), lineData[18], Convert.ToBoolean(lineData[19]),
            //            Convert.ToBoolean(lineData[20]));
            //        calendar.Add(entry);
            //    }

            //}

            //else
            //{
            //    Item entry = new Item();
            //    entry.DefaultEntry();
            //    calendar.Add(entry);

            //}


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new CalendarForm());


            //List<GroupBox> cells = new List<GroupBox>();
            //foreach(Control control in )
            //{

            //}

            //List<Cell> cells = new List<Cell>();
            //Cell ee = new Cell();
            //cells.Add(ee);


        }
        
    }

}