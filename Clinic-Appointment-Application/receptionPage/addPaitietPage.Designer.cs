namespace Clinic_Appointment_Application
{
    partial class addPaitietPage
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
            label1 = new Label();
            patientNameTxt = new TextBox();
            patientIDTxt = new TextBox();
            label2 = new Label();
            addPatient = new Button();
            errorLbl = new Label();
            doctorsComboBox = new ComboBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(222, 134);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Patient Name";
            // 
            // patientNameTxt
            // 
            patientNameTxt.Location = new Point(387, 132);
            patientNameTxt.Margin = new Padding(2);
            patientNameTxt.Name = "patientNameTxt";
            patientNameTxt.Size = new Size(193, 27);
            patientNameTxt.TabIndex = 1;
            // 
            // patientIDTxt
            // 
            patientIDTxt.Location = new Point(387, 203);
            patientIDTxt.Margin = new Padding(2);
            patientIDTxt.Name = "patientIDTxt";
            patientIDTxt.Size = new Size(193, 27);
            patientIDTxt.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(232, 206);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 2;
            label2.Text = "Patient ID";
            // 
            // addPatient
            // 
            addPatient.BackColor = Color.FromArgb(249, 223, 223);
            addPatient.FlatAppearance.BorderSize = 0;
            addPatient.FlatStyle = FlatStyle.Flat;
            addPatient.ForeColor = SystemColors.ControlDarkDark;
            addPatient.Location = new Point(355, 422);
            addPatient.Margin = new Padding(2);
            addPatient.Name = "addPatient";
            addPatient.Size = new Size(125, 44);
            addPatient.TabIndex = 4;
            addPatient.Text = "Add Paitient";
            addPatient.UseVisualStyleBackColor = false;
            addPatient.Click += addPatient_Click;
            // 
            // errorLbl
            // 
            errorLbl.ForeColor = Color.Red;
            errorLbl.Location = new Point(346, 83);
            errorLbl.Margin = new Padding(2, 0, 2, 0);
            errorLbl.Name = "errorLbl";
            errorLbl.Size = new Size(266, 32);
            errorLbl.TabIndex = 5;
            errorLbl.Text = "label3";
            errorLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // doctorsComboBox
            // 
            doctorsComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            doctorsComboBox.FormattingEnabled = true;
            doctorsComboBox.Location = new Point(377, 337);
            doctorsComboBox.Margin = new Padding(2);
            doctorsComboBox.Name = "doctorsComboBox";
            doctorsComboBox.Size = new Size(294, 31);
            doctorsComboBox.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(232, 339);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 7;
            label3.Text = "Pick a Doctor";
            // 
            // addPaitietPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 239, 239);
            Controls.Add(label3);
            Controls.Add(doctorsComboBox);
            Controls.Add(errorLbl);
            Controls.Add(addPatient);
            Controls.Add(patientIDTxt);
            Controls.Add(label2);
            Controls.Add(patientNameTxt);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "addPaitietPage";
            Size = new Size(820, 506);
            Load += addPaitietPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox patientNameTxt;
        private TextBox patientIDTxt;
        private Label label2;
        private Button addPatient;
        private Label errorLbl;
        private ComboBox doctorsComboBox;
        private Label label3;
    }
}
