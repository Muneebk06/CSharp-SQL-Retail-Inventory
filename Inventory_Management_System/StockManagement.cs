using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class StockManagement : Form
    {
        public StockManagement()
        {
            InitializeComponent();
            LoadStockData(); // Loads the grids as soon as the screen opens
        }

        // ==========================================
        // 1. LOAD THE GRIDS (Auto-Generating)
        // ==========================================
        private void LoadStockData()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // --- LOAD STOCK IN ---
                    string queryIn = "SELECT ProductID, Reference, Quantity, TransactionDate FROM StockTransactions WHERE TransactionType = 'IN'";
                    SqlDataAdapter sdaIn = new SqlDataAdapter(queryIn, conn);
                    DataTable dtIn = new DataTable();
                    sdaIn.Fill(dtIn);

                    // Let C# build the columns automatically based on the SQL query!
                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dtIn;

                    // --- LOAD STOCK OUT ---
                    string queryOut = "SELECT ProductID, Reference, Quantity, TransactionDate FROM StockTransactions WHERE TransactionType = 'OUT'";
                    SqlDataAdapter sdaOut = new SqlDataAdapter(queryOut, conn);
                    DataTable dtOut = new DataTable();
                    sdaOut.Fill(dtOut);

                    // Let C# build the columns automatically based on the SQL query!
                    dataGridView2.AutoGenerateColumns = true;
                    dataGridView2.DataSource = dtOut;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock grids: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 2. UPDATE BUTTON CLICK (Handles IN & OUT)
        // ==========================================
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validate that the user filled out all 4 boxes
            if (string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please fill out all fields: Type, Reference, Product ID, and Quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ProcessTransaction", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // 2. Pass the exact values from your UI to the Database
                        cmd.Parameters.AddWithValue("@Type", comboBox1.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@Ref", textBox3.Text);
                        cmd.Parameters.AddWithValue("@ProdID", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Qty", Convert.ToInt32(textBox2.Text));

                        cmd.ExecuteNonQuery();

                        // 3. Show a success message depending on if they bought or sold stock
                        if (comboBox1.Text.ToUpper() == "IN")
                        {
                            MessageBox.Show("Stock Received Successfully! Inventory increased.", "Purchase Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Sale Processed Successfully! Inventory decreased.", "Sale Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadStockData(); // Refresh the grids so you see the new row instantly

                        // 4. Clear the boxes for the next entry
                        comboBox1.SelectedIndex = -1;
                        textBox3.Clear();
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}