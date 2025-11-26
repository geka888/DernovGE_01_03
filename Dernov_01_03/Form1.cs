using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dernov_01_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            double price = double.TryParse(txtPrice.Text, out double p) ? p : 0;
            double area = double.TryParse(txtArea.Text, out double a) ? a : 0;
            MobileOperator op = new MobileOperator(name, price, area);
            foreach (var line in op.GetInfo().Split('\n'))
            {
                listBoxOutput.Items.Add(line);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            double price = double.TryParse(txtPrice.Text, out double p) ? p : 0;
            double area = double.TryParse(txtArea.Text, out double a) ? a : 0;
            MobileOperatorPrice opPrice = new MobileOperatorPrice(name, price, area, false);
            
            foreach (var line in opPrice.GetInfo().Split('\n'))
            {
                listBox1.Items.Add(line);
            }
        }
    }
    public class MobileOperator {

        public string Name_operator { get; set; }
        public double Price_minuta { get; set; }
        public double Area { get; set; }

        public MobileOperator(string name_operator, double price_minuta,double area)
        {
            Name_operator = name_operator;
            Price_minuta = price_minuta;
            Area = area;

        }
        public virtual double Quality()
        {
            return 100 * Area / Price_minuta;
        }
        public virtual string GetInfo()
        {
            return $"Оператор {Name_operator} \n" +
                   $"Стоимость минуты: {Price_minuta} \n" +
                   $"Площадь: {Area} \n" +
                   $"Качество: {Quality()}";
        }



        

}
}
