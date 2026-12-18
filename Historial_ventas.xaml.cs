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
    /// Lógica de interacción para Historial_ventas.xaml
    /// </summary>
    public partial class Historial_ventas : Window
    {
        private DatabaseManager db = new DatabaseManager();

        public Historial_ventas()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            CargarVentas();
            

            if (!Sesion.Activa)
            {
                MessageBox.Show("Debes iniciar sesión");
                this.Close();
                return;
            }
        }
        private void CargarVentas()
        {
            List<VentaView> lista = db.GetVentas();
            dgVentas.ItemsSource = lista;
            lblTot.Content ="Total Ventas: $" + db.VentasTotales().ToString("0.00");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (dgVentas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una venta");
                return;
            }

            VentaView venta = (VentaView)dgVentas.SelectedItem;
            Detalle_Venta detalle = new Detalle_Venta(venta.IdVenta);
            Animaciones.Transicion(this, detalle);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
        }
    }
}
