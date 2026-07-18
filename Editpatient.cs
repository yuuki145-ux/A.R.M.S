using System;
using System.Collections;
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
    public partial class Editpatient : Form
    {
        // Database connection string
        private DataRow patientRow;
        private string connStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;";

        // Constructor accepting DataRow for the patient to edit
        public Editpatient(DataRow row)
        {
            string[] gender = { "Male", "Female" };
            string[] animal = { "Dog", "Cat", "Other" };
            string[] injury = { "Bite", "Scratch" };
            string[] category = { "Category 1", "Category 2", "Category 3" };
            string[] status = { "Pending", "Ongoing", "Complete" };

            InitializeComponent();

            guna2ComboBox5.Items.AddRange(gender);
            guna2ComboBox1.Items.AddRange(animal);
            guna2ComboBox2.Items.AddRange(injury);
            guna2ComboBox3.Items.AddRange(category);
            guna2ComboBox4.Items.AddRange(status);
            patientRow = row;
        }
        // Basic validation for patient data
        private bool ValidatePatientData()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text)) errors.AppendLine("First name is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox2.Text)) errors.AppendLine("Last name is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox6.Text)) errors.AppendLine("Contact is required.");
            else if (guna2TextBox6.Text.Length != 10) errors.AppendLine("Contact must be 10 digits.");
            if (string.IsNullOrWhiteSpace(guna2TextBox7.Text)) errors.AppendLine("Address is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox5.Text)) errors.AppendLine("Email is required.");
            else if (!guna2TextBox5.Text.Contains("@") || !guna2TextBox5.Text.Contains(".")) errors.AppendLine("Invalid email format.");
            if (guna2ComboBox5.SelectedIndex == -1) errors.AppendLine("Gender must be selected.");
            if (guna2ComboBox1.SelectedIndex == -1) errors.AppendLine("Animal type must be selected.");
            if (guna2ComboBox2.SelectedIndex == -1) errors.AppendLine("Injury type must be selected.");
            if (guna2ComboBox3.SelectedIndex == -1) errors.AppendLine("Category must be selected.");
            if (guna2ComboBox4.SelectedIndex == -1) errors.AppendLine("Status must be selected.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Save button click event to update patient data
        private void save_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientData()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = @"UPDATE patientdb SET
                        First_name=@First_name,
                        Last_name=@Last_name,
                        Middle_name=@Middle_name,
                        Suffix=@Suffix,
                        Gender=@Gender,
                        Date_of_Birth=@Date_of_Birth,
                        Email_Address=@Email_Address,
                        Contact=@Contact,
                        Address=@Address,
                        Animal_type=@Animal_type,
                        Injury_type=@Injury_type,
                        Category=@Category,
                        Status=@Status,
                        Exposure_date=@Exposure_date,
                        Visit_date=@Visit_date
                     WHERE Patient_ID=@Patient_ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@First_name", guna2TextBox1.Text);
                        cmd.Parameters.AddWithValue("@Last_name", guna2TextBox2.Text);
                        cmd.Parameters.AddWithValue("@Middle_name", guna2TextBox3.Text);
                        cmd.Parameters.AddWithValue("@Suffix", guna2TextBox4.Text);
                        cmd.Parameters.AddWithValue("@Gender", guna2ComboBox5.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Date_of_Birth", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Email_Address", guna2TextBox5.Text);
                        cmd.Parameters.AddWithValue("@Contact", guna2TextBox6.Text);
                        cmd.Parameters.AddWithValue("@Address", guna2TextBox7.Text);
                        cmd.Parameters.AddWithValue("@Animal_type", guna2ComboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Injury_type", guna2ComboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Category", guna2ComboBox3.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Status", guna2ComboBox4.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Exposure_date", dateTimePicker2.Value);
                        cmd.Parameters.AddWithValue("@Visit_date", dateTimePicker3.Value);
                        cmd.Parameters.AddWithValue("@Patient_ID", patientRow["Patient_ID"]);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Patient updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the patient list if it's open
                foreach (Form form in Application.OpenForms)
                {
                    if (form is PatientList listForm)
                    {
                        listForm.LoadPatients();
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Home home = new Home();
            home.Show();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
            PatientList patientList = new PatientList();
            patientList.Show();
        }

        private void guna2TextBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // blocks non-numeric input
            }
        }

        // Load event to pre-fill form with existing patient data
        private void Editpatient_Load(object sender, EventArgs e)
        {
            // Pre-fill form with patient data
            guna2TextBox1.Text = patientRow["First_name"].ToString();
            guna2TextBox2.Text = patientRow["Last_name"].ToString();
            guna2TextBox3.Text = patientRow["Middle_name"].ToString();
            guna2TextBox4.Text = patientRow["Suffix"].ToString();
            guna2ComboBox5.SelectedItem = patientRow["Gender"].ToString();
            dateTimePicker1.Value = Convert.ToDateTime(patientRow["Date_of_Birth"]);
            guna2TextBox5.Text = patientRow["Email_Address"].ToString();
            guna2TextBox6.Text = patientRow["Contact"].ToString();
            guna2TextBox7.Text = patientRow["Address"].ToString();
            guna2ComboBox1.SelectedItem = patientRow["Animal_type"].ToString();
            guna2ComboBox2.SelectedItem = patientRow["Injury_type"].ToString();
            guna2ComboBox3.SelectedItem = patientRow["Category"].ToString();
            guna2ComboBox4.SelectedItem = patientRow["Status"].ToString();
            dateTimePicker2.Value = Convert.ToDateTime(patientRow["Exposure_date"]);
            dateTimePicker3.Value = Convert.ToDateTime(patientRow["Visit_date"]);
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

    }
}
