using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    public partial class AddFood : Form
    {
        ViewProduct product;

        public string foodName;
        public string foodPrice;


        public AddFood(ViewProduct food)
        {
            InitializeComponent();

            product = food;

        }

        private void AddFood_Load(object sender, EventArgs e)
        {
            
        }

  

        private void addFoodBtn_Click(object sender, EventArgs e)
        {
            foodName = productName.Text;
            foodPrice = price.Text;

            if (string.IsNullOrEmpty(foodName) || string.IsNullOrEmpty(foodPrice))
            {
                addFoodResult.Text = "Please enter a food name/price before adding.";
                return;
            }

            if (product.foodTable.ContainsKey(foodName))
            {
                addFoodResult.Text = $"{foodName} already exists in the food list.";
            }
            else
            {
                product.foodTable.Add(foodName, foodPrice);
                product.FoodList();
                addFoodResult.Text = $"{foodName} has been added with a price of {foodPrice}.";
            }








        }
    }
}
