namespace Clinic_Appointment_Application.Page
{
    partial class addDoctor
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
            label2 = new Label();
            addDoctorPasswordTxt = new TextBox();
            label1 = new Label();
            addDoctorBtn = new Button();
            addDoctorTxtID = new TextBox();
            label3 = new Label();
            addDoctorNameTxt = new TextBox();
            DoctorSpectialist = new Label();
            addDoctorSpectialistTxt = new TextBox();
            addDoctorErrorLbl = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(445, 331);
            label2.Name = "label2";
            label2.Size = new Size(149, 24);
            label2.TabIndex = 10;
            label2.Text = "Doctor Password";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDoctorPasswordTxt
            // 
            addDoctorPasswordTxt.Anchor = AnchorStyles.None;
            addDoctorPasswordTxt.Location = new Point(600, 331);
            addDoctorPasswordTxt.Name = "addDoctorPasswordTxt";
            addDoctorPasswordTxt.Size = new Size(202, 27);
            addDoctorPasswordTxt.TabIndex = 9;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(458, 180);
            label1.Name = "label1";
            label1.Size = new Size(106, 24);
            label1.TabIndex = 8;
            label1.Text = "Doctor ID";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDoctorBtn
            // 
            addDoctorBtn.Anchor = AnchorStyles.None;
            addDoctorBtn.BackColor = Color.FromArgb(249, 223, 223);
            addDoctorBtn.FlatAppearance.BorderColor = Color.White;
            addDoctorBtn.FlatAppearance.BorderSize = 2;
            addDoctorBtn.FlatStyle = FlatStyle.Flat;
            addDoctorBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            addDoctorBtn.ForeColor = SystemColors.ControlDarkDark;
            addDoctorBtn.Location = new Point(560, 522);
            addDoctorBtn.Name = "addDoctorBtn";
            addDoctorBtn.Size = new Size(139, 51);
            addDoctorBtn.TabIndex = 6;
            addDoctorBtn.Text = "Add Doctor";
            addDoctorBtn.UseVisualStyleBackColor = false;
            addDoctorBtn.Click += addDoctorBtn_Click;
            // 
            // addDoctorTxtID
            // 
            addDoctorTxtID.Anchor = AnchorStyles.None;
            addDoctorTxtID.Location = new Point(600, 180);
            addDoctorTxtID.Name = "addDoctorTxtID";
            addDoctorTxtID.Size = new Size(202, 27);
            addDoctorTxtID.TabIndex = 7;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(445, 256);
            label3.Name = "label3";
            label3.Size = new Size(149, 24);
            label3.TabIndex = 12;
            label3.Text = "Doctor Name";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDoctorNameTxt
            // 
            addDoctorNameTxt.Anchor = AnchorStyles.None;
            addDoctorNameTxt.Location = new Point(600, 256);
            addDoctorNameTxt.Name = "addDoctorNameTxt";
            addDoctorNameTxt.Size = new Size(202, 27);
            addDoctorNameTxt.TabIndex = 11;
            // 
            // DoctorSpectialist
            // 
            DoctorSpectialist.Anchor = AnchorStyles.None;
            DoctorSpectialist.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            DoctorSpectialist.Location = new Point(445, 411);
            DoctorSpectialist.Name = "DoctorSpectialist";
            DoctorSpectialist.Size = new Size(149, 24);
            DoctorSpectialist.TabIndex = 14;
            DoctorSpectialist.Text = "Doctor Spectialist";
            DoctorSpectialist.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDoctorSpectialistTxt
            // 
            addDoctorSpectialistTxt.Anchor = AnchorStyles.None;
            addDoctorSpectialistTxt.Location = new Point(600, 411);
            addDoctorSpectialistTxt.Name = "addDoctorSpectialistTxt";
            addDoctorSpectialistTxt.Size = new Size(202, 27);
            addDoctorSpectialistTxt.TabIndex = 13;
            // 
            // addDoctorErrorLbl
            // 
            addDoctorErrorLbl.Anchor = AnchorStyles.None;
            addDoctorErrorLbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            addDoctorErrorLbl.ForeColor = Color.Red;
            addDoctorErrorLbl.Location = new Point(445, 111);
            addDoctorErrorLbl.Name = "addDoctorErrorLbl";
            addDoctorErrorLbl.Size = new Size(377, 52);
            addDoctorErrorLbl.TabIndex = 15;
            addDoctorErrorLbl.Text = "label3";
            addDoctorErrorLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDoctor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 239, 239);
            Controls.Add(addDoctorErrorLbl);
            Controls.Add(DoctorSpectialist);
            Controls.Add(addDoctorSpectialistTxt);
            Controls.Add(label3);
            Controls.Add(addDoctorNameTxt);
            Controls.Add(label2);
            Controls.Add(addDoctorPasswordTxt);
            Controls.Add(label1);
            Controls.Add(addDoctorBtn);
            Controls.Add(addDoctorTxtID);
            Name = "addDoctor";
            Size = new Size(1290, 727);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox addDoctorPasswordTxt;
        private Label label1;
        private Button addDoctorBtn;
        private TextBox addDoctorTxtID;
        private Label label3;
        private TextBox addDoctorNameTxt;
        private Label DoctorSpectialist;
        private TextBox addDoctorSpectialistTxt;
        private Label addDoctorErrorLbl;
    }
}
