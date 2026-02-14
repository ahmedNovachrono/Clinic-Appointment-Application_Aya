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
    public partial class addReception : UserControl
    {
        public addReception()
        {
            InitializeComponent();
            addRceptionistErrorLbl.Text = "";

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

            addeRceptionistTxtID.Text = string.Empty;
            addRceptionistPasswordTxt.Text = string.Empty;
            addRceptionistNameTxt.Text = string.Empty;
            addRceptionistErrorLbl.Text = string.Empty;
        }


        private void addRceptionistToDatabase(string recpName, string recpPassword, string recpID)
        {
            //loading the Rceptionist database
            string rceptionDatabasePath = Path.Combine(logInForm.GetPath(), "DB", "recptionDatabase.xml");
            XDocument rceptioDB = XDocument.Load(rceptionDatabasePath);

            foreach (XElement rception in rceptioDB.Descendants("Rception"))
            {
                if (recpID == rception.Element("rceptionistID")?.Value)
                {
                    addRceptionistErrorLbl.Text = "ID already exist for another rception";
                    return;
                }
            }

            rceptioDB.Root.Add(new XElement("Rception", new XElement("rceptionistID", recpID),
                new XElement("recptionistName", recpName),
                new XElement("recptionistPassword", recpPassword))
                );

            rceptioDB.Save(rceptionDatabasePath);


        }

        private void addRecptionPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void addRceptionistErrorLbl_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void addRceptionistNameTxt_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void addRceptionistPasswordTxt_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void addeRceptionistTxtID_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
