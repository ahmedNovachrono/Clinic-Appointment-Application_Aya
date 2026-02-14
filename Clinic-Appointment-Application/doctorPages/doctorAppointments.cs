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

namespace Clinic_Appointment_Application
{
    public partial class doctorAppointments : UserControl
    {
        public doctorAppointments()
        {
            InitializeComponent();
            DataTable dt = new DataTable();

            dt.Columns.Add("Patient ID");
            dt.Columns.Add("Patient Name");
            dt.Columns.Add("Doctor ID");
            dt.Columns.Add("Doctor Name");
            dt.Columns.Add("Status");
            //doctorAppointmentsLoad(dt);
            loadDataToTable(dt);
        }




        public void loadDataToTable(DataTable dt)
        {

            //Getting Project Path
            string rootPath = logInForm.GetPath();

            //Grab Appointments From DB
            string appointmentsDBPath = Path.Combine(rootPath, "DB", "appointments.xml");
            XDocument appointmensDB = XDocument.Load(appointmentsDBPath);

            //Loading Doctor Time table
            string doctorLogdInID = logInForm.logdID ;
           


            foreach (XElement appointment in appointmensDB.Descendants("Appointment"))
            {
                if(doctorLogdInID == appointment.Element("doctorID").Value)
                {
                    string doctorID = appointment.Element("doctorID").Value;
                     string doctorName = appointment.Element("doctorName").Value;
                    string status = appointment.Element("status").Value;

                    string paitientID = appointment.Element("patientID").Value;
                    string paitientName = appointment.Element("patientName").Value;


                    dt.Rows.Add(paitientID, paitientName, doctorID, doctorName, status);

                    doctorAppointmentsDataGridView.DataSource = dt;
                    doctorAppointmentsDataGridView.ReadOnly = true;
                    doctorAppointmentsDataGridView.AllowUserToAddRows = false;
                    doctorAppointmentsDataGridView.AllowUserToDeleteRows = false;

                    doctorAppointmentsDataGridView.Columns["Doctor ID"].Visible = false;
                    doctorAppointmentsDataGridView.Columns["Patient ID"].Visible = false;
                   
                }



            }

        }

        private void doctorAppointmentsLoad(DataTable dt)
        {

            dt.Columns.Add("Patient ID");
            dt.Columns.Add("Patient Name");
            dt.Columns.Add("Doctor ID");
            dt.Columns.Add("Doctor Name");
            dt.Columns.Add("Doctor Specialist");
            dt.Columns.Add("Status");


            string rootPath = logInForm.GetPath();
            string appointmentsDBPath = Path.Combine(rootPath, "DB", "appointments.xml");
            XDocument appointmensDB = XDocument.Load(appointmentsDBPath);

          

        



        }
    }
}