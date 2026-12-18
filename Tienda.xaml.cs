using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Sistema_Inventario
{
    /// <summary>
    /// Lógica de interacción para Tienda.xaml
    /// </summary>
    public partial class Tienda : Window
    {
        private int contadorOrden = 1;
        private DatabaseManager db = new DatabaseManager();

        private ObservableCollection<ItemVenta> lista = new ObservableCollection<ItemVenta>();
        private DispatcherTimer timer2;

        public Tienda()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            lblOrden.Text = $"Orden #{contadorOrden.ToString("D6")}";
            dgProductos.ItemsSource = lista;

            if (!Sesion.Activa)
            {
                MessageBox.Show("Debes iniciar sesión");
                this.Close();
                return;
            }
            timer2 = new DispatcherTimer();
            timer2.Interval = TimeSpan.FromSeconds(1);

            timer2.Tick += (s, e) =>
            {
                ActualizarTicket(); 
            };

            timer2.Start();


            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) =>
            {
               lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            timer.Start();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                try
                {
                    string codigo = txtCodigo.Text.Trim();

                    if (codigo == "") return;

                    AgregarProducto(codigo);

                    txtCodigo.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void AgregarProducto(string codigo)
        {
            var libro = db.BuscarLibroPorCodigo(codigo);

            if (libro == null)
            {
                MessageBox.Show("Libro no encontrado");
                return;
            }

            var existente = lista.FirstOrDefault(x => x.IdLibro == libro.Id);

            if (existente != null)
            {
                existente.Cantidad++;
                ActualizarTicket();
              
            }
            else
            {
                lista.Add(new ItemVenta
                {
                    IdLibro = libro.Id,
                    Nombre = libro.Nombre,
                    Cantidad = 1,
                    Precio = libro.Precio,
                   
                });
            }

            dgProductos.Items.Refresh(); 
            CalcularTotal();
            ActualizarTicket();
        }


        private void CalcularTotal()
        {
            decimal subtotal = lista.Sum(x => x.Total);
            decimal iva = subtotal * 0.16m;
            decimal totalFinal = subtotal + iva;

            lblTotal.Text = "Total: $" + totalFinal.ToString("0.00");
            lblt.Text = "Subtotal: $" + subtotal.ToString("0.00");
        }

        private void TxtCodigo_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void ActualizarTicket()
        {
            var cultura = new CultureInfo("en-US");
            txtTicket.Text = "       LIBRERÍA\n";
            txtTicket.Text += DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\n";
            txtTicket.Text += "------------------------------\n";

            foreach (var item in lista)
            {
                string nombreCorto = item.Nombre.Length > 20
                   ? item.Nombre.Substring(0, 20) + "..."
                      : item.Nombre;

                string nombre = (nombreCorto + $" x{item.Cantidad}").PadRight(28);
                string total = item.Total.ToString("0.00", cultura);

                txtTicket.Text += $"{nombre}{("$" + total).PadLeft(10)}\n";
            }

            txtTicket.Text += "------------------------------\n";

            decimal subtotal = lista.Sum(x => x.Total);
            decimal iva = subtotal * 0.16m;
            decimal totalFinal = subtotal + iva;

            txtTicket.Text += $"Subtotal:".PadRight(30) + $"${subtotal.ToString("0.00", cultura)}\n";
            txtTicket.Text += $"IVA (16%):".PadRight(30) + $"${iva.ToString("0.00", cultura)}\n";
            txtTicket.Text += $"TOTAL:".PadRight(30) + $"${totalFinal.ToString("0.00", cultura)}\n";
        }

        private void BtnCobrar_Click(object sender, RoutedEventArgs e)
        {
            if (lista.Count == 0)
            {
                MessageBox.Show("No hay productos");
                return;
            }

            decimal total = lista.Sum(x => x.Total);

            int idVenta = db.CrearVenta(Sesion.UsuarioId, total);

            foreach (var item in lista)
            {
                db.InsertDetalleVenta(idVenta, item.IdLibro, item.Cantidad, item.Precio);
            }

            MessageBox.Show("Venta realizada");
            contadorOrden++;

            lblOrden.Text = $"Orden #{contadorOrden.ToString("D6")}";

            dgProductos.Items.Refresh();
            CalcularTotal();
            lista.Clear();
            ActualizarTicket();

            txtCodigo.Clear();
            txtTicket.Clear();
            lblt.Text = "";
            lblTotal.Text = "";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
        
        }

        private void BtnCliente_Click(object sender, RoutedEventArgs e)
        {
           
        }
    }
}

    

