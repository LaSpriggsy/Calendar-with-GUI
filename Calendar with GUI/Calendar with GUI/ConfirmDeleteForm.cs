using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calendar_with_GUI
{
    public partial class ConfirmDeleteForm : Form
    {
        Item selectedEntry;
        List<Item> entries;

        public ConfirmDeleteForm(List<Item> calendar, Item selectedEntry)
        {
            this.entries = calendar;

            foreach (Item entry in calendar)
            {
                if (entry == selectedEntry)//this is to get the entry from the list,
                                           //then save the list with or without the entry
                {
                    this.selectedEntry = entry;
                    break;
                }
            }
            InitializeComponent();
        }

        private void ConfirmDeleteButton_Click(object sender, EventArgs e)
        {
            selectedEntry.forgetEntry = true;
            selectedEntry.name = " N/A ";




            this.Close();
        }

        private void DoNotDeleteButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void SaveEntries()
        {
            string data = "";
            foreach (Item entry in entries)
            {

                if (!entry.forgetEntry) data += entry.SaveItem();
            }
            File.WriteAllText("calendar-data.txt", data);

        }

        private void ConfirmDeleteForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveEntries();
        }
    }
}
