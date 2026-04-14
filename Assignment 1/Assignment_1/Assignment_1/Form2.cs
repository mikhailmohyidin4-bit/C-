using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_1
{
    public partial class formmenulist : Form
    {
        public formmenulist()
        {
            InitializeComponent();
        }

        private void btnGetFood_Click(object sender, EventArgs e)
        {
            lsBxFoodItem.Items.Clear();
            if (chkAppetizers.Checked) lsBxFoodItem.Items.Add("Array of Appetizers");
            if (chkBurger.Checked) lsBxFoodItem.Items.Add("Classy Burger");
            if (chkSalad.Checked) lsBxFoodItem.Items.Add("Exceptionally Salad");
            if (chkButtonBurger.Checked) lsBxFoodItem.Items.Add("Button Burger");
            if (chkDessert.Checked) lsBxFoodItem.Items.Add("Dialog Dessert");
        }

        private void btnGetHotDrink_Click(object sender, EventArgs e)
        {
            lsBxHotDrinkItem.Items.Clear();
            foreach(string s in chkListHot.CheckedItems)
            {
                lsBxHotDrinkItem.Items.Add(s);
            }
        }

        private void btnGetIcedDrink_Click(object sender, EventArgs e)
        {
            lsBxIcedDrinkItem.Items.Clear();
            foreach (string s in chkListIced.CheckedItems)
            {
                lsBxIcedDrinkItem.Items.Add(s);
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            List<string> allItems = new List<string>();
            foreach(var item in lsBxFoodItem.Items)
            {
                allItems.Add(item.ToString());
            }
            foreach (var item in lsBxHotDrinkItem.Items)
            {
                allItems.Add(item.ToString());
            }
            foreach (var item in lsBxIcedDrinkItem.Items)
            {
                allItems.Add(item.ToString());
            }
 

            FormCheckout checkoutForm = new FormCheckout(allItems);
            checkoutForm.Show();

           
            

            checkoutForm.Show();
            this.Hide();
        }
    }
}
