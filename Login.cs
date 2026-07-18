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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace clinicfinals
{   
    public partial class Login: Form
    {
        // this is the connection string for the clinic database
        SqlConnection connection = new SqlConnection
            (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;");

        // predefines accounts for login
        string[,] accs =
            {
            { "admin1", "0000" },
            { "admin2", "1111" },
            };

        // counter for the login attempts
        int attempt = 0;

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Test Database connection when form loads
            try
            {
                connection.Open();
                connection.Close();
            }
            catch (Exception)
            {
                
            }
        }

        
        //log in button
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            //will only allow 5 attempts to log in
            if (attempt < 5)
            {
                bool found = false;

                //this checks the entered username and passowrd
                for (int i = 0; i < accs.GetLength(0); i++)
                {
                    if (guna2TextBox3.Text == accs[i, 0] && guna2TextBox4.Text == accs[i, 1])
                    {
                        MessageBox.Show("Login Successful");
                        found = true;

                        // this opens the home page
                        Home home = new Home();
                        home.Show();
                        this.Hide();
                        break;

                    }

                }
                // if no match found, increment attempt counter and show message
                if (!found)
                {
                    attempt++;
                    MessageBox.Show("Invalid username or password. Attempt " + attempt + " of 5.");
                }
            }
            else
            { // after failing to input the correct login information 5 times, the application will close
                MessageBox.Show("Maximum login attempts exceeded. Application will close.");
                Application.Exit();
            }
        }

        //this shows/hides the password when the checkbox is clicked
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                guna2TextBox4.UseSystemPasswordChar = false;
            }
            else
            {
                guna2TextBox4.UseSystemPasswordChar = true;
            }
        }

        // acts as the X button to close the application
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();           
        }
        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        

       

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
    }
}
