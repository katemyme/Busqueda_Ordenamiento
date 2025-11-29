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
    public partial class FrmMergeSort : Form
    {
        List<long> numeros = new List<long>();
        public FrmMergeSort()
        {
            InitializeComponent();
        }

        private void FrmMergeSort_Load(object sender, EventArgs e)
        {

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

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0)
            {
                MessageBox.Show("Primero genere los números.");
                return;
            }

            btnOrdenar.Enabled = false;
            Stopwatch sw = new Stopwatch();
            lbTimeIniSorted.Text = "Tiempo de inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();
            List<long> Merge(List<long> izquierda, List<long> derecha)
            {
                List<long> resultado = new List<long>();
                int i = 0, j = 0;

                while (i < izquierda.Count && j < derecha.Count)
                {
                    if (izquierda[i] <= derecha[j])
                        resultado.Add(izquierda[i++]);
                    else
                        resultado.Add(derecha[j++]);
                }

                while (i < izquierda.Count)
                    resultado.Add(izquierda[i++]);

                while (j < derecha.Count)
                    resultado.Add(derecha[j++]);

                return resultado;
            }
            List<long> MergeSort(List<long> lista)
            {
                if (lista.Count <= 1)
                    return lista;

                int medio = lista.Count / 2;
                List<long> izquierda = MergeSort(lista.GetRange(0, medio));
                List<long> derecha = MergeSort(lista.GetRange(medio, lista.Count - medio));

                return Merge(izquierda, derecha);
            }
            List<long> ordenados = MergeSort(numeros);
            sw.Stop();
            lbTimeEndSorted.Text = "Tiempo de fin: " + DateTime.Now.ToString("HH:mm:ss");
            lbDurationSorted.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0000 + " segundos";
            lbOrdenada.DataSource = null;
            lbOrdenada.DataSource = ordenados;
            btnOrdenar.Enabled = true;
        }

        private void btnBuscarInterpolada_Click(object sender, EventArgs e)
        {
            if (lbOrdenada.DataSource == null)
            {
                MessageBox.Show("Primero ordene los números.");
                return;
            }
            try
            {
                long objetivo = long.Parse(tbNumBusc.Text);
                List<long> lista = (List<long>)lbOrdenada.DataSource;
                int BuscarInterpolada(List<long> arr, long x)
                {
                    int low = 0, high = arr.Count - 1;
                    while (low <= high && x >= arr[low] && x <= arr[high])
                    {
                        if (low == high)
                        {
                            if (arr[low] == x) return low;
                            return -1;
                        }
                        int pos = low + ((int)((double)(high - low) / (arr[high] - arr[low]) * (x - arr[low])));
                        if (arr[pos] == x)
                            return pos;
                        if (arr[pos] < x)
                            low = pos + 1;
                        else
                            high = pos - 1;
                    }
                    return -1;
                }
                int resultado = BuscarInterpolada(lista, objetivo);
                if (resultado != -1)
                    MessageBox.Show($"Número {objetivo} encontrado en la posición {resultado}.");
                else
                    MessageBox.Show($"Número {objetivo} no encontrado en la lista.");
                btnBuscarInterpolada.Enabled = true;
                lbOrdenada.DataSource = null;
                lbOrdenada.DataSource = lista;
                lbOrdenada.SelectedIndex = resultado;
                lbOrdenada.TopIndex = resultado;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
