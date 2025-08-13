using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace YardHandiCraft
{
    public partial class Form2 : Form
    {
        private readonly List<(string item, int qty, decimal lineTotal)> purchases;
        private readonly decimal subtotal;
        private readonly decimal amountPaid;
        private readonly decimal change;

        public Form2(List<(string item, int qty, decimal lineTotal)> purchases, decimal subtotal, decimal amountPaid, decimal change)
        {
            InitializeComponent();

            this.purchases = purchases;
            this.subtotal = subtotal;
            this.amountPaid = amountPaid;
            this.change = change;

            foreach (var p in purchases)
            {
                var lvi = new ListViewItem(p.item);
                lvi.SubItems.Add(p.qty.ToString());
                lvi.SubItems.Add($"₱{p.lineTotal}");
                lvSummary.Items.Add(lvi);
            }

            lblSubtotal.Text = $"Subtotal: ₱{subtotal}";
            lblAmountPaid.Text = $"Amount Paid: ₱{amountPaid}";
            lblChange.Text = $"Change: ₱{change}";
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            string receipt = "YardHandiCraft Flower Shop\n";
            receipt += $"Date: {DateTime.Now}\n";
            receipt += "-----------------------------\n";
            receipt += "Item\tQty\tTotal\n";
            foreach (var p in purchases)
            {
                receipt += $"{p.item}\t{p.qty}\t₱{p.lineTotal}\n";
            }
            receipt += "-----------------------------\n";
            receipt += $"Subtotal:\t\t₱{subtotal}\n";
            receipt += $"Amount Paid:\t\t₱{amountPaid}\n";
            receipt += $"Change:\t\t₱{change}\n";
            receipt += "-----------------------------\n";
            receipt += "Thank you for shopping at YardHandiCraft!\n";

            string filePath = "receipt.txt";
            try
            {
                File.WriteAllText(filePath, receipt);
                // Open in Notepad
                Process.Start(new ProcessStartInfo("notepad.exe", filePath) { UseShellExecute = true });
                MessageBox.Show("Receipt generated and opened in Notepad.", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating receipt: " + ex.Message, "File Error");
            }
        }
    }
}
