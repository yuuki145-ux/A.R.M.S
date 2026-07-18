using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clinicfinals
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        // Button to log out and return to login page
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.Show();
        }

        // Button to navigate to Nursepage
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Nursepage nursepage = new Nursepage();
            nursepage.Show();
            this.Close();
        }

        // Button to navigate to Analytics
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Analytics analytics = new Analytics();
            analytics.Show();
            this.Close();
        }


        // Button to navigate to Patientpage
        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Patientpage patientpage = new Patientpage();
            patientpage.Show();
            this.Close();
        }

        // Button to navigate to PatientList
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            this.Close();
            PatientList patientList = new PatientList();
            patientList.Show();
        }


        // Button to navigate to NurseList
        private void guna2Button4_Click_1(object sender, EventArgs e)
        {
            this.Close();
            NurseList nurseList = new NurseList();
            nurseList.Show();

        }
        private void Home_Load(object sender, EventArgs e)
        {

        }
        private void guna2Panel9_Paint(object sender, PaintEventArgs e)
        {

        }
        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}
