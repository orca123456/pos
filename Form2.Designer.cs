namespace YardHandiCraft
{
    partial class Form2
    {
    
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvSummary;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnGenerateReceipt;

       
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

        private void InitializeComponent()
        {
            this.lvSummary = new System.Windows.Forms.ListView();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnGenerateReceipt = new System.Windows.Forms.Button();

            
            this.lvSummary.Location = new System.Drawing.Point(30, 60);
            this.lvSummary.Name = "lvSummary";
            this.lvSummary.Size = new System.Drawing.Size(400, 200);
            this.lvSummary.TabIndex = 0;
            this.lvSummary.View = System.Windows.Forms.View.Details;
            this.lvSummary.Columns.Add("Item", 120);
            this.lvSummary.Columns.Add("Quantity", 80);
            this.lvSummary.Columns.Add("Line Total", 120);

            
            this.lblTitle.Text = "Purchase Summary";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Size = new System.Drawing.Size(300, 30);

            
            this.lblSubtotal.Location = new System.Drawing.Point(30, 270);
            this.lblSubtotal.Size = new System.Drawing.Size(200, 25);

            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.Location = new System.Drawing.Point(30, 300);
            this.lblAmountPaid.Size = new System.Drawing.Size(200, 25);

            // 
            // lblChange
            // 
            this.lblChange.Location = new System.Drawing.Point(30, 330);
            this.lblChange.Size = new System.Drawing.Size(200, 25);

            // 
            // btnGenerateReceipt
            // 
            this.btnGenerateReceipt.Location = new System.Drawing.Point(330, 330);
            this.btnGenerateReceipt.Name = "btnGenerateReceipt";
            this.btnGenerateReceipt.Size = new System.Drawing.Size(100, 30);
            this.btnGenerateReceipt.TabIndex = 5;
            this.btnGenerateReceipt.Text = "Generate Receipt";
            this.btnGenerateReceipt.UseVisualStyleBackColor = true;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);

            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(470, 380);
            this.Controls.Add(this.lvSummary);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lblAmountPaid);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.btnGenerateReceipt);
            this.Name = "Form2";
            this.Text = "Purchase Summary";
        }
    }
    #endregion
}
