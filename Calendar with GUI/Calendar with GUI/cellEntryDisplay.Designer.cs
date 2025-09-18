namespace Calendar_with_GUI
{
    partial class CellEntryDisplay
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
            displayedEntryList = new ListBox();
            exitButton = new Button();
            changeEntryButton = new Button();
            removeEntryButton = new Button();
            addEntryButton = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // displayedEntryList
            // 
            displayedEntryList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            displayedEntryList.FormattingEnabled = true;
            displayedEntryList.Location = new Point(18, 12);
            displayedEntryList.Name = "displayedEntryList";
            displayedEntryList.Size = new Size(576, 424);
            displayedEntryList.TabIndex = 0;
            displayedEntryList.SelectedIndexChanged += displayedEntryList_SelectedIndexChanged;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(694, 407);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(94, 29);
            exitButton.TabIndex = 1;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // changeEntryButton
            // 
            changeEntryButton.Location = new Point(600, 54);
            changeEntryButton.Name = "changeEntryButton";
            changeEntryButton.Size = new Size(188, 29);
            changeEntryButton.TabIndex = 2;
            changeEntryButton.Text = "Edit/View info";
            changeEntryButton.UseVisualStyleBackColor = true;
            changeEntryButton.Visible = false;
            changeEntryButton.Click += changeEntryButton_Click;
            // 
            // removeEntryButton
            // 
            removeEntryButton.Location = new Point(600, 89);
            removeEntryButton.Name = "removeEntryButton";
            removeEntryButton.Size = new Size(188, 29);
            removeEntryButton.TabIndex = 3;
            removeEntryButton.Text = "Delete";
            removeEntryButton.UseVisualStyleBackColor = true;
            removeEntryButton.Visible = false;
            removeEntryButton.Click += removeEntryButton_Click;
            // 
            // addEntryButton
            // 
            addEntryButton.Location = new Point(694, 12);
            addEntryButton.Name = "addEntryButton";
            addEntryButton.Size = new Size(94, 29);
            addEntryButton.TabIndex = 4;
            addEntryButton.Text = "Add entry";
            addEntryButton.UseVisualStyleBackColor = true;
            addEntryButton.Click += addEntryButton_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(614, 159);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(150, 101);
            textBox1.TabIndex = 6;
            textBox1.Text = "Select an entry and then either edit/view entry info or delete the entry.";
            // 
            // CellEntryDisplay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(addEntryButton);
            Controls.Add(removeEntryButton);
            Controls.Add(changeEntryButton);
            Controls.Add(exitButton);
            Controls.Add(displayedEntryList);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CellEntryDisplay";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "cellEntryDisplay";
            Shown += cellEntryDisplay_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox displayedEntryList;
        private Button exitButton;
        private Button changeEntryButton;
        private Button removeEntryButton;
        private Button addEntryButton;
        private TextBox textBox1;
    }
}