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

            addFoodResult.Text = "Test 1";

            product.foodTable.Add(foodName, foodPrice);

            product.FoodList();
            



        }
    }
}
