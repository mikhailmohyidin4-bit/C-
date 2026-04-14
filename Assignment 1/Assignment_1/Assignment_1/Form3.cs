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
    public partial class FormCheckout : Form
    {

        public FormCheckout(List<string> allItems)
        {
            InitializeComponent();
            foreach(string item in allItems)
            {
                listBoxOrders.Items.Add(item);
            }
        }
        public FormCheckout()
        {
            InitializeComponent();
        }

        private void FormCheckout_Load(object sender, EventArgs e)
        {
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            foreach(var item in checkedListSideOrders.CheckedItems)
            {
                if (!listBoxSelectedSideOrders.Items.Contains(item.ToString()))
                {
                    listBoxSelectedSideOrders.Items.Add(item.ToString());
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(listBoxSelectedSideOrders.SelectedItems != null)
            {
                listBoxSelectedSideOrders.Items.Remove(listBoxSelectedSideOrders.SelectedItem);
            }
            else
            {
                MessageBox.Show("Please select an item to remove., No Item Selected", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
