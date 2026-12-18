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
    /// Lógica de interacción para Compra_Libros.xaml
    /// </summary>
    public partial class Compra_Libros : Window
    {
        private DatabaseManager db = new DatabaseManager();
        public Compra_Libros()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            CargarProveedores();

            if (!Sesion.Activa)
            {
                MessageBox.Show("Debes iniciar sesión");
                this.Close();
                return;
            }
        }
        private void CargarProveedores()
        {
            List<ProveedorView> lista = db.GetProveedores();
            cbProveedor.ItemsSource = lista;
            cbProveedor.DisplayMemberPath = "NombreCompleto";
            cbProveedor.SelectedValuePath = "Id";
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (cbProveedor.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un proveedor");
                return;
            }

            string libro = txtLibro.Text.Trim();
            string cantidadTxt = txtCantidad.Text.Trim();
            string precioTxt = txtPrecio.Text.Trim();

            if (libro == "" || cantidadTxt == "" || precioTxt == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            if (!int.TryParse(cantidadTxt, out int cantidad))
            {
                MessageBox.Show("Cantidad inválida");
                return;
            }

            if (!decimal.TryParse(precioTxt, out decimal precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            int idProveedor = (int)cbProveedor.SelectedValue;

            bool ok = db.InsertCompra(idProveedor, libro, cantidad, precio);

            if (ok)
            {
                MessageBox.Show("Compra registrada correctamente");
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al guardar compra");
            }
        }

        private void Limpiar()
        {
            txtLibro.Clear();
            txtCantidad.Clear();
            txtPrecio.Clear();
            cbProveedor.SelectedIndex = -1;
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
        }
    }
}
