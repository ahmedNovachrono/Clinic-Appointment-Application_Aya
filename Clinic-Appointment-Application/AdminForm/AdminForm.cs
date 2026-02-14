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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }



        private void addDoctorBtn_Click(object sender, EventArgs e)
        {
            loadPage(new addDoctor());
            headerLbl.Text = "Add Doctor";

        }


        private void loadPage(UserControl page)
        {
            contentPanel.Controls.Clear();

            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
        }

        private void addRecptionBtn_Click(object sender, EventArgs e)
        {
            loadPage(new addReception());
            headerLbl.Text = "Add Rceptionest";
        }

        private void appointmensBtn_Click(object sender, EventArgs e)
        {
            headerLbl.Text = "Appointments";
            loadPage(new drSechedual());
        }

        private void signOutBtn_Click(object sender, EventArgs e)
        {
            logInForm logForm = new logInForm();
            this.Hide();
            logForm.Show();
            logForm.FormClosed += (s, args) => this.Close();
        }
    }
}
