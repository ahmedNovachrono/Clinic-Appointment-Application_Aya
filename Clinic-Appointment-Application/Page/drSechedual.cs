using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Clinic_Appointment_Application.Page
{
    public partial class drSechedual : UserControl
    {
        public drSechedual()
        {
            InitializeComponent();
        }

        private void drSechedual_Load(object sender, EventArgs e)
        {
            
            DataTable dt = new DataTable();

            dt.Columns.Add("Patient ID");
            dt.Columns.Add("Patient Name");
            dt.Columns.Add("Doctor ID");
            dt.Columns.Add("Doctor Name");
            dt.Columns.Add("Doctor Specialist");
            dt.Columns.Add("Status");

            loadDataToTable(dt);
        }

        public void loadDataToTable(DataTable dt)
        {

            //Getting Project Path
            string rootPath = logInForm.GetPath();

            //Grab Appointments From DB
            string appointmentsDBPath = Path.Combine(rootPath, "DB", "appointments.xml");
            XDocument appointmensDB = XDocument.Load(appointmentsDBPath);

            foreach (XElement appointment in appointmensDB.Descendants("Appointment"))
            {
                string paitientID = appointment.Element("patientID").Value;
                string paitientName = appointment.Element("patientName").Value;

                string doctorID = appointment.Element("doctorID").Value;
                string doctorName = appointment.Element("doctorName").Value;
                string doctorSpecialist = appointment.Element("doctorSpecialist").Value;
                string status = appointment.Element("status").Value;

               

                dt.Rows.Add(paitientID, paitientName, doctorID, doctorName, doctorSpecialist, status);

                appointmentsDataGridView.DataSource = dt;
                appointmentsDataGridView.ReadOnly = true;
                appointmentsDataGridView.AllowUserToAddRows = false;
                appointmentsDataGridView.AllowUserToDeleteRows = false;

                appointmentsDataGridView.Columns["Doctor ID"].Visible = false;
                appointmentsDataGridView.Columns["Patient ID"].Visible = false;

            }

        }
    }
}
