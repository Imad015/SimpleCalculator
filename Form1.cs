using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double number1 = 0 ; double number2 = 0; double result; char operation;
        bool numberInput = false;
        private void Click(object sender, EventArgs e)
        { 
            Screen.Text += ((Button)sender).Text;
            
            
        }
        
        private void Click_dout(object sender, EventArgs e)
        {
            Screen.Text += ((Button)sender).Text;
            
            dout.Enabled = false;
     
        }
       void Acfunc()
        {
            Screen.Clear();
            numberInput = false;
            number1 = 0;
            number1 = 0;
            dout.Enabled = true;
        }
        
        private void Click_Operation(object sender, EventArgs e)
        {
            try
            {
                operation = Convert.ToChar(((Button)sender).Tag);
            }
            catch (Exception ex)
            {
                Acfunc();
                Screen.Text = "error";
                
            }

            saveResult();
            numberInput = true;
            dout.Enabled = true;
            Screen.Clear();            
        }
        void saveResult()
        {
            if (!numberInput)
            {
                try
                {
                    number1 = Convert.ToDouble(Screen.Text);
                }
                catch(Exception ex)
                {
                    Screen.Text = "error!";
                    Acfunc();
                }
                
                
            }
            else
            {
                try
                {
                    number2 = Convert.ToDouble(Screen.Text);
                }
                catch (Exception ex)
                {
                    Screen.Text = "error!";
                    Acfunc();
                }
            }
        }
        double calculateResult()
        {
            switch (operation)
            {
                case '+':
                    return number1 + number2;
                case '-':
                    return number1 - number2;
                case '*':
                    return number1 * number2;
                case '/':
                    if (number2 == 0)
                    {
                        return 0;
                    }
                    return number1 / number2;
                default:
                    return 0;
            }
        }
        private void Result_Click(object sender, EventArgs e)
        {
            saveResult();
            Screen.Clear();
            number1 = calculateResult();
            Screen.Text = number1.ToString();
            
        }

        private void clear_Click(object sender, EventArgs e)
        {
            Screen.Text = (Screen.Text).Remove(0, (Screen.Text).Length-1);
        }

        private void Ac_Click(object sender, EventArgs e)
        {
            Acfunc();


        }
    }
    
}
