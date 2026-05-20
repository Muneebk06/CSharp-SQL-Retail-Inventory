namespace Inventory_Management_System
{
    partial class Inventory_Reports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label3 = new Label();
            label2 = new Label();
            dataGridView2 = new DataGridView();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            label4 = new Label();
            dataGridView3 = new DataGridView();
            ID_stockin = new DataGridViewTextBoxColumn();
            ProdName_stockin = new DataGridViewTextBoxColumn();
            Qty_stockin = new DataGridViewTextBoxColumn();
            Price_inv = new DataGridViewTextBoxColumn();
            ID_stockout = new DataGridViewTextBoxColumn();
            Name_sup = new DataGridViewTextBoxColumn();
            Contact_sup = new DataGridViewTextBoxColumn();
            Email_sup = new DataGridViewTextBoxColumn();
            Date_his = new DataGridViewTextBoxColumn();
            Type_his = new DataGridViewTextBoxColumn();
            Reference_his = new DataGridViewTextBoxColumn();
            Qty_his = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(1483, 217);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(412, 68);
            label3.TabIndex = 25;
            label3.Text = "Supplier Report";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(348, 217);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(438, 68);
            label2.TabIndex = 21;
            label2.Text = "Inventory Report";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { ID_stockout, Name_sup, Contact_sup, Email_sup });
            dataGridView2.Location = new Point(1143, 318);
            dataGridView2.Margin = new Padding(6, 6, 6, 6);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(1048, 385);
            dataGridView2.TabIndex = 24;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID_stockin, ProdName_stockin, Qty_stockin, Price_inv });
            dataGridView1.Location = new Point(26, 318);
            dataGridView1.Margin = new Padding(6, 6, 6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1084, 385);
            dataGridView1.TabIndex = 23;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(47, 43);
            panel1.Margin = new Padding(6, 6, 6, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(2110, 150);
            panel1.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(848, 35);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(438, 76);
            label1.TabIndex = 0;
            label1.Text = "Reports Screen";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(774, 730);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(683, 68);
            label4.TabIndex = 26;
            label4.Text = "Product Movement History";
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { Date_his, Type_his, Reference_his, Qty_his });
            dataGridView3.Location = new Point(591, 820);
            dataGridView3.Margin = new Padding(6, 6, 6, 6);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(1175, 385);
            dataGridView3.TabIndex = 27;
            // 
            // ID_stockin
            // 
            ID_stockin.HeaderText = "ID#";
            ID_stockin.MinimumWidth = 6;
            ID_stockin.Name = "ID_stockin";
            ID_stockin.Width = 165;
            // 
            // ProdName_stockin
            // 
            ProdName_stockin.HeaderText = "Prod Name";
            ProdName_stockin.MinimumWidth = 6;
            ProdName_stockin.Name = "ProdName_stockin";
            ProdName_stockin.Width = 165;
            // 
            // Qty_stockin
            // 
            Qty_stockin.HeaderText = "Qty";
            Qty_stockin.MinimumWidth = 6;
            Qty_stockin.Name = "Qty_stockin";
            Qty_stockin.Width = 165;
            // 
            // Price_inv
            // 
            Price_inv.HeaderText = "Price";
            Price_inv.MinimumWidth = 6;
            Price_inv.Name = "Price_inv";
            Price_inv.Width = 165;
            // 
            // ID_stockout
            // 
            ID_stockout.HeaderText = "ID#";
            ID_stockout.MinimumWidth = 6;
            ID_stockout.Name = "ID_stockout";
            ID_stockout.Width = 165;
            // 
            // Name_sup
            // 
            Name_sup.HeaderText = "Name";
            Name_sup.MinimumWidth = 6;
            Name_sup.Name = "Name_sup";
            Name_sup.Width = 165;
            // 
            // Contact_sup
            // 
            Contact_sup.HeaderText = "Contact";
            Contact_sup.MinimumWidth = 6;
            Contact_sup.Name = "Contact_sup";
            Contact_sup.Width = 165;
            // 
            // Email_sup
            // 
            Email_sup.HeaderText = "Email";
            Email_sup.MinimumWidth = 6;
            Email_sup.Name = "Email_sup";
            Email_sup.Width = 165;
            // 
            // Date_his
            // 
            Date_his.HeaderText = "Date";
            Date_his.MinimumWidth = 6;
            Date_his.Name = "Date_his";
            Date_his.Width = 165;
            // 
            // Type_his
            // 
            Type_his.HeaderText = "Type";
            Type_his.MinimumWidth = 6;
            Type_his.Name = "Type_his";
            Type_his.Width = 165;
            // 
            // Reference_his
            // 
            Reference_his.HeaderText = "Reference";
            Reference_his.MinimumWidth = 6;
            Reference_his.Name = "Reference_his";
            Reference_his.Width = 165;
            // 
            // Qty_his
            // 
            Qty_his.HeaderText = "Qty";
            Qty_his.MinimumWidth = 6;
            Qty_his.Name = "Qty_his";
            Qty_his.Width = 165;
            // 
            // Inventory_Reports
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(2218, 1224);
            Controls.Add(dataGridView3);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Margin = new Padding(6, 6, 6, 6);
            Name = "Inventory_Reports";
            Text = "Inventory_Reports";
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private DataGridView dataGridView2;
        private DataGridView dataGridView1;
        private Panel panel1;
        private Label label1;
        private Label label4;
        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn ID_stockout;
        private DataGridViewTextBoxColumn Name_sup;
        private DataGridViewTextBoxColumn Contact_sup;
        private DataGridViewTextBoxColumn Email_sup;
        private DataGridViewTextBoxColumn ID_stockin;
        private DataGridViewTextBoxColumn ProdName_stockin;
        private DataGridViewTextBoxColumn Qty_stockin;
        private DataGridViewTextBoxColumn Price_inv;
        private DataGridViewTextBoxColumn Date_his;
        private DataGridViewTextBoxColumn Type_his;
        private DataGridViewTextBoxColumn Reference_his;
        private DataGridViewTextBoxColumn Qty_his;
    }
}