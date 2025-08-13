using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace YardHandiCraft
{
    public partial class Form1 : Form
    {
        // Prices
        private readonly decimal priceRose = 50m;
        private readonly decimal priceTulip = 40m;
        private readonly decimal priceSunflower = 60m;
        private readonly decimal priceDaisy = 30m;
        private readonly decimal priceOrchid = 80m;

        // Cart to store purchases
        private List<(string item, int qty, decimal lineTotal)> cart = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        /// <summary>   
        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            // Gather selections and quantities
            decimal subtotal = 0;
            var purchases = new List<(string item, int qty, decimal lineTotal)>();
            string receipt = "YardHandiCraft Flower Shop\n";
            receipt += $"Date: {DateTime.Now}\n";
            receipt += "-----------------------------\n";
            receipt += "Item\tQty\tTotal\n";

            // Rose
            if (chkRose.Checked)
            {
                int qty = (int)numRose.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Rose must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceRose * qty;
                subtotal += line;
                purchases.Add(("Rose", qty, line));
                receipt += $"Rose\t{qty}\t₱{line}\n";
            }
            // Tulip
            if (chkTulip.Checked)
            {
                int qty = (int)numTulip.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Tulip must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceTulip * qty;
                subtotal += line;
                purchases.Add(("Tulip", qty, line));
                receipt += $"Tulip\t{qty}\t₱{line}\n";
            }
            // Sunflower
            if (chkSunflower.Checked)
            {
                int qty = (int)numSunflower.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Sunflower must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceSunflower * qty;
                subtotal += line;
                purchases.Add(("Sunflower", qty, line));
                receipt += $"Sunflower\t{qty}\t₱{line}\n";
            }
            // Daisy
            if (chkDaisy.Checked)
            {
                int qty = (int)numDaisy.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Daisy must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceDaisy * qty;
                subtotal += line;
                purchases.Add(("Daisy", qty, line));
                receipt += $"Daisy\t{qty}\t₱{line}\n";
            }
            // Orchid
            if (chkOrchid.Checked)
            {
                int qty = (int)numOrchid.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Orchid must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceOrchid * qty;
                subtotal += line;
                purchases.Add(("Orchid", qty, line));
                receipt += $"Orchid\t{qty}\t₱{line}\n";
            }

            if (subtotal == 0)
            {
                MessageBox.Show("Please select at least one item.", "No Selection");
                return;
            }

            // Amount paid
            if (!decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid))
            {
                MessageBox.Show("Please enter a valid amount paid.", "Input Error");
                return;
            }
            if (amountPaid < subtotal)
            {
                MessageBox.Show("Amount paid is not enough to cover the subtotal.", "Payment Error");
                return;
            }

            decimal change = amountPaid - subtotal;

            // Summary
            receipt += "-----------------------------\n";
            receipt += $"Subtotal:\t\t₱{subtotal}\n";
            receipt += $"Amount Paid:\t\t₱{amountPaid}\n";
            receipt += $"Change:\t\t₱{change}\n";
            receipt += "-----------------------------\n";
            receipt += "Thank you for shopping at YardHandiCraft!\n";

            // Display in RichTextBox
            rtbReceipt.Text = receipt;

            // Save to file
            try
            {
                File.WriteAllText("receipt.txt", receipt);
                MessageBox.Show("Receipt generated and saved as receipt.txt.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving receipt: " + ex.Message, "File Error");
            }

            var summaryForm = new Form2(purchases, subtotal, amountPaid, change);
            summaryForm.ShowDialog();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Uncheck all
            chkRose.Checked = false;
            chkTulip.Checked = false;
            chkSunflower.Checked = false;
            chkDaisy.Checked = false;
            chkOrchid.Checked = false;

            // Reset quantities
            numRose.Value = 0;
            numTulip.Value = 0;
            numSunflower.Value = 0;
            numDaisy.Value = 0;
            numOrchid.Value = 0;

            // Clear payment and receipt
            txtAmountPaid.Text = "";
            rtbReceipt.Clear();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            cart.Clear();
            decimal subtotal = 0;
            string cartText = "Cart:\nItem\tQty\tTotal\n";

            // Rose
            if (chkRose.Checked)
            {
                int qty = (int)numRose.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Rose must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceRose * qty;
                subtotal += line;
                cart.Add(("Rose", qty, line));
                cartText += $"Rose\t{qty}\t₱{line}\n";
            }
            // Tulip
            if (chkTulip.Checked)
            {
                int qty = (int)numTulip.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Tulip must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceTulip * qty;
                subtotal += line;
                cart.Add(("Tulip", qty, line));
                cartText += $"Tulip\t{qty}\t₱{line}\n";
            }
            // Sunflower
            if (chkSunflower.Checked)
            {
                int qty = (int)numSunflower.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Sunflower must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceSunflower * qty;
                subtotal += line;
                cart.Add(("Sunflower", qty, line));
                cartText += $"Sunflower\t{qty}\t₱{line}\n";
            }
            // Daisy
            if (chkDaisy.Checked)
            {
                int qty = (int)numDaisy.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Daisy must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceDaisy * qty;
                subtotal += line;
                cart.Add(("Daisy", qty, line));
                cartText += $"Daisy\t{qty}\t₱{line}\n";
            }
            // Orchid
            if (chkOrchid.Checked)
            {
                int qty = (int)numOrchid.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for Orchid must be at least 1.", "Input Error");
                    return;
                }
                decimal line = priceOrchid * qty;
                subtotal += line;
                cart.Add(("Orchid", qty, line));
                cartText += $"Orchid\t{qty}\t₱{line}\n";
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Please select at least one item.", "No Selection");
                return;
            }

            cartText += $"-----------------------------\nSubtotal:\t\t₱{subtotal}\n";
            rtbReceipt.Text = cartText;
        }

        private void btnViewSummary_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty. Please add items to cart first.", "No Items");
                return;
            }

            if (!decimal.TryParse(txtAmountPaid.Text, out decimal amountPaid))
            {
                MessageBox.Show("Please enter a valid amount paid.", "Input Error");
                return;
            }

            decimal subtotal = 0;
            foreach (var item in cart)
                subtotal += item.lineTotal;

            if (amountPaid < subtotal)
            {
                MessageBox.Show("Amount paid is not enough to cover the subtotal.", "Payment Error");
                return;
            }

            decimal change = amountPaid - subtotal;

            var summaryForm = new Form2(cart, subtotal, amountPaid, change);
            summaryForm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void rtbReceipt_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
