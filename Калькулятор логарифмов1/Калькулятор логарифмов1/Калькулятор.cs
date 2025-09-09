using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;

namespace Калькулятор_логарифмов
{
    public partial class Калькулятор: Form
    {
        private readonly TextBox logBase = new TextBox();
        private readonly Label answer = new Label();

        public Калькулятор()
        {
            InitializeComponent();
        }

        private void buttonLog_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "log ";
        }

        private void textBoxExample_TextChanged(object sender, EventArgs e)
        {
            logBase.Font = new Font("Arial", 12);
            logBase.Location = new Point(70, 100);
            logBase.Width = 30;
            if (textBoxExample.Text.Contains("log"))
            {
                Controls.Add(logBase);
            }
            else
            {
                Controls.Remove(logBase);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "0";
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += " = ";
        }

        private void buttonLg_Click_1(object sender, EventArgs e)
        {
            textBoxExample.Text += "lg ";
        }

        private void buttonLn_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "ln ";
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            string example = textBoxExample.Text.Split()[0];
            example += ' ' + textBoxExample.Text.Split(' ')[1];
            if (textBoxExample.Text.Split()[0] == "log")
            {
                example += ' ' + logBase.Text;
            }
            for (int i = 2; i < textBoxExample.Text.Split().Length; i++)
            {
                example += ' ' + textBoxExample.Text.Split()[i];
            }
            answer.Font = new Font("Arial", 22);
            answer.Size = new Size(230, 300);
            answer.Location = new Point(350, 50);
            answer.Text = "Решение: \n" + Log.Algorithm(example);
            Controls.Add(answer);
        }

        private void buttonX_Click(object sender, EventArgs e)
        {
            textBoxExample.Text += "x";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Controls.Remove(logBase);
            Controls.Remove(answer);
            textBoxExample.Text = "";
        }
    }
}
public class Log
    {
        public static double CountLog(string strExample)
        {
            string[] example = strExample.Split();
            if (example[0] == "log")
            {
                return Math.Log(Convert.ToDouble(example[1]), Convert.ToInt32(example[2]));
            }
            if (example[0] == "lg")
            {
                return Math.Log10(Convert.ToDouble(example[1]));
            }
            if (example[0] == "ln")
            {
                return Math.Log(Convert.ToDouble(example[1]));
            }
            return -1;
        }
        public static double SolveEquation(string strEquation)
        {
            string[] equation = strEquation.Split();
            if (equation[0] == "log")
            {
                if (equation[1] == "x")
                {
                    return Math.Pow(Convert.ToDouble(equation[2]), Convert.ToDouble(equation[4]));
                }
                if (equation[2] == "x")
                {
                    return Math.Pow(Convert.ToDouble(equation[1]), Convert.ToDouble(1 / Convert.ToDouble(equation[4])));
                }
                if (equation[4] == "x")
                {
                    return CountLog(strEquation);
                }
            }
            if (equation[0] == "lg")
            {
                if (equation[1] == "x")
                {
                    return Math.Pow(10, Convert.ToDouble(equation[3]));
                }

                if (equation[3] == "x")
                {
                    return CountLog(strEquation);
                }
            }
            if (equation[0] == "ln")
            {
                if (equation[1] == "x")
                {
                    return Math.Pow(Math.E, Convert.ToDouble(equation[3]));
                }

                if (equation[3] == "x")
                {
                    return CountLog(strEquation);
                }
            }
            return -1;
        }
        public static string Algorithm(string task)
        {
            string res = "";
            string[] taskList = task.Split();
            try
            {
                if (!task.Contains('='))
                {
                    if (taskList[0] == "log")
                    {
                        res += taskList[2] + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                        if (Convert.ToDouble(taskList[2]) == 1 || Convert.ToInt32(taskList[2]) <= 0)
                        {
                            return "Основание логарифма не может быть меньше или равно нулю или равно 1";
                        }
                    }
                    if (taskList[0] == "lg")
                    {
                        res += "10" + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                    }
                    if (taskList[0] == "ln")
                    {
                        res += "2.71" + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                    }
                }
                if (task.Contains('='))
                {
                    if (taskList[0] == "log")
                    {

                        if (taskList[1] == "x")
                        {
                            res += "x = " + taskList[2] + " ^ " + taskList[4] + '\n' + "x = " + SolveEquation(task).ToString("F2");
                        }
                        if (taskList[2] == "x")
                        {
                            res += "x ^ " + taskList[4] + " = " + taskList[1] + '\n' + "x = " + taskList[1] + " ^ (1 / " + taskList[4] + ")" + 
                                '\n' + "x = " + SolveEquation(task).ToString("F2");
                        }
                        if (taskList[4] == "x")
                        {
                            res += taskList[2] + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                        }
                    }
                    if (taskList[0] == "lg")
                    {
                        if (taskList[1] == "x")
                        {
                            res += "x = " + "10" + " ^ " + taskList[3] + '\n' + "x = " + SolveEquation(task).ToString("F2");
                        }
                        if (taskList[3] == "x")
                        {
                            res += "10" + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                        }
                    }
                    if (taskList[0] == "ln")
                    {
                        if (taskList[1] == "x")
                        {
                            res += "x = " + "2.71" + " ^ " + taskList[3] + '\n' + "x = " + SolveEquation(task).ToString("F2");
                        }
                        if (taskList[3] == "x")
                        {
                            res += "2.71" + " ^ " + "x" + " = " + taskList[1] + '\n' + "x = " + CountLog(task).ToString("F2");
                        }
                    }
                }
                return res;
            }
            catch
            {
                return "Введено некорректное выражение";
            }
        }
}