using System;
using System.Collections.Generic;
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

namespace Sistema_Inventario
{
    /// <summary>
    /// Lógica de interacción para Inventario.xaml
    /// </summary>
    public partial class Inventario : Window
    {
        private DatabaseManager db = new DatabaseManager();
        private List<LibroView> lista = new List<LibroView>();

        public Inventario()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            CargarInventario();

            if (!Sesion.Activa)
            {
                MessageBox.Show("Debes iniciar sesión");
                this.Close();
                return;
            }
        }

        private void CargarInventario()
        { 
            lista = db.GetLibros();
            dgInventario.ItemsSource = lista;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Add_Producto añadir_producto=new Add_Producto();
            Animaciones.Transicion(this, añadir_producto);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
          
            MainWindow inicio=new MainWindow();
            Animaciones.Transicion(this, inicio);
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                CargarInventario();
                return;
            }
            var filtrado = lista
                .Where(x => x.Nombre.ToLower().Contains(texto.ToLower())
                         || x.Codigo.Contains(texto))
                .ToList();

            dgInventario.ItemsSource = filtrado;
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
           
        }

        private void dgInventario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgInventario.SelectedItem == null) return;
            LibroView libro = (LibroView)dgInventario.SelectedItem;

            lblNombre.Text = $"Nombre: {libro.Nombre}";
            lblCodigo.Text = $"Código: {libro.Codigo}";
            lblStock.Text = $"Cantidad: {libro.Stock}";
            lblPrecio.Text = $"Precio: ${libro.Precio}";
        }
    }
}
