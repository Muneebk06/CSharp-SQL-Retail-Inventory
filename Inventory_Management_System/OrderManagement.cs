using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class OrderManagement : Form
    {
        public OrderManagement()
        {
            InitializeComponent();
            LoadOrdersData(); // Load grids when the screen opens
        }

        // ==========================================
        // 1. LOAD PURCHASE AND SALES GRIDS
        // ==========================================
        private void LoadOrdersData()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // --- 1. LOAD PURCHASE ORDERS ---
                    // We pull all 'IN' transactions and treat them as purchases from Suppliers
                    string queryPurchases = @"SELECT TransactionID AS OrderID, Reference AS Supplier, TransactionDate AS Date 
                                              FROM StockTransactions 
                                              WHERE TransactionType = 'IN'";

                    SqlDataAdapter sdaPurchases = new SqlDataAdapter(queryPurchases, conn);
                    DataTable dtPurchases = new DataTable();
                    sdaPurchases.Fill(dtPurchases);

                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dtPurchases;

                    // Match these to your Left DataGridView (Purchase Orders) columns
                    dataGridView1.Columns[0].DataPropertyName = "OrderID";
                    dataGridView1.Columns[1].DataPropertyName = "Supplier";
                    dataGridView1.Columns[2].DataPropertyName = "Date";

                    // --- 2. LOAD SALES ORDERS ---
                    // We pull all 'OUT' transactions. We join with Products to multiply Qty * Price to get the Total!
                    string querySales = @"SELECT t.TransactionID AS OrderID, t.Reference AS Customer, 
                                                 (t.Quantity * p.Price) AS Total, 'Completed' AS Status 
                                          FROM StockTransactions t
                                          INNER JOIN Products p ON t.ProductID = p.ProductID
                                          WHERE t.TransactionType = 'OUT'";

                    SqlDataAdapter sdaSales = new SqlDataAdapter(querySales, conn);
                    DataTable dtSales = new DataTable();
                    sdaSales.Fill(dtSales);

                    dataGridView2.AutoGenerateColumns = false;
                    dataGridView2.DataSource = dtSales;

                    // Match these to your Right DataGridView (Sales Orders) columns
                    dataGridView2.Columns[0].DataPropertyName = "OrderID";
                    dataGridView2.Columns[1].DataPropertyName = "Customer";
                    dataGridView2.Columns[2].DataPropertyName = "Total";
                    dataGridView2.Columns[3].DataPropertyName = "Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 2. ADD NEW PURCHASE BUTTON
        // ==========================================
        // Double click button1 (Add New Purchase) to wire this up
        private void button1_Click(object sender, EventArgs e)
        {
            // Since you didn't design a popup form for this yet, we will show a descriptive message.
            MessageBox.Show("In a full system, this would open a new window to select a Supplier and process a new Purchase Order.\n\nFor now, you can add new incoming stock via the 'Stock Management' screen!",
                            "Add New Purchase",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        // ==========================================
        // 3. ADD NEW SALES BUTTON
        // ==========================================
        // Double click button2 (Add New Sales) to wire this up
        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("In a full system, this would open a new window to select a Customer and process a Sales Order.\n\nFor now, you can log outgoing sales via the 'Stock Management' screen!",
                            "Add New Sales",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        // This is the default load event Visual Studio might have created for you
        private void OrderManagement_Load(object sender, EventArgs e)
        {
            // You can leave this blank, as we put our loading logic in the Constructor at the top!
        }
    }
}