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

            product = product;
        }

        private void RemoveFood_Load(object sender, EventArgs e)
        {
            removedFood = rmFood_tb.Text;

            if (string.IsNullOrWhiteSpace(removedFood))
            {
                rmFoodResult.Text = "Please enter a food name to remove.";
                return;
            }

            


        }
    }
}
