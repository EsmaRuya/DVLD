namespace DVLD.Applications.Local_Driving_License
{
    partial class frmLocalDrivingLicenseApplicationInfo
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
            ctrlDrivingLicenseApplicationInfo = new ctrlDrivingLicenseApplicationInfo();
            btnClose = new Button();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo
            // 
            ctrlDrivingLicenseApplicationInfo.BackColor = Color.White;
            ctrlDrivingLicenseApplicationInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDrivingLicenseApplicationInfo.Location = new Point(-1, 13);
            ctrlDrivingLicenseApplicationInfo.Margin = new Padding(4);
            ctrlDrivingLicenseApplicationInfo.Name = "ctrlDrivingLicenseApplicationInfo";
            ctrlDrivingLicenseApplicationInfo.Size = new Size(1040, 455);
            ctrlDrivingLicenseApplicationInfo.TabIndex = 0;
            ctrlDrivingLicenseApplicationInfo.Load += ctrlDrivingLicenseApplicationInfo1_Load;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F);
            btnClose.ForeColor = SystemColors.ActiveCaptionText;
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(883, 506);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(156, 36);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmLocalDrivingLicenseApplicationInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1054, 554);
            Controls.Add(btnClose);
            Controls.Add(ctrlDrivingLicenseApplicationInfo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLocalDrivingLicenseApplicationInfo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Local Driving License Application Info";
            Resize += frmLocalDrivingLicenseApplicationInfo_Resize;
            ResumeLayout(false);
        }

        #endregion

        private ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo;
        private Button btnClose;
    }
}