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
    public partial class ViewOrder : Form
    {
        ViewProduct viewProduct;
        ProcessOrder processOrder;

        string drink;
        string price;

        string food;
        string drinkPrice;
        public ViewOrder(ViewProduct product, ProcessOrder process = null)
        {
            InitializeComponent();

            viewProduct = product;
            processOrder = process;
        }

        private void ViewOrder_Load(object sender, EventArgs e)
        {
            DisplayFoodOrder();
            DisplayDrinkOrder();
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            if (processOrder == null)
            {
                processOrder = new ProcessOrder(viewProduct, this); // pass required arguments
            }

            processOrder.ShowDialog();
        }

        private void DisplayDrinkOrder()
        {
            drinksListView.Items.Clear();

            foreach (DictionaryEntry drinkData in viewProduct.drinkTable )
            {
                drink = drinkData.Key.ToString();
                drinkPrice = drinkData.Value.ToString();

                drinksListView.Items.Add($"{drink}: P{drinkPrice}"); //test
            }
        }

        private void DisplayFoodOrder()
        {
            foodListView.Items.Clear();
            foreach (DictionaryEntry foodData in viewProduct.foodTable)
            {
                food = foodData.Key.ToString();
                price = foodData.Value.ToString();
                foodListView.Items.Add($"{food}: P{price}");
            }
        }
    }
}
