namespace DVLD.Licenses.Local_Licenses
{
    partial class frmShowLicenseInfo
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
            lblTitle = new Label();
            ctrlDriverLicenseInfo = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfo();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaption;
            lblTitle.Location = new Point(318, 131);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(256, 37);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Driver License Info";
            // 
            // ctrlDriverLicenseInfo
            // 
            ctrlDriverLicenseInfo.BackColor = Color.White;
            ctrlDriverLicenseInfo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDriverLicenseInfo.Location = new Point(13, 164);
            ctrlDriverLicenseInfo.Margin = new Padding(4);
            ctrlDriverLicenseInfo.Name = "ctrlDriverLicenseInfo";
            ctrlDriverLicenseInfo.Size = new Size(867, 365);
            ctrlDriverLicenseInfo.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.driver_license;
            pictureBox1.Location = new Point(374, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 116);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // frmShowLicenseInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(889, 536);
            Controls.Add(lblTitle);
            Controls.Add(pictureBox1);
            Controls.Add(ctrlDriverLicenseInfo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmShowLicenseInfo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Show License Info";
            Load += frmShowLicenseInfo_Load;
            Resize += frmShowLicenseInfo_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Controls.ctrlDriverLicenseInfo ctrlDriverLicenseInfo;
        private PictureBox pictureBox1;
    }
}