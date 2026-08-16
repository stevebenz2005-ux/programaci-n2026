using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    // BRYAN STEVE BENITEZ BENAVIDES USS036026

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // SOLO textBox1 (SUELDO) SE PUEDE ESCRIBIR
            textBox1.ReadOnly = false;

            // LOS DEMÁS SOLO MUESTRAN RESULTADOS
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            textBox5.ReadOnly = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        // BOTÓN CALCULAR
        private void button1_Click(object sender, EventArgs e)
        {
            double sueldo;

            // Verifica que se haya escrito un número
            if (!double.TryParse(textBox1.Text, out sueldo))
            {
                MessageBox.Show("Ingrese un sueldo válido.");
                textBox1.Focus();
                return;
            }

            // ISSS 3%
            double isss = sueldo * 0.03;

            // AFP 7.25%
            double afp = sueldo * 0.0725;

            // Salario para calcular ISR
            double salarioISR = sueldo - isss - afp;

            double isr = 0;

            // Cálculo del ISR
            if (salarioISR <= 472.00)
            {
                isr = 0;
            }
            else if (salarioISR <= 895.24)
            {
                isr = ((salarioISR - 472.00) * 0.10) + 17.67;
            }
            else if (salarioISR <= 2038.10)
            {
                isr = ((salarioISR - 895.24) * 0.20) + 60.00;
            }
            else
            {
                isr = ((salarioISR - 2038.10) * 0.30) + 288.57;
            }

            // Sueldo neto
            double sueldoNeto = sueldo - isss - afp - isr;

            // Mostrar resultados
            textBox2.Text = isss.ToString("F2");
            textBox3.Text = afp.ToString("F2");
            textBox4.Text = isr.ToString("F2");
            textBox5.Text = sueldoNeto.ToString("F2");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
        }

        // BOTÓN LIMPIAR
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            textBox1.Focus();
        }

        // BOTÓN SALIR
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
