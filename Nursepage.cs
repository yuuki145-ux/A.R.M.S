using Guna.UI2.WinForms;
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
using System.Web.UI.HtmlControls;
using System.Windows.Forms;


namespace clinicfinals
{
    public partial class Nursepage : Form
    {
        private int nurseId = -1;

        // Database connection
        private SqlConnection con = new SqlConnection
            (@"Data Source=(localdb)\MSSQLLocalDB;AttachDbFilename=C:\Users\JAYSO\OneDrive\Documents\ClinicDB.mdf;Integrated Security=True;");

        public Nursepage()
        {
            string[] gender = { "Male", "Female" };
            InitializeComponent();
            guna2ComboBox1.Items.AddRange(gender);
        }

        // this loads all the existing nurse data for editing
        public Nursepage(DataRow nurseRow) : this()
        {
            if (nurseRow != null)
            {
                nurseId = Convert.ToInt32(nurseRow["Nurse_Id"]);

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
        }

        // basic validation for nurse data
        private bool ValidateNurseData()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text))
                errors.AppendLine("First name is required.");
            if (string.IsNullOrWhiteSpace(guna2TextBox2.Text))
                errors.AppendLine("Last name is required.");
            if (guna2ComboBox1.SelectedIndex == -1)
                errors.AppendLine("Gender must be selected.");
            if (string.IsNullOrWhiteSpace(guna2TextBox5.Text))
                errors.AppendLine("Email address is required.");
            else if (!guna2TextBox5.Text.Contains("@") || !guna2TextBox5.Text.Contains("."))
                errors.AppendLine("Invalid email format.");
            if (string.IsNullOrWhiteSpace(guna2TextBox6.Text))
                errors.AppendLine("Contact number is required.");
            else if (guna2TextBox6.Text.Length != 10)
                errors.AppendLine("Contact number must be exactly 10 digits.");
            if (string.IsNullOrWhiteSpace(guna2TextBox7.Text))
                errors.AppendLine("Address is required.");
            if (dateTimePicker1.Value > DateTime.Now)
                errors.AppendLine("Date of birth cannot be in the future.");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // clears the form inputs
        private void clear_Click(object sender, EventArgs e)
        {

            guna2TextBox1.Clear();
            guna2TextBox2.Clear();
            guna2TextBox3.Clear();
            guna2TextBox4.Clear();
            guna2TextBox5.Clear();
            guna2TextBox6.Clear();
            guna2TextBox7.Clear();
            guna2ComboBox1.SelectedIndex = -1;
            
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            NurseList nurseList = new NurseList();
            this.Hide();
            nurseList.Show();
        }

        // saves or updates nurse data
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (!ValidateNurseData())
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;"))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM nursedb WHERE Email_Address=@Email AND Nurse_Id<>@Id";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", guna2TextBox5.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@Id", nurseId);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            MessageBox.Show("A nurse with this email already exists.", "Duplicate Entry",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query;
                    if (nurseId == -1)
                    {
                        query = @"INSERT INTO nursedb 
                        (First_name, Last_name, Middle_name, Suffix, Gender, Date_of_Birth, Email_Address, Contact, Address)
                        VALUES (@First_name, @Last_name, @Middle_name, @Suffix, @Gender, @Date_of_Birth, @Email_Address, @Contact, @Address)";
                    }
                    else
                    {
                        query = @"UPDATE nursedb SET 
                        First_name=@First_name, Last_name=@Last_name, Middle_name=@Middle_name, Suffix=@Suffix, Gender=@Gender, 
                        Date_of_Birth=@Date_of_Birth, Email_Address=@Email_Address, Contact=@Contact, Address=@Address
                        WHERE Nurse_Id=@Nurse_Id";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@First_name", guna2TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Last_name", guna2TextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Middle_name", guna2TextBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Suffix", guna2TextBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", guna2ComboBox1.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@Date_of_Birth", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Email_Address", guna2TextBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contact", guna2TextBox6.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", guna2TextBox7.Text.Trim());

                        if (nurseId != -1)
                            cmd.Parameters.AddWithValue("@Nurse_Id", nurseId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show(nurseId == -1
                           ? "Nurse successfully added!"
                           : "Nurse record updated successfully!",
                           "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    NurseList nurseList = new NurseList();
                    nurseList.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2TextBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // blocks non-numeric input
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Hide();
            home.Show();
        }

        private void Nursepage_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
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

        private void guna2TextBox5_KeyPress(object sender, KeyPressEventArgs e)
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
        
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        } 
        
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
