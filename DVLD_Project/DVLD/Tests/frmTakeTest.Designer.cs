namespace DVLD.Tests
{
    partial class frmTakeTest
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
            label2 = new Label();
            lblMessageToUser = new Label();
            rdbtnPass = new RadioButton();
            rdbtnFail = new RadioButton();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            ctrlScheduledTest = new DVLD.Tests.Controls.ctrlScheduledTest();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(61, 501);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 1;
            label1.Text = "Result ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(57, 542);
            label2.Name = "label2";
            label2.Size = new Size(54, 21);
            label2.TabIndex = 2;
            label2.Text = "Notes";
            // 
            // lblMessageToUser
            // 
            lblMessageToUser.AutoSize = true;
            lblMessageToUser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMessageToUser.ForeColor = Color.Red;
            lblMessageToUser.Location = new Point(337, 501);
            lblMessageToUser.Name = "lblMessageToUser";
            lblMessageToUser.Size = new Size(230, 21);
            lblMessageToUser.TabIndex = 3;
            lblMessageToUser.Text = "You can not change the result!";
            // 
            // rdbtnPass
            // 
            rdbtnPass.AutoSize = true;
            rdbtnPass.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            rdbtnPass.Location = new Point(161, 499);
            rdbtnPass.Name = "rdbtnPass";
            rdbtnPass.Size = new Size(59, 25);
            rdbtnPass.TabIndex = 4;
            rdbtnPass.TabStop = true;
            rdbtnPass.Text = "Pass";
            rdbtnPass.UseVisualStyleBackColor = true;
            // 
            // rdbtnFail
            // 
            rdbtnFail.AutoSize = true;
            rdbtnFail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            rdbtnFail.Location = new Point(224, 499);
            rdbtnFail.Name = "rdbtnFail";
            rdbtnFail.Size = new Size(51, 25);
            rdbtnFail.TabIndex = 5;
            rdbtnFail.TabStop = true;
            rdbtnFail.Text = "Fail";
            rdbtnFail.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Number_32;
            pictureBox2.Location = new Point(112, 490);
            pictureBox2.Margin = new Padding(4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(42, 42);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Number_32;
            pictureBox1.Location = new Point(112, 531);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 42);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // ctrlScheduledTest
            // 
            ctrlScheduledTest.BackColor = Color.White;
            ctrlScheduledTest.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlScheduledTest.Location = new Point(1, -2);
            ctrlScheduledTest.Margin = new Padding(4);
            ctrlScheduledTest.Name = "ctrlScheduledTest";
            ctrlScheduledTest.Size = new Size(576, 504);
            ctrlScheduledTest.TabIndex = 13;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(161, 531);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(406, 79);
            txtNotes.TabIndex = 14;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ActiveCaption;
            btnSave.Location = new Point(424, 616);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(143, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ActiveCaption;
            btnClose.Location = new Point(273, 616);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(143, 34);
            btnClose.TabIndex = 16;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmTakeTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(579, 662);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(pictureBox2);
            Controls.Add(rdbtnFail);
            Controls.Add(rdbtnPass);
            Controls.Add(lblMessageToUser);
            Controls.Add(label1);
            Controls.Add(ctrlScheduledTest);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            MaximizeBox = false;
            Name = "frmTakeTest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Take Test";
            Load += frmTakeTest_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label lblMessageToUser;
        private RadioButton rdbtnPass;
        private RadioButton rdbtnFail;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Controls.ctrlScheduledTest ctrlScheduledTest;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnClose;
    }
}