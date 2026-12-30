namespace DVLD.Licenses.Local_Licenses.Controls
{
    partial class ctrlDriverLicenseInfoWithFilter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ctrlDriverLicenseInfo = new ctrlDriverLicenseInfo();
            gbFilter = new GroupBox();
            btnSearch = new Button();
            txtLicenseID = new TextBox();
            label1 = new Label();
            errorProvider = new ErrorProvider(components);
            gbFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfo
            // 
            ctrlDriverLicenseInfo.BackColor = Color.White;
            ctrlDriverLicenseInfo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ctrlDriverLicenseInfo.Location = new Point(0, 86);
            ctrlDriverLicenseInfo.Margin = new Padding(4);
            ctrlDriverLicenseInfo.Name = "ctrlDriverLicenseInfo";
            ctrlDriverLicenseInfo.Size = new Size(867, 365);
            ctrlDriverLicenseInfo.TabIndex = 0;
            // 
            // gbFilter
            // 
            gbFilter.Controls.Add(btnSearch);
            gbFilter.Controls.Add(txtLicenseID);
            gbFilter.Controls.Add(label1);
            gbFilter.Location = new Point(5, 4);
            gbFilter.Margin = new Padding(4);
            gbFilter.Name = "gbFilter";
            gbFilter.Padding = new Padding(4);
            gbFilter.Size = new Size(859, 81);
            gbFilter.TabIndex = 1;
            gbFilter.TabStop = false;
            gbFilter.Text = "Filter";
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = SystemColors.ActiveCaption;
            btnSearch.Image = Properties.Resources.id_help_32;
            btnSearch.Location = new Point(672, 33);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(180, 29);
            btnSearch.TabIndex = 2;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtLicenseID
            // 
            txtLicenseID.Location = new Point(109, 33);
            txtLicenseID.Name = "txtLicenseID";
            txtLicenseID.Size = new Size(557, 29);
            txtLicenseID.TabIndex = 1;
            txtLicenseID.KeyPress += txtLicenseID_KeyPress;
            txtLicenseID.Validating += txtLicenseID_Validating;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 37);
            label1.Name = "label1";
            label1.Size = new Size(84, 21);
            label1.TabIndex = 0;
            label1.Text = "License ID";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // ctrlDriverLicenseInfoWithFilter
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(gbFilter);
            Controls.Add(ctrlDriverLicenseInfo);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ctrlDriverLicenseInfoWithFilter";
            Size = new Size(874, 453);
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo;
        private GroupBox gbFilter;
        private TextBox txtLicenseID;
        private Label label1;
        private Button btnSearch;
        private ErrorProvider errorProvider;
    }
}
