using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asisignment9_Adam_Shehadeh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            int quantity = int.Parse(txtQuantity.Text);

            double price = 0;

            if (radCappuccino.Checked) price = 3.00;
            else if (radEspresso.Checked) price = 2.50;
            else if (radLatte.Checked) price = 3.50;
            else if (radIcedLatte.Checked) price = 4.00;
            else if (radIcedCappuccino.Checked) price = 4.50;

            double itemAmount = quantity * price;
            txtItemAmount.Text = itemAmount.ToString();

            double subtotal = itemAmount;
            txtSubTotal.Text = subtotal.ToString();

            double tax = 0;
            if (chkTakeout.Checked)
            {
                tax = subtotal * 0.08;
            }
            txtTax.Text = tax.ToString();

            double total = subtotal + tax;
            txtTotal.Text = total.ToString();
        }
    }
}
