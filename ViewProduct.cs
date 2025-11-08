using System;
using System.Collections;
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
    public partial class ViewProduct : Form
    {
        ICollection foodCollectionKey;
        ICollection foodCollectionValue;
        public Hashtable foodTable;

        
       

        AddDrink addDrink = new AddDrink();
        RemoveDrink removeDrink = new RemoveDrink();


        public ViewProduct()
        {
            InitializeComponent();
            
            foodTable = new Hashtable();

           

        }

        

        private void addFoodBtn_Click(object sender, EventArgs e)
        {
            AddFood addFood = new AddFood(this);

            addFood.ShowDialog();
        }

        private void removeFoodBtn_Click(object sender, EventArgs e)
        {
            RemoveFood removeFood = new RemoveFood(this);
            removeFood.ShowDialog();
        }

        private void addDrinksBtn_Click(object sender, EventArgs e)
        {
            AddDrink addDrink = new AddDrink();
            addDrink.ShowDialog();
        }

        private void removeDrinksBtn_Click(object sender, EventArgs e)
        {
            RemoveDrink removeDrink = new RemoveDrink();

            removeDrink.ShowDialog();
        }

        private void ViewProduct_Load(object sender, EventArgs e)
        {
            FoodList();
        }

        

        public void FoodList()
        {
            foodListView.Items.Clear();

            foodCollectionKey  = foodTable.Keys;
            foodCollectionValue = foodTable.Values;

            foreach (string food in foodCollectionKey)
            {

                foreach (string price in foodCollectionValue)
                {
                    foodListView.Items.Add(food + price);
                    foodListView.Items.Add($"{food}: P{price}");

                }


            }

            
        }
    }
}
