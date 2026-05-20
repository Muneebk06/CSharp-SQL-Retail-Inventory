using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductManagement pm = new ProductManagement();
            pm.ShowDialog(); // Opens the screen and locks the dashboard until closed
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 supp = new Form1(); // Using Form1 since that was the name in your designer
            supp.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StockManagement sm = new StockManagement();
            sm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OrderManagement om = new OrderManagement();
            om.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
           Reports rep = new Reports();
           rep.ShowDialog();
        }
    }
}
