using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlueSystem_1
{
    
    public partial class Form1 : Form
    {
        int[] array = { 0, 50, 50, 0, 0, 0 };
         Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                // Cambia el color del panel al color elegido
                button2.BackColor = colorDialog1.Color;

                // Si quieres obtener valores RGB:
                array[0] = colorDialog1.Color.R / 5;
                array[1] = colorDialog1.Color.G / 5;
                array[2] = colorDialog1.Color.B / 5;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (colorDialog2.ShowDialog() == DialogResult.OK)
            {
                // Cambia el color del panel al color elegido
                button3.BackColor = colorDialog2.Color;

                // Si quieres obtener valores RGB:
                array[3] = colorDialog2.Color.R / 5;
                array[4] = colorDialog2.Color.G / 5;
                array[5] = colorDialog2.Color.B / 5;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] destinos = { "10.10.0.2", "10.10.0.3", "10.10.0.4"};
            int puerto = 4210;

            using (UdpClient cliente = new UdpClient())
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("El campo no puede estar vacío.");
                    return;
                }
                if (!int.TryParse(textBox1.Text, out int numero))
                {
                    MessageBox.Show("Debes ingresar un número válido.");
                    return;
                }
                
                 // entre 1 y 10 (el límite superior es exclusivo)
                Console.WriteLine(numero);

                string mensaje = textBox1.Text + ",";
                for (int i = 0; i < array.Length; i++)
                {
                    if (i != array.Length - 1)
                        mensaje += array[i].ToString() + ",";
                    else
                        mensaje += array[i].ToString() + "\0";
                }

                byte[] datos = Encoding.ASCII.GetBytes(mensaje);

                foreach (string ip in destinos)
                {
                    try
                    {
                        cliente.Send(datos, datos.Length, ip, puerto);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"❌ Error al enviar a {ip}: {ex.Message}",
                    "Error de envío",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    }
                }



            }



        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string[] destinos = { "10.10.0.2", "10.10.0.3", "10.10.0.4" };
            int puerto = 4210;

            using (UdpClient cliente = new UdpClient())
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("El campo no puede estar vacío.");
                    return;
                }
                if (!int.TryParse(textBox1.Text, out int numero))
                {
                    MessageBox.Show("Debes ingresar un número válido.");
                    return;
                }

                // entre 1 y 10 (el límite superior es exclusivo)
                Console.WriteLine(numero);

                string mensaje = rnd.Next(1, 7).ToString() + ",";
                for (int i = 0; i < array.Length; i++)
                {
                    if (i != array.Length - 1)
                        mensaje += rnd.Next(1, 51).ToString() + ",";
                    else
                        mensaje += rnd.Next(1, 51).ToString() + "\0";
                }

                byte[] datos = Encoding.ASCII.GetBytes(mensaje);

                foreach (string ip in destinos)
                {
                    try
                    {
                        cliente.Send(datos, datos.Length, ip, puerto);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"❌ Error al enviar a {ip}: {ex.Message}",
                    "Error de envío",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    }
                }



            }



        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled==true)
                { timer1.Enabled = false;
                button4.BackColor = Color.Red;
                }
            else { timer1.Enabled=true;
                button4.BackColor = Color.Green;
            }
        }
    }
}
