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
    public partial class NurseList : Form
    {
        // Database connection
        private SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jayso\OneDrive\Documents\clinicdb.mdf;Integrated Security=True;Connect Timeout=30;");

        public NurseList()
        {
            InitializeComponent();
        }

        // Load nurses from database
        public void LoadNurses()
        {
            try


            {


                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Nursedb ORDER BY Nurse_Id DESC", con);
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
                MessageBox.Show("Error loading nurses: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load nurses when form loads
        private void NurseList_Load(object sender, EventArgs e)
        {
            LoadNurses();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
          
        }
        

         private void guna2Button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        // this button is for deleting selected nurse
        private void clear_Click(object sender, EventArgs e)
        {
            //for deleting selected nurse
            if (guna2DataGridView1.CurrentRow != null)
            {
                DataRowView rowView = (DataRowView)guna2DataGridView1.CurrentRow.DataBoundItem;
                DataRow row = rowView.Row;

                var confirmResult = MessageBox.Show("Are you sure to delete this nurse?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Nursedb WHERE Nurse_ID = @Nurse_ID", con);
                        cmd.Parameters.AddWithValue("@Nurse_ID", row["Nurse_ID"]);
                        cmd.ExecuteNonQuery();
                        con.Close();

                        MessageBox.Show("Nurse deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadNurses();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting nurse: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a nurse to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        private void save_Click(object sender, EventArgs e)//add button
        {
            Nursepage nursepage = new Nursepage();
            nursepage.ShowDialog(); // Wait until form is closed
            LoadNurses(); // Refresh list
        }


        // this button is for editing selected nurse
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (guna2DataGridView1.CurrentRow != null)
            {
                DataRowView rowView = (DataRowView)guna2DataGridView1.CurrentRow.DataBoundItem;
                DataRow row = rowView.Row;


                Editnurse editForm = new Editnurse(row); // Pass DataRow
                editForm.ShowDialog(); // Wait for editing to finish
                LoadNurses(); // Refresh after edit
                
            }
            else
            {
                MessageBox.Show("Please select a nurse to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }
        
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
 
        private void guna2DataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
