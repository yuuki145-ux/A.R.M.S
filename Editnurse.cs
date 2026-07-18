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

namespace clinicfinals
{
    public partial class Editnurse : Form
    {
        // database connection string
        private string connStr =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;";
        private DataRow nurseRow;


        // constructor that accepts a DataRow for the nurse to be edited
        public Editnurse(DataRow row)
        {
            InitializeComponent();

            if (row == null || !row.Table.Columns.Contains("Nurse_Id"))
            {
                MessageBox.Show("Invalid data provided for editing a nurse.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            nurseRow = row;

            // Add combobox items AFTER InitializeComponent
            string[] gender = { "Male", "Female" };
            guna2ComboBox1.Items.AddRange(gender);
        }

        // Basic validation for nurse data
        private bool ValidateNurseData()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text)) errors.AppendLine("First name is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox2.Text)) errors.AppendLine("Last name is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox6.Text)) errors.AppendLine("Contact is required.");
            else if (guna2TextBox6.Text.Length != 10) errors.AppendLine("Contact must be 10 digits.");
            if (string.IsNullOrWhiteSpace(guna2TextBox7.Text)) errors.AppendLine("Address is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox5.Text)) errors.AppendLine("Email is required.");
            else if (!guna2TextBox5.Text.Contains("@") || !guna2TextBox5.Text.Contains(".")) errors.AppendLine("Invalid email format.");
            if (guna2ComboBox1.SelectedIndex == -1) errors.AppendLine("Gender must be selected.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Close();
            home.Show();
        }

        // Update nurse data in database
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (!ValidateNurseData()) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string query = @"UPDATE Nursedb SET
                                First_name=@First_name,
                                Last_name=@Last_name,
                                Middle_name=@Middle_name,
                                Suffix=@Suffix,
                                Gender=@Gender,
                                Date_of_Birth=@Date_of_Birth,
                                Email_Address=@Email_Address,
                                Contact=@Contact,
                                Address=@Address
                                WHERE Nurse_Id=@Nurse_Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        cmd.Parameters.AddWithValue("@First_name", guna2TextBox1.Text);
                        cmd.Parameters.AddWithValue("@Last_name", guna2TextBox2.Text);
                        cmd.Parameters.AddWithValue("@Middle_name", guna2TextBox3.Text);
                        cmd.Parameters.AddWithValue("@Suffix", guna2TextBox4.Text);
                        cmd.Parameters.AddWithValue("@Gender", guna2ComboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Date_of_Birth", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Email_Address", guna2TextBox5.Text);
                        cmd.Parameters.AddWithValue("@Contact", guna2TextBox6.Text);
                        cmd.Parameters.AddWithValue("@Address", guna2TextBox7.Text);
                        cmd.Parameters.AddWithValue("@Nurse_Id", nurseRow["Nurse_Id"]);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Nurse updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh NurseList if open
                foreach (Form form in Application.OpenForms)
                {
                    if (form is NurseList nurseListForm)
                    {
                        nurseListForm.LoadNurses(); // Refresh DataGrid
                        nurseListForm.BringToFront();
                        break; // Exit loop once found
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating nurse: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
            NurseList nurseList = new NurseList();
            nurseList.Show();
        }

        private void guna2TextBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // blocks non-numeric input
            }
        }

        // Load existing nurse data into form fields
        private void Editnurse_Load_1(object sender, EventArgs e)
        {
            guna2TextBox1.Text = nurseRow["First_name"].ToString();
            guna2TextBox2.Text = nurseRow["Last_name"].ToString();
            guna2TextBox3.Text = nurseRow["Middle_name"].ToString();
            guna2TextBox4.Text = nurseRow["Suffix"].ToString();
            guna2ComboBox1.SelectedItem = nurseRow["Gender"].ToString();
            dateTimePicker1.Value = Convert.ToDateTime(nurseRow["Date_of_Birth"]);
            guna2TextBox5.Text = nurseRow["Email_Address"].ToString();
            guna2TextBox6.Text = nurseRow["Contact"].ToString();
            guna2TextBox7.Text = nurseRow["Address"].ToString();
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

        private void guna2TextBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }


        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        }

    }

