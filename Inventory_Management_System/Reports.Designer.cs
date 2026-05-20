namespace Inventory_Management_System
{
    partial class Reports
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
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            prodName = new DataGridViewTextBoxColumn();
            qty = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            dataGridView2 = new DataGridView();
            id2 = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            contact = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            dataGridView3 = new DataGridView();
            date = new DataGridViewTextBoxColumn();
            type = new DataGridViewTextBoxColumn();
            Ref = new DataGridViewTextBoxColumn();
            qty2 = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(85, 25);
            panel1.Name = "panel1";
            panel1.Size = new Size(1136, 73);
            panel1.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(461, 16);
            label1.Name = "label1";
            label1.Size = new Size(222, 39);
            label1.TabIndex = 0;
            label1.Text = "Reports Screen";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(188, 113);
            label2.Name = "label2";
            label2.Size = new Size(246, 39);
            label2.TabIndex = 19;
            label2.Text = "Inventory Report";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(847, 113);
            label3.Name = "label3";
            label3.Size = new Size(232, 39);
            label3.TabIndex = 20;
            label3.Text = "Supplier Report";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(446, 368);
            label4.Name = "label4";
            label4.Size = new Size(385, 39);
            label4.TabIndex = 21;
            label4.Text = "Product Movement History";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, prodName, qty, price });
            dataGridView1.Location = new Point(85, 161);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(554, 188);
            dataGridView1.TabIndex = 22;
            // 
            // id
            // 
            id.HeaderText = "ID#";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.Width = 125;
            // 
            // prodName
            // 
            prodName.HeaderText = "Prod Name";
            prodName.MinimumWidth = 6;
            prodName.Name = "prodName";
            prodName.Width = 125;
            // 
            // qty
            // 
            qty.HeaderText = "Qty";
            qty.MinimumWidth = 6;
            qty.Name = "qty";
            qty.Width = 125;
            // 
            // price
            // 
            price.HeaderText = "Price";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.Width = 125;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { id2, name, contact, email });
            dataGridView2.Location = new Point(671, 161);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(550, 188);
            dataGridView2.TabIndex = 23;
            // 
            // id2
            // 
            id2.HeaderText = "ID#";
            id2.MinimumWidth = 6;
            id2.Name = "id2";
            id2.Width = 125;
            // 
            // name
            // 
            name.HeaderText = "Name";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.Width = 125;
            // 
            // contact
            // 
            contact.HeaderText = "Contact";
            contact.MinimumWidth = 6;
            contact.Name = "contact";
            contact.Width = 125;
            // 
            // email
            // 
            email.HeaderText = "Email";
            email.MinimumWidth = 6;
            email.Name = "email";
            email.Width = 125;
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { date, type, Ref, qty2 });
            dataGridView3.Location = new Point(365, 420);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(553, 188);
            dataGridView3.TabIndex = 24;
            // 
            // date
            // 
            date.HeaderText = "Date";
            date.MinimumWidth = 6;
            date.Name = "date";
            date.Width = 125;
            // 
            // type
            // 
            type.HeaderText = "Type";
            type.MinimumWidth = 6;
            type.Name = "type";
            type.Width = 125;
            // 
            // Ref
            // 
            Ref.HeaderText = "Referance";
            Ref.MinimumWidth = 6;
            Ref.Name = "Ref";
            Ref.Width = 125;
            // 
            // qty2
            // 
            qty2.HeaderText = "Qty";
            qty2.MinimumWidth = 6;
            qty2.Name = "qty2";
            qty2.Width = 125;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1422, 676);
            Controls.Add(dataGridView3);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Location = new Point(56, 24);
            Name = "Reports";
            Text = "Reports";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn prodName;
        private DataGridViewTextBoxColumn qty;
        private DataGridViewTextBoxColumn price;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn id2;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn contact;
        private DataGridViewTextBoxColumn email;
        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn date;
        private DataGridViewTextBoxColumn type;
        private DataGridViewTextBoxColumn Ref;
        private DataGridViewTextBoxColumn qty2;
    }
}