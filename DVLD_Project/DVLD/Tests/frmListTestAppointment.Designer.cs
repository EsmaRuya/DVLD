namespace DVLD.Tests
{
    partial class frmListTestAppointment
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
            ctrlDrivingLicenseApplicationInfo = new DVLD.Applications.Local_Driving_License.ctrlDrivingLicenseApplicationInfo();
            pictureBox = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            lblRecords = new Label();
            btnClose = new Button();
            btnAddNewAppointment = new Button();
            contextMenuStrip = new ContextMenuStrip(components);
            editToolStripMenuItem = new ToolStripMenuItem();
            takeTestToolStripMenuItem = new ToolStripMenuItem();
            dgvTestAppointments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            contextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestAppointments).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ActiveCaption;
            lblTitle.Location = new Point(416, 119);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(230, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Vision Test Appointment";
            // 
            // ctrlDrivingLicenseApplicationInfo
            // 
            ctrlDrivingLicenseApplicationInfo.BackColor = Color.White;
            ctrlDrivingLicenseApplicationInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDrivingLicenseApplicationInfo.Location = new Point(13, 140);
            ctrlDrivingLicenseApplicationInfo.Margin = new Padding(4);
            ctrlDrivingLicenseApplicationInfo.Name = "ctrlDrivingLicenseApplicationInfo";
            ctrlDrivingLicenseApplicationInfo.Size = new Size(1042, 464);
            ctrlDrivingLicenseApplicationInfo.TabIndex = 1;
            // 
            // pictureBox
            // 
            pictureBox.Image = Properties.Resources.eye_chart;
            pictureBox.Location = new Point(472, 12);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(125, 100);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.TabIndex = 2;
            pictureBox.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(13, 599);
            label2.Name = "label2";
            label2.Size = new Size(131, 21);
            label2.TabIndex = 3;
            label2.Text = "Appointments : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ActiveCaption;
            label3.Location = new Point(12, 782);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 4;
            label3.Text = "#Records : ";
            // 
            // lblRecords
            // 
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecords.ForeColor = SystemColors.ActiveCaption;
            lblRecords.Location = new Point(99, 782);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(19, 21);
            lblRecords.TabIndex = 5;
            lblRecords.Text = "0";
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(926, 775);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(124, 34);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnAddNewAppointment
            // 
            btnAddNewAppointment.FlatStyle = FlatStyle.Flat;
            btnAddNewAppointment.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddNewAppointment.Image = Properties.Resources.add_calendar_32;
            btnAddNewAppointment.Location = new Point(1004, 580);
            btnAddNewAppointment.Name = "btnAddNewAppointment";
            btnAddNewAppointment.Size = new Size(44, 42);
            btnAddNewAppointment.TabIndex = 7;
            btnAddNewAppointment.UseVisualStyleBackColor = true;
            btnAddNewAppointment.Click += btnAddNewAppointment_Click;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, takeTestToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip1";
            contextMenuStrip.Size = new Size(121, 48);
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(120, 22);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // takeTestToolStripMenuItem
            // 
            takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            takeTestToolStripMenuItem.Size = new Size(120, 22);
            takeTestToolStripMenuItem.Text = "Take Test";
            takeTestToolStripMenuItem.Click += takeTestToolStripMenuItem_Click;
            // 
            // dgvTestAppointments
            // 
            dgvTestAppointments.BackgroundColor = Color.White;
            dgvTestAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTestAppointments.ContextMenuStrip = contextMenuStrip;
            dgvTestAppointments.Location = new Point(13, 626);
            dgvTestAppointments.Name = "dgvTestAppointments";
            dgvTestAppointments.Size = new Size(1035, 143);
            dgvTestAppointments.TabIndex = 8;
            // 
            // frmListTestAppointment
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1068, 821);
            Controls.Add(lblTitle);
            Controls.Add(dgvTestAppointments);
            Controls.Add(btnAddNewAppointment);
            Controls.Add(btnClose);
            Controls.Add(lblRecords);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox);
            Controls.Add(ctrlDrivingLicenseApplicationInfo);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmListTestAppointment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "List Test Appointment";
            Load += frmListTestAppointment_Load;
            Resize += frmListTestAppointment_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            contextMenuStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTestAppointments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Applications.Local_Driving_License.ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo;
        private PictureBox pictureBox;
        private Label label2;
        private Label label3;
        private Label lblRecords;
        private Button btnClose;
        private Button btnAddNewAppointment;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem takeTestToolStripMenuItem;
        private DataGridView dgvTestAppointments;
    }
}