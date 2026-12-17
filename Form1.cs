using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DodoPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void buttoncalc_Click(object sender, EventArgs e)
        {
            double summaOrder = 0;
            //размер пиццы
            if (sm20.Checked) { summaOrder += 345; }
            if (sm25.Checked) { summaOrder += 515; }
            if (sm30.Checked) { summaOrder += 765; }
            if (sm35.Checked) { summaOrder += 945; }

            //добавки
            if (sauce.Checked) { summaOrder += 75; }
            if (moca.Checked) { summaOrder += 149; }
            if (bacon.Checked) { summaOrder += 119; }
            if (shrimps.Checked) { summaOrder += 299; }

            if (Skidka.Checked) { summaOrder *= 0.8; }

            calc.Text = summaOrder.ToString("N2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double price;
        if (double.TryParse(calc.Text, out price) && price >= 1)
            {
            calc.Text = (price - 1).ToString("N2");
            }
        }
    }
}
