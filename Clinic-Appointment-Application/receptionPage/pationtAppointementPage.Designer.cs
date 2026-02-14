namespace Clinic_Appointment_Application
{
    partial class pationtAppointementPage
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
            appintmentsGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)appintmentsGrid).BeginInit();
            SuspendLayout();
            // 
            // appintmentsGrid
            // 
            appintmentsGrid.BackgroundColor = Color.FromArgb(251, 239, 239);
            appintmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            appintmentsGrid.Location = new Point(100, 35);
            appintmentsGrid.Name = "appintmentsGrid";
            appintmentsGrid.RowHeadersWidth = 62;
            appintmentsGrid.RowTemplate.Height = 33;
            appintmentsGrid.Size = new Size(911, 560);
            appintmentsGrid.TabIndex = 0;
            // 
            // pationtAppointementPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 223, 223);
            Controls.Add(appintmentsGrid);
            Name = "pationtAppointementPage";
            Size = new Size(1097, 637);
            Load += pationtAppointementPage_Load;
            ((System.ComponentModel.ISupportInitialize)appintmentsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView appintmentsGrid;
    }
}
