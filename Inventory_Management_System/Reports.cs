using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    // Make sure this matches your actual form name (e.g., Reports, Inventory_Reports, or FormX)
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
            LoadAllReports(); // Fetch all data immediately when the dashboard opens
        }

        // ==========================================
        // LOAD ALL THREE DASHBOARD GRIDS
        // ==========================================
        private void LoadAllReports()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // --- 1. INVENTORY REPORT (Top Left) ---
                    // Shows current assets and pricing
                    string queryInventory = "SELECT ProductID, Name, Quantity, Price FROM Products";
                    SqlDataAdapter sdaInv = new SqlDataAdapter(queryInventory, conn);
                    DataTable dtInv = new DataTable();
                    sdaInv.Fill(dtInv);

                    dataGridView1.AutoGenerateColumns = false;
                    dataGridView1.DataSource = dtInv;
                    dataGridView1.Columns[0].DataPropertyName = "ProductID";
                    dataGridView1.Columns[1].DataPropertyName = "Name";
                    dataGridView1.Columns[2].DataPropertyName = "Quantity";
                    dataGridView1.Columns[3].DataPropertyName = "Price";

                    // --- 2. SUPPLIER REPORT (Top Right) ---
                    // Lists active vendor contact details
                    string querySuppliers = "SELECT SupplierID, Name, ContactPerson, Email FROM Suppliers";
                    SqlDataAdapter sdaSupp = new SqlDataAdapter(querySuppliers, conn);
                    DataTable dtSupp = new DataTable();
                    sdaSupp.Fill(dtSupp);

                    dataGridView2.AutoGenerateColumns = false;
                    dataGridView2.DataSource = dtSupp;
                    dataGridView2.Columns[0].DataPropertyName = "SupplierID";
                    dataGridView2.Columns[1].DataPropertyName = "Name";
                    dataGridView2.Columns[2].DataPropertyName = "ContactPerson";
                    dataGridView2.Columns[3].DataPropertyName = "Email";

                    // --- 3. PRODUCT MOVEMENT HISTORY (Bottom) ---
                    // Chronological history of all IN and OUT shifts. We use ORDER BY DESC to show newest first!
                    string queryHistory = "SELECT TransactionDate, TransactionType, Reference, Quantity FROM StockTransactions ORDER BY TransactionDate DESC";
                    SqlDataAdapter sdaHist = new SqlDataAdapter(queryHistory, conn);
                    DataTable dtHist = new DataTable();
                    sdaHist.Fill(dtHist);

                    dataGridView3.AutoGenerateColumns = false;
                    dataGridView3.DataSource = dtHist;
                    dataGridView3.Columns[0].DataPropertyName = "TransactionDate";
                    dataGridView3.Columns[1].DataPropertyName = "TransactionType";
                    dataGridView3.Columns[2].DataPropertyName = "Reference";
                    dataGridView3.Columns[3].DataPropertyName = "Quantity";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading analytical reports: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}