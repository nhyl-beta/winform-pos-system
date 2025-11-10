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
    public partial class AddDrink : Form
    {
        ViewProduct product;

        public string drinkName;
        public string drinkPrice;


        public AddDrink(ViewProduct drink)
        {
            InitializeComponent();

            product = drink;
        }

        private void AddDrink_Load(object sender, EventArgs e)
        {

        }

        private void addDrinkBtn_Click(object sender, EventArgs e)
        {
            drinkName = productName.Text;
            drinkPrice = productPrice.Text;

            if (string.IsNullOrEmpty(drinkName) || string.IsNullOrEmpty(drinkPrice))
            {
                addDrinkResult.Text = "Please enter a food name/price before adding.";
                return;
            }

            if (product.foodTable.ContainsKey(drinkName))
            {
                addDrinkResult.Text = $"{drinkName} already exists in the food list.";
            }
            else
            {
                product.drinkTable.Add(drinkName, drinkPrice);
                product.DrinkList();
                addDrinkResult.Text = $"{drinkName} has been added with a price of {drinkPrice}.";
            }
        }
    }
}
