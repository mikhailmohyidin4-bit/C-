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
    public partial class form_main : Form
    {
        public form_main()
        {
            InitializeComponent();
        }
        int i = -1;
        private void btnNextImage_Click(object sender, EventArgs e)
        {
            if (i < 2)
            {
                i++;
                picBx.Image = imgListCafe.Images[i];
            }
        }

        private void btnPrevImage_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                picBx.Image = imgListCafe.Images[i];
            }
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            Random random = new Random();

            int i = random.Next(0, 3);

            switch (i)
            {
                case 0:
                    this.BackColor = Color.Red;
                    break;

                case 1:
                    this.BackColor = Color.Green;
                    break;

                case 2:
                    this.BackColor = Color.Blue;
                    break;

                case 3:
                    this.BackColor = System.Drawing.Color.Aquamarine;
                    break;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text != "" && txtPassword.Text != "")
            {
                formmenulist menuForm = new formmenulist();
                menuForm.Show();
                this.Hide();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}
