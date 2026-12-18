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
    /// Lógica de interacción para Detalle_Compra.xaml
    /// </summary>
    public partial class Detalle_Compra : Window
    {
        private DatabaseManager db = new DatabaseManager();
        private int idCompra;
        public Detalle_Compra(int id)
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            idCompra = id;
            Cargar();
        }
        private void Cargar()
        {
            dgDetalle.ItemsSource = db.GetDetalleCompra(idCompra);
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Historial_Compras r = new Historial_Compras();
            Animaciones.Transicion(this, r);
        }
    }
}
