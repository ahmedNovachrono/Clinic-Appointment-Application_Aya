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
using System.Linq;
using System.Diagnostics;


namespace Clinic_Appointment_Application
{
    public partial class addPaitietPage : UserControl
    {
        public addPaitietPage()
        {
            InitializeComponent();
            errorLbl.Text = "";
        }

        public string GetDatabasePath(string DBFolder, string DBFile)
        {
            string projectPath = Application.StartupPath;
            string rootPath = Directory.GetParent(projectPath).Parent.Parent.Parent.FullName;
            string DBPath = Path.Combine(rootPath, DBFolder, DBFile);
            return DBPath;
        }

        private void addPaitietPage_Load(object sender, EventArgs e)
        {
            loadDoctorsToComboBox();

        }

        private void loadDoctorsToComboBox()
        {
            string DBFolder = "DB";
            string DBFile = "doctorDatabase.xml";
            string doctorsDBPath = GetDatabasePath(DBFolder, DBFile);

            XDocument doctorsDB = XDocument.Load(doctorsDBPath);

            var doctorsList = doctorsDB.Descendants("Doctor").Select(doctor => new
            {
                Text = doctor.Element("doctorName").Value + " <---> " + doctor.Element("doctorSpecialist").Value + " Doctor",
                ID = doctor.Element("doctorID").Value,
            }).ToList();

            doctorsComboBox.DisplayMember = "Text";
            doctorsComboBox.ValueMember = "ID";
            doctorsComboBox.DataSource = doctorsList;
        }





        private void addPatient_Click(object sender, EventArgs e)
        {

            //Inputs Vars
            string patientName = patientNameTxt.Text;
            string patientID = patientIDTxt.Text;

            string assignedDoctor = doctorsComboBox.Text;
            string doctorName = "";

            //doctor name destructre
            foreach (char c in assignedDoctor)
            {
                if (c != '<')
                {
                    doctorName += c;
                }
                else
                {
                    break;
                }

            }



            string doctorID = doctorsComboBox.SelectedValue.ToString();


            //DB infos
            string DBFolder = "DB";
            string DBFile = "appointments.xml";
            //Getting the path of DB
            string appointmentDBPath = GetDatabasePath(DBFolder, DBFile);


            //Handling Errors
            if (patientName.Any(char.IsDigit))
            {
                errorLbl.Text = "Name  should not include numbers";
            }
            else if (string.IsNullOrWhiteSpace(patientName) || string.IsNullOrWhiteSpace(patientID))
            {
                errorLbl.Text = "Please Fill The Fields";
            }
            else if (patientID.Any(c => !char.IsDigit(c)))
            {
                errorLbl.Text = "ID should only include Numbers";
            }
            else
            {
                addPatientToDB(patientName, patientID, doctorName, doctorID, appointmentDBPath);

            }


            patientIDTxt.Text = string.Empty;
            patientNameTxt.Text = string.Empty;
            errorLbl.Text = string.Empty;

        }

        private void addPatientToDB(string pName, string pID, string doctor, string doctorID, string appointmentDBPath)
        {
            errorLbl.Text = "";
            XDocument appointmentDB = XDocument.Load(appointmentDBPath);

            appointmentDB.Root?.Add(new XElement("Appointment",
                new XElement("patientID", pID),
                new XElement("patientName", pName),
                new XElement("doctorID", doctorID),
                new XElement("doctorName", doctor),
                new XElement("status", "Not Active")
                ));

            Debug.Write(doctorID);

            appointmentDB.Save(appointmentDBPath);
        }




    }
}
