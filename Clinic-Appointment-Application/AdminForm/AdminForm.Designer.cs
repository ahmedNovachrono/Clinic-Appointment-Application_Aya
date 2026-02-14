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
            menuPanel = new Panel();
            menuLblHolderPanel = new Panel();
            label1 = new Label();
            appointmensBtn = new Button();
            mangeBtn = new Button();
            addDoctorBtn = new Button();
            addRecptionBtn = new Button();
            headerPnel = new Panel();
            signOutBtn = new Button();
            headerLbl = new Label();
            contentPanel = new Panel();
            menuPanel.SuspendLayout();
            menuLblHolderPanel.SuspendLayout();
            headerPnel.SuspendLayout();
            SuspendLayout();
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.FromArgb(245, 175, 175);
            menuPanel.Controls.Add(menuLblHolderPanel);
            menuPanel.Controls.Add(appointmensBtn);
            menuPanel.Controls.Add(mangeBtn);
            menuPanel.Controls.Add(addDoctorBtn);
            menuPanel.Controls.Add(addRecptionBtn);
            menuPanel.Dock = DockStyle.Left;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(200, 634);
            menuPanel.TabIndex = 0;
            // 
            // menuLblHolderPanel
            // 
            menuLblHolderPanel.Controls.Add(label1);
            menuLblHolderPanel.Dock = DockStyle.Top;
            menuLblHolderPanel.Location = new Point(0, 0);
            menuLblHolderPanel.Name = "menuLblHolderPanel";
            menuLblHolderPanel.Size = new Size(200, 125);
            menuLblHolderPanel.TabIndex = 4;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(200, 125);
            label1.TabIndex = 0;
            label1.Text = "Menu";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // appointmensBtn
            // 
            appointmensBtn.FlatAppearance.BorderSize = 0;
            appointmensBtn.FlatStyle = FlatStyle.Flat;
            appointmensBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            appointmensBtn.ForeColor = Color.White;
            appointmensBtn.Location = new Point(0, 143);
            appointmensBtn.Name = "appointmensBtn";
            appointmensBtn.Size = new Size(197, 52);
            appointmensBtn.TabIndex = 0;
            appointmensBtn.Text = "Appointments";
            appointmensBtn.UseVisualStyleBackColor = true;
            appointmensBtn.Click += appointmensBtn_Click;
            // 
            // mangeBtn
            // 
            mangeBtn.FlatAppearance.BorderSize = 0;
            mangeBtn.FlatStyle = FlatStyle.Flat;
            mangeBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            mangeBtn.ForeColor = Color.White;
            mangeBtn.Location = new Point(3, 368);
            mangeBtn.Name = "mangeBtn";
            mangeBtn.Size = new Size(197, 52);
            mangeBtn.TabIndex = 3;
            mangeBtn.Text = "Mange";
            mangeBtn.UseVisualStyleBackColor = true;
            // 
            // addDoctorBtn
            // 
            addDoctorBtn.FlatAppearance.BorderSize = 0;
            addDoctorBtn.FlatStyle = FlatStyle.Flat;
            addDoctorBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addDoctorBtn.ForeColor = Color.White;
            addDoctorBtn.Location = new Point(0, 293);
            addDoctorBtn.Name = "addDoctorBtn";
            addDoctorBtn.Size = new Size(197, 52);
            addDoctorBtn.TabIndex = 2;
            addDoctorBtn.Text = "Add Doctor";
            addDoctorBtn.UseVisualStyleBackColor = true;
            addDoctorBtn.Click += addDoctorBtn_Click;
            // 
            // addRecptionBtn
            // 
            addRecptionBtn.FlatAppearance.BorderSize = 0;
            addRecptionBtn.FlatStyle = FlatStyle.Flat;
            addRecptionBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addRecptionBtn.ForeColor = Color.White;
            addRecptionBtn.Location = new Point(3, 219);
            addRecptionBtn.Name = "addRecptionBtn";
            addRecptionBtn.Size = new Size(197, 52);
            addRecptionBtn.TabIndex = 1;
            addRecptionBtn.Text = "Add Recption";
            addRecptionBtn.UseVisualStyleBackColor = true;
            addRecptionBtn.Click += addRecptionBtn_Click;
            // 
            // headerPnel
            // 
            headerPnel.Controls.Add(signOutBtn);
            headerPnel.Controls.Add(headerLbl);
            headerPnel.Dock = DockStyle.Top;
            headerPnel.Location = new Point(200, 0);
            headerPnel.Name = "headerPnel";
            headerPnel.Size = new Size(874, 100);
            headerPnel.TabIndex = 1;
            // 
            // signOutBtn
            // 
            signOutBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            signOutBtn.BackColor = Color.FromArgb(249, 223, 223);
            signOutBtn.FlatAppearance.BorderSize = 0;
            signOutBtn.FlatStyle = FlatStyle.Flat;
            signOutBtn.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            signOutBtn.ForeColor = Color.IndianRed;
            signOutBtn.Location = new Point(728, 0);
            signOutBtn.Name = "signOutBtn";
            signOutBtn.Size = new Size(146, 100);
            signOutBtn.TabIndex = 5;
            signOutBtn.Text = "Sign Out";
            signOutBtn.UseVisualStyleBackColor = false;
            signOutBtn.Click += signOutBtn_Click;
            // 
            // headerLbl
            // 
            headerLbl.BackColor = Color.FromArgb(249, 223, 223);
            headerLbl.Dock = DockStyle.Fill;
            headerLbl.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            headerLbl.ForeColor = Color.IndianRed;
            headerLbl.Location = new Point(0, 0);
            headerLbl.Name = "headerLbl";
            headerLbl.Size = new Size(874, 100);
            headerLbl.TabIndex = 0;
            headerLbl.Text = "Admin";
            headerLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(251, 239, 239);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(200, 100);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(874, 534);
            contentPanel.TabIndex = 1;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1074, 634);
            Controls.Add(contentPanel);
            Controls.Add(headerPnel);
            Controls.Add(menuPanel);
            Name = "AdminForm";
            Text = "Form2";
            menuPanel.ResumeLayout(false);
            menuLblHolderPanel.ResumeLayout(false);
            headerPnel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel menuPanel;
        private Button addRecptionBtn;
        private Button addDoctorBtn;
        private Panel headerPnel;
        private Label headerLbl;
        private Panel contentPanel;
        private Panel menuLblHolderPanel;
        private Label label1;
        private Button appointmensBtn;
        private Button mangeBtn;
        private Button signOutBtn;
    }
}