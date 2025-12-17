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
    public partial class addReception : UserControl
    {
        public addReception()
        {
            InitializeComponent();
        }

        private void addRecptionPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void addRceptionistBtn_Click(object sender, EventArgs e)
        {

            string recpName = addRceptionistNameTxt.Text;
            string recpID = addeRceptionistTxtID.Text;
            string recpPassword = addRceptionistPasswordTxt.Text;


            if (recpName == "" || recpID == "" || recpPassword == "")
            {
                addRceptionistErrorLbl.Text = "Please Enter Information";
            }
            else if (!recpID.Contains("rc"))
            {
                addRceptionistErrorLbl.Text = "Rceptionist ID must start with rc";
            }
            else
                addRceptionistToDatabase(recpName, recpPassword, recpID);
        }


        private void addRceptionistToDatabase(string recpName, string recpPassword, string recpID)
        {
            //loading the Rceptionist database
            string doctorDatabasePath = Path.Combine(logInForm.GetPath(), "DB", "recptionDatabase.xml");
            XDocument doctorDB = XDocument.Load(doctorDatabasePath);


            doctorDB.Root.Add(new XElement("doctor"),
                new XElement("rceptionistID", recpID),
                new XElement("recptionistName", recpName),
                new XElement("recptionistPassword", recpPassword)
                );

            doctorDB.Save(doctorDatabasePath);

            //Load everything to the table

        }
    }
}
