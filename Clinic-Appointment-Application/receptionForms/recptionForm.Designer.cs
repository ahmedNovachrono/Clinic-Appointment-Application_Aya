
namespace Clinic_Appointment_Application
{
    partial class recptionForm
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
            addPatientBtn = new Button();
            headerPanel = new Panel();
            signOutBtn = new Button();
            headerLbl = new Label();
            contentPanel = new Panel();
            menuPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.FromArgb(245, 175, 175);
            menuPanel.Controls.Add(addPatientBtn);
            menuPanel.Dock = DockStyle.Left;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Margin = new Padding(2);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(160, 683);
            menuPanel.TabIndex = 0;
            // 
            // addPatientBtn
            // 
            addPatientBtn.FlatAppearance.BorderSize = 0;
            addPatientBtn.FlatStyle = FlatStyle.Flat;
            addPatientBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            addPatientBtn.ForeColor = Color.White;
            addPatientBtn.Location = new Point(2, 256);
            addPatientBtn.Margin = new Padding(2);
            addPatientBtn.Name = "addPatientBtn";
            addPatientBtn.Size = new Size(160, 52);
            addPatientBtn.TabIndex = 0;
            addPatientBtn.Text = "Add Patient";
            addPatientBtn.UseVisualStyleBackColor = true;
            addPatientBtn.Click += addPatientBtn_Click;
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(signOutBtn);
            headerPanel.Controls.Add(headerLbl);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(160, 0);
            headerPanel.Margin = new Padding(2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(925, 80);
            headerPanel.TabIndex = 1;
            // 
            // signOutBtn
            // 
            signOutBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            signOutBtn.BackColor = Color.FromArgb(249, 223, 223);
            signOutBtn.FlatAppearance.BorderSize = 0;
            signOutBtn.FlatStyle = FlatStyle.Flat;
            signOutBtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            signOutBtn.ForeColor = Color.IndianRed;
            signOutBtn.Location = new Point(765, 0);
            signOutBtn.Name = "signOutBtn";
            signOutBtn.Size = new Size(157, 80);
            signOutBtn.TabIndex = 5;
            signOutBtn.Text = "Sign Out";
            signOutBtn.UseVisualStyleBackColor = false;
            signOutBtn.Click += signOutBtn_Click;
            // 
            // headerLbl
            // 
            headerLbl.BackColor = Color.FromArgb(249, 223, 223);
            headerLbl.Dock = DockStyle.Fill;
            headerLbl.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            headerLbl.Location = new Point(0, 0);
            headerLbl.Margin = new Padding(2, 0, 2, 0);
            headerLbl.Name = "headerLbl";
            headerLbl.Size = new Size(925, 80);
            headerLbl.TabIndex = 0;
            headerLbl.Text = "Rception";
            headerLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(251, 239, 239);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(160, 80);
            contentPanel.Margin = new Padding(2);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(925, 603);
            contentPanel.TabIndex = 2;
            // 
            // recptionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 683);
            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(menuPanel);
            Margin = new Padding(2);
            Name = "recptionForm";
            Text = "Form1";
            menuPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel menuPanel;
        private Panel headerPanel;
        private Label headerLbl;
        private Panel contentPanel;
        private Button addPatientBtn;
        private Button signOutBtn;
    }
}
