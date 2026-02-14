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
    public partial class addDoctor : UserControl
    {
        public addDoctor()
        {
            InitializeComponent();
            addDoctorErrorLbl.Text = "";
        }

        private void addDoctorBtn_Click(object sender, EventArgs e)
        {
            string docName = addDoctorNameTxt.Text.Trim();
            string docPassword = addDoctorPasswordTxt.Text.Trim();
            string doctorID = addDoctorTxtID.Text.Trim();
            string docSpecialist = addDoctorSpectialistTxt.Text.Trim();
            if (string.IsNullOrWhiteSpace(doctorID) || string.IsNullOrWhiteSpace(docName) || string.IsNullOrWhiteSpace(docPassword) || string.IsNullOrWhiteSpace(docSpecialist))
            {
                addDoctorErrorLbl.Text = "Please Enter Information";
            }
            else if (!doctorID.Contains("dr"))
            {
                addDoctorErrorLbl.Text = "Doctor ID must start with dr";
            }
            else
                addDoctorToDatabase(docName, docPassword, doctorID, docSpecialist);

            addDoctorNameTxt.Text = string.Empty;
            addDoctorPasswordTxt.Text = string.Empty;
            addDoctorSpectialistTxt.Text = string.Empty;
            addDoctorTxtID.Text = string.Empty;
            addDoctorErrorLbl.Text = string.Empty;

        }


        private void addDoctorToDatabase(string docName, string docPassword, string doctorID, string docSpecialist)
        {
            //loading the doctor database
            string doctorDatabasePath = Path.Combine(logInForm.GetPath(), "DB", "doctorDatabase.xml");
            XDocument doctorDB = XDocument.Load(doctorDatabasePath);

            foreach (XElement doctor in doctorDB.Descendants("Doctor"))
            {
                if (doctorID == doctor.Element("doctorID")?.Value)
                {
                    addDoctorErrorLbl.Text = "ID already exist with another doctor";
                    return;
                }
            }

            doctorDB.Root?.Add(new XElement("Doctor", new XElement("doctorID", doctorID),
                new XElement("doctorName", docName),
                new XElement("doctorPassword", docPassword),
                new XElement("doctorSpecialist", docSpecialist))

                );

            doctorDB.Save(doctorDatabasePath);

            //Load everything to the table

        }

       
    }
}
