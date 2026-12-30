namespace DVLD.Applications.ReplaceLostOrDamagedLicense
{
    partial class frmReplaceLostOrDamagedLicenseApplication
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
            ctrlDriverLicenseInfoWithFilter1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            gbReplacement = new GroupBox();
            rbLost = new RadioButton();
            rbDamaged = new RadioButton();
            btnClose = new Button();
            btnReplace = new Button();
            linkShowNewLicenseInfo = new LinkLabel();
            linkShowLicensesHistory = new LinkLabel();
            gbApplicationNewLicenseInfo = new GroupBox();
            lblCreatedBy = new Label();
            lblOldLicenseID = new Label();
            lblReplacedLicenseID = new Label();
            lblApplicationFees = new Label();
            lblApplicationDate = new Label();
            lblReplaceLicenseAppID = new Label();
            pictureBox7 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            gbReplacement.SuspendLayout();
            gbApplicationNewLicenseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            ctrlDriverLicenseInfoWithFilter1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(1, 115);
            ctrlDriverLicenseInfoWithFilter1.Margin = new Padding(4);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(874, 453);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected;
            // 
            // gbReplacement
            // 
            gbReplacement.Controls.Add(rbLost);
            gbReplacement.Controls.Add(rbDamaged);
            gbReplacement.Location = new Point(6, 60);
            gbReplacement.Name = "gbReplacement";
            gbReplacement.Size = new Size(857, 60);
            gbReplacement.TabIndex = 1;
            gbReplacement.TabStop = false;
            gbReplacement.Text = "Replacement For : ";
            // 
            // rbLost
            // 
            rbLost.AutoSize = true;
            rbLost.Location = new Point(263, 23);
            rbLost.Name = "rbLost";
            rbLost.Size = new Size(117, 25);
            rbLost.TabIndex = 1;
            rbLost.TabStop = true;
            rbLost.Text = "Lost License";
            rbLost.UseVisualStyleBackColor = true;
            rbLost.CheckedChanged += rbLost_CheckedChanged;
            // 
            // rbDamaged
            // 
            rbDamaged.AutoSize = true;
            rbDamaged.Location = new Point(93, 23);
            rbDamaged.Name = "rbDamaged";
            rbDamaged.Size = new Size(156, 25);
            rbDamaged.TabIndex = 0;
            rbDamaged.TabStop = true;
            rbDamaged.Text = "Damaged License";
            rbDamaged.UseVisualStyleBackColor = true;
            rbDamaged.CheckedChanged += rbDamaged_CheckedChanged;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = SystemColors.ActiveCaption;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(563, 722);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(115, 33);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnReplace
            // 
            btnReplace.FlatStyle = FlatStyle.Flat;
            btnReplace.ForeColor = SystemColors.ActiveCaption;
            btnReplace.Location = new Point(684, 722);
            btnReplace.Name = "btnReplace";
            btnReplace.Size = new Size(180, 33);
            btnReplace.TabIndex = 13;
            btnReplace.Text = "Issue Replacement";
            btnReplace.UseVisualStyleBackColor = true;
            btnReplace.Click += btnReplace_Click;
            // 
            // linkShowNewLicenseInfo
            // 
            linkShowNewLicenseInfo.AutoSize = true;
            linkShowNewLicenseInfo.Enabled = false;
            linkShowNewLicenseInfo.Location = new Point(193, 719);
            linkShowNewLicenseInfo.Name = "linkShowNewLicenseInfo";
            linkShowNewLicenseInfo.Size = new Size(179, 21);
            linkShowNewLicenseInfo.TabIndex = 12;
            linkShowNewLicenseInfo.TabStop = true;
            linkShowNewLicenseInfo.Text = "Show New License Info";
            linkShowNewLicenseInfo.LinkClicked += linkShowNewLicenseInfo_LinkClicked;
            // 
            // linkShowLicensesHistory
            // 
            linkShowLicensesHistory.AutoSize = true;
            linkShowLicensesHistory.Location = new Point(14, 719);
            linkShowLicensesHistory.Name = "linkShowLicensesHistory";
            linkShowLicensesHistory.Size = new Size(173, 21);
            linkShowLicensesHistory.TabIndex = 11;
            linkShowLicensesHistory.TabStop = true;
            linkShowLicensesHistory.Text = "Show Licenses History";
            linkShowLicensesHistory.LinkClicked += linkShowLicensesHistory_LinkClicked;
            // 
            // gbApplicationNewLicenseInfo
            // 
            gbApplicationNewLicenseInfo.Controls.Add(lblCreatedBy);
            gbApplicationNewLicenseInfo.Controls.Add(lblOldLicenseID);
            gbApplicationNewLicenseInfo.Controls.Add(lblReplacedLicenseID);
            gbApplicationNewLicenseInfo.Controls.Add(lblApplicationFees);
            gbApplicationNewLicenseInfo.Controls.Add(lblApplicationDate);
            gbApplicationNewLicenseInfo.Controls.Add(lblReplaceLicenseAppID);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox7);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox8);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox9);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox3);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox2);
            gbApplicationNewLicenseInfo.Controls.Add(pictureBox1);
            gbApplicationNewLicenseInfo.Controls.Add(label8);
            gbApplicationNewLicenseInfo.Controls.Add(label9);
            gbApplicationNewLicenseInfo.Controls.Add(label10);
            gbApplicationNewLicenseInfo.Controls.Add(label3);
            gbApplicationNewLicenseInfo.Controls.Add(label2);
            gbApplicationNewLicenseInfo.Controls.Add(label1);
            gbApplicationNewLicenseInfo.Location = new Point(6, 565);
            gbApplicationNewLicenseInfo.Name = "gbApplicationNewLicenseInfo";
            gbApplicationNewLicenseInfo.Size = new Size(866, 151);
            gbApplicationNewLicenseInfo.TabIndex = 10;
            gbApplicationNewLicenseInfo.TabStop = false;
            gbApplicationNewLicenseInfo.Text = "Application New License Info";
            // 
            // lblCreatedBy
            // 
            lblCreatedBy.AutoSize = true;
            lblCreatedBy.Location = new Point(590, 108);
            lblCreatedBy.Name = "lblCreatedBy";
            lblCreatedBy.Size = new Size(64, 21);
            lblCreatedBy.TabIndex = 29;
            lblCreatedBy.Text = "######";
            // 
            // lblOldLicenseID
            // 
            lblOldLicenseID.AutoSize = true;
            lblOldLicenseID.Location = new Point(590, 72);
            lblOldLicenseID.Name = "lblOldLicenseID";
            lblOldLicenseID.Size = new Size(64, 21);
            lblOldLicenseID.TabIndex = 28;
            lblOldLicenseID.Text = "######";
            // 
            // lblReplacedLicenseID
            // 
            lblReplacedLicenseID.AutoSize = true;
            lblReplacedLicenseID.Location = new Point(590, 33);
            lblReplacedLicenseID.Name = "lblReplacedLicenseID";
            lblReplacedLicenseID.Size = new Size(64, 21);
            lblReplacedLicenseID.TabIndex = 27;
            lblReplacedLicenseID.Text = "######";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(187, 108);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(64, 21);
            lblApplicationFees.TabIndex = 24;
            lblApplicationFees.Text = "######";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(187, 72);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(64, 21);
            lblApplicationDate.TabIndex = 23;
            lblApplicationDate.Text = "######";
            // 
            // lblReplaceLicenseAppID
            // 
            lblReplaceLicenseAppID.AutoSize = true;
            lblReplaceLicenseAppID.Location = new Point(187, 33);
            lblReplaceLicenseAppID.Name = "lblReplaceLicenseAppID";
            lblReplaceLicenseAppID.Size = new Size(64, 21);
            lblReplaceLicenseAppID.TabIndex = 22;
            lblReplaceLicenseAppID.Text = "######";
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.person_man_72;
            pictureBox7.Location = new Point(561, 108);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(23, 21);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 19;
            pictureBox7.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = Properties.Resources.Number_32;
            pictureBox8.Location = new Point(561, 72);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(23, 21);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 18;
            pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.Number_32;
            pictureBox9.Location = new Point(561, 33);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(23, 21);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 17;
            pictureBox9.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.bill_32;
            pictureBox3.Location = new Point(158, 108);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(23, 21);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 13;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Calendar_32;
            pictureBox2.Location = new Point(158, 72);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(23, 21);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Number_32;
            pictureBox1.Location = new Point(158, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(23, 21);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(464, 108);
            label8.Name = "label8";
            label8.Size = new Size(90, 21);
            label8.TabIndex = 7;
            label8.Text = "Created By";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(440, 72);
            label9.Name = "label9";
            label9.Size = new Size(114, 21);
            label9.TabIndex = 6;
            label9.Text = "Old License ID";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(398, 33);
            label10.Name = "label10";
            label10.Size = new Size(156, 21);
            label10.TabIndex = 5;
            label10.Text = "Replaced License ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 108);
            label3.Name = "label3";
            label3.Size = new Size(131, 21);
            label3.TabIndex = 2;
            label3.Text = "Applicaiotn Fees";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 72);
            label2.Name = "label2";
            label2.Size = new Size(132, 21);
            label2.TabIndex = 1;
            label2.Text = "Application Date";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 33);
            label1.Name = "label1";
            label1.Size = new Size(144, 21);
            label1.TabIndex = 0;
            label1.Text = "L.R. Application ID";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaption;
            lblTitle.Location = new Point(326, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(216, 30);
            lblTitle.TabIndex = 15;
            lblTitle.Text = "License Replacement";
            // 
            // frmReplaceLostOrDamagedLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(870, 779);
            Controls.Add(lblTitle);
            Controls.Add(btnClose);
            Controls.Add(btnReplace);
            Controls.Add(linkShowNewLicenseInfo);
            Controls.Add(linkShowLicensesHistory);
            Controls.Add(gbApplicationNewLicenseInfo);
            Controls.Add(gbReplacement);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReplaceLostOrDamagedLicenseApplication";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmReplaceLostOrDamagedLicense";
            Activated += frmReplaceLostOrDamagedLicenseApplication_Activated;
            Load += frmReplaceLostOrDamagedLicenseApplication_Load;
            Resize += frmReplaceLostOrDamagedLicense_Resize;
            gbReplacement.ResumeLayout(false);
            gbReplacement.PerformLayout();
            gbApplicationNewLicenseInfo.ResumeLayout(false);
            gbApplicationNewLicenseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox gbReplacement;
        private RadioButton rbLost;
        private RadioButton rbDamaged;
        private Button btnClose;
        private Button btnReplace;
        private LinkLabel linkShowNewLicenseInfo;
        private LinkLabel linkShowLicensesHistory;
        private GroupBox gbApplicationNewLicenseInfo;
        private Label lblCreatedBy;
        private Label lblOldLicenseID;
        private Label lblReplacedLicenseID;
        private Label lblApplicationFees;
        private Label lblApplicationDate;
        private Label lblReplaceLicenseAppID;
        private PictureBox pictureBox7;
        private PictureBox pictureBox8;
        private PictureBox pictureBox9;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblTitle;
    }
}