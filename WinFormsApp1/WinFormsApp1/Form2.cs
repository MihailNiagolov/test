using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            double oldSum = double.Parse(textBox2.Text);
            double newSum = double.Parse(textBox3.Text);


            if (oldSum != newSum)
            {

                double subtractionResult = oldSum - newSum;

                textBox4.Text = subtractionResult.ToString();


                if (radioButton1.Checked) subtractionResult = subtractionResult + 0.2 * subtractionResult;
                if (radioButton2.Checked) subtractionResult = subtractionResult + 0.5 * subtractionResult;
                if (radioButton3.Checked) subtractionResult = subtractionResult + 0.75 * subtractionResult;


                textBox5.Text = subtractionResult.ToString();

            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // 1. SAFE INPUT READING: Use TryParse to avoid crashes with empty or invalid text.
            bool isOldValid = double.TryParse(textBox2.Text, out double oldSum);
            bool isNewValid = double.TryParse(textBox3.Text, out double newSum);

            // If either input is not a valid number, clear the result fields and stop.
            if (!isOldValid || !isNewValid)
            {
                textBox4.Text = ""; // Clear consumption
                textBox5.Text = ""; // Clear total
                return; // Exit the method
            }

            // 2. CONSUMPTION CALCULATION: Check for logical errors and calculate.
            if (newSum < oldSum)
            {
                textBox4.Text = "Error: New < Old";
                textBox5.Text = ""; // Clear total if there's an error
                return; // Exit the method
            }

            // Calculate consumption correctly (New - Old)
            double consumption = newSum - oldSum;

            // Display consumption in textBox4, formatted to 2 decimal places.
            textBox4.Text = consumption.ToString("F2");

            // 3. TOTAL BILL CALCULATION: Calculate based on the selected tariff.
            double totalBill = 0.0;

            if (radioButton1.Checked)
            {
                totalBill = consumption * 0.20;
            }
            else if (radioButton2.Checked)
            {
                totalBill = consumption * 0.50;
            }
            else if (radioButton3.Checked)
            {
                totalBill = consumption * 0.75;
            }

            // Display the final total bill in textBox5.
            // If no radio button is selected, this will correctly show "0.00".
            textBox5.Text = totalBill.ToString("F2");
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
