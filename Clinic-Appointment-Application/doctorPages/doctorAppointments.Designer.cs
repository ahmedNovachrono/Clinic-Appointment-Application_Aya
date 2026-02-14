namespace Clinic_Appointment_Application
{
    partial class doctorAppointments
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
            tableLayoutPanel1 = new TableLayoutPanel();
            doctorAppointmentsDataGridView = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)doctorAppointmentsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(doctorAppointmentsDataGridView, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1095, 566);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // doctorAppointmentsDataGridView
            // 
            doctorAppointmentsDataGridView.AllowUserToAddRows = false;
            doctorAppointmentsDataGridView.AllowUserToDeleteRows = false;
            doctorAppointmentsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            doctorAppointmentsDataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            doctorAppointmentsDataGridView.BackgroundColor = Color.FromArgb(251, 239, 239);
            doctorAppointmentsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            doctorAppointmentsDataGridView.Dock = DockStyle.Fill;
            doctorAppointmentsDataGridView.Location = new Point(147, 33);
            doctorAppointmentsDataGridView.Name = "doctorAppointmentsDataGridView";
            doctorAppointmentsDataGridView.ReadOnly = true;
            doctorAppointmentsDataGridView.RowHeadersWidth = 51;
            doctorAppointmentsDataGridView.RowTemplate.Height = 29;
            doctorAppointmentsDataGridView.Size = new Size(800, 500);
            doctorAppointmentsDataGridView.TabIndex = 0;
            // 
            // doctorAppointments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "doctorAppointments";
            Size = new Size(1095, 566);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)doctorAppointmentsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView doctorAppointmentsDataGridView;
    }
}
