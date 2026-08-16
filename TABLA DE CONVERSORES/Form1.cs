using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TABLA_DE_CONVERSORES
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // TIPOS DE CONVERSORES
            comboBox1.Items.Add("DIVISAS");
            comboBox1.Items.Add("LONGITUD");
            comboBox1.Items.Add("MASA");
            comboBox1.Items.Add("ALMACENAMIENTO");
            comboBox1.Items.Add("TIEMPO");
            comboBox1.Items.Add("VOLUMEN");
            comboBox1.Items.Add("AREAS");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        // BOTÓN LIMPIAR
        private void button2_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;

            comboBox2.Items.Clear();
            comboBox3.Items.Clear();
            comboBox4.Items.Clear();
        }

        // SELECCIONAR TIPO DE CONVERSOR
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox3.Items.Clear();
            comboBox4.Items.Clear();

            string tipo = comboBox1.Text;

            if (tipo == "DIVISAS")
            {
                comboBox3.Items.Add("DOLAR");
                comboBox3.Items.Add("EURO");

                comboBox4.Items.Add("DOLAR");
                comboBox4.Items.Add("EURO");
            }
            else if (tipo == "LONGITUD")
            {
                comboBox3.Items.Add("METRO");
                comboBox3.Items.Add("KILOMETRO");
                comboBox3.Items.Add("CENTIMETRO");
                comboBox3.Items.Add("MILIMETRO");

                comboBox4.Items.Add("METRO");
                comboBox4.Items.Add("KILOMETRO");
                comboBox4.Items.Add("CENTIMETRO");
                comboBox4.Items.Add("MILIMETRO");
            }
            else if (tipo == "MASA")
            {
                comboBox3.Items.Add("KILOGRAMO");
                comboBox3.Items.Add("GRAMO");
                comboBox3.Items.Add("LIBRA");
                comboBox3.Items.Add("TONELADA");

                comboBox4.Items.Add("KILOGRAMO");
                comboBox4.Items.Add("GRAMO");
                comboBox4.Items.Add("LIBRA");
                comboBox4.Items.Add("TONELADA");
            }
            else if (tipo == "ALMACENAMIENTO")
            {
                comboBox3.Items.Add("BYTE");
                comboBox3.Items.Add("KB");
                comboBox3.Items.Add("MB");
                comboBox3.Items.Add("GB");
                comboBox3.Items.Add("TB");

                comboBox4.Items.Add("BYTE");
                comboBox4.Items.Add("KB");
                comboBox4.Items.Add("MB");
                comboBox4.Items.Add("GB");
                comboBox4.Items.Add("TB");
            }
            else if (tipo == "TIEMPO")
            {
                comboBox3.Items.Add("SEGUNDO");
                comboBox3.Items.Add("MINUTO");
                comboBox3.Items.Add("HORA");
                comboBox3.Items.Add("DIA");

                comboBox4.Items.Add("SEGUNDO");
                comboBox4.Items.Add("MINUTO");
                comboBox4.Items.Add("HORA");
                comboBox4.Items.Add("DIA");
            }
            else if (tipo == "VOLUMEN")
            {
                comboBox3.Items.Add("LITRO");
                comboBox3.Items.Add("MILILITRO");
                comboBox3.Items.Add("GALON");

                comboBox4.Items.Add("LITRO");
                comboBox4.Items.Add("MILILITRO");
                comboBox4.Items.Add("GALON");
            }
            else if (tipo == "AREAS")
            {
                comboBox3.Items.Add("METRO CUADRADO");
                comboBox3.Items.Add("KILOMETRO CUADRADO");
                comboBox3.Items.Add("CENTIMETRO CUADRADO");
                comboBox3.Items.Add("HECTAREA");

                comboBox4.Items.Add("METRO CUADRADO");
                comboBox4.Items.Add("KILOMETRO CUADRADO");
                comboBox4.Items.Add("CENTIMETRO CUADRADO");
                comboBox4.Items.Add("HECTAREA");
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // BOTÓN CONVERTIR
        private void button1_Click(object sender, EventArgs e)
        {
            double cantidad;

            if (!double.TryParse(comboBox2.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }

            if (comboBox3.SelectedIndex == -1 ||
                comboBox4.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la unidad inicial y final.");
                return;
            }

            string tipo = comboBox1.Text;
            string inicial = comboBox3.Text;
            string final = comboBox4.Text;

            double resultado = 0;

            // DIVISAS
            if (tipo == "DIVISAS")
            {
                if (inicial == final)
                    resultado = cantidad;
                else if (inicial == "DOLAR" && final == "EURO")
                    resultado = cantidad * 0.92;
                else if (inicial == "EURO" && final == "DOLAR")
                    resultado = cantidad * 1.09;
            }

            // LONGITUD
            else if (tipo == "LONGITUD")
            {
                double metros = 0;

                if (inicial == "METRO")
                    metros = cantidad;
                else if (inicial == "KILOMETRO")
                    metros = cantidad * 1000;
                else if (inicial == "CENTIMETRO")
                    metros = cantidad / 100;
                else if (inicial == "MILIMETRO")
                    metros = cantidad / 1000;

                if (final == "METRO")
                    resultado = metros;
                else if (final == "KILOMETRO")
                    resultado = metros / 1000;
                else if (final == "CENTIMETRO")
                    resultado = metros * 100;
                else if (final == "MILIMETRO")
                    resultado = metros * 1000;
            }

            // MASA
            else if (tipo == "MASA")
            {
                double gramos = 0;

                if (inicial == "KILOGRAMO")
                    gramos = cantidad * 1000;
                else if (inicial == "GRAMO")
                    gramos = cantidad;
                else if (inicial == "LIBRA")
                    gramos = cantidad * 453.592;
                else if (inicial == "TONELADA")
                    gramos = cantidad * 1000000;

                if (final == "KILOGRAMO")
                    resultado = gramos / 1000;
                else if (final == "GRAMO")
                    resultado = gramos;
                else if (final == "LIBRA")
                    resultado = gramos / 453.592;
                else if (final == "TONELADA")
                    resultado = gramos / 1000000;
            }

            // ALMACENAMIENTO
            else if (tipo == "ALMACENAMIENTO")
            {
                double bytes = 0;

                if (inicial == "BYTE")
                    bytes = cantidad;
                else if (inicial == "KB")
                    bytes = cantidad * 1024;
                else if (inicial == "MB")
                    bytes = cantidad * 1024 * 1024;
                else if (inicial == "GB")
                    bytes = cantidad * 1024 * 1024 * 1024;
                else if (inicial == "TB")
                    bytes = cantidad * 1024 * 1024 * 1024 * 1024;

                if (final == "BYTE")
                    resultado = bytes;
                else if (final == "KB")
                    resultado = bytes / 1024;
                else if (final == "MB")
                    resultado = bytes / (1024 * 1024);
                else if (final == "GB")
                    resultado = bytes / (1024 * 1024 * 1024);
                else if (final == "TB")
                    resultado = bytes / (1024 * 1024 * 1024 * 1024);
            }

            // TIEMPO
            else if (tipo == "TIEMPO")
            {
                double segundos = 0;

                if (inicial == "SEGUNDO")
                    segundos = cantidad;
                else if (inicial == "MINUTO")
                    segundos = cantidad * 60;
                else if (inicial == "HORA")
                    segundos = cantidad * 3600;
                else if (inicial == "DIA")
                    segundos = cantidad * 86400;

                if (final == "SEGUNDO")
                    resultado = segundos;
                else if (final == "MINUTO")
                    resultado = segundos / 60;
                else if (final == "HORA")
                    resultado = segundos / 3600;
                else if (final == "DIA")
                    resultado = segundos / 86400;
            }

            // VOLUMEN
            else if (tipo == "VOLUMEN")
            {
                double litros = 0;

                if (inicial == "LITRO")
                    litros = cantidad;
                else if (inicial == "MILILITRO")
                    litros = cantidad / 1000;
                else if (inicial == "GALON")
                    litros = cantidad * 3.78541;

                if (final == "LITRO")
                    resultado = litros;
                else if (final == "MILILITRO")
                    resultado = litros * 1000;
                else if (final == "GALON")
                    resultado = litros / 3.78541;
            }

            // AREAS
            else if (tipo == "AREAS")
            {
                double metrosCuadrados = 0;

                if (inicial == "METRO CUADRADO")
                    metrosCuadrados = cantidad;
                else if (inicial == "KILOMETRO CUADRADO")
                    metrosCuadrados = cantidad * 1000000;
                else if (inicial == "CENTIMETRO CUADRADO")
                    metrosCuadrados = cantidad / 10000;
                else if (inicial == "HECTAREA")
                    metrosCuadrados = cantidad * 10000;

                if (final == "METRO CUADRADO")
                    resultado = metrosCuadrados;
                else if (final == "KILOMETRO CUADRADO")
                    resultado = metrosCuadrados / 1000000;
                else if (final == "CENTIMETRO CUADRADO")
                    resultado = metrosCuadrados * 10000;
                else if (final == "HECTAREA")
                    resultado = metrosCuadrados / 10000;
            }

            MessageBox.Show(
                "Resultado: " + resultado.ToString("F2"),
                "CONVERSIÓN",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // BOTÓN SALIR
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}