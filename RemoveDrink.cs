using System;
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
    public partial class RemoveDrink : Form
    {
        ViewProduct product;    

        public string removedDrink;
        public RemoveDrink(ViewProduct product)
        {
            InitializeComponent();

            this.product = product;
        }

        private void RemoveDrink_Load(object sender, EventArgs e) {}

        private void removeProductBtn_Click(object sender, EventArgs e)
        {
            removedDrink = removeDrink_tb.Text;

            if (string.IsNullOrWhiteSpace(removedDrink))
            {
                rmDrinkResult.Text = "Please enter a food name to remove.";
                return;
            }

            // check if the food exists in the hashtable
            if (product.drinkTable.ContainsKey(removedDrink))
            {
                product.drinkTable.Remove(removedDrink);
                product.DrinkList();
                rmDrinkResult.Text = $"{removedDrink} has been removed.";
            }
            else
            {
                rmDrinkResult.Text = $"{removedDrink} not found in the food list.";
            }
        }
    }
}
