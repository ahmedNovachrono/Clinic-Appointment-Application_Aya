namespace Clinic_Appointment_Application
{
    partial class AdminForm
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
            panel1 = new Panel();
            panel2 = new Panel();
            homeButton = new Button();
            addReceptionButton = new Button();
            addDoctorButton = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(addDoctorButton);
            panel1.Controls.Add(addReceptionButton);
            panel1.Controls.Add(homeButton);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 450);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(250, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(596, 450);
            panel2.TabIndex = 1;
            // 
            // homeButton
            // 
            homeButton.BackColor = SystemColors.ControlDarkDark;
            homeButton.FlatAppearance.BorderColor = Color.Red;
            homeButton.FlatAppearance.BorderSize = 0;
            homeButton.FlatStyle = FlatStyle.Flat;
            homeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            homeButton.ForeColor = SystemColors.ButtonHighlight;
            homeButton.Location = new Point(26, 77);
            homeButton.Name = "homeButton";
            homeButton.RightToLeft = RightToLeft.No;
            homeButton.Size = new Size(194, 40);
            homeButton.TabIndex = 0;
            homeButton.Text = "Home";
            homeButton.UseVisualStyleBackColor = false;
            homeButton.Click += button1_Click;
            // 
            // addReceptionButton
            // 
            addReceptionButton.BackColor = SystemColors.ControlDarkDark;
            addReceptionButton.FlatAppearance.BorderColor = Color.Red;
            addReceptionButton.FlatAppearance.BorderSize = 0;
            addReceptionButton.FlatStyle = FlatStyle.Flat;
            addReceptionButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            addReceptionButton.ForeColor = SystemColors.ButtonHighlight;
            addReceptionButton.Location = new Point(26, 182);
            addReceptionButton.Name = "addReceptionButton";
            addReceptionButton.RightToLeft = RightToLeft.No;
            addReceptionButton.Size = new Size(194, 40);
            addReceptionButton.TabIndex = 1;
            addReceptionButton.Text = "Add Receptionest";
            addReceptionButton.UseVisualStyleBackColor = false;
            // 
            // addDoctorButton
            // 
            addDoctorButton.BackColor = SystemColors.ControlDarkDark;
            addDoctorButton.FlatAppearance.BorderColor = Color.Red;
            addDoctorButton.FlatAppearance.BorderSize = 0;
            addDoctorButton.FlatStyle = FlatStyle.Flat;
            addDoctorButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            addDoctorButton.ForeColor = SystemColors.ButtonHighlight;
            addDoctorButton.Location = new Point(26, 284);
            addDoctorButton.Name = "addDoctorButton";
            addDoctorButton.RightToLeft = RightToLeft.No;
            addDoctorButton.Size = new Size(194, 40);
            addDoctorButton.TabIndex = 2;
            addDoctorButton.Text = "Add Doctor";
            addDoctorButton.UseVisualStyleBackColor = false;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "AdminForm";
            Text = "Form2";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button homeButton;
        private Panel panel2;
        private Button addDoctorButton;
        private Button addReceptionButton;
    }
}