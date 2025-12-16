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
            addRecptionBtn = new Button();
            addDoctorBtn = new Button();
            mangeBtn = new Button();
            appointmensBtn = new Button();
            headerPnel = new Panel();
            label1 = new Label();
            contentPanel = new Panel();
            menuPanel.SuspendLayout();
            headerPnel.SuspendLayout();
            SuspendLayout();
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.FromArgb(245, 175, 175);
            menuPanel.Controls.Add(appointmensBtn);
            menuPanel.Controls.Add(mangeBtn);
            menuPanel.Controls.Add(addDoctorBtn);
            menuPanel.Controls.Add(addRecptionBtn);
            menuPanel.Dock = DockStyle.Left;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(200, 643);
            menuPanel.TabIndex = 0;
            // 
            // addRecptionBtn
            // 
            addRecptionBtn.FlatAppearance.BorderSize = 0;
            addRecptionBtn.FlatStyle = FlatStyle.Flat;
            addRecptionBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addRecptionBtn.Location = new Point(3, 219);
            addRecptionBtn.Name = "addRecptionBtn";
            addRecptionBtn.Size = new Size(197, 52);
            addRecptionBtn.TabIndex = 0;
            addRecptionBtn.Text = "Add Recption";
            addRecptionBtn.UseVisualStyleBackColor = true;
            addRecptionBtn.Click += button1_Click_1;
            // 
            // addDoctorBtn
            // 
            addDoctorBtn.FlatAppearance.BorderSize = 0;
            addDoctorBtn.FlatStyle = FlatStyle.Flat;
            addDoctorBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addDoctorBtn.Location = new Point(0, 319);
            addDoctorBtn.Name = "addDoctorBtn";
            addDoctorBtn.Size = new Size(197, 52);
            addDoctorBtn.TabIndex = 2;
            addDoctorBtn.Text = "Add Doctor";
            addDoctorBtn.UseVisualStyleBackColor = true;
            // 
            // mangeBtn
            // 
            mangeBtn.FlatAppearance.BorderSize = 0;
            mangeBtn.FlatStyle = FlatStyle.Flat;
            mangeBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            mangeBtn.Location = new Point(3, 412);
            mangeBtn.Name = "mangeBtn";
            mangeBtn.Size = new Size(197, 52);
            mangeBtn.TabIndex = 3;
            mangeBtn.Text = "Mange";
            mangeBtn.UseVisualStyleBackColor = true;
            // 
            // appointmensBtn
            // 
            appointmensBtn.FlatAppearance.BorderSize = 0;
            appointmensBtn.FlatStyle = FlatStyle.Flat;
            appointmensBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            appointmensBtn.Location = new Point(0, 143);
            appointmensBtn.Name = "appointmensBtn";
            appointmensBtn.Size = new Size(197, 52);
            appointmensBtn.TabIndex = 4;
            appointmensBtn.Text = "Appointments";
            appointmensBtn.UseVisualStyleBackColor = true;
            // 
            // headerPnel
            // 
            headerPnel.Controls.Add(label1);
            headerPnel.Dock = DockStyle.Top;
            headerPnel.Location = new Point(200, 0);
            headerPnel.Name = "headerPnel";
            headerPnel.Size = new Size(854, 100);
            headerPnel.TabIndex = 1;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(249, 223, 223);
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 17F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(854, 100);
            label1.TabIndex = 0;
            label1.Text = "label1";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(251, 239, 239);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(200, 100);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(854, 543);
            contentPanel.TabIndex = 1;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1054, 643);
            Controls.Add(contentPanel);
            Controls.Add(headerPnel);
            Controls.Add(menuPanel);
            Name = "AdminForm";
            Text = "Form2";
            menuPanel.ResumeLayout(false);
            headerPnel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel menuPanel;
        private Button addRecptionBtn;
        private Button appointmensBtn;
        private Button mangeBtn;
        private Button addDoctorBtn;
        private Panel headerPnel;
        private Label label1;
        private Panel contentPanel;
    }
}