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
    /// Lógica de interacción para Cliente_Lista.xaml
    /// </summary>
    public partial class Cliente_Lista : Window
    {
        private DatabaseManager db = new DatabaseManager();
        public Cliente_Lista()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            Cargar();
        }
        private void Cargar()
        {
            dgClientes.ItemsSource = null;
            dgClientes.ItemsSource = db.GetClientes();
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
