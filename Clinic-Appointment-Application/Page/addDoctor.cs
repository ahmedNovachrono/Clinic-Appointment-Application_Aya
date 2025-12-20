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
    public partial class addDoctor : UserControl
    {
        public addDoctor()
        {
            InitializeComponent();
            addDoctorErrorLbl.Text = "";
        }

        private void addDoctorBtn_Click(object sender, EventArgs e)
        {
            string docName = addDoctorNameTxt.Text;
            string docPasswor = addDoctorPasswordTxt.Text;
            string doctorID = addDoctorTxtID.Text;
            string docSpecialist = addDoctorSpectialistTxt.Text;
            if (doctorID == "" || docName == "" || docPasswor == "" || docSpecialist == "")
            {
                addDoctorErrorLbl.Text = "Please Enter Information";
            }
            else if (!doctorID.Contains("dr"))
            {
                addDoctorErrorLbl.Text = "Doctor ID must start with dr";
            }
            else
                addDoctorToDatabase(docName, docPasswor, doctorID, docSpecialist);

        }


        private void addDoctorToDatabase(string docName, string docPassword, string doctorID, string docSpecialist)
        {
            //loading the doctor database
            string doctorDatabasePath = Path.Combine(logInForm.GetPath(), "DB", "doctorDatabase.xml");
            XDocument doctorDB = XDocument.Load(doctorDatabasePath);

            foreach(XElement doctor in doctorDB.Descendants("Doctor"))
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

        private void addDoctor_Load(object sender, EventArgs e)
        {

        }
    }
}
