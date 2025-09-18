using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calendar_with_GUI
{
    public partial class CellEntryDisplay : Form
    {
        GroupBox cellGroupBox = new GroupBox();
        CellData selectedCell = new CellData();
        List<Item> calendar;

        public CellEntryDisplay(List<Item> calendar, GroupBox cellGroupBox, CellData selectedCell)
        {
            this.calendar = calendar;
            this.cellGroupBox = cellGroupBox;
            this.selectedCell = selectedCell;
            InitializeComponent();
            this.Text = "Entries for: "+selectedCell.cellDate.Date.ToString("dd/MM/yyyy");
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void displayedEntryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (displayedEntryList.SelectedIndex != -1)
            {
                changeEntryButton.Show();
                removeEntryButton.Show();
            }
        }

        private void changeEntryButton_Click(object sender, EventArgs e)
        {
            int i = displayedEntryList.SelectedIndex;
            if (i != -1)
            {
                Item entryToEdit = selectedCell.cellEntries[i];
                AddEntryForm entryAddingForm = new AddEntryForm(true, entryToEdit, null);
                entryAddingForm.FormClosed += EntryAddingFormClosed;
                entryAddingForm.Show();

                this.Hide();
            }
        }

        private void EntryAddingFormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
            this.Close();
        }

        private void removeEntryButton_Click(object sender, EventArgs e)
        {
            int i = displayedEntryList.SelectedIndex;
            if (i != -1)
            {
                Item selectedEntry = selectedCell.cellEntries[i];
                ConfirmDeleteForm confirmDelete = new ConfirmDeleteForm(calendar, selectedEntry);
                confirmDelete.FormClosed += RefreshCellEntryDisplay;
                confirmDelete.Show();
            }

        }

        private void RefreshCellEntryDisplay(object sender, FormClosedEventArgs e)
        {
            //simply doing this.hide then this this.show won't work.
            LoadEntries();
        }
        private void cellEntryDisplay_Shown(object sender, EventArgs e)
        {
            LoadEntries();
        }
        private void LoadEntries()
        {
            displayedEntryList.Items.Clear();
            int i = -1;
            foreach (Item entry in selectedCell.cellEntries)
            {
                if (!entry.forgetEntry)
                {
                    i++;
                    displayedEntryList.Items.Add(entry.name);
                    if (entry.oneDay)
                    {
                        if (entry.allDay) displayedEntryList.Items[i] += "   |All Day";
                        else displayedEntryList.Items[i] += $"   |From{entry.startTime}   Until:{entry.endTime}";
                    }
                    else
                    {
                        string startDate = $"{entry.startYear}/{entry.startMonth}/{entry.startDay}";
                        string endDate = $"{entry.endYear}/{entry.endMonth}/{entry.endDay}";
                        if (entry.allDay) displayedEntryList.Items[i] += $"   |From:{startDate}   Until:{endDate}";
                        else displayedEntryList.Items[i] += $"   |From:{startDate} {entry.startTime}   Until:{endDate} {entry.endTime}";
                    }
                    if (entry.location != " N/A ")
                    {
                        displayedEntryList.Items[i] += $"\n |Location: {entry.location}";
                    }
                }

            }
        }

        private void addEntryButton_Click(object sender, EventArgs e)
        {
            AddEntryForm entryAddingForm = new AddEntryForm(false, null, selectedCell.cellDate);
            entryAddingForm.FormClosed += EntryAddingFormClosed;
            entryAddingForm.Show();
            this.Hide();
        }
    }
}
