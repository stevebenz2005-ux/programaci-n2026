using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CONSUMO_DE_AGUA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Solo se puede escribir en metros consumidos
            textBox1.ReadOnly = false;

            // El valor a pagar lo calcula el programa
            textBox2.ReadOnly = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        // BOTÓN CALCULAR
        private void button1_Click(object sender, EventArgs e)
        {
            double metros;

            if (!double.TryParse(textBox1.Text, out metros))
            {
                MessageBox.Show("Ingrese una cantidad válida de metros.");
                textBox1.Focus();
                return;
            }

            if (metros < 0)
            {
                MessageBox.Show("Los metros no pueden ser negativos.");
                return;
            }

            double pago = 0;

            // TARIFAS
            if (metros <= 10)
            {
                pago = metros * 0.50;
            }
            else if (metros <= 20)
            {
                pago = (10 * 0.50) + ((metros - 10) * 0.75);
            }
            else if (metros <= 30)
            {
                pago = (10 * 0.50) +
                       (10 * 0.75) +
                       ((metros - 20) * 1.00);
            }
            else
            {
                pago = (10 * 0.50) +
                       (10 * 0.75) +
                       (10 * 1.00) +
                       ((metros - 30) * 1.50);
            }

            textBox2.Text = "$" + pago.ToString("F2");
        }

        // BOTÓN LIMPIAR
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

            textBox1.Focus();
        }

        // BOTÓN SALIR
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}