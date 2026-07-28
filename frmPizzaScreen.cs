using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmTryNewThings
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            rbSmall.Select();
            rbThinCrust.Select();
            rbEatIn.Select();
        }


        int CalcluateToppingsPrice()
        {
            int price = 0;
            if (chkExtraChees.Checked)
            {
                price += 5;
            }
            if (chkGreenPeppers.Checked)
            {
                price += 5;
            }
            if (chkMushrooms.Checked)
            {
                price += 5; 

            }
            if (chkOlive.Checked)
            {
                price += 5;
            }
            if (chkOnion.Checked)
            {
                price += 5;
            }
            if (chkTomatos.Checked)
            {
                price += 5;
            }
            return price;
        }
        int CalcluateCrusteTypePrice()
        {
            if (rbThinkCrust.Checked)
            {
                return 10;
            }
            return 0;
        }
        int CalcluateTotalSizePrice()
        {
            if (rbSmall.Checked)
            {
                return 30;
            }
            else if (rbMid.Checked)
            {
                return 40;
            }
            else if (rbLarg.Checked)
            {
                return 50;
            }
            return 0;
        }
        int calculateTotalPrice()
        {
            return (CalcluateCrusteTypePrice() + CalcluateTotalSizePrice() + CalcluateToppingsPrice());
        }
        void UpdateTotalPrice()
        {
            lblPrice.Text = (calculateTotalPrice().ToString() + "$");
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
            }
            else if (rbMid.Checked)
            {
                lblSize.Text = "Midium";

            }
            else if (rbLarg.Checked)
            {
                lblSize.Text = "Larg";
            }

        }
        void UpdateCrustType()
        {
            UpdateTotalPrice();
            if (rbThinCrust.Checked)
            {
                lblSize.Text = "Thin Crust";
            }
            else if (rbThinkCrust.Checked)
            {
                lblSize.Text = "Think Crust";
            }
        }

        void UpdateWhereToEat()
        {
            UpdateTotalPrice();
            if (rbEatIn.Checked)
            {
                lblSize.Text = "Eat In";
            }
            else if (rbTakeOut.Checked)
            {
                lblSize.Text = "Take Out";
            }

        }
        
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";
            if (chkExtraChees.Checked)
            {
                sToppings += "Extra Cheese";
            }
            if (chkOnion.Checked)
            {
                sToppings += ", Onion";
            }
            if (chkMushrooms.Checked)
            {
                sToppings += ", Mushromms";
            }
            if (chkOlive.Checked)
            {
                sToppings += ", Olive";
            }
            if (chkTomatos.Checked)
            {
                sToppings += ", Tomatos";
            }
            if (chkGreenPeppers.Checked)
            {
                sToppings += ", Green Peppers";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1, sToppings.Length - 1).Trim();
            }
            if (sToppings == "")
                lblToppings.Text = "No Toppings";

            lblToppings.Text = sToppings;
        }
        bool IsAllToppingsIsCheckedTrue()
        {
            return (chkExtraChees.Checked && chkGreenPeppers.Checked && chkMushrooms.Checked &&
                chkOlive.Checked && chkTomatos.Checked);
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMid_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }


        private void rbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkOlive_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {

            UpdateCrustType();
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {

            UpdateCrustType();

        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {

            UpdateWhereToEat();
        }

        bool IsAllOptionsCheckedTrue()
        {
            return ((rbSmall.Checked || rbMid.Checked || rbLarg.Checked) 
                &&
                (rbEatIn.Checked || rbTakeOut.Checked) && (rbThinCrust.Checked || rbThinkCrust.Checked));
        }
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (IsAllOptionsCheckedTrue())
            {
                if (MessageBox.Show("Your Order in Menu", "Oreder Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) 
                    == DialogResult.OK)
                {
                    gbSize.Enabled = false;
                    gbToppings.Enabled = false;
                    gbWhereToEat.Enabled = false;
                    gbCrustType.Enabled = false;
                    btnOrderPizza.Enabled = false;
                }

            }
            else
            {
                MessageBox.Show("Complete Order to Save", "Oreder Confirm", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbCrustType.Enabled = true;

            rbSmall.Select();
            rbThinCrust.Select();
            rbEatIn.Select();

            chkExtraChees.Checked = false;
            chkGreenPeppers.Checked = false;
            chkMushrooms.Checked = false;
            chkOlive.Checked = false;
            chkOnion.Checked = false;  
            chkTomatos.Checked = false;

            btnOrderPizza.Enabled = true;
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbMid.Select();
            rbThinCrust.Select();
            rbEatIn.Select();
        }
    }

}