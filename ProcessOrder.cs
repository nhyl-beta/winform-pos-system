using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    public partial class ProcessOrder : Form
    {
        private readonly ViewProduct viewProduct;
        private readonly ViewOrder viewOrder;

        private decimal total;
        private static int orderCounter = 1000;


        public ProcessOrder(ViewProduct product, ViewOrder order)
        {
            InitializeComponent();

            viewProduct = product;
            viewOrder = order;

        }

        private void ProcessOrder_Load(object sender, EventArgs e)
        {
            UpdateTotal();
        }




        private void addOrderBtn_Click(object sender, EventArgs e)
        {
            string item = processOrder_tb.Text.Trim();

            if (string.IsNullOrWhiteSpace(item))
            {
                MessageBox.Show("Please enter an item to add.");
                return;
            }

            if (TryAddOrderItem(item))
            {
                processOrder_tb.Clear();
                TryCalculateTotal();
            }
            else
            {
                MessageBox.Show("Item not found in product list.");
            }
        }

        private void rmOrderBtn_Click(object sender, EventArgs e)
        {
            string item = processOrder_tb.Text.Trim();

            if (string.IsNullOrWhiteSpace(item))
            {
                MessageBox.Show("Please enter an item to remove.");
                return;
            }

            if (TryRemoveOrderItem(item))
            {
                MessageBox.Show($"{item} has been removed from the order.");
            }
            else
            {
                MessageBox.Show("Item not found in the order list.");
            }

            processOrder_tb.Clear();
            TryCalculateTotal();

        }

        private decimal TryCalculateTotal()
        {
            total = 0;

            foreach (ListViewItem listViewItem in processOrderListView.Items)
            {
                string[] parts = listViewItem.Text.Split(':');

                if (parts.Length == 2 && decimal.TryParse(parts[1].Trim().TrimStart('P'), out decimal itemPrice))
                {
                    total += itemPrice;
                }
            }

            totalResult.Text = $"P{total}";
            return total;

        }

        private void processOrder_tb_KeyPress(object sender, KeyPressEventArgs e) { }


        private void payBtn_Click(object sender, EventArgs e)
        {
            if (!ValidatePaymentInput(out decimal payment))
                return;

            decimal total = CalculateTotal();

            if (payment < total)
            {
                MessageBox.Show("Insufficient payment.");
                return;
            }

            decimal change = payment - total;
            changeResult.Text = $"Change: P{change}";

            string orderId = GenerateOrderID();
            GenerateReceipt(payment, total, change, orderId);

            MessageBox.Show($"Payment successful!\nOrder ID: {orderId}\nReceipt has been saved.");
        }

        private bool TryAddOrderItem(string item)
        {
            if (viewProduct.foodTable.ContainsKey(item))
            {
                string price = viewProduct.foodTable[item].ToString();
                processOrderListView.Items.Add($"{item}: P{price}");
                return true;
            }

            if (viewProduct.drinkTable.ContainsKey(item))
            {
                string price = viewProduct.drinkTable[item].ToString();
                processOrderListView.Items.Add($"{item}: P{price}");
                return true;
            }

            return false;
        }

        private bool TryRemoveOrderItem(string item)
        {
            foreach (ListViewItem listViewItem in processOrderListView.Items)
            {
                string listItem = listViewItem.Text.Split(':')[0].Trim();

                if (string.Equals(listItem, item, StringComparison.OrdinalIgnoreCase))
                {
                    processOrderListView.Items.Remove(listViewItem);
                    return true;
                }
            }
            return false;
        }

        private decimal CalculateTotal()
        {
            total = 0;

            foreach (ListViewItem listViewItem in processOrderListView.Items)
            {
                string[] parts = listViewItem.Text.Split(':');
                if (parts.Length == 2 && decimal.TryParse(parts[1].Trim().TrimStart('P'), out decimal price))
                    total += price;
            }

            totalResult.Text = $"P{total}";
            return total;
        }

        private void UpdateTotal()
        {
            totalResult.Text = $"P{CalculateTotal()}";
        }

        

        private bool ValidatePaymentInput(out decimal payment)
        {
            payment = 0;

            if (string.IsNullOrWhiteSpace(payment_tb.Text))
            {
                MessageBox.Show("Please enter a payment amount.");
                return false;
            }

            if (!decimal.TryParse(payment_tb.Text, out payment))
            {
                MessageBox.Show("Invalid input. Please enter a valid number.");
                return false;
            }

            return true;
        }

        private string GenerateOrderID()
        {
            orderCounter++;
            return $"ORD-{orderCounter}-{DateTime.Now:MMddHHmmss}";
        }

        private void GenerateReceipt(decimal payment, decimal total, decimal change, string orderId)
        {

            string receiptsDir = @"D:\Project\Text Files";


            if (!Directory.Exists(receiptsDir))
            {
                Directory.CreateDirectory(receiptsDir);
            }


            string fileName = $"Receipt_{orderId}.txt";
            string filePath = Path.Combine(receiptsDir, fileName);


            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("========== RECEIPT ==========");
                writer.WriteLine($"Order ID: {orderId}");
                writer.WriteLine($"Date: {DateTime.Now}");
                writer.WriteLine();
                writer.WriteLine("Items Ordered:");

                foreach (ListViewItem listViewItem in processOrderListView.Items)
                    writer.WriteLine($"- {listViewItem.Text}");

                writer.WriteLine();
                writer.WriteLine($"Total: P{total}");
                writer.WriteLine($"Payment: P{payment}");
                writer.WriteLine($"Change: P{change}");
                writer.WriteLine("=============================");
                writer.WriteLine("Thank you for your purchase!");
            }

            MessageBox.Show($"Receipt saved at:\n{filePath}", "Receipt Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void payment_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains('.'))
                e.Handled = true;
        }
    }
}
