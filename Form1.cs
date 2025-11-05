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
    public partial class Calculator : Form
    {
        private string input
        {
            set; get;
        }
        private string number1 { set; get; }
        private string number2 { set; get; }
        private string oparator { set; get; }
        public Calculator()
        {
            InitializeComponent();
        }


        private void AcBtn_Click(object sender, EventArgs e)
        {
            answerBox.Text = "0";
            allAnswerBox.Text = "0";
            input = "";
        }

        private void PercentageBtn_Click(object sender, EventArgs e)
        {
            float num = 0;

            if (input == "" && allAnswerBox.Text != "")
            {
                num = float.Parse(allAnswerBox.Text);
            }
            else
            {
                num = float.Parse(input);
            }

            float percent = num / 100;

            input = percent.ToString();
            answerBox.Text = input;
            allAnswerBox.Text += "%";

            /*if (input == "")
            {
                number1 = allAnswerBox.Text;
            }
            else
            {
                number1 = input;
            }
            oparator = "%";
            input = "";
            answerBox.Text = "";
            allAnswerBox.Text += " % ";*/
        }


        private void DivideBtn_Click(object sender, EventArgs e)
        {
            if (input == "")
            {
                number1 = allAnswerBox.Text;
            }
            else
            {
                number1 = input;
            }
            oparator = "/";
            input = "";
            answerBox.Text = "";
            allAnswerBox.Text += " / ";
        }

        private void MultiBtn_Click(object sender, EventArgs e)
        {
            if (input == "")
            {
                number1 = allAnswerBox.Text;
            }
            else
            {
                number1 = input;
            }
            oparator = "x";
            input = "";
            answerBox.Text = "";
            allAnswerBox.Text += " x ";
        }

        private void SubBtn_Click(object sender, EventArgs e)
        {
            if (input == "")
            {
                number1 = allAnswerBox.Text;
            }
            else
            {
                number1 = input;
            }
            oparator = "-";
            input = "";
            answerBox.Text = "";
            allAnswerBox.Text += " - ";
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (input == "")
            {
                number1 = allAnswerBox.Text;
            }
            else
            {
                number1 = input;
            }
            oparator = "+";
            input = "";
            answerBox.Text = "";
            allAnswerBox.Text += " + ";
        }



        private void OneBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "1";
                answerBox.Text = "1";
                allAnswerBox.Text = "1";
            }
            else
            {
                input += "1";
                answerBox.Text += "1";
                allAnswerBox.Text += "1";
            }

        }

        private void TwoBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "2";
                answerBox.Text = "2";
                allAnswerBox.Text = "2";
            }
            else
            {
                input += "2";
                answerBox.Text += "2";
                allAnswerBox.Text += "2";
            }
        }

        private void ThreeBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "3";
                answerBox.Text = "3";
                allAnswerBox.Text = "3";
            }
            else
            {
                input += "3";
                answerBox.Text += "3";
                allAnswerBox.Text += "3";
            }
        }

        private void FourBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "4";
                answerBox.Text = "4";
                allAnswerBox.Text = "4";
            }
            else
            {
                input += "4";
                answerBox.Text += "4";
                allAnswerBox.Text += "4";
            }
        }

        private void FiveBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "5";
                answerBox.Text = "5";
                allAnswerBox.Text = "5";
            }
            else
            {
                input += "5";
                answerBox.Text += "5";
                allAnswerBox.Text += "5";
            }
        }

        private void SixBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "6";
                answerBox.Text = "6";
                allAnswerBox.Text = "6";
            }
            else
            {
                input += "6";
                answerBox.Text += "6";
                allAnswerBox.Text += "6";
            }
        }

        private void SevenBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "7";
                answerBox.Text = "7";
                allAnswerBox.Text = "7";
            }
            else
            {
                input += "7";
                answerBox.Text += "7";
                allAnswerBox.Text += "7";
            }
        }

        private void EightBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "8";
                answerBox.Text = "8";
                allAnswerBox.Text = "8";
            }
            else
            {
                input += "8";
                answerBox.Text += "8";
                allAnswerBox.Text += "8";
            }
        }

        private void NineBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "9";
                answerBox.Text = "9";
                allAnswerBox.Text = "9";
            }
            else
            {
                input += "9";
                answerBox.Text += "9";
                allAnswerBox.Text += "9";
            }
        }

        private void ZeroBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "0";
                answerBox.Text = "0";
                allAnswerBox.Text = "0";
            }
            else
            {
                input += "0";
                answerBox.Text += "0";
                allAnswerBox.Text += "0";
            }
        }

        private void DoubleZeroBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text != "")
            {
                input += "00";
                answerBox.Text += "00";
                allAnswerBox.Text += "00";
            }
            else
            {
                input += "0";
                answerBox.Text += "0";
                allAnswerBox.Text += "0";
            }
        }

        private void DotBtn_Click(object sender, EventArgs e)
        {
            if (answerBox.Text == "0")
            {
                input = "0.";
                answerBox.Text = "0.";
                allAnswerBox.Text = "0.";
            }
            else
            {
                input += ".";
                answerBox.Text += ".";
                allAnswerBox.Text += ".";
            }
        }

        private void SolutionBtn_Click(object sender, EventArgs e)
        {
            try
            {
                allAnswerBox.Text = "";
                number2 = answerBox.Text;
                answerBox.Text = "0";
                if (oparator == "+")
                {
                    if (input == "")
                    {
                        var result = float.Parse(allAnswerBox.Text) + float.Parse(answerBox.Text);
                        answerBox.Text = "";
                        allAnswerBox.Text += result.ToString();
                    }
                    else
                    {
                        var result = float.Parse(number1) + float.Parse(number2);
                        allAnswerBox.Text += result.ToString();
                    }
                }
                else if (oparator == "-")
                {
                    if (input == "")
                    {
                        var result = float.Parse(allAnswerBox.Text) - float.Parse(answerBox.Text);
                        answerBox.Text = "";
                        allAnswerBox.Text += result.ToString();
                    }
                    else
                    {
                        var result = float.Parse(number1) - float.Parse(number2);
                        allAnswerBox.Text += result.ToString();
                    }
                }
                else if (oparator == "x")
                {
                    if (input == "")
                    {
                        var result = float.Parse(allAnswerBox.Text) * float.Parse(answerBox.Text);
                        answerBox.Text = "";
                        allAnswerBox.Text += result.ToString();
                    }
                    else
                    {
                        var result = float.Parse(number1) * float.Parse(number2);
                        allAnswerBox.Text += result.ToString();
                    }
                }
                else if (oparator == "/")
                {
                    if (input == "")
                    {
                        var result = float.Parse(allAnswerBox.Text) / float.Parse(answerBox.Text);
                        answerBox.Text = "";
                        allAnswerBox.Text += result.ToString();
                    }
                    else
                    {
                        var result = float.Parse(number1) / float.Parse(number2);
                        allAnswerBox.Text += result.ToString();
                    }
                }
                else if (oparator == "%")
                {
                    if (input == "")
                    {
                        var result = float.Parse(allAnswerBox.Text) % float.Parse(answerBox.Text);
                        answerBox.Text = "";
                        allAnswerBox.Text += result.ToString();
                    }
                    else
                    {
                        var result = float.Parse(number1) % float.Parse(number2);
                        allAnswerBox.Text += result.ToString();
                    }
                }
                input = "";
                oparator = "";
            }catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (input != "")
            {
                input = input.Substring(0, input.Length - 1);
                answerBox.Text = input;
                allAnswerBox.Text = allAnswerBox.Text.Substring(0, allAnswerBox.Text.Length - 1);
            }
        }
    }
}
