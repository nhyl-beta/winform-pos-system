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
        public Hashtable foodTable;
        ICollection foodCollectionKey;
        ICollection foodCollectionValue;

        public Hashtable drinkTable;
        ICollection drinkCollectionKey;
        ICollection drinkCollectionValue;

       

        


        public ViewProduct()
        {
            InitializeComponent();
            foodTable = new Hashtable();

            drinkTable = new Hashtable();

           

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
            AddDrink addDrink = new AddDrink(this);
            addDrink.ShowDialog();
        }

        private void removeDrinksBtn_Click(object sender, EventArgs e)
        {
            RemoveDrink removeDrink = new RemoveDrink(this);

            removeDrink.ShowDialog();
        }

        private void ViewProduct_Load(object sender, EventArgs e)
        {
            FoodList();
            DrinkList();
        }

        

        public void FoodList()
        {
            foodListView.Items.Clear();

            foreach (DictionaryEntry foodData in foodTable)
            {
                string food = foodData.Key.ToString();
                string price = foodData.Value.ToString();

                foodListView.Items.Add($"{food}: P{price}");
            }
        }

        public void DrinkList()
        {
            drinksListView.Items.Clear();

            foreach (DictionaryEntry drinkData in drinkTable)
            {
                string drink = drinkData.Key.ToString();
                string price = drinkData.Value.ToString();

                drinksListView.Items.Add($"{drink}: P{price}");
            }
        }


    }
}
