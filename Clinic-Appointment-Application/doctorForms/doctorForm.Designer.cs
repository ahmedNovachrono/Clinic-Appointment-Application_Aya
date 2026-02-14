namespace Clinic_Appointment_Application
{
    partial class doctorForm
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
            menuPanel = new Panel();
            appoitBtn = new Button();
            hederPanl = new Panel();
            signOutBtn = new Button();
            docFormHeaderLbl = new Label();
            contentpanl = new Panel();
            menuPanel.SuspendLayout();
            hederPanl.SuspendLayout();
            SuspendLayout();
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.FromArgb(245, 175, 175);
            menuPanel.Controls.Add(appoitBtn);
            menuPanel.Dock = DockStyle.Left;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(200, 611);
            menuPanel.TabIndex = 0;
            // 
            // appoitBtn
            // 
            appoitBtn.FlatAppearance.BorderSize = 0;
            appoitBtn.FlatStyle = FlatStyle.Flat;
            appoitBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            appoitBtn.ForeColor = Color.White;
            appoitBtn.Location = new Point(0, 137);
            appoitBtn.Name = "appoitBtn";
            appoitBtn.Size = new Size(197, 55);
            appoitBtn.TabIndex = 1;
            appoitBtn.Text = "Appointment";
            appoitBtn.UseVisualStyleBackColor = true;
            appoitBtn.Click += appoitBtn_Click;
            // 
            // hederPanl
            // 
            hederPanl.Controls.Add(signOutBtn);
            hederPanl.Controls.Add(docFormHeaderLbl);
            hederPanl.Dock = DockStyle.Top;
            hederPanl.Location = new Point(200, 0);
            hederPanl.Name = "hederPanl";
            hederPanl.Size = new Size(695, 100);
            hederPanl.TabIndex = 2;
            // 
            // signOutBtn
            // 
            signOutBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            signOutBtn.BackColor = Color.FromArgb(249, 223, 223);
            signOutBtn.FlatAppearance.BorderSize = 0;
            signOutBtn.FlatStyle = FlatStyle.Flat;
            signOutBtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            signOutBtn.ForeColor = Color.IndianRed;
            signOutBtn.Location = new Point(538, 0);
            signOutBtn.Name = "signOutBtn";
            signOutBtn.Size = new Size(157, 100);
            signOutBtn.TabIndex = 4;
            signOutBtn.Text = "Sign Out";
            signOutBtn.UseVisualStyleBackColor = false;
            signOutBtn.Click += signOutBtn_Click;
            // 
            // docFormHeaderLbl
            // 
            docFormHeaderLbl.BackColor = Color.FromArgb(249, 223, 223);
            docFormHeaderLbl.Dock = DockStyle.Fill;
            docFormHeaderLbl.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            docFormHeaderLbl.Location = new Point(0, 0);
            docFormHeaderLbl.Name = "docFormHeaderLbl";
            docFormHeaderLbl.Size = new Size(695, 100);
            docFormHeaderLbl.TabIndex = 3;
            docFormHeaderLbl.Text = "Main Page";
            docFormHeaderLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // contentpanl
            // 
            contentpanl.BackColor = Color.FromArgb(251, 239, 239);
            contentpanl.Dock = DockStyle.Fill;
            contentpanl.Location = new Point(200, 100);
            contentpanl.Name = "contentpanl";
            contentpanl.Size = new Size(695, 511);
            contentpanl.TabIndex = 3;
            // 
            // doctorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(895, 611);
            Controls.Add(contentpanl);
            Controls.Add(hederPanl);
            Controls.Add(menuPanel);
            Name = "doctorForm";
            Text = "Form1";
            Load += doctorForm_Load;
            menuPanel.ResumeLayout(false);
            hederPanl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel menuPanel;
        private Button appoitBtn;
        private Panel hederPanl;
        private Panel contentpanl;
        private Button signOutBtn;
        public Label docFormHeaderLbl;
    }
}