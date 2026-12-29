namespace DVLD.Tests
{
    partial class frmScheduleTest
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
            ctrlScheduleTest = new DVLD.Tests.Controls.ctrlScheduleTest();
            btnClose = new Button();
            SuspendLayout();
            // 
            // ctrlScheduleTest
            // 
            ctrlScheduleTest.BackColor = Color.White;
            ctrlScheduleTest.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlScheduleTest.Location = new Point(13, 2);
            ctrlScheduleTest.Margin = new Padding(4);
            ctrlScheduleTest.Name = "ctrlScheduleTest";
            ctrlScheduleTest.Size = new Size(501, 643);
            ctrlScheduleTest.TabIndex = 0;
            ctrlScheduleTest.TestTypeID = DVLD_Business.clsTestType.enTestType.VisionTest;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(100, 636);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(326, 36);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmScheduleTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(524, 684);
            Controls.Add(btnClose);
            Controls.Add(ctrlScheduleTest);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmScheduleTest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Schedule Test";
            Load += frmScheduleTest_Load;
            Resize += frmScheduleTest_Resize;
            ResumeLayout(false);
        }

        #endregion

        private Controls.ctrlScheduleTest ctrlScheduleTest;
        private Button btnClose;
    }
}