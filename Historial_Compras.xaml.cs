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
    /// Lógica de interacción para Historial_Compras.xaml
    /// </summary>
    public partial class Historial_Compras : Window
    {
        private DatabaseManager db = new DatabaseManager();
        public Historial_Compras()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            Cargar();
        }
        private void Cargar()
        {
            dgCompras.ItemsSource = null;
            try
            {
                dgCompras.ItemsSource = db.GetCompras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            lblTot2.Content = "Total Compras: $" + db.ComprasTotales().ToString("0.00");
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow r= new MainWindow();
            Animaciones.Transicion(this, r);
        }

        private void BtnDetalle_Click(object sender, RoutedEventArgs e)
        {
            if (dgCompras.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una compra");
                return;
            }

            CompraView compra = (CompraView)dgCompras.SelectedItem;
            Detalle_Compra detalle = new Detalle_Compra(compra.Id);
            Animaciones.Transicion(this, detalle);
        }
    }
}
