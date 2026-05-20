using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Form1 : Form // Ensure this matches your class name (Form1 or SupplierManagement)
    {
        public Form1()
        {
            InitializeComponent();
            LoadSupplierData(); // Load data immediately when opened
        }

        // ==========================================
        // 1. LOAD DATA INTO THE GRID
        // ==========================================
        private void LoadSupplierData()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT SupplierID, Name, ContactPerson, Email, Phone, Address FROM Suppliers";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dt;

                    // *IMPORTANT*: Make sure these index numbers [0], [1] match the order of columns in your UI Designer!
                    dataGridView1.Columns[0].DataPropertyName = "SupplierID";
                    dataGridView1.Columns[1].DataPropertyName = "Name";
                    dataGridView1.Columns[2].DataPropertyName = "ContactPerson";
                    dataGridView1.Columns[3].DataPropertyName = "Email";
                    dataGridView1.Columns[4].DataPropertyName = "Phone";
                    // If you added an Address column to your grid, it would be Columns[5]
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 2. ADD NEW BUTTON
        // ==========================================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_InsertSupplier", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@SuppID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Contact", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Email", textBox4.Text);
                        cmd.Parameters.AddWithValue("@Phone", textBox5.Text);
                        cmd.Parameters.AddWithValue("@Address", textBox6.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Supplier Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadSupplierData();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 3. UPDATE BUTTON
        // ==========================================
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateSupplier", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@SuppID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Contact", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Email", textBox4.Text);
                        cmd.Parameters.AddWithValue("@Phone", textBox5.Text);
                        cmd.Parameters.AddWithValue("@Address", textBox6.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadSupplierData();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Supplier ID not found. Cannot update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 4. CLEAR BUTTON
        // ==========================================
        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox1.Focus();
        }
    }
}