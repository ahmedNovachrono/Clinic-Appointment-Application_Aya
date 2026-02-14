using System.Diagnostics;
using System.Xml.Linq;
namespace Clinic_Appointment_Application
{
    public partial class logInForm : Form
    {
        public logInForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            errorLbl.Text = "";
        }


      
       

        private void logBtn_Click(object sender, EventArgs e)
        {
            
            string ID = userIDtxt.Text;
            string password = passwordTxt.Text;


            //Detect the log in informations
            if (ID != "" && password != "")
            {
                logInDetector(ID, password);
            }
            else
            {
                errorLbl.Text = "Please Enter Your Information";
            }
        }

        //Get the Project Path
        public static string GetPath()
        {
            string projectPath = Application.StartupPath;
            string projectRootPath = Directory.GetParent(projectPath).Parent.Parent.Parent.FullName;
            return projectRootPath;
        }


        //Function log in based on postion
        private void logInDetector(string ID, string password)
        {
            errorLbl.Text = "";
            XDocument doctorsDB = XDocument.Load(Path.Combine(GetPath(), "DB", "doctorDatabase.xml"));
            XDocument recptionDB = XDocument.Load(Path.Combine(GetPath(), "DB", "recptionDatabase.xml"));
            if (ID == "admin" && password == "admin")
            {
                AdminForm adminForm = new AdminForm();
                this.Hide();
                adminForm.Show();
                adminForm.FormClosed += (s, args) => this.Close();
            }
            else if (ID.Contains("dr"))
            {
                drLogIn(ID, password, doctorsDB);

            }else if (ID.Contains("rc"))
            {
                rcLogIn(ID, password, recptionDB);
            }
            else
            {
                errorLbl.Text = "Wronf Information Please Try Again";
            }
        }

        public static string logdID;
        private void drLogIn(string ID, string password, XDocument doctorsDB)
        {
            logdID = ID;
            foreach (XElement doctor in doctorsDB.Descendants("Doctor"))
            {
                string docID = doctor.Element("doctorID").Value;
                string docPassword = doctor.Element("doctorPassword").Value;

                if (ID == docID && password == docPassword)
                {
                    doctorForm docForm = new doctorForm();
                    this.Hide();
                    docForm.Show();
                    docForm.FormClosed += (e, args) => this.Close();

                }
                else
                {
                    errorLbl.Text = "Wrong Information Please Try Again";
                }

            }
        }

        private void rcLogIn(string ID, string password, XDocument recptionDB)
        {
            foreach (XElement recption in recptionDB.Descendants("Rception"))
            {
                string recpID = recption.Element("rceptionistID").Value;
                string recpPassword = recption.Element("recptionistPassword").Value;

                if (ID == recpID && password == recpPassword)
                {
                    recptionForm recpForm = new recptionForm();
                    this.Hide();
                    recpForm.Show();
                    recpForm.FormClosed += (s, args) => this.Close();

                }
                else
                {
                    errorLbl.Text = "Wrong Information Please Try Again";
                }

            }
        }
    }
}