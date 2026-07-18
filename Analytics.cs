using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace clinicfinals
{
    public partial class Analytics : Form
    {
        // Database connection string
        private string connStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;";
        public Analytics()
        {
            InitializeComponent();

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.Show();
        }
        // Load total nurses from database and shows the count in labell2
        private void LoadTotalNurse()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM Nursedb";
                    conn.Open();
                    var scalar = cmd.ExecuteScalar();
                    int total = 0;
                    if (scalar != null && scalar != DBNull.Value)
                        total = Convert.ToInt32(scalar);

                    if (labell2 != null)
                        labell2.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                // keep UI responsive and show a minimal error(debugging)
                if (labell2 != null)
                    labell2.Text = "0";
                Guna2MessageDialog dialog = new Guna2MessageDialog();
                dialog.Caption = "Database Error";
                dialog.Text = "Failed to load total accounts: " + ex.Message;
                dialog.Style = MessageDialogStyle.Dark;
                dialog.Icon = MessageDialogIcon.Error;
                dialog.Buttons = MessageDialogButtons.OK;
                dialog.Parent = this; // Centers relative to your form
                dialog.Show();


            }
        }
        // Load total patients from database and shows the count in labell1
        private void LoadTotalPatient()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM patientdb";
                    conn.Open();
                    var scalar = cmd.ExecuteScalar();
                    int total = 0;
                    if (scalar != null && scalar != DBNull.Value)
                        total = Convert.ToInt32(scalar);

                    if (labell1 != null)
                        labell1.Text = total.ToString();
                }
            }
            catch (Exception ex)
            {
                // keep UI responsive and show a minimal error(debugging)
                if (labell1 != null)
                    labell1.Text = "0";
                Guna2MessageDialog dialog = new Guna2MessageDialog();
                dialog.Caption = "Database Error";
                dialog.Text = "Failed to load total accounts: " + ex.Message;
                dialog.Style = MessageDialogStyle.Dark;
                dialog.Icon = MessageDialogIcon.Error;
                dialog.Buttons = MessageDialogButtons.OK;
                dialog.Parent = this; // Centers relative to your form
                dialog.Show();


            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void labell1_Click(object sender, EventArgs e)
        {

        }

        private void labell2_Click(object sender, EventArgs e)
        {

        }

        private void Analytics_Load(object sender, EventArgs e)
        {
            LoadTotalNurse();
            LoadTotalPatient();
        }
    }
}
