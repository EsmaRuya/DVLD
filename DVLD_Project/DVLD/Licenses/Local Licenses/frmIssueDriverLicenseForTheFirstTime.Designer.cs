namespace DVLD.Licenses.Local_Licenses
{
    partial class frmIssueDriverLicenseForTheFirstTime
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
            ctrlDrivingLicenseApplicationInfo1 = new DVLD.Applications.Local_Driving_License.ctrlDrivingLicenseApplicationInfo();
            label1 = new Label();
            btnIssue = new Button();
            txtNotes = new TextBox();
            btnClose = new Button();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            ctrlDrivingLicenseApplicationInfo1.BackColor = Color.White;
            ctrlDrivingLicenseApplicationInfo1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDrivingLicenseApplicationInfo1.Location = new Point(1, -4);
            ctrlDrivingLicenseApplicationInfo1.Margin = new Padding(4);
            ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            ctrlDrivingLicenseApplicationInfo1.Size = new Size(1042, 465);
            ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 465);
            label1.Name = "label1";
            label1.Size = new Size(66, 21);
            label1.TabIndex = 1;
            label1.Text = "Notes : ";
            // 
            // btnIssue
            // 
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.ForeColor = SystemColors.ActiveCaption;
            btnIssue.Location = new Point(888, 588);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(143, 36);
            btnIssue.TabIndex = 2;
            btnIssue.Text = "Issue";
            btnIssue.UseVisualStyleBackColor = true;
            btnIssue.Click += btnIssue_Click;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(74, 472);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(957, 110);
            txtNotes.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = SystemColors.ActiveCaption;
            btnClose.Location = new Point(739, 588);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(143, 36);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmIssueDriverLicenseForTheFirstTime
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1044, 629);
            Controls.Add(btnClose);
            Controls.Add(txtNotes);
            Controls.Add(btnIssue);
            Controls.Add(label1);
            Controls.Add(ctrlDrivingLicenseApplicationInfo1);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmIssueDriverLicenseForTheFirstTime";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Issue Driver License For The First Time";
            Load += frmIssueDriverLicenseForTheFirstTime_Load;
            Resize += frmIssueDriverLicenseForTheFirstTime_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Applications.Local_Driving_License.ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo1;
        private Label label1;
        private Button btnIssue;
        private TextBox txtNotes;
        private Button btnClose;
    }
}