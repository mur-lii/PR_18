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
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChoise_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Add("БРИЛЛИАНТ");
            if (radioButton1.Checked)
                MessageBox.Show("Кнопочка нажата", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //if (checkBox1.Checked && checkBox2.Checked)
            //    MessageBox.Show("Зачем ты сделал два выбора..", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (checkBox1.Checked || checkBox2.Checked)
                MessageBox.Show("Ты сделал свой выбор...", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
