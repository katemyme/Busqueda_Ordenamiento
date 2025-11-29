using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Busqueda_Ordenamiento.Formularios
{
    public partial class Frmselectionsort : Form
    {
        List<long> numeros = new List<long>();
        public Frmselectionsort()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.Parse(tbCantidad.Text) > 0)
                {
                    btnGenerar.Enabled = false;
                    long num = long.Parse(tbCantidad.Text);
                    Random rdn = new Random();
                    numeros.Clear();
                    Stopwatch sw = new Stopwatch();
                    lblTiempoINIT.Text = "Tiempo de inicio: " + DateTime.Now.ToString("HH:mm:ss");
                    sw.Start();
                    for (int i = 0; i < num; i++)
                    {
                        numeros.Add(rdn.Next(1, 100000));
                    }
                    lbOrdenar.DataSource = null;
                    lbOrdenar.DataSource = numeros;
                    sw.Stop();
                    lblTiempoFINAL.Text = "Tiempo de fin: " + DateTime.Now.ToString("HH:mm:ss");
                    lbDuration.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0000 + " segundos";
                    btnGenerar.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Ingrese una cantidad válida mayor a 0.");
                    tbCantidad.Clear();
                    tbCantidad.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                btnGenerar.Enabled = true;
                tbCantidad.Clear();
                tbCantidad.Focus();
            }
        }



        private void lblTiempoINIT_Click(object sender, EventArgs e)
        {

        }

        private void Frmselectionsort_Load(object sender, EventArgs e)
        {

        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            btnOrdenar.Enabled = false;
            List<long> numerosOrdenados = new List<long>(numeros);
            Stopwatch sw = new Stopwatch();
            lbTimeIniSorted.Text = "Tiempo de inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();
            for (int i = 0; i < numerosOrdenados.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < numerosOrdenados.Count; j++)
                {
                    if (numerosOrdenados[j] < numerosOrdenados[minIndex])
                    {
                        minIndex = j;
                    }
                }
                long temp = numerosOrdenados[i];
                numerosOrdenados[i] = numerosOrdenados[minIndex];
                numerosOrdenados[minIndex] = temp;
            }
            sw.Stop();
            lbTimeEndSorted.Text = "Tiempo de fin: " + DateTime.Now.ToString("HH:mm:ss");
            lbDurationSorted.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0000 + " segundos";
            lbOrdenada.DataSource = null;
            lbOrdenada.DataSource = numerosOrdenados;
            btnOrdenar.Enabled = true;

        }

        private void btnJumpSearch_Click(object sender, EventArgs e)
        {

            try
            {
                btnJumpSearch.Enabled = false;
                long objetivo = long.Parse(tbNumBusc.Text);
                List<long> numerosOrdenados = new List<long>(numeros);

                numerosOrdenados.Sort();
                int n = numerosOrdenados.Count;
                int step = (int)Math.Floor(Math.Sqrt(n));
                int prev = 0;
                while (numerosOrdenados[Math.Min(step, n) - 1] < objetivo)
                {
                    prev = step;
                    step += (int)Math.Floor(Math.Sqrt(n));
                    if (prev >= n)
                    {
                        MessageBox.Show("Número no encontrado.");
                        btnJumpSearch.Enabled = true;
                        return;
                    }
                }
                while (numerosOrdenados[prev] < objetivo)
                {
                    prev++;
                    if (prev == Math.Min(step, n))
                    {
                        MessageBox.Show("Número no encontrado.");
                        btnJumpSearch.Enabled = true;
                        return;
                    }
                }
                if (numerosOrdenados[prev] == objetivo)
                {
                    MessageBox.Show("Número encontrado en el índice: " + prev);
                }
                else
                {
                    MessageBox.Show("Número no encontrado.");
                }
                btnJumpSearch.Enabled = true;
                lbOrdenada.DataSource = null;
                lbOrdenada.DataSource = numerosOrdenados;
                lbOrdenada.SelectedIndex = prev;
                lbOrdenada.TopIndex = prev;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                btnJumpSearch.Enabled = true;
                tbNumBusc.Clear();
                tbNumBusc.Focus();
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}





