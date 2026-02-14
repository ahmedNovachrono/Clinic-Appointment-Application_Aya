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
    public partial class doctorForm : Form
    {
        public doctorForm()
        {
            InitializeComponent();
        }


        private void appoitBtn_Click(object sender, EventArgs e)
        {
            doctorAppointments docAPage = new doctorAppointments();
            docFormHeaderLbl.Text = "Appointments";
            loadPage(docAPage);
        }

        private void loadPage(UserControl page)
        {
            contentpanl.Controls.Clear();


            page.Dock = DockStyle.Fill;
            contentpanl.Controls.Add(page);
        }

        private void signOutBtn_Click(object sender, EventArgs e)
        {
            logInForm.logdID = string.Empty;
            logInForm logForm = new logInForm();
            this.Hide();
            logForm.Show();
            logForm.FormClosed += (s, args) => this.Close();
        }

        private void doctorForm_Load(object sender, EventArgs e)
        {
            //Getting Doctor Name
            string rootPath = logInForm.GetPath();
            string doctorDBPath = Path.Combine(rootPath, "DB", "doctorDatabase.xml");
            string doctorLogdID = logInForm.logdID;
            XDocument doctorsDB = XDocument.Load(doctorDBPath);

            foreach (XElement doctor in doctorsDB.Descendants("Doctor"))
            {
                if (doctor.Element("doctorID").Value == doctorLogdID)
                    docFormHeaderLbl.Text = "Welcome Dr." + doctor.Element("doctorName").Value;


            }


        }
    }
}
