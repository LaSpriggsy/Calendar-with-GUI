using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calendar_with_GUI
{
    public partial class AddEntryForm : Form
    {
        List<Item> calendar = new List<Item>();
        bool changingEntry;
        Item selectedEntry;
        DateTime? currentDate;
        public AddEntryForm(bool changingEntry, Item? selectedEntry, DateTime? currentDate)
        {
            InitializeComponent();
            this.changingEntry = changingEntry;
            this.selectedEntry = selectedEntry;
            this.currentDate = currentDate;

        }
        bool oneDay = true;
        bool allDay = true;
        bool hasLocation = false;
        bool locationInvalid = false;
        bool dateInvalid = false;
        bool endTimeInvalid = false;
        bool invalidTime = false;
        bool nameConatiansforbiddenCharacter = false;
        bool nameInputNull = false;
        bool repeatedName = false;
        bool invalidFields = false;
        bool cannotDoMonthly = false;

        bool scheduleOneOff = true;

        bool scheduleDaily = false;
        bool scheduleWeekly = false;
        bool scheduleMonthly = false;
        bool scheduleYearly = false;

        bool scheduleCustom = false;
        bool everyDay = false;
        bool everyWeek = false;
        bool everyMonth = false;

        bool leapYearError = false;


        private void UpdateForm()
        {
            if (oneDay)
            {
                oneDayButtom.BackColor = Color.LightSteelBlue;
                multipleDayButton.BackColor = Color.White;
                entryEndDate.Text = entryStartDate.Text;
                endLabel.BackColor = Color.Silver;
            }
            else
            {
                oneDayButtom.BackColor = Color.White;
                multipleDayButton.BackColor = Color.LightSteelBlue;
                endLabel.BackColor = Color.Transparent;
            }

            if (allDay)
            {
                allDayButton.BackColor = Color.LightSteelBlue;
                startTimeBox.Text = "00:00";
                endTimeBox.Text = "23:59";
            }
            else
            {
                allDayButton.BackColor = Color.White;

            }

            if (locationInvalid)
            {
                locationInvalidMessage.Show();
            }
            else
            {
                locationInvalidMessage.Hide();
            }
            if (nameConatiansforbiddenCharacter)
            {
                entryNameInvalidMessage.Text = "Entry name cannot contain the character \"|\"";
                entryNameInvalidMessage.Show();
            }
            else if (repeatedName)
            {
                entryNameInvalidMessage.Text = "This name is already in use, change to another";
                entryNameInvalidMessage.Show();
            }
            else if (nameInputNull)
            {
                entryNameInvalidMessage.Text = "Entry name cannot be left blank";
                entryNameInvalidMessage.Show();
            }
            else
            {
                entryNameInvalidMessage.Hide();
            }
            if (endTimeInvalid) timeInvalidBox.Show();
            else timeInvalidBox.Hide();
            if(invalidTime) invalidTimeBox.Show();
            else invalidTimeBox.Hide();
            if (!scheduleCustom)
            {
                daysButton.BackColor = Color.LightGray;
                daysButton.Enabled = false;
                weeksButton.BackColor = Color.LightGray;
                weeksButton.Enabled = false;
                monthsButton.BackColor = Color.LightGray;
                monthsButton.Enabled = false;
                frequencyTextBox.BackColor = Color.LightGray;
                frequencyTextBox.Enabled = false;

                if (scheduleOneOff) frequencyTextBox.Text = "0";
                if (scheduleDaily)
                {
                    frequencyTextBox.Text = "1";
                    everyDay = true;
                    daysButton.BackColor = Color.LightSteelBlue;
                }
                if (scheduleWeekly)
                {
                    frequencyTextBox.Text = "1"; everyWeek = true; weeksButton.BackColor = Color.LightSteelBlue;
                }
                if (scheduleMonthly)
                {
                    frequencyTextBox.Text = "1";
                    everyMonth = true;
                    monthsButton.BackColor = Color.LightSteelBlue;
                }
                if (scheduleYearly)
                {
                    frequencyTextBox.Text = "12";
                    everyMonth = true;
                    monthsButton.BackColor = Color.LightSteelBlue;
                }
            }
            else
            {
                daysButton.BackColor = Color.White;
                daysButton.Enabled = true;
                weeksButton.BackColor = Color.White;
                weeksButton.Enabled = true;
                monthsButton.BackColor = Color.White;
                monthsButton.Enabled = true;
                frequencyTextBox.BackColor = Color.White;
                frequencyTextBox.Enabled = true;

                if (everyDay)
                {
                    daysButton.BackColor = Color.LightSteelBlue;
                }
                if (everyWeek)
                {
                    weeksButton.BackColor = Color.LightSteelBlue;
                }
                if (everyMonth)
                {
                    monthsButton.BackColor = Color.LightSteelBlue;
                }
            }
            if (scheduleOneOff) oneOffButton.BackColor = Color.LightSteelBlue;
            else oneOffButton.BackColor = Color.White;
            if (scheduleMonthly || everyMonth)
            {
                if ((scheduleMonthly || everyMonth) && (entryStartDate.Value.Day > 28 || entryEndDate.Value.Day > 28))
                {
                    cannotDoMonthly = true;
                }
                else cannotDoMonthly = false;
            }
            bool startDateIsLeapYear = false;
            bool endDateIsLeapYear = false;
            if (entryStartDate.Value.Year % 4 == 0) startDateIsLeapYear = true;
            if (entryEndDate.Value.Year % 4 == 0) endDateIsLeapYear = true;


            if ((startDateIsLeapYear && entryStartDate.Value.Month == 12 && entryStartDate.Value.Day == 31) || (endDateIsLeapYear && entryEndDate.Value.Month == 12 && entryEndDate.Value.Day == 31))
            {
                leapYearError = true;
            }
            else leapYearError = false;

            if (cannotDoMonthly) no29thText.Show();
            else no29thText.Hide();
            if (leapYearError) leapYearText.Show();
            else leapYearText.Hide();

            fieldsInvalidBox.Hide();
        }





        private void Form2_Load(object sender, EventArgs e)
        {
            LoadEntries();
            UpdateForm();
        }

        private void createEntryButton_Click(object sender, EventArgs e)
        {
            string entryNameText = entryNameBox.Text.Trim();
            if (entryNameText.Length == 0)
            {
                nameInputNull = true;
            }
            else
            {
                nameInputNull = false;
            }
            UpdateForm();
            if (locationInvalid || dateInvalid || endTimeInvalid|| invalidTime || 
                nameConatiansforbiddenCharacter || nameInputNull || repeatedName || 
                cannotDoMonthly || leapYearError)
            {
                fieldsInvalidBox.Show();

            }
            else
            {
                if (changingEntry)
                {
                    foreach (Item item in calendar)
                    {
                        if (selectedEntry.name == item.name)
                        {
                            calendar.Remove(item);
                            break;
                        }

                    }
                    selectedEntry.forgetEntry = true;//this isn't really needed as the calendar will
                                                     //save without this entry anyway, but I will
                                                     //keep this here anyway as what I guess is a safety 
                                                     //measure. And anything else I add
                                                     //that might end up referencing this item
                                                     //will be able to check if it's to be forgotten.
                }
                Item entry = new Item();

                DateTime entryStartingDate = new DateTime(entryStartDate.Value.Year, entryStartDate.Value.Month, entryStartDate.Value.Day);
                //DateTime entryEndingDate = new DateTime(entryEndDate.Value.Year, entryEndDate.Value.Month, entryEndDate.Value.Day);
                string locationInfo = locationInfoBox.Text.Trim();
                int frequency = Convert.ToInt32(frequencyTextBox.Text);
                if (everyWeek) frequency *= 7;
                if (everyMonth) frequency *= -1;
                if (locationInfo.Length == 0) { locationInfo = " N/A "; }
                entry.name = entryNameText;
                entry.startYear = entryStartingDate.Year;
                entry.startMonth = entryStartingDate.Month;
                entry.startDay = entryStartingDate.Day;
                entry.endYear = entryEndDate.Value.Year;
                entry.endMonth = entryEndDate.Value.Month;
                entry.endDay = entryEndDate.Value.Day;
                entry.startTime = startTimeBox.Text;
                entry.endTime = endTimeBox.Text;
                entry.location = locationInfo;
                entry.scheduleFrequency = frequency;
                entry.AdjustItemInfo();
                calendar.Add(entry);
                SaveEntries();
                //Debug.Assert(locationInvalid || dateInvalid || endTimeInvalid || invalidTime 
                //    || nameConatiansforbiddenCharacter || nameInputNull 
                //    || repeatedName || cannotDoMonthly || leapYearError);
                this.Close();
            }
        }

        private void cancelEntryButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void allDayButton_Click(object sender, EventArgs e)
        {
            if (allDay)
            {
                allDay = false;
            }
            else
            {
                allDay = true;
            }
            UpdateForm();
        }

        private void locationInfoBox_TextChanged(object sender, EventArgs e)
        {
            if (locationInfoBox.Text.Contains('|'))
            {
                locationInvalidMessage.Show();
                locationInvalid = true;
            }
            else
            {
                locationInvalidMessage.Hide();
                locationInvalid = false;
            }
        }

        private void multipleDayButton_Click(object sender, EventArgs e)
        {
            oneDay = false;
            UpdateForm();
        }

        private void oneDayButtom_Click(object sender, EventArgs e)
        {
            oneDay = true;
            UpdateForm();
        }
        private void startTimeBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = numbersOnly(e);
        }

        private void endTimeBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = numbersOnly(e);
        }
        private void CheckTime(TextBox timeBox)
        {
            string text = timeBox.Text;
            int inputLength = text.Length;
            bool hoursFullyInputed = false;
            if (inputLength == 2) hoursFullyInputed = int.TryParse(text.Substring(0, 2), out int hoursInputed);
            int hours = 0;
            if (hoursFullyInputed)
            {
                timeBox.Text += ":";

            }
            int minutes = 0;
            string char1 = "";
            string char2 = "";
            string char3 = "";
            string char4 = "";
            string char5 = "";
            if (inputLength >= 1) char1 = Convert.ToString(text[0]);
            if (inputLength >= 2) char2 = Convert.ToString(text[1]);
            if (inputLength >= 3) char3 = Convert.ToString(text[2]);
            if (inputLength >= 4) char4 = Convert.ToString(text[3]);
            if (inputLength >= 5) char5 = Convert.ToString(text[4]);
            if (inputLength > 1 && char3 == ":") hours = Convert.ToInt32(text.Substring(0, 2));
            if ((inputLength > 4 && char3 == ":") || (inputLength > 3 && char2 == ":") || (inputLength > 2 && char1 == ":"))
            {
                if (char1 == ":") minutes = Convert.ToInt32(text.Substring(1));
                if (char2 == ":") minutes = Convert.ToInt32(text.Substring(2));
                if (char3 == ":") minutes = Convert.ToInt32(text.Substring(3));
            }
            if (inputLength == 5)
            {
                if (hours > 23)
                {
                    hours = 23;
                    minutes = 59;
                    timeBox.Text = $"{hours}:{minutes}";
                }
                else if (minutes > 59)
                {
                    text = timeBox.Text.Substring(0, 3) + "59";
                    timeBox.Text = text;
                }
            }
            
            if (startTimeBox.Text.Length == 5 && endTimeBox.Text.Length == 5)
            {
                if (startTimeBox.Text.Substring(0, 2).Contains(':') || startTimeBox.Text.Substring(3).Contains(':')|| endTimeBox.Text.Substring(0, 2).Contains(':') || endTimeBox.Text.Substring(3).Contains(':')|| !startTimeBox.Text.Contains(':')||!endTimeBox.Text.Contains(':'))
                {
                    invalidTime = true;
                    UpdateForm();
                }
                else
                {
                    invalidTime = false;
                    UpdateForm();
                    int startTimeHour = Convert.ToInt32(startTimeBox.Text.Substring(0, 2));
                    int startTimeMin = Convert.ToInt32(startTimeBox.Text.Substring(3));
                    int endTimeHour = Convert.ToInt32(endTimeBox.Text.Substring(0, 2));
                    int endTimeMin = Convert.ToInt32(endTimeBox.Text.Substring(3));
                    if (endTimeHour < startTimeHour || (endTimeHour == startTimeHour && endTimeMin < startTimeMin))
                    {
                        endTimeInvalid = true;
                        UpdateForm();
                    }
                    else
                    {
                        endTimeInvalid = false;
                        UpdateForm();
                    }
                }
            }
            if (startTimeBox.Text == "00:00" && endTimeBox.Text == "23:59")
            {
                allDay = true;
                UpdateForm();
            }
            else
            {
                allDay = false;
                UpdateForm();
            }
        }

        private void entryNameBox_TextChanged(object sender, EventArgs e)
        {
            string userInput = entryNameBox.Text.Trim();
            if (userInput.Contains('|'))
            {
                nameConatiansforbiddenCharacter = true;
            }
            else
            {
                nameConatiansforbiddenCharacter = false;
            }
            if (userInput.Length == 0)
            {
                nameInputNull = true;
            }
            else
            {
                nameInputNull = false;
            }
            foreach (Item entry in calendar)
            {
                if (userInput == entry.name && !changingEntry)
                {
                    repeatedName = true;
                    break;
                }
                else
                {
                    repeatedName = false;
                }
            }
            UpdateForm();
        }

        private void startTimeBox_TextChanged(object sender, EventArgs e)
        {
            CheckTime(startTimeBox);
        }

        private void endTimeBox_TextChanged(object sender, EventArgs e)
        {
            CheckTime(endTimeBox);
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
                //entry.DefaultEntry();
                calendar.Add(entry);

            }
        }

        private void SaveEntries()
        {
            string data = "";
            foreach (Item entry in calendar)
            {

                if (!entry.forgetEntry) data += entry.SaveItem();
            }
            File.WriteAllText("calendar-data.txt", data);

        }

        private void entryStartDate_ValueChanged(object sender, EventArgs e)
        {
            if (allDay || entryStartDate.Value > entryEndDate.Value)
            {
                entryEndDate.Value = entryStartDate.Value;
            }
            else if (allDay && entryStartDate.Value < DateTime.Now)
            {
                entryStartDate.Value = DateTime.Now;
            }
            if (entryStartDate.Value == entryEndDate.Value)
            {
                oneDay = true;
                UpdateForm();
            }
        }

        private void entryEndDate_ValueChanged(object sender, EventArgs e)
        {
            if (oneDay)
            {
                oneDay = false;
                UpdateForm();
            }
            if (entryEndDate.Value < entryStartDate.Value)
            {
                entryStartDate.Value = entryEndDate.Value;
            }
            if (entryStartDate.Value == entryEndDate.Value)
            {
                oneDay = true;
                UpdateForm();
            }
        }

        private void SetAllScheduleToFalse()
        {
            scheduleOneOff = false;
            scheduleDaily = false;
            scheduleWeekly = false;
            scheduleMonthly = false;
            scheduleYearly = false;
            scheduleCustom = false;
            everyDay = false;
            everyWeek = false;
            everyMonth = false;
        }

        private void oneOffButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleOneOff = true;
            UpdateForm();
        }

        private void dailyButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleDaily = true;
            UpdateForm();
        }

        private void weeklyButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleWeekly = true;
            UpdateForm();
        }

        private void monthlyButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleMonthly = true;
            UpdateForm();
        }

        private void yearlyButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleYearly = true;
            UpdateForm();
        }

        private void customScheduleButton_Click(object sender, EventArgs e)
        {
            SetAllScheduleToFalse();
            scheduleCustom = true;
            UpdateForm();
        }

        private void daysButton_Click(object sender, EventArgs e)
        {
            everyDay = true;
            everyWeek = false;
            everyMonth = false;
        }

        private void weeksButton_Click(object sender, EventArgs e)
        {
            everyDay = false;
            everyWeek = true;
            everyMonth = false;
        }

        private void monthsButton_Click(object sender, EventArgs e)
        {
            everyDay = false;
            everyWeek = false;
            everyMonth = true;
        }


        private void frequencyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = numbersOnly(e);
        }

        private bool numbersOnly(KeyPressEventArgs userInput)
        {
            if (!char.IsDigit(userInput.KeyChar) && !char.IsControl(userInput.KeyChar))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void AddEntryForm_Shown(object sender, EventArgs e)
        {
            if (currentDate != null)
            {
                entryStartDate.Value = currentDate.Value;
                entryEndDate.Value = currentDate.Value;
            }
            if (changingEntry)
            {
                entryNameBox.Text = selectedEntry.name;
                locationInfoBox.Text = selectedEntry.location;
                if (selectedEntry.location == " N/A ") locationInfoBox.Text = "";
                DateTime selectedEntryStartDate = new DateTime(selectedEntry.startYear, selectedEntry.startMonth, selectedEntry.startDay);
                DateTime selectedEntryEndDate = new DateTime(selectedEntry.endYear, selectedEntry.endMonth, selectedEntry.endDay);
                entryStartDate.Value = (selectedEntryStartDate);
                entryEndDate.Value = (selectedEntryEndDate);
                startTimeBox.Text = selectedEntry.startTime;
                endTimeBox.Text = selectedEntry.endTime;
                createEntryButton.Text = "change";
                if (entryStartDate.Value == entryEndDate.Value) oneDay = true;
                else oneDay = false;
                if (startTimeBox.Text == "00:00" && endTimeBox.Text == "23:59") allDay = true;
                else allDay = false;
                if (locationInfoBox.Text == "") hasLocation = false;
                else hasLocation = true;
                float frequency = selectedEntry.scheduleFrequency;
                if (frequency == 0f) scheduleOneOff = true;
                else scheduleOneOff = false;
                if (frequency == 1f) scheduleDaily = true;
                else scheduleDaily = false;
                if (frequency == 7f)
                {
                    scheduleWeekly = true;
                }
                if (frequency == -1f)
                {
                    scheduleMonthly = true;
                }
                if (frequency == -12f)
                {
                    scheduleYearly = true;
                }
                if (frequency / 7 == 1f)
                {
                    everyWeek = true;
                    frequencyTextBox.Text = frequency.ToString();
                }
                if (frequency < -1f)
                {
                    everyMonth = true;
                    frequencyTextBox.Text = Convert.ToString(frequency * -1);
                }
                if (frequencyTextBox.Text == "0" && !scheduleOneOff)
                {
                    everyDay = true;
                    frequencyTextBox.Text = frequency.ToString();
                }
                UpdateForm();//the user will still have to press the custom button if
                             //they want to change the schedule, this is intentional
            }
        }
    }
}
