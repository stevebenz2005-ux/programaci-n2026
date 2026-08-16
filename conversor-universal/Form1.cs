using System;
using System.Windows.Forms;

namespace CONVERSOR_UNIVERSAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // CARGAR FORMULARIO
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Monedas");
            comboBox1.Items.Add("Longitud");
            comboBox1.Items.Add("Masa");
            comboBox1.Items.Add("Volumen");
            comboBox1.Items.Add("Almacenamiento");
            comboBox1.Items.Add("Tiempo");
            comboBox1.Items.Add("Área");

            comboBox1.SelectedIndex = 0;

            // El resultado y el valor de conversión no se pueden modificar
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
        }

        // CAMBIAR CATEGORÍA
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox3.Items.Clear();

            switch (comboBox1.Text)
            {
                case "Monedas":
                    comboBox2.Items.Add("Dólar");
                    comboBox2.Items.Add("Euro");
                    comboBox2.Items.Add("Libra");

                    comboBox3.Items.Add("Dólar");
                    comboBox3.Items.Add("Euro");
                    comboBox3.Items.Add("Libra");
                    break;

                case "Longitud":
                    comboBox2.Items.Add("Metro");
                    comboBox2.Items.Add("Kilómetro");
                    comboBox2.Items.Add("Centímetro");
                    comboBox2.Items.Add("Pie");

                    comboBox3.Items.Add("Metro");
                    comboBox3.Items.Add("Kilómetro");
                    comboBox3.Items.Add("Centímetro");
                    comboBox3.Items.Add("Pie");
                    break;

                case "Masa":
                    comboBox2.Items.Add("Kilogramo");
                    comboBox2.Items.Add("Gramo");
                    comboBox2.Items.Add("Libra");

                    comboBox3.Items.Add("Kilogramo");
                    comboBox3.Items.Add("Gramo");
                    comboBox3.Items.Add("Libra");
                    break;

                case "Volumen":
                    comboBox2.Items.Add("Litro");
                    comboBox2.Items.Add("Mililitro");
                    comboBox2.Items.Add("Galón");

                    comboBox3.Items.Add("Litro");
                    comboBox3.Items.Add("Mililitro");
                    comboBox3.Items.Add("Galón");
                    break;

                case "Almacenamiento":
                    comboBox2.Items.Add("Byte");
                    comboBox2.Items.Add("Kilobyte");
                    comboBox2.Items.Add("Megabyte");
                    comboBox2.Items.Add("Gigabyte");

                    comboBox3.Items.Add("Byte");
                    comboBox3.Items.Add("Kilobyte");
                    comboBox3.Items.Add("Megabyte");
                    comboBox3.Items.Add("Gigabyte");
                    break;

                case "Tiempo":
                    comboBox2.Items.Add("Segundo");
                    comboBox2.Items.Add("Minuto");
                    comboBox2.Items.Add("Hora");
                    comboBox2.Items.Add("Día");

                    comboBox3.Items.Add("Segundo");
                    comboBox3.Items.Add("Minuto");
                    comboBox3.Items.Add("Hora");
                    comboBox3.Items.Add("Día");
                    break;

                case "Área":
                    comboBox2.Items.Add("Metro cuadrado");
                    comboBox2.Items.Add("Kilómetro cuadrado");
                    comboBox2.Items.Add("Hectárea");

                    comboBox3.Items.Add("Metro cuadrado");
                    comboBox3.Items.Add("Kilómetro cuadrado");
                    comboBox3.Items.Add("Hectárea");
                    break;
            }

            if (comboBox2.Items.Count > 0)
                comboBox2.SelectedIndex = 0;

            if (comboBox3.Items.Count > 1)
                comboBox3.SelectedIndex = 1;
            else if (comboBox3.Items.Count > 0)
                comboBox3.SelectedIndex = 0;

            textBox2.Clear();
            textBox3.Clear();
        }

        // CAMBIAR ORIGEN
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
        }

        // CAMBIAR DESTINO
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
        }

        // BOTÓN CONVERTIR
        private void button1_Click(object sender, EventArgs e)
        {
            double cantidad;

            // Comprobar cantidad
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(
                    "Ingrese una cantidad.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox1.Focus();
                return;
            }

            if (!double.TryParse(textBox1.Text, out cantidad))
            {
                MessageBox.Show(
                    "Ingrese una cantidad numérica válida.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                textBox1.Focus();
                return;
            }

            if (comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                MessageBox.Show(
                    "Seleccione la unidad de origen y destino.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string origen = comboBox2.Text;
            string destino = comboBox3.Text;

            double resultado = 0;
            double valorConversion = 0;

            // =========================
            // MONEDAS
            // =========================
            if (comboBox1.Text == "Monedas")
            {
                double dolar;

                if (origen == "Dólar")
                    dolar = cantidad;
                else if (origen == "Euro")
                    dolar = cantidad / 0.85;
                else
                    dolar = cantidad / 0.74;

                if (destino == "Dólar")
                {
                    resultado = dolar;
                    valorConversion = 1;
                }
                else if (destino == "Euro")
                {
                    resultado = dolar * 0.85;
                    valorConversion = 0.85;
                }
                else
                {
                    resultado = dolar * 0.74;
                    valorConversion = 0.74;
                }
            }

            // =========================
            // LONGITUD
            // =========================
            else if (comboBox1.Text == "Longitud")
            {
                double metros;

                if (origen == "Metro")
                    metros = cantidad;
                else if (origen == "Kilómetro")
                    metros = cantidad * 1000;
                else if (origen == "Centímetro")
                    metros = cantidad / 100;
                else
                    metros = cantidad * 0.3048;

                if (destino == "Metro")
                {
                    resultado = metros;
                    valorConversion = 1;
                }
                else if (destino == "Kilómetro")
                {
                    resultado = metros / 1000;
                    valorConversion = 0.001;
                }
                else if (destino == "Centímetro")
                {
                    resultado = metros * 100;
                    valorConversion = 100;
                }
                else
                {
                    resultado = metros / 0.3048;
                    valorConversion = 3.28084;
                }
            }

            // =========================
            // MASA
            // =========================
            else if (comboBox1.Text == "Masa")
            {
                double kilogramos;

                if (origen == "Kilogramo")
                    kilogramos = cantidad;
                else if (origen == "Gramo")
                    kilogramos = cantidad / 1000;
                else
                    kilogramos = cantidad * 0.45359237;

                if (destino == "Kilogramo")
                {
                    resultado = kilogramos;
                    valorConversion = 1;
                }
                else if (destino == "Gramo")
                {
                    resultado = kilogramos * 1000;
                    valorConversion = 1000;
                }
                else
                {
                    resultado = kilogramos / 0.45359237;
                    valorConversion = 2.20462;
                }
            }

            // =========================
            // VOLUMEN
            // =========================
            else if (comboBox1.Text == "Volumen")
            {
                double litros;

                if (origen == "Litro")
                    litros = cantidad;
                else if (origen == "Mililitro")
                    litros = cantidad / 1000;
                else
                    litros = cantidad * 3.78541;

                if (destino == "Litro")
                {
                    resultado = litros;
                    valorConversion = 1;
                }
                else if (destino == "Mililitro")
                {
                    resultado = litros * 1000;
                    valorConversion = 1000;
                }
                else
                {
                    resultado = litros / 3.78541;
                    valorConversion = 0.264172;
                }
            }

            // =========================
            // ALMACENAMIENTO
            // =========================
            else if (comboBox1.Text == "Almacenamiento")
            {
                double bytes;

                if (origen == "Byte")
                    bytes = cantidad;
                else if (origen == "Kilobyte")
                    bytes = cantidad * 1024;
                else if (origen == "Megabyte")
                    bytes = cantidad * 1024 * 1024;
                else
                    bytes = cantidad * 1024 * 1024 * 1024;

                if (destino == "Byte")
                {
                    resultado = bytes;
                    valorConversion = 1;
                }
                else if (destino == "Kilobyte")
                {
                    resultado = bytes / 1024;
                    valorConversion = 1.0 / 1024;
                }
                else if (destino == "Megabyte")
                {
                    resultado = bytes / (1024 * 1024);
                    valorConversion = 1.0 / (1024 * 1024);
                }
                else
                {
                    resultado = bytes / (1024 * 1024 * 1024);
                    valorConversion = 1.0 / (1024 * 1024 * 1024);
                }
            }

            // =========================
            // TIEMPO
            // =========================
            else if (comboBox1.Text == "Tiempo")
            {
                double segundos;

                if (origen == "Segundo")
                    segundos = cantidad;
                else if (origen == "Minuto")
                    segundos = cantidad * 60;
                else if (origen == "Hora")
                    segundos = cantidad * 3600;
                else
                    segundos = cantidad * 86400;

                if (destino == "Segundo")
                {
                    resultado = segundos;
                    valorConversion = 1;
                }
                else if (destino == "Minuto")
                {
                    resultado = segundos / 60;
                    valorConversion = 1.0 / 60;
                }
                else if (destino == "Hora")
                {
                    resultado = segundos / 3600;
                    valorConversion = 1.0 / 3600;
                }
                else
                {
                    resultado = segundos / 86400;
                    valorConversion = 1.0 / 86400;
                }
            }

            // =========================
            // ÁREA
            // =========================
            else if (comboBox1.Text == "Área")
            {
                double metrosCuadrados;

                if (origen == "Metro cuadrado")
                    metrosCuadrados = cantidad;
                else if (origen == "Kilómetro cuadrado")
                    metrosCuadrados = cantidad * 1000000;
                else
                    metrosCuadrados = cantidad * 10000;

                if (destino == "Metro cuadrado")
                {
                    resultado = metrosCuadrados;
                    valorConversion = 1;
                }
                else if (destino == "Kilómetro cuadrado")
                {
                    resultado = metrosCuadrados / 1000000;
                    valorConversion = 0.000001;
                }
                else
                {
                    resultado = metrosCuadrados / 10000;
                    valorConversion = 0.0001;
                }
            }

            // MOSTRAR VALOR DE CONVERSIÓN
            textBox2.Text = valorConversion.ToString("0.########");

            // MOSTRAR RESULTADO
            textBox3.Text = resultado.ToString("0.00");
        }

        // BOTÓN LIMPIAR
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            comboBox1.SelectedIndex = 0;

            textBox1.Focus();
        }

        // BOTÓN SALIR
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir del programa?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // RESULTADO
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        // LABEL
        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}