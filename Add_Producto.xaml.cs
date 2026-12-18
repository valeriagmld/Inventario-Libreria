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
    /// Lógica de interacción para Add_Producto.xaml
    /// </summary>
    public partial class Add_Producto : Window
    {
        private DatabaseManager db = new DatabaseManager();

        public Add_Producto()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string precio = txtPrecio.Text.Trim();
            string stock = txtStock.Text.Trim();

            if (codigo == "" || nombre == "" || precio == "" || stock == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            if (!decimal.TryParse(precio, out decimal precioDecimal))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(stock, out int stockInt))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            bool ok = db.InsertLibro(codigo, nombre, precioDecimal, stockInt);

            if (ok)
            {
                MessageBox.Show("Producto agregado correctamente");
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al guardar");
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Inventario r = new Inventario();
            Animaciones.Transicion(this, r);
        }
        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }
    }
}
