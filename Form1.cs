using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace интерфейс_лекция
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMessage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Лучше споем!","Предемет беседы", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxMessage.Clear(); // очистка поля
            //textBoxMessage.ReadOnly = false;
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            string message = textBoxMessage.Text;
            MessageBox.Show(message, "Посмотри, че ты мне пишешь", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0); // Корректное завершение программы
            //Close(); //2 вариант, закрыте текущей формы
        }

        private void считатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnRead_Click(sender, e); //вызов события кнопки btnRead
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e); //вызов события кнопки btnClear
        }

        private void поговоритьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnMessage_Click(sender, e); //вызов события кнопки btnMessage
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnExit_Click(sender, e); //вызов события кнопки btnExit
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout information = new FormAbout();
            information.ShowDialog(); // отображение формы FormAbout
        }

        private void btnClear_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnClear, "Удаляет то, что ты черканул");
        }
    }
}
