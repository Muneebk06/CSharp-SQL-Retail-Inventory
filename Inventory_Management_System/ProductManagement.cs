using System;
using System.Data;
using Microsoft.Data.SqlClient; // Don't forget this!
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class ProductManagement : Form
    {
        public ProductManagement()
        {
            InitializeComponent();
            LoadProductData(); // This loads the grid the moment the screen opens!
        }

        // ==========================================
        // 1. LOAD DATA INTO THE GRID
        // ==========================================
        private void LoadProductData()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    // We just select the columns that match your UI
                    string query = "SELECT ProductID, Name, Category, Quantity, Price FROM Products";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    // Map the database data to your DataGridView
                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dt;

                    // Note: Ensure these strings match the actual "Name" property of your grid columns!
                    // If you changed them earlier to fix the warning (e.g., to "colName"), use that here.
                    dataGridView1.Columns[0].DataPropertyName = "ProductID";
                    dataGridView1.Columns[1].DataPropertyName = "Name";
                    dataGridView1.Columns[2].DataPropertyName = "Category";
                    dataGridView1.Columns[3].DataPropertyName = "Quantity";
                    dataGridView1.Columns[4].DataPropertyName = "Price";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    // Calling the Stored Procedure we made earlier!
                    using (SqlCommand cmd = new SqlCommand("sp_InsertProduct", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProdID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Category", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Brand", textBox4.Text);

                        // Convert string text to numbers for the database
                        cmd.Parameters.AddWithValue("@Qty", Convert.ToInt32(textBox5.Text));
                        cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(textBox6.Text));

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Product Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadProductData(); // Refresh the grid to show the new item
                        ClearFields();     // Empty the text boxes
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
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateProduct", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProdID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Category", textBox3.Text);
                        cmd.Parameters.AddWithValue("@Brand", textBox4.Text);
                        cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(textBox6.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProductData(); // Refresh grid
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Product ID not found. Cannot update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            textBox1.Focus(); // Puts the blinking cursor back in the first box
        }
    }
}