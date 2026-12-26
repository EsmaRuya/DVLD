namespace DVLD.Applications.Local_Driving_License
{
    partial class frmListLocalDrivingLicenseApplications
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            txtFilter = new TextBox();
            lblRecordsCount = new Label();
            label3 = new Label();
            cbxFilerBy = new ComboBox();
            label2 = new Label();
            btnClose = new Button();
            dgvListLDLapp = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            showApplicationDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            editApplicationToolStripMenuItem = new ToolStripMenuItem();
            deleteApplicationToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            cancelApplicationToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            sechduleTestsToolStripMenuItem = new ToolStripMenuItem();
            schuduleVisionTestToolStripMenuItem = new ToolStripMenuItem();
            sechduleWrittenTestToolStripMenuItem = new ToolStripMenuItem();
            sechduleStreetTestToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            issueDrivingLicenseFirstTimeToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            showLicenseToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            pictureBox1 = new PictureBox();
            btnAddNewApp = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListLDLapp).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaption;
            lblTitle.Location = new Point(290, 144);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(506, 37);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "List Local Driving License Applications";
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(247, 216);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(230, 29);
            txtFilter.TabIndex = 28;
            txtFilter.Visible = false;
            txtFilter.TextChanged += txtFilter_TextChanged;
            txtFilter.KeyPress += txtFilter_KeyPress;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecordsCount.ForeColor = SystemColors.ActiveCaption;
            lblRecordsCount.Location = new Point(106, 546);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(37, 21);
            lblRecordsCount.TabIndex = 26;
            lblRecordsCount.Text = "###";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaption;
            label3.Location = new Point(16, 546);
            label3.Name = "label3";
            label3.Size = new Size(95, 21);
            label3.TabIndex = 25;
            label3.Text = "# Records : ";
            // 
            // cbxFilerBy
            // 
            cbxFilerBy.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbxFilerBy.FormattingEnabled = true;
            cbxFilerBy.Items.AddRange(new object[] { "None", "L.D.L App ID", "National No.", "Full Name", "Status" });
            cbxFilerBy.Location = new Point(94, 216);
            cbxFilerBy.Name = "cbxFilerBy";
            cbxFilerBy.Size = new Size(147, 29);
            cbxFilerBy.TabIndex = 23;
            cbxFilerBy.Text = "None";
            cbxFilerBy.SelectedIndexChanged += cbxFilerBy_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(16, 217);
            label2.Name = "label2";
            label2.Size = new Size(72, 21);
            label2.TabIndex = 22;
            label2.Text = "Filter By";
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(1039, 539);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(135, 35);
            btnClose.TabIndex = 27;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // dgvListLDLapp
            // 
            dgvListLDLapp.AllowUserToAddRows = false;
            dgvListLDLapp.AllowUserToDeleteRows = false;
            dgvListLDLapp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListLDLapp.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvListLDLapp.BackgroundColor = Color.White;
            dgvListLDLapp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListLDLapp.ContextMenuStrip = contextMenuStrip1;
            dgvListLDLapp.Location = new Point(16, 254);
            dgvListLDLapp.Name = "dgvListLDLapp";
            dgvListLDLapp.ReadOnly = true;
            dgvListLDLapp.Size = new Size(1158, 274);
            dgvListLDLapp.TabIndex = 21;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { showApplicationDetailsToolStripMenuItem, toolStripSeparator1, editApplicationToolStripMenuItem, deleteApplicationToolStripMenuItem, toolStripSeparator2, cancelApplicationToolStripMenuItem, toolStripSeparator3, sechduleTestsToolStripMenuItem, toolStripSeparator4, issueDrivingLicenseFirstTimeToolStripMenuItem, toolStripSeparator5, showLicenseToolStripMenuItem, toolStripSeparator6, showPersonLicenseHistoryToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(246, 216);
            // 
            // showApplicationDetailsToolStripMenuItem
            // 
            showApplicationDetailsToolStripMenuItem.Name = "showApplicationDetailsToolStripMenuItem";
            showApplicationDetailsToolStripMenuItem.Size = new Size(245, 22);
            showApplicationDetailsToolStripMenuItem.Text = "Show Application Details";
            showApplicationDetailsToolStripMenuItem.Click += showApplicationDetailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(242, 6);
            // 
            // editApplicationToolStripMenuItem
            // 
            editApplicationToolStripMenuItem.Name = "editApplicationToolStripMenuItem";
            editApplicationToolStripMenuItem.Size = new Size(245, 22);
            editApplicationToolStripMenuItem.Text = "Edit Application";
            editApplicationToolStripMenuItem.Click += editApplicationToolStripMenuItem_Click;
            // 
            // deleteApplicationToolStripMenuItem
            // 
            deleteApplicationToolStripMenuItem.Name = "deleteApplicationToolStripMenuItem";
            deleteApplicationToolStripMenuItem.Size = new Size(245, 22);
            deleteApplicationToolStripMenuItem.Text = "Delete Application";
            deleteApplicationToolStripMenuItem.Click += deleteApplicationToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(242, 6);
            // 
            // cancelApplicationToolStripMenuItem
            // 
            cancelApplicationToolStripMenuItem.Name = "cancelApplicationToolStripMenuItem";
            cancelApplicationToolStripMenuItem.Size = new Size(245, 22);
            cancelApplicationToolStripMenuItem.Text = "Cancel Application";
            cancelApplicationToolStripMenuItem.Click += cancelApplicationToolStripMenuItem_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(242, 6);
            // 
            // sechduleTestsToolStripMenuItem
            // 
            sechduleTestsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { schuduleVisionTestToolStripMenuItem, sechduleWrittenTestToolStripMenuItem, sechduleStreetTestToolStripMenuItem });
            sechduleTestsToolStripMenuItem.Name = "sechduleTestsToolStripMenuItem";
            sechduleTestsToolStripMenuItem.Size = new Size(245, 22);
            sechduleTestsToolStripMenuItem.Text = "Sechdule Tests";
            // 
            // schuduleVisionTestToolStripMenuItem
            // 
            schuduleVisionTestToolStripMenuItem.Name = "schuduleVisionTestToolStripMenuItem";
            schuduleVisionTestToolStripMenuItem.Size = new Size(187, 22);
            schuduleVisionTestToolStripMenuItem.Text = "Schedule Vision Test";
            schuduleVisionTestToolStripMenuItem.Click += schuduleVisionTestToolStripMenuItem_Click;
            // 
            // sechduleWrittenTestToolStripMenuItem
            // 
            sechduleWrittenTestToolStripMenuItem.Name = "sechduleWrittenTestToolStripMenuItem";
            sechduleWrittenTestToolStripMenuItem.Size = new Size(187, 22);
            sechduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            sechduleWrittenTestToolStripMenuItem.Click += sechduleWrittenTestToolStripMenuItem_Click;
            // 
            // sechduleStreetTestToolStripMenuItem
            // 
            sechduleStreetTestToolStripMenuItem.Name = "sechduleStreetTestToolStripMenuItem";
            sechduleStreetTestToolStripMenuItem.Size = new Size(187, 22);
            sechduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            sechduleStreetTestToolStripMenuItem.Click += sechduleStreetTestToolStripMenuItem_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(242, 6);
            // 
            // issueDrivingLicenseFirstTimeToolStripMenuItem
            // 
            issueDrivingLicenseFirstTimeToolStripMenuItem.Name = "issueDrivingLicenseFirstTimeToolStripMenuItem";
            issueDrivingLicenseFirstTimeToolStripMenuItem.Size = new Size(245, 22);
            issueDrivingLicenseFirstTimeToolStripMenuItem.Text = "Issue Driving License (First Time)";
            issueDrivingLicenseFirstTimeToolStripMenuItem.Click += issueDrivingLicenseFirstTimeToolStripMenuItem_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(242, 6);
            // 
            // showLicenseToolStripMenuItem
            // 
            showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            showLicenseToolStripMenuItem.Size = new Size(245, 22);
            showLicenseToolStripMenuItem.Text = "Show License";
            showLicenseToolStripMenuItem.Click += showLicenseToolStripMenuItem_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(242, 6);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(245, 22);
            showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Applications;
            pictureBox1.Location = new Point(413, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(261, 121);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 29;
            pictureBox1.TabStop = false;
            // 
            // btnAddNewApp
            // 
            btnAddNewApp.FlatStyle = FlatStyle.Flat;
            btnAddNewApp.Image = Properties.Resources.papers_321;
            btnAddNewApp.Location = new Point(1113, 210);
            btnAddNewApp.Name = "btnAddNewApp";
            btnAddNewApp.Size = new Size(61, 38);
            btnAddNewApp.TabIndex = 30;
            btnAddNewApp.UseVisualStyleBackColor = true;
            btnAddNewApp.Click += btnAddNewApp_Click;
            // 
            // frmListLocalDrivingLicenseApplications
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1186, 586);
            Controls.Add(btnAddNewApp);
            Controls.Add(pictureBox1);
            Controls.Add(txtFilter);
            Controls.Add(lblRecordsCount);
            Controls.Add(label3);
            Controls.Add(cbxFilerBy);
            Controls.Add(label2);
            Controls.Add(btnClose);
            Controls.Add(dgvListLDLapp);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmListLocalDrivingLicenseApplications";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "List Local Driving License Applications";
            Load += frmListLocalDrivingLicenseApplications_Load;
            Resize += frmListLocalDrivingLicenseApplications_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvListLDLapp).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox cbisActive;
        private TextBox txtFilter;
        private Label lblRecordsCount;
        private Label label3;
        private Button btnAddNewUser;
        private ComboBox cbxFilerBy;
        private Label label2;
        private Button btnClose;
        private DataGridView dgvListLDLapp;
        private PictureBox pictureBox1;
        private Button btnAddNewApplication;
        private Button btnAddNewApp;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem showApplicationDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem editApplicationToolStripMenuItem;
        private ToolStripMenuItem deleteApplicationToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem cancelApplicationToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem sechduleTestsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem issueDrivingLicenseFirstTimeToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem showLicenseToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripMenuItem schuduleVisionTestToolStripMenuItem;
        private ToolStripMenuItem sechduleWrittenTestToolStripMenuItem;
        private ToolStripMenuItem sechduleStreetTestToolStripMenuItem;
    }
}