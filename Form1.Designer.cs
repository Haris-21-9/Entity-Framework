namespace SmartMartApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnPurchases;
        private System.Windows.Forms.Button btnNoPurchases;
        private System.Windows.Forms.Button btnCustomerCounts;
        private System.Windows.Forms.Button btnCategorySales;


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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnPurchases = new System.Windows.Forms.Button();
            this.btnNoPurchases = new System.Windows.Forms.Button();
            this.btnCustomerCounts = new System.Windows.Forms.Button();
            this.btnCategorySales = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 29;
            this.dataGridView1.Size = new System.Drawing.Size(776, 350);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnPurchases
            // 
            this.btnPurchases.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPurchases.Location = new System.Drawing.Point(12, 378);
            this.btnPurchases.Name = "btnPurchases";
            this.btnPurchases.Size = new System.Drawing.Size(120, 30);
            this.btnPurchases.TabIndex = 1;
            this.btnPurchases.Text = "Purchases";
            this.btnPurchases.UseVisualStyleBackColor = true;
            this.btnPurchases.Click += new System.EventHandler(this.btnPurchases_Click);
            // 
            // btnNoPurchases
            // 
            this.btnNoPurchases.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNoPurchases.Location = new System.Drawing.Point(138, 378);
            this.btnNoPurchases.Name = "btnNoPurchases";
            this.btnNoPurchases.Size = new System.Drawing.Size(140, 30);
            this.btnNoPurchases.TabIndex = 2;
            this.btnNoPurchases.Text = "No Purchases";
            this.btnNoPurchases.UseVisualStyleBackColor = true;
            this.btnNoPurchases.Click += new System.EventHandler(this.btnNoPurchases_Click);
            // 
            // btnCustomerCounts
            // 
            this.btnCustomerCounts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCustomerCounts.Location = new System.Drawing.Point(284, 378);
            this.btnCustomerCounts.Name = "btnCustomerCounts";
            this.btnCustomerCounts.Size = new System.Drawing.Size(160, 30);
            this.btnCustomerCounts.TabIndex = 3;
            this.btnCustomerCounts.Text = "Customer Counts";
            this.btnCustomerCounts.UseVisualStyleBackColor = true;
            this.btnCustomerCounts.Click += new System.EventHandler(this.btnCustomerCounts_Click);
            // 
            // btnCategorySales
            // 
            this.btnCategorySales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCategorySales.Location = new System.Drawing.Point(450, 378);
            this.btnCategorySales.Name = "btnCategorySales";
            this.btnCategorySales.Size = new System.Drawing.Size(150, 30);
            this.btnCategorySales.TabIndex = 4;
            this.btnCategorySales.Text = "Category Sales";
            this.btnCategorySales.UseVisualStyleBackColor = true;
            this.btnCategorySales.Click += new System.EventHandler(this.btnCategorySales_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Controls.Add(this.btnCategorySales);
            this.Controls.Add(this.btnCustomerCounts);
            this.Controls.Add(this.btnNoPurchases);
            this.Controls.Add(this.btnPurchases);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMart";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
