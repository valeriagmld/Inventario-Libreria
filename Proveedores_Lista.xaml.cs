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
    /// Lógica de interacción para Proveedores_Lista.xaml
    /// </summary>
    public partial class Proveedores_Lista : Window
    {
        private DatabaseManager db = new DatabaseManager();
        public Proveedores_Lista()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            Cargar();
        }

        private void Cargar()
        {
            List<Proveedor_Lista> lista = db.GetProveedoresFull();
            dgProveedores.ItemsSource = lista;
        }

        private void BtnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
        }
    }
}
