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
            }
            else
            {
                errorLbl.Text = "Wronf Information Please Try Again";
            }
        }

        private void drLogIn(string ID, string password, XDocument doctorsDB)
        {
            foreach (XElement doctor in doctorsDB.Descendants("Doctor"))
            {
                string docID = doctor.Element("doctorID").Value;
                string docPassword = doctor.Element("doctorPassword").Value;

                if (ID == docID && password == docPassword)
                {
                    Debug.WriteLine(docID + " " + docPassword);

                }
                else
                {
                    errorLbl.Text = "Wronf Information Please Try Again";
                }

            }
        }
    }
}