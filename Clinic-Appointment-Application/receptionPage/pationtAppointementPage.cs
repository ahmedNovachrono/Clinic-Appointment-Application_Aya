using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Clinic_Appointment_Application
{
    public partial class pationtAppointementPage : UserControl
    {
        public pationtAppointementPage()
        {
            InitializeComponent();
        }

        private void pationtAppointementPage_Load(object sender, EventArgs e)
        {
            //Access to GetPath
            addPaitietPage addPP  = new addPaitietPage();

            //DB Pathes
            string paitientDBPath = addPP.GetDatabasePath("DB", "patientDatabase.xml");
            string doctorsDBPath = addPP.GetDatabasePath("DB", "doctorDatabase.xml");

            //DB
            XDocument doctorsDB = XDocument.Load(doctorsDBPath);
            XDocument paitientDB = XDocument.Load(paitientDBPath);
            
            loadAppointments(doctorsDB, paitientDB);
        }

        public void loadAppointments(XDocument doctorsDB, XDocument paitientDB) {
            //Paitient Infos
            string paitientID;
            string paitientName;

            foreach(XElement paitient in paitientDB.Descendants("Paitients"))
            {
                paitientID = paitient.Element("paitientID").Value;
                paitientName = paitient.Element("paitientName").Value;
            }
            
            
        }
    }
}
