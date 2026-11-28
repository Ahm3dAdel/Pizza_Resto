using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

         //My Logic
        void GetTopping()
        {

            string Topping = "";


            if (checkBox1.Checked==true)
            {
                Topping += checkBox1.Text+"\n";


            }


            if (checkBox2.Checked == true)
            {

                Topping += "," + checkBox2.Text +"\n";
                

            }


            if (checkBox3.Checked == true)
            {
                

                   Topping += "," + checkBox3.Text+"\n";
               
            }


            if (checkBox4.Checked == true)
            {


                Topping += "," + checkBox4.Text + "\n";


            }
            if (checkBox5.Checked == true)
            {
                
                    Topping += "," + checkBox5.Text + "\n";


            }


            if (checkBox6.Checked == true)
            {

                
                    Topping += "," + checkBox6.Text;
                     
               
            }

            try
            {
                lbTopping.Text = Topping.Substring(1, Topping.Length - 1);
            }
            catch 
            {

                lbTopping.Text = "No Topping";
            }

        }
        void GetTotalPrice()
        {
            //Size

            int TotalPrice = 0;
            
            if (rbSmall.Checked)
            {

                TotalPrice += 20;
            }
            if (rbMeduim.Checked)
            {

                TotalPrice += 30;
            }
            if (rbLage.Checked)
            {

                TotalPrice += 40;
            }

            //Crust

            if (rbThick.Checked)
            {

                TotalPrice += 10;
            }

            //Topping

            if (checkBox1.Checked)
            {

                TotalPrice += 5;
            }
            if (checkBox2.Checked)
            {

                TotalPrice += 5;
            }
            if (checkBox3.Checked)
            {

                TotalPrice += 5;
            }
            if (checkBox4.Checked)
            {

                TotalPrice += 5;
            }
            if (checkBox5.Checked)
            {

                TotalPrice += 5;
            }
            if (checkBox6.Checked)
            {

                TotalPrice += 5;
            }

            TotalPrice *= (int)numericUpDown1.Value;



            if (checkBox7.Checked)
            {
                TotalPrice += 20;
            }
            if (checkBox8.Checked)
            {
                TotalPrice += 20;
            }
            if (checkBox9.Checked)
            {
                TotalPrice += 20;
            }
            if (checkBox10.Checked)
            {
                TotalPrice += 20;
            }
            if (checkBox11.Checked)
            {
                TotalPrice += 20;
            }
            if (checkBox12.Checked)
            {
                TotalPrice += 20;
            }
            



            label3.Text = Convert.ToString(TotalPrice);

        }

        //Size Siting
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {

            lbSize.Text = "Size : Small";
            GetTotalPrice();
        }
        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {

            lbSize.Text = "Size : Meduim";
            GetTotalPrice();

        }
        private void rbLage_CheckedChanged(object sender, EventArgs e)
        {

            lbSize.Text = "Size : Large";
            GetTotalPrice();

        }

        //Crust
        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {

            lbCrust.Text = "Crust : Thick";
            GetTotalPrice();

        }
        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {

            lbCrust.Text = "Crust : Thin";
        }


        //Topping Siting
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                GetTotalPrice();
                GetTopping();
            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }

        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox2.Checked)
            {
                GetTopping();
                GetTotalPrice();

            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox3.Checked)
            {
                GetTopping();
                GetTotalPrice();

            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }

        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox4.Checked)
            {
                GetTopping();
                GetTotalPrice();

            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }
        }
        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox5.Checked)
            {
                GetTopping();
                GetTotalPrice();

            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }

        }
        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                GetTopping();
                GetTotalPrice();

            }
            else
            {
                GetTopping();
                GetTotalPrice();

            }
        }

        //Where To Eat
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            lbWhere.Text = "Where To Eat : Eat In~";
        }
        //Where To Eat
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

            lbWhere.Text = "Where To Eat : Take Out~";

        }

         
        //Ordered
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order ?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)==DialogResult.OK)
            {
                MessageBox.Show("Order Placed Succesfully", "Succes");
                gbSize.Enabled = false;
                gbCrust.Enabled = false;
                gbTopping.Enabled = false;
                gbWhere.Enabled = false;
                numericUpDown1.Enabled = false;
            }
        }
        //Reset
        private void button2_Click(object sender, EventArgs e)
        {
            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            gbTopping.Enabled = true;
            gbWhere.Enabled = true;


            rbSmall.Checked = true;
            rbThick.Checked = true;

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            numericUpDown1.Enabled = true;
            numericUpDown1.Value = 1;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

            GetTotalPrice();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void gbSize_Enter(object sender, EventArgs e)
        {

        }

        private void gbWhere_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();

        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();

        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();

        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();

        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            GetTotalPrice();

        }
    }
}
