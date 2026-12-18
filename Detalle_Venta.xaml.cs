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
    /// Lógica de interacción para Detalle_Venta.xaml
    /// </summary>
    public partial class Detalle_Venta : Window
    {
        private DatabaseManager db = new DatabaseManager();
        private int idVenta;

        public Detalle_Venta(int idVenta)
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            this.idVenta = idVenta;
            CargarDetalle();
        }
        private void CargarDetalle()
        {
            List<DetalleVentaView> lista = db.GetDetalleVenta(idVenta);
            dgDetalle.ItemsSource = lista;
            decimal total = db.GetTotalVenta(idVenta);
            txtTotal.Text = $"Total: ${total:0.00}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Historial_ventas r=new Historial_ventas();
            Animaciones.Transicion(this, r);
        }
    }
}
