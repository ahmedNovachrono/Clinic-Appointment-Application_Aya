namespace Clinic_Appointment_Application
{
    partial class logInForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            logLbl = new Label();
            logInPanel = new Panel();
            label2 = new Label();
            passwordTxt = new TextBox();
            label1 = new Label();
            logBtn = new Button();
            userIDtxt = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            errorLbl = new Label();
            panel1.SuspendLayout();
            logInPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(logLbl);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1217, 95);
            panel1.TabIndex = 0;
            // 
            // logLbl
            // 
            logLbl.BackColor = Color.FromArgb(249, 223, 223);
            logLbl.Dock = DockStyle.Fill;
            logLbl.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            logLbl.Location = new Point(0, 0);
            logLbl.Name = "logLbl";
            logLbl.Size = new Size(1217, 95);
            logLbl.TabIndex = 0;
            logLbl.Text = "Log In";
            logLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logInPanel
            // 
            logInPanel.BackColor = Color.FromArgb(251, 239, 239);
            logInPanel.Controls.Add(errorLbl);
            logInPanel.Controls.Add(label2);
            logInPanel.Controls.Add(passwordTxt);
            logInPanel.Controls.Add(label1);
            logInPanel.Controls.Add(logBtn);
            logInPanel.Controls.Add(userIDtxt);
            logInPanel.Dock = DockStyle.Fill;
            logInPanel.Location = new Point(0, 95);
            logInPanel.Name = "logInPanel";
            logInPanel.Size = new Size(1217, 524);
            logInPanel.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(436, 230);
            label2.Name = "label2";
            label2.Size = new Size(106, 24);
            label2.TabIndex = 5;
            label2.Text = "Password";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // passwordTxt
            // 
            passwordTxt.Location = new Point(548, 230);
            passwordTxt.Name = "passwordTxt";
            passwordTxt.Size = new Size(202, 27);
            passwordTxt.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(436, 155);
            label1.Name = "label1";
            label1.Size = new Size(106, 24);
            label1.TabIndex = 3;
            label1.Text = "UserID";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logBtn
            // 
            logBtn.BackColor = Color.FromArgb(249, 223, 223);
            logBtn.FlatAppearance.BorderColor = Color.White;
            logBtn.FlatAppearance.BorderSize = 2;
            logBtn.FlatStyle = FlatStyle.Flat;
            logBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            logBtn.ForeColor = SystemColors.ControlDarkDark;
            logBtn.Location = new Point(548, 341);
            logBtn.Name = "logBtn";
            logBtn.Size = new Size(139, 51);
            logBtn.TabIndex = 1;
            logBtn.Text = "Log In";
            logBtn.UseVisualStyleBackColor = false;
            logBtn.Click += logBtn_Click;
            // 
            // userIDtxt
            // 
            userIDtxt.Location = new Point(548, 155);
            userIDtxt.Name = "userIDtxt";
            userIDtxt.Size = new Size(202, 27);
            userIDtxt.TabIndex = 2;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // errorLbl
            // 
            errorLbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            errorLbl.ForeColor = Color.Red;
            errorLbl.Location = new Point(436, 78);
            errorLbl.Name = "errorLbl";
            errorLbl.Size = new Size(377, 52);
            errorLbl.TabIndex = 6;
            errorLbl.Text = "label3";
            errorLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 619);
            Controls.Add(logInPanel);
            Controls.Add(panel1);
            Name = "logInForm";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            logInPanel.ResumeLayout(false);
            logInPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label logLbl;
        private Panel logInPanel;
        private Label label1;
        private Button logBtn;
        private TextBox userIDtxt;
        private Label label2;
        private TextBox passwordTxt;
        private ErrorProvider errorProvider1;
        private Label errorLbl;
    }
}