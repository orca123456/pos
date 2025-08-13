
namespace YardHandiCraft
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.CheckBox chkRose;
        private System.Windows.Forms.CheckBox chkTulip;
        private System.Windows.Forms.CheckBox chkSunflower;
        private System.Windows.Forms.CheckBox chkDaisy;
        private System.Windows.Forms.CheckBox chkOrchid;

        private System.Windows.Forms.NumericUpDown numRose;
        private System.Windows.Forms.NumericUpDown numTulip;
        private System.Windows.Forms.NumericUpDown numSunflower;
        private System.Windows.Forms.NumericUpDown numDaisy;
        private System.Windows.Forms.NumericUpDown numOrchid;

        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.TextBox txtAmountPaid;

        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnViewSummary;

        private System.Windows.Forms.RichTextBox rtbReceipt;

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            chkRose = new CheckBox();
            chkTulip = new CheckBox();
            chkSunflower = new CheckBox();
            chkDaisy = new CheckBox();
            chkOrchid = new CheckBox();
            numRose = new NumericUpDown();
            numTulip = new NumericUpDown();
            numSunflower = new NumericUpDown();
            numDaisy = new NumericUpDown();
            numOrchid = new NumericUpDown();
            lblAmountPaid = new Label();
            txtAmountPaid = new TextBox();
            btnAddToCart = new Button();
            btnClear = new Button();
            btnViewSummary = new Button();
            rtbReceipt = new RichTextBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numRose).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTulip).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSunflower).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDaisy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOrchid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
           
            chkRose.AutoSize = true;
            chkRose.Location = new Point(88, 72);
            chkRose.Name = "chkRose";
            chkRose.Size = new Size(102, 24);
            chkRose.TabIndex = 0;
            chkRose.Text = "Rose (₱50)";
            chkRose.UseVisualStyleBackColor = true;
          
            chkTulip.AutoSize = true;
            chkTulip.Location = new Point(87, 131);
            chkTulip.Name = "chkTulip";
            chkTulip.Size = new Size(103, 24);
            chkTulip.TabIndex = 2;
            chkTulip.Text = "Tulip (₱40)";
            chkTulip.UseVisualStyleBackColor = true;
           
            chkSunflower.AutoSize = true;
            chkSunflower.Location = new Point(87, 186);
            chkSunflower.Name = "chkSunflower";
            chkSunflower.Size = new Size(136, 24);
            chkSunflower.TabIndex = 4;
            chkSunflower.Text = "Sunflower (₱60)";
            chkSunflower.UseVisualStyleBackColor = true;
           
            chkDaisy.AutoSize = true;
            chkDaisy.Location = new Point(88, 241);
            chkDaisy.Name = "chkDaisy";
            chkDaisy.Size = new Size(106, 24);
            chkDaisy.TabIndex = 6;
            chkDaisy.Text = "Daisy (₱30)";
            chkDaisy.UseVisualStyleBackColor = true;
            
            chkOrchid.AutoSize = true;
            chkOrchid.Location = new Point(87, 296);
            chkOrchid.Name = "chkOrchid";
            chkOrchid.Size = new Size(114, 24);
            chkOrchid.TabIndex = 8;
            chkOrchid.Text = "Orchid (₱80)";
            chkOrchid.UseVisualStyleBackColor = true;
          
            numRose.Location = new Point(229, 69);
            numRose.Name = "numRose";
            numRose.Size = new Size(60, 27);
            numRose.TabIndex = 1;
          
            numTulip.Location = new Point(229, 131);
            numTulip.Name = "numTulip";
            numTulip.Size = new Size(60, 27);
            numTulip.TabIndex = 3;
            
            numSunflower.Location = new Point(229, 183);
            numSunflower.Name = "numSunflower";
            numSunflower.Size = new Size(60, 27);
            numSunflower.TabIndex = 5;
             
            numDaisy.Location = new Point(229, 240);
            numDaisy.Name = "numDaisy";
            numDaisy.Size = new Size(60, 27);
            numDaisy.TabIndex = 7;
           
            numOrchid.Location = new Point(229, 296);
            numOrchid.Name = "numOrchid";
            numOrchid.Size = new Size(60, 27);
            numOrchid.TabIndex = 9;
            
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.Location = new Point(87, 356);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(97, 20);
            lblAmountPaid.TabIndex = 10;
            lblAmountPaid.Text = "Amount Paid:";
          
            txtAmountPaid.Location = new Point(190, 356);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(100, 27);
            txtAmountPaid.TabIndex = 11;
            
            btnAddToCart.Location = new Point(34, 409);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(150, 35);
            btnAddToCart.TabIndex = 12;
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            
            btnClear.Location = new Point(229, 409);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 35);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
          
            btnViewSummary.Location = new Point(489, 409);
            btnViewSummary.Name = "btnViewSummary";
            btnViewSummary.Size = new Size(150, 35);
            btnViewSummary.TabIndex = 22;
            btnViewSummary.Text = "View Summary";
            btnViewSummary.UseVisualStyleBackColor = true;
            btnViewSummary.Click += btnViewSummary_Click;
            
            rtbReceipt.Location = new Point(387, 60);
            rtbReceipt.Name = "rtbReceipt";
            rtbReceipt.Size = new Size(350, 285);
            rtbReceipt.TabIndex = 14;
            rtbReceipt.Text = "";
            rtbReceipt.TextChanged += rtbReceipt_TextChanged;
           
            pictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 60);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 49);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
           
            pictureBox2.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox2.Location = new Point(12, 115);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(52, 49);
            pictureBox2.TabIndex = 16;
            pictureBox2.TabStop = false;
            
            pictureBox3.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox3.Location = new Point(12, 170);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(52, 49);
            pictureBox3.TabIndex = 17;
            pictureBox3.TabStop = false;
            
            pictureBox4.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox4.Location = new Point(12, 225);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(52, 49);
            pictureBox4.TabIndex = 18;
            pictureBox4.TabStop = false;
          
            pictureBox5.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox5.BackgroundImage");
            pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox5.Location = new Point(12, 280);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(52, 49);
            pictureBox5.TabIndex = 19;
            pictureBox5.TabStop = false;
          
            pictureBox6.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox6.BackgroundImage");
            pictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            pictureBox6.Location = new Point(12, 6);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(66, 48);
            pictureBox6.TabIndex = 20;
            pictureBox6.TabStop = false;
            pictureBox6.Click += pictureBox6_Click;
            
            label1.AutoSize = true;
            label1.Location = new Point(84, 23);
            label1.Name = "label1";
            label1.Size = new Size(112, 20);
            label1.TabIndex = 21;
            label1.Text = "Yard Handicraft";
            label1.Click += label1_Click;
         
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new Size(824, 541);
            Controls.Add(label1);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(chkRose);
            Controls.Add(numRose);
            Controls.Add(chkTulip);
            Controls.Add(numTulip);
            Controls.Add(chkSunflower);
            Controls.Add(numSunflower);
            Controls.Add(chkDaisy);
            Controls.Add(numDaisy);
            Controls.Add(chkOrchid);
            Controls.Add(numOrchid);
            Controls.Add(lblAmountPaid);
            Controls.Add(txtAmountPaid);
            Controls.Add(btnAddToCart);
            Controls.Add(btnClear);
            Controls.Add(btnViewSummary);
            Controls.Add(rtbReceipt);
            Name = "Form1";
            Text = "YardHandiCraft Flower ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numRose).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTulip).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSunflower).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDaisy).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOrchid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
            }
}