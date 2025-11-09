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

            addDrinkResult.Text = "Test 1";

            product.drinkTable.Add(drinkName, drinkPrice);

            product.DrinkList();
        }
    }
}
