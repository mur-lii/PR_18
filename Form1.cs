using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox2, "Введите число.");
        }

        private void textBox3_MouseHover(object sender, EventArgs e)
        {
            toolTip2.SetToolTip(textBox3, "Введите число.");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_MouseHover(object sender, EventArgs e)
        {
            toolTip3.SetToolTip(textBoxResult, "Здесь будет выведен результат.");
        }

        private void btnMath_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    throw new FormatException("Поля x и b должны быть заполнены.");
                }

                double x, y, b;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12;

                x = Convert.ToDouble(textBox2.Text);//конвертирует в нужный тип данных
                b = Convert.ToDouble(textBox3.Text);

                v1 = b - 1;
                v2 = b * x;
                v3 = 1 - v2;
                if (v3 == 0) throw new DivideByZeroException("1 - b * x = 0");

                v4 = Math.Pow(x, 3);//возводим в степень
                v5 = v4 + 1;
                if (v5 == 0) throw new DivideByZeroException("x³ + 1 = 0");

                v6 = v4 - b;
                if (v6 == 0) throw new DivideByZeroException("x³ - b = 0");

                v7 = v1 / v3 / v5 / v6; //результат первой части

                v1 = Math.Pow(x, 2);
                v2 = 17 * b * x;
                v3 = v1 - v2 + 7;
                v4 = Math.Pow(x, b);
                if (double.IsNaN(v4))
                    throw new ArithmeticException("x^b не определён");

                v5 = 2 * v4;
                v6 = v5 + 5;
                if (v6 < 0) throw new ArithmeticException("Подкоренное выражение < 0");

                v8 = Math.Sqrt(v6);//вычисляем корень
                v9 = 3 * v8;
                v10 = v9 - x;
                if (v10 == 0) throw new DivideByZeroException("3*sqrt(...) - x = 0");

                v11 = v3 / v10;
                v12 = Math.Abs(v11);//находим модуль
                if (v12 == 0) throw new ArithmeticException("lg(0) не определён");

                v1 = Math.Log10(v12);//вычисление логарифма
                v2 = v1 * 3;

                y = v7 + v2;
                if (double.IsNaN(y) || double.IsInfinity(y))
                    throw new ArithmeticException("Результат не определён");

                y = Math.Round(y, 3);//округление

                textBoxResult.Text = y.ToString();
            }
            catch (FormatException ex)
            {
                HandleError(ex);
                textBoxResult.Clear();
            }
            catch (DivideByZeroException ex)
            {
                HandleError(ex);
                textBoxResult.Clear();
            }
            catch (ArithmeticException ex)
            {
                HandleError(ex);
                textBoxResult.Clear();
            }
            catch (Exception ex)
            {
                HandleError(ex);
                textBoxResult.Clear();
            }
        }

        private void HandleError(Exception ex)
        {
            MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout information = new FormAbout();
            information.ShowDialog();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
            textBoxResult.Clear();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
        
        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnMath_Click(sender, e);
        }
    }
}
