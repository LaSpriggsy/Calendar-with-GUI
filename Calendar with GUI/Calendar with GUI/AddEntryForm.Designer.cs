namespace Calendar_with_GUI
{
    partial class AddEntryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            entryStartDate = new DateTimePicker();
            entryEndDate = new DateTimePicker();
            label1 = new Label();
            oneDayButtom = new Button();
            multipleDayButton = new Button();
            label2 = new Label();
            endLabel = new Label();
            label4 = new Label();
            allDayButton = new Button();
            label5 = new Label();
            startTimeBox = new TextBox();
            endTimeBox = new TextBox();
            label6 = new Label();
            label7 = new Label();
            entryNameBox = new TextBox();
            locationInfoBox = new TextBox();
            label9 = new Label();
            createEntryButton = new Button();
            cancelEntryButton = new Button();
            entryNameInvalidMessage = new Label();
            locationInvalidMessage = new Label();
            fieldsInvalidBox = new Label();
            timeInvalidBox = new Label();
            label3 = new Label();
            label8 = new Label();
            oneOffButton = new Button();
            dailyButton = new Button();
            monthlyButton = new Button();
            yearlyButton = new Button();
            customScheduleButton = new Button();
            label10 = new Label();
            frequencyTextBox = new TextBox();
            weeksButton = new Button();
            monthsButton = new Button();
            daysButton = new Button();
            weeklyButton = new Button();
            no29thText = new Label();
            leapYearText = new Label();
            invalidTimeBox = new Label();
            SuspendLayout();
            // 
            // entryStartDate
            // 
            entryStartDate.Location = new Point(32, 193);
            entryStartDate.Name = "entryStartDate";
            entryStartDate.Size = new Size(250, 27);
            entryStartDate.TabIndex = 0;
            entryStartDate.ValueChanged += entryStartDate_ValueChanged;
            // 
            // entryEndDate
            // 
            entryEndDate.CalendarMonthBackground = Color.White;
            entryEndDate.Location = new Point(421, 193);
            entryEndDate.Name = "entryEndDate";
            entryEndDate.Size = new Size(250, 27);
            entryEndDate.TabIndex = 1;
            entryEndDate.ValueChanged += entryEndDate_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 170);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 2;
            label1.Text = "Start:";
            // 
            // oneDayButtom
            // 
            oneDayButtom.Location = new Point(32, 128);
            oneDayButtom.Name = "oneDayButtom";
            oneDayButtom.Size = new Size(94, 29);
            oneDayButtom.TabIndex = 4;
            oneDayButtom.Text = "One day";
            oneDayButtom.UseVisualStyleBackColor = true;
            oneDayButtom.Click += oneDayButtom_Click;
            // 
            // multipleDayButton
            // 
            multipleDayButton.Location = new Point(132, 128);
            multipleDayButton.Name = "multipleDayButton";
            multipleDayButton.Size = new Size(129, 29);
            multipleDayButton.TabIndex = 5;
            multipleDayButton.Text = "Multiple days";
            multipleDayButton.UseVisualStyleBackColor = true;
            multipleDayButton.Click += multipleDayButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 105);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 6;
            label2.Text = "Entry length:";
            // 
            // endLabel
            // 
            endLabel.AutoSize = true;
            endLabel.BackColor = SystemColors.Control;
            endLabel.Location = new Point(421, 170);
            endLabel.Name = "endLabel";
            endLabel.Size = new Size(37, 20);
            endLabel.TabIndex = 7;
            endLabel.Text = "End:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 242);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 8;
            label4.Text = "Entry times:";
            // 
            // allDayButton
            // 
            allDayButton.Location = new Point(32, 265);
            allDayButton.Name = "allDayButton";
            allDayButton.Size = new Size(94, 29);
            allDayButton.TabIndex = 9;
            allDayButton.Text = "All day";
            allDayButton.UseVisualStyleBackColor = true;
            allDayButton.Click += allDayButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 23);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 11;
            label5.Text = "Entry name:";
            // 
            // startTimeBox
            // 
            startTimeBox.Location = new Point(263, 266);
            startTimeBox.MaxLength = 5;
            startTimeBox.Name = "startTimeBox";
            startTimeBox.Size = new Size(41, 27);
            startTimeBox.TabIndex = 12;
            startTimeBox.Text = "00:00";
            startTimeBox.TextChanged += startTimeBox_TextChanged;
            startTimeBox.KeyPress += startTimeBox_KeyPress;
            // 
            // endTimeBox
            // 
            endTimeBox.Location = new Point(382, 266);
            endTimeBox.MaxLength = 5;
            endTimeBox.Name = "endTimeBox";
            endTimeBox.Size = new Size(43, 27);
            endTimeBox.TabIndex = 13;
            endTimeBox.Text = "23:59";
            endTimeBox.TextChanged += endTimeBox_TextChanged;
            endTimeBox.KeyPress += endTimeBox_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(211, 268);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 14;
            label6.Text = "From:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(335, 269);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 15;
            label7.Text = "Until:";
            // 
            // entryNameBox
            // 
            entryNameBox.Location = new Point(32, 46);
            entryNameBox.MaxLength = 30;
            entryNameBox.Name = "entryNameBox";
            entryNameBox.Size = new Size(229, 27);
            entryNameBox.TabIndex = 16;
            entryNameBox.TextChanged += entryNameBox_TextChanged;
            // 
            // locationInfoBox
            // 
            locationInfoBox.Location = new Point(431, 46);
            locationInfoBox.MaxLength = 50;
            locationInfoBox.Multiline = true;
            locationInfoBox.Name = "locationInfoBox";
            locationInfoBox.Size = new Size(278, 50);
            locationInfoBox.TabIndex = 19;
            locationInfoBox.TextChanged += locationInfoBox_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(431, 23);
            label9.Name = "label9";
            label9.Size = new Size(169, 20);
            label9.TabIndex = 20;
            label9.Text = "Location info (optional):";
            // 
            // createEntryButton
            // 
            createEntryButton.Location = new Point(577, 409);
            createEntryButton.Name = "createEntryButton";
            createEntryButton.Size = new Size(94, 29);
            createEntryButton.TabIndex = 21;
            createEntryButton.Text = "Add Entry";
            createEntryButton.UseVisualStyleBackColor = true;
            createEntryButton.Click += createEntryButton_Click;
            // 
            // cancelEntryButton
            // 
            cancelEntryButton.Location = new Point(677, 409);
            cancelEntryButton.Name = "cancelEntryButton";
            cancelEntryButton.Size = new Size(94, 29);
            cancelEntryButton.TabIndex = 22;
            cancelEntryButton.Text = "Cancel";
            cancelEntryButton.UseVisualStyleBackColor = true;
            cancelEntryButton.Click += cancelEntryButton_Click;
            // 
            // entryNameInvalidMessage
            // 
            entryNameInvalidMessage.AutoSize = true;
            entryNameInvalidMessage.ForeColor = Color.Red;
            entryNameInvalidMessage.Location = new Point(32, 76);
            entryNameInvalidMessage.Name = "entryNameInvalidMessage";
            entryNameInvalidMessage.Size = new Size(0, 20);
            entryNameInvalidMessage.TabIndex = 23;
            // 
            // locationInvalidMessage
            // 
            locationInvalidMessage.AutoSize = true;
            locationInvalidMessage.ForeColor = Color.Red;
            locationInvalidMessage.Location = new Point(431, 99);
            locationInvalidMessage.Name = "locationInvalidMessage";
            locationInvalidMessage.Size = new Size(278, 20);
            locationInvalidMessage.TabIndex = 24;
            locationInvalidMessage.Text = "Location cannot contain the character \"|\"";
            // 
            // fieldsInvalidBox
            // 
            fieldsInvalidBox.AutoSize = true;
            fieldsInvalidBox.ForeColor = Color.Red;
            fieldsInvalidBox.Location = new Point(577, 386);
            fieldsInvalidBox.Name = "fieldsInvalidBox";
            fieldsInvalidBox.Size = new Size(160, 20);
            fieldsInvalidBox.TabIndex = 26;
            fieldsInvalidBox.Text = "Some fields are invalid";
            // 
            // timeInvalidBox
            // 
            timeInvalidBox.AutoSize = true;
            timeInvalidBox.ForeColor = Color.Red;
            timeInvalidBox.Location = new Point(431, 268);
            timeInvalidBox.Name = "timeInvalidBox";
            timeInvalidBox.Size = new Size(253, 20);
            timeInvalidBox.TabIndex = 27;
            timeInvalidBox.Text = "Entry cannot end before it has begun";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(263, 242);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 28;
            label3.Text = "hh:mm";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(32, 312);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 29;
            label8.Text = "Schedule";
            // 
            // oneOffButton
            // 
            oneOffButton.Location = new Point(32, 335);
            oneOffButton.Name = "oneOffButton";
            oneOffButton.Size = new Size(94, 29);
            oneOffButton.TabIndex = 30;
            oneOffButton.Text = "One off";
            oneOffButton.UseVisualStyleBackColor = true;
            oneOffButton.Click += oneOffButton_Click;
            // 
            // dailyButton
            // 
            dailyButton.Location = new Point(32, 370);
            dailyButton.Name = "dailyButton";
            dailyButton.Size = new Size(94, 29);
            dailyButton.TabIndex = 31;
            dailyButton.Text = "Daily";
            dailyButton.UseVisualStyleBackColor = true;
            dailyButton.Click += dailyButton_Click;
            // 
            // monthlyButton
            // 
            monthlyButton.Location = new Point(232, 370);
            monthlyButton.Name = "monthlyButton";
            monthlyButton.Size = new Size(94, 29);
            monthlyButton.TabIndex = 32;
            monthlyButton.Text = "Monthly";
            monthlyButton.UseVisualStyleBackColor = true;
            monthlyButton.Click += monthlyButton_Click;
            // 
            // yearlyButton
            // 
            yearlyButton.Location = new Point(332, 370);
            yearlyButton.Name = "yearlyButton";
            yearlyButton.Size = new Size(94, 29);
            yearlyButton.TabIndex = 33;
            yearlyButton.Text = "Yearly";
            yearlyButton.UseVisualStyleBackColor = true;
            yearlyButton.Click += yearlyButton_Click;
            // 
            // customScheduleButton
            // 
            customScheduleButton.Location = new Point(32, 405);
            customScheduleButton.Name = "customScheduleButton";
            customScheduleButton.Size = new Size(94, 29);
            customScheduleButton.TabIndex = 34;
            customScheduleButton.Text = "Custom";
            customScheduleButton.UseVisualStyleBackColor = true;
            customScheduleButton.Click += customScheduleButton_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(132, 409);
            label10.Name = "label10";
            label10.Size = new Size(47, 20);
            label10.TabIndex = 35;
            label10.Text = "Every:";
            // 
            // frequencyTextBox
            // 
            frequencyTextBox.Location = new Point(185, 407);
            frequencyTextBox.Name = "frequencyTextBox";
            frequencyTextBox.Size = new Size(41, 27);
            frequencyTextBox.TabIndex = 36;
            frequencyTextBox.KeyPress += frequencyTextBox_KeyPress;
            // 
            // weeksButton
            // 
            weeksButton.Location = new Point(338, 406);
            weeksButton.Name = "weeksButton";
            weeksButton.Size = new Size(94, 29);
            weeksButton.TabIndex = 40;
            weeksButton.Text = "Week(s)";
            weeksButton.UseVisualStyleBackColor = true;
            weeksButton.Click += weeksButton_Click;
            // 
            // monthsButton
            // 
            monthsButton.Location = new Point(438, 406);
            monthsButton.Name = "monthsButton";
            monthsButton.Size = new Size(94, 29);
            monthsButton.TabIndex = 39;
            monthsButton.Text = "Month(s)";
            monthsButton.UseVisualStyleBackColor = true;
            monthsButton.Click += monthsButton_Click;
            // 
            // daysButton
            // 
            daysButton.Location = new Point(238, 405);
            daysButton.Name = "daysButton";
            daysButton.Size = new Size(94, 29);
            daysButton.TabIndex = 38;
            daysButton.Text = "Day(s)";
            daysButton.UseVisualStyleBackColor = true;
            daysButton.Click += daysButton_Click;
            // 
            // weeklyButton
            // 
            weeklyButton.Location = new Point(132, 370);
            weeklyButton.Name = "weeklyButton";
            weeklyButton.Size = new Size(94, 29);
            weeklyButton.TabIndex = 41;
            weeklyButton.Text = "Weekly";
            weeklyButton.UseVisualStyleBackColor = true;
            weeklyButton.Click += weeklyButton_Click;
            // 
            // no29thText
            // 
            no29thText.AutoSize = true;
            no29thText.ForeColor = Color.Red;
            no29thText.Location = new Point(132, 347);
            no29thText.Name = "no29thText";
            no29thText.Size = new Size(355, 20);
            no29thText.TabIndex = 42;
            no29thText.Text = "Monthly schedules cannot be set on the 29th or later";
            // 
            // leapYearText
            // 
            leapYearText.AutoSize = true;
            leapYearText.ForeColor = Color.Red;
            leapYearText.Location = new Point(132, 327);
            leapYearText.Name = "leapYearText";
            leapYearText.Size = new Size(499, 20);
            leapYearText.TabIndex = 43;
            leapYearText.Text = "Yearly schedules cannot be set on the 31st of december during a leap year";
            // 
            // invalidTimeBox
            // 
            invalidTimeBox.AutoSize = true;
            invalidTimeBox.ForeColor = Color.Red;
            invalidTimeBox.Location = new Point(238, 296);
            invalidTimeBox.Name = "invalidTimeBox";
            invalidTimeBox.Size = new Size(306, 20);
            invalidTimeBox.TabIndex = 44;
            invalidTimeBox.Text = "Invalid time, please follow the hh:mm format";
            // 
            // AddEntryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(invalidTimeBox);
            Controls.Add(leapYearText);
            Controls.Add(no29thText);
            Controls.Add(weeklyButton);
            Controls.Add(weeksButton);
            Controls.Add(monthsButton);
            Controls.Add(daysButton);
            Controls.Add(frequencyTextBox);
            Controls.Add(label10);
            Controls.Add(customScheduleButton);
            Controls.Add(yearlyButton);
            Controls.Add(monthlyButton);
            Controls.Add(dailyButton);
            Controls.Add(oneOffButton);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(timeInvalidBox);
            Controls.Add(fieldsInvalidBox);
            Controls.Add(locationInvalidMessage);
            Controls.Add(entryNameInvalidMessage);
            Controls.Add(cancelEntryButton);
            Controls.Add(createEntryButton);
            Controls.Add(label9);
            Controls.Add(locationInfoBox);
            Controls.Add(entryNameBox);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(endTimeBox);
            Controls.Add(startTimeBox);
            Controls.Add(label5);
            Controls.Add(allDayButton);
            Controls.Add(label4);
            Controls.Add(endLabel);
            Controls.Add(label2);
            Controls.Add(multipleDayButton);
            Controls.Add(oneDayButtom);
            Controls.Add(label1);
            Controls.Add(entryEndDate);
            Controls.Add(entryStartDate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AddEntryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add/Edit Entry";
            Load += Form2_Load;
            Shown += AddEntryForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker entryStartDate;
        private DateTimePicker entryEndDate;
        private Label label1;
        private Button oneDayButtom;
        private Button multipleDayButton;
        private Label label2;
        private Label endLabel;
        private Label label4;
        private Button allDayButton;
        private Label label5;
        private TextBox startTimeBox;
        private TextBox endTimeBox;
        private Label label6;
        private Label label7;
        private TextBox entryNameBox;
        private TextBox locationInfoBox;
        private Label label9;
        private Button createEntryButton;
        private Button cancelEntryButton;
        private Label entryNameInvalidMessage;
        private Label locationInvalidMessage;
        private Label fieldsInvalidBox;
        private Label timeInvalidBox;
        private Label label3;
        private Label label8;
        private Button oneOffButton;
        private Button dailyButton;
        private Button monthlyButton;
        private Button yearlyButton;
        private Button customScheduleButton;
        private Label label10;
        private TextBox frequencyTextBox;
        private Button weeksButton;
        private Button monthsButton;
        private Button daysButton;
        private Button weeklyButton;
        private Label no29thText;
        private Label leapYearText;
        private Label invalidTimeBox;
    }
}