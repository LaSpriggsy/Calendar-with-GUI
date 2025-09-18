using System.Diagnostics;
using System.Reflection.Emit;
using System.Web;

namespace Calendar_with_GUI
{
    //Somewhere amongst my notes I think I said the DateTimePicker was called a monthSelectorTab.
    //This is obviously not true, so if you do find that note please ignore it.
    public partial class CalendarForm : Form
    {
        public List<Item> calendar = new List<Item>();
        List<GroupBox> cells = new List<GroupBox>();
        public List<CellData> displayedCells = new List<CellData>();
        public string cellName = "";
        public CalendarForm()
        {
            InitializeComponent();

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            calendar.Clear();
            LoadEntries();
            currentDateAndTime.Text = DateTime.Now.Date.ToString();
            SetCalendar();
        }

        private void SetCalendar()
        {
            displayedCells.Clear();
            DateTime selectedDate = new DateTime(monthSelectorTab.Value.Year, monthSelectorTab.Value.Month, 01);
            string firstDayOfMonth = Convert.ToString(selectedDate.DayOfWeek);
            int day1 = -1;
            switch (firstDayOfMonth)
            {
                case "Monday":
                    day1 = 0;
                    break;
                case "Tuesday":
                    day1 = 1;
                    break;
                case "Wednesday":
                    day1 = 2;
                    break;
                case "Thursday":
                    day1 = 3;
                    break;
                case "Friday":
                    day1 = 4;
                    break;
                case "Saturday":
                    day1 = 5;
                    break;
                case "Sunday":
                    day1 = 6;
                    break;
                default:
                    break;
            }
            int daysInMonth = DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month);
            for (int i = 0; i < daysInMonth; i++)
            {
                CellData nextCell = new CellData();
                nextCell.AssignToCell(day1 + i, i + 1);
                nextCell.AssignDate(selectedDate.Year, selectedDate.Month);
                nextCell.AssignEntries(calendar);
                displayedCells.Add(nextCell);
            }
            AssignToTable(displayedCells);
        }

        void AssignToTable(List<CellData> displayedCells)
        {
            foreach (Control control in calendarTable.Controls)
            {
                if (control.GetType() == typeof(GroupBox))
                {
                    if (control.Name.StartsWith("cell"))
                    {
                        bool isCellNull = true;
                        foreach (CellData DisplayedCell in displayedCells)
                        {
                            control.BackColor = Color.White;
                            if (DisplayedCell.cellName == control.Name)
                            {
                                //I know I can add labels via code but I only want three
                                //in each box no matter what, so this method is more suitable
                                control.Text = DisplayedCell.shownDayOfMonth;
                                control.Controls[0].Text = DisplayedCell.displayedEntry1;
                                control.Controls[1].Text = DisplayedCell.displayedEntry2;
                                control.Controls[2].Text = DisplayedCell.displayedEntry3OrMore;
                                //I'm sure looks won't affect my mark
                                if (DisplayedCell.cellEntries.Count > 3)
                                { }
                                for (int i = 0; i < 3; i++)
                                {
                                    control.Controls[i].RightToLeft = RightToLeft.No;//The labels were set as Right to left which caused the ellipis issue we were having
                                    if (control.Controls[i].Text.Length > 20)
                                    {
                                        control.Controls[i].Text = $"{control.Controls[i].Text.Substring(0, 19)}...";
                                    }
                                }
                                if (DisplayedCell.cellEntries.Count > 3)
                                {
                                    int i = DisplayedCell.cellEntries.Count - 3;
                                    control.Controls[2].Text += $" |+{i}more";
                                }
                                isCellNull = false; break;
                            }
                        }
                        if (isCellNull)
                        {
                            control.Text = "";
                            control.BackColor = Color.Gray;
                            control.Controls[0].Text = "";
                            control.Controls[1].Text = "";
                            control.Controls[2].Text = "";
                        }
                        if (control.BackColor != Color.Gray) control.Click += groupBox_Click;
                    }
                }
            }

        }

        private void addEntry_Click(object sender, EventArgs e)
        {
            DateTime? cellDate = null;
            foreach (Control control in calendarTable.Controls)
            {
                if (control.GetType() == typeof(GroupBox))
                {
                    if (control.Name.StartsWith("cell") && control.BackColor == Color.SteelBlue)
                    {
                        foreach(CellData cell in displayedCells)
                        {
                            if (cell.cellName == control.Name)
                            {
                                cellDate = cell.cellDate;
                            }
                        }
                    }
                }
            }
            AddEntryForm entryAddingForm = new AddEntryForm(false, null, cellDate);
            entryAddingForm.FormClosed += DisplayedFormClosed;
            entryAddingForm.Show();
            this.Hide();
        }

        private void groupBox_Click(object sender, EventArgs e)
        {
            foreach (Control control in calendarTable.Controls)
            {
                if (control.GetType() == typeof(GroupBox))
                {
                    if (control.Name.StartsWith("cell") && control.BackColor != Color.Gray)
                    {
                        control.BackColor = Color.White;
                        control.DoubleClick -= Cell_Click;
                    }
                }
            }
            Control cell = sender as GroupBox;

            cellName = cell.Name;
            cell.BackColor = Color.SteelBlue;
            foreach (Control control in calendarTable.Controls)
            {
                if (control.GetType() == typeof(GroupBox))
                {
                    if (control.Name.StartsWith("cell"))
                    {
                        if (control.BackColor == Color.SteelBlue) cell.DoubleClick += Cell_Click;
                    }
                }
            }


        }

        private void Cell_Click(object sender, EventArgs e)
        {
            Control cellGroupBox = sender as GroupBox;
            CellData selectedCell = new CellData();
            foreach (CellData cell in displayedCells)
            {
                if (cell.cellName == cellGroupBox.Name)
                {
                    selectedCell = cell;
                }
            }
            CellEntryDisplay displayCell = new CellEntryDisplay(calendar, (GroupBox)sender, selectedCell);
            displayCell.FormClosed += DisplayedFormClosed;
            displayCell.Show();
            this.Hide();

        }
        private void DisplayedFormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
            calendar.Clear();
            LoadEntries();
            currentDateAndTime.Text = DateTime.Now.Date.ToString();
            SetCalendar();
        }
        private void Form1_Shown(object sender, EventArgs e)
        {
            LoadEntries();
            currentDateAndTime.Text = DateTime.Now.Date.ToString();
            SetCalendar();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();//this is so the program actually closes.
        }

        private void LoadEntries()
        {
            if (File.Exists("calendar-data.txt"))
            {
                List<string> fileData = File.ReadAllLines("calendar-data.txt").ToList();
                foreach (string line in fileData)
                {
                    List<string> lineData = line.Split("|").ToList();
                    Item entry = new Item(lineData[0], Convert.ToInt32(lineData[1]),
                        Convert.ToInt32(lineData[2]), Convert.ToInt32(lineData[3]),
                        Convert.ToInt32(lineData[4]), Convert.ToInt32(lineData[5]),
                        Convert.ToInt32(lineData[6]), lineData[7],
                        lineData[8], Convert.ToBoolean(lineData[9]),
                        Convert.ToBoolean(lineData[10]), lineData[11],
                        Convert.ToInt32(lineData[12]));

                    calendar.Add(entry);
                }

            }
            else
            {
                Item entry = new Item();
                calendar.Add(entry);
                string data = entry.SaveItem();
                File.WriteAllText("calendar-data.txt", data);

            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            currentDateAndTime.Text = DateTime.Now.ToString();
        }
    }
}
