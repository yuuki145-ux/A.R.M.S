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

namespace clinicfinals
{
    public partial class PatientList : Form
    {
        // Database connection
        private SqlConnection con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;");

        public PatientList()
        {
            InitializeComponent();
        }

        // Load patients from database
        public void LoadPatients()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM patientdb ORDER BY Patient_ID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                guna2DataGridView1.DataSource = dt;

                // Grid formatting
                guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                guna2DataGridView1.MultiSelect = false;
                guna2DataGridView1.ReadOnly = true;
                guna2DataGridView1.AllowUserToAddRows = false;
                guna2DataGridView1.RowHeadersVisible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patients: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // this button is for adding/registering new patient
        private void save_Click(object sender, EventArgs e)//addbutton
        {
            this.Close();
            Patientpage patientpage = new Patientpage();
            patientpage.Show();
            LoadPatients();
            
        }
        private void back_Click(object sender, EventArgs e)
        {

        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.Show();
        }

        // this button is for editing selected patient
        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            if (guna2DataGridView1.CurrentRow != null)
            {
                DataRowView rowView = (DataRowView)guna2DataGridView1.CurrentRow.DataBoundItem;
                DataRow row = rowView.Row;

                Editpatient editForm = new Editpatient(row); // open Editpatient form
                editForm.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a patient to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void PatientList_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        // this button is for deleting selected patient
        private void clear_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a patient to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this patient?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DataRowView rowView = (DataRowView)guna2DataGridView1.CurrentRow.DataBoundItem;
                    int patientId = Convert.ToInt32(rowView["Patient_ID"]);

                    using (SqlConnection con = new SqlConnection(
                        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;"))
                    {
                        con.Open();
                        string query = "DELETE FROM patientdb WHERE Patient_ID=@Patient_ID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Patient_ID", patientId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Patient deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the DataGridView
                    LoadPatients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            // this code is for searching a specific patient
            string search = guna2TextBox1.Text.Trim();


            if (guna2DataGridView1.DataSource is DataTable dt)
            {
                if (string.IsNullOrEmpty(search))
                {
                    // Clear filter to show all rows
                    dt.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    // Escape single quotes to avoid syntax errors in the filter expression
                    string safe = search.Replace("'", "''");
                    dt.DefaultView.RowFilter = $"First_name LIKE '%{safe}%'";
                }
            }
        }
    }
}
