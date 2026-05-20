namespace Inventory_Management_System
{
    partial class Dashboard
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
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 20.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(747, 131);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(1010, 95);
            label1.TabIndex = 0;
            label1.Text = "THE NAVIGATION SCREEN";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            button1.Location = new Point(907, 308);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(679, 88);
            button1.TabIndex = 1;
            button1.Text = "Manage Products";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            button2.Location = new Point(907, 462);
            button2.Margin = new Padding(5);
            button2.Name = "button2";
            button2.Size = new Size(679, 88);
            button2.TabIndex = 2;
            button2.Text = "Manage Suppliers";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            button3.Location = new Point(907, 609);
            button3.Margin = new Padding(5);
            button3.Name = "button3";
            button3.Size = new Size(679, 88);
            button3.TabIndex = 3;
            button3.Text = "Stock Management";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            button4.Location = new Point(907, 772);
            button4.Margin = new Padding(5);
            button4.Name = "button4";
            button4.Size = new Size(679, 88);
            button4.TabIndex = 4;
            button4.Text = "Order Management";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            button5.Location = new Point(907, 908);
            button5.Margin = new Padding(5);
            button5.Name = "button5";
            button5.Size = new Size(689, 88);
            button5.TabIndex = 5;
            button5.Text = "View Reports";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(29F, 62F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2378, 1231);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Segoe UI Black", 14.1F, FontStyle.Bold);
            Margin = new Padding(5);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}