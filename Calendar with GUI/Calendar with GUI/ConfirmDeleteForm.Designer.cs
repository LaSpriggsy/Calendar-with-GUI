namespace Calendar_with_GUI
{
    partial class ConfirmDeleteForm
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
            label1 = new Label();
            confirmDeleteButton = new Button();
            doNotDeleteButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(355, 23);
            label1.TabIndex = 0;
            label1.Text = "Are you sure you want to delete this entry?";
            // 
            // confirmDeleteButton
            // 
            confirmDeleteButton.Location = new Point(64, 75);
            confirmDeleteButton.Name = "confirmDeleteButton";
            confirmDeleteButton.Size = new Size(94, 29);
            confirmDeleteButton.TabIndex = 1;
            confirmDeleteButton.Text = "YES";
            confirmDeleteButton.UseVisualStyleBackColor = true;
            confirmDeleteButton.Click += ConfirmDeleteButton_Click;
            // 
            // doNotDeleteButton
            // 
            doNotDeleteButton.Location = new Point(207, 75);
            doNotDeleteButton.Name = "doNotDeleteButton";
            doNotDeleteButton.Size = new Size(94, 29);
            doNotDeleteButton.TabIndex = 2;
            doNotDeleteButton.Text = "NO";
            doNotDeleteButton.UseVisualStyleBackColor = true;
            doNotDeleteButton.Click += DoNotDeleteButton_Click;
            // 
            // ConfirmDeleteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 138);
            Controls.Add(doNotDeleteButton);
            Controls.Add(confirmDeleteButton);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfirmDeleteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Delete Entry?";
            FormClosing += ConfirmDeleteForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button confirmDeleteButton;
        private Button doNotDeleteButton;
    }
}