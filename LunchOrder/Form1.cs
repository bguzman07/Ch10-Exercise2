namespace LunchOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gbxMainCourse_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbHamburger.Checked = true;
        }

        private void ClearTotals()
        {
            txtSubTotal.Text = string.Empty;
            txtSalesTax.Text = string.Empty;
            txtOrderTotal.Text = string.Empty;
        }

        private void ClearAddOns()
        {
            cbOne.Checked = false;
            cbTwo.Checked = false;
            cbThree.Checked = false;
        }

        private void rbPizza_CheckedChanged(object sender, EventArgs e)
        {
            cbOne.Text = "Pepperoni";
            cbTwo.Text = "Sausage";
            cbThree.Text = "Olives";

            gbAddOns.Text = "Add-on items ($0.75/each)";

            ClearAddOns();
            ClearTotals();
        }

        private void rbSalad_CheckedChanged(object sender, EventArgs e)
        {
            cbOne.Text = "Croutons";
            cbTwo.Text = "Bacon bits";
            cbThree.Text = "Break Sticks";

            gbAddOns.Text = "Add-on items ($0.50/each)";

            ClearAddOns();
            ClearTotals();
        }

        private void rbHamburger_CheckedChanged(object sender, EventArgs e)
        {
            cbOne.Text = "Lettuce, tomato, and onions";
            cbTwo.Text = "Ketchup, mustard, and mayo";
            cbThree.Text = "French fries";

            gbAddOns.Text = "Add-on items ($1.25/each)";

            ClearAddOns();
            ClearTotals();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            decimal subTotal = 0m;
            bool addOnOne = cbOne.Checked;
            bool addOnTwo = cbTwo.Checked;
            bool addOnThree = cbThree.Checked;

            List<bool> addOnList = new List<bool> { addOnOne, addOnTwo, addOnThree };

            if (rbHamburger.Checked)
            {
                subTotal += 7.95m;

                for (int i = 0; i < 3; i++)
                {
                    if (addOnList[i])
                    {
                        subTotal += 1.25m;
                    }
                }
            }
            else if (rbPizza.Checked)
            {
                subTotal += 6.95m;

                for (int i = 0; i < 3; i++)
                {
                    if (addOnList[i])
                    {
                        subTotal += .75m;
                    }
                }
            }
            else if (rbSalad.Checked)
            {
                subTotal += 6.75m;

                for (int i = 0; i < 3; i++)
                {
                    if (addOnList[i])
                    {
                        subTotal += .50m;
                    }
                }
            }

            decimal salesTax = subTotal * .0775m;
            decimal orderTotal = salesTax + subTotal;

            txtSubTotal.Text = subTotal.ToString("c");
            txtSalesTax.Text = salesTax.ToString("c");
            txtOrderTotal.Text = orderTotal.ToString("c");
        }

        private void cbOne_CheckedChanged(object sender, EventArgs e)
        {
            ClearTotals();
        }

        private void cbTwo_CheckedChanged(object sender, EventArgs e)
        {
            ClearTotals();
        }

        private void cbThree_CheckedChanged(object sender, EventArgs e)
        {
            ClearTotals();
        }
    }
}