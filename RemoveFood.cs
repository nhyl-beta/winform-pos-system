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
    public partial class RemoveFood : Form
    {
        ViewProduct product;

        public string removedFood;
        public RemoveFood(ViewProduct product)
        {
            InitializeComponent();

            this.product = product;
        }

        private void RemoveFood_Load(object sender, EventArgs e){ }


        private void removeFoodBtn_Click(object sender, EventArgs e)
        {
            removedFood = rmFood_tb.Text;


            // check if the input is empty or whitespace
            if (string.IsNullOrWhiteSpace(removedFood))
            {
                rmFoodResult.Text = "Please enter a food name to remove.";
                return;
            }

            // check if the food exists in the hashtable
            if (product.foodTable.ContainsKey(removedFood))
            {
                product.foodTable.Remove(removedFood);
                product.FoodList();
                rmFoodResult.Text = $"{removedFood} has been removed.";
            }
            else
            {
                rmFoodResult.Text = $"{removedFood} not found in the food list.";
            }
        }
    }
}
