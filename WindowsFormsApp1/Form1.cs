using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form : System.Windows.Forms.Form
    {

        public int point = 0;
        public int xd = 1;
        public int upgrade =20 ;
        public int lol = 0;


        public Form()
        {
            InitializeComponent();
        }

        private void Кликай_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            point = point+xd;
            label1.Text = $"Point:{point}$";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (point > upgrade - 1)
            {
                point = point - upgrade;
                label1.Text = $"Поинты: {point}$";
                lol++;
                label2.Text = $"Прокачка: {lol}$";
                upgrade = upgrade * 2;
                label3.Text = $"Стоимость прокачки: {upgrade}";
                xd++;
                label4.Text = $"Кол-во за каждый клик: {xd}$";
            }
            else
                MessageBox.Show("У вас недостаточно поинтов", "Ошибка");

        }
    }
}
