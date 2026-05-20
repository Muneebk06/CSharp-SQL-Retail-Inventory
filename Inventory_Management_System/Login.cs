using Microsoft.Data.SqlClient;
namespace Inventory_Management_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Grab the text from your textboxes
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // 1. Basic Validation: Don't let them submit blank fields
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both a Username and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Database Verification
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // We use COUNT(1) to see if a matching row exists. @User and @Pass prevent SQL Injection attacks.
                    string query = "SELECT COUNT(1) FROM Users WHERE Username = @User AND Password = @Pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", username);
                        cmd.Parameters.AddWithValue("@Pass", password);

                        // ExecuteScalar returns the first column of the first row (which is our COUNT number)
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 1)
                        {
                            MessageBox.Show("Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.Hide(); // Hide the login screen

                            // Open the new Dashboard instead!
                            Dashboard dash = new Dashboard();

                            // This line is super important! It ensures that when the user hits the red 'X' 
                            // on the Dashboard, the entire application actually completely shuts down.
                            dash.FormClosed += (s, args) => this.Close();

                            dash.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Your exact server name is plugged in here
            string connectionString = @"Data Source=DESKTOP-10AUGS1\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Success! The C# form is connected to InventoryDB perfectly.", "Database Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed. Error details:\n\n" + ex.Message, "Database Test Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
