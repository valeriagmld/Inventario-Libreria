using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using Microsoft.Data.SqlClient;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sistema_Inventario
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DatabaseManager db = new DatabaseManager();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
            CargarDashboard();
            bloquear();

            if (Sesion.Activa)
            {
                activar();
                lblUsuario.Text = $"Bienvenido: {Sesion.Username}";

                CargarDashboard();
                
            }
        }
        private void CargarDashboard()
        {
            lblLibros.Text = db.TotalLibros().ToString();
            lblClientes.Text = db.TotalClientes().ToString();
            lblProveedores.Text = db.TotalProveedores().ToString();
            lblVentasHoy.Text = "$" + db.VentasHoy().ToString("0.00");
            lblVentasTotal.Text = "$" + db.VentasTotales().ToString("0.00");
            lblComprasTotal.Text = "$" + db.ComprasTotales().ToString("0.00");
            lblStockBajo.Text = db.StockBajo().ToString();

            panelActividad.Children.Clear();

            foreach (var item in db.ActividadReciente())
            {
                panelActividad.Children.Add(new TextBlock
                {
                    Text = "✔ " + item,
                    Margin = new Thickness(0, 5, 0, 5)
                });
            }
        }

        private void bloquear()
        {
            btnInventario.IsEnabled = false;
            btnVentas.IsEnabled = false;
            btnHistorial.IsEnabled = false;
            btnCompras.IsEnabled = false;
            btnProveedores.IsEnabled = false;
            btnClientes.IsEnabled = false;
        }

        private void activar()
        {
            btnInventario.IsEnabled = true;
            btnVentas.IsEnabled = true;
            btnHistorial.IsEnabled = true;
            btnCompras.IsEnabled = true;
            btnProveedores.IsEnabled = true;
            btnClientes.IsEnabled = true;

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Animaciones.AnimarSalida(this);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Ingresar iniciar_sesion=new Ingresar();
            Animaciones.Transicion(this, iniciar_sesion);
            CargarDashboard();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Inventario inv=new Inventario();
            Animaciones.Transicion(this, inv);
            CargarDashboard();
            
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            Tienda v=new Tienda();
            Animaciones.Transicion(this, v);
            CargarDashboard();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            Historial_ventas hv=new Historial_ventas();
            Animaciones.Transicion(this, hv);
            CargarDashboard();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            Compra_Libros cl=new Compra_Libros();
            Animaciones.Transicion(this, cl);
            CargarDashboard(); 
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
           Proveedores_Lista list=new Proveedores_Lista();
            Animaciones.Transicion(this, list);
            CargarDashboard();
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            Cliente_Lista listcl=new Cliente_Lista();
            Animaciones.Transicion(this, listcl);
            CargarDashboard();
        }

        private void btnAgregar_Proveedor(object sender, RoutedEventArgs e)
        {
            Proveedores p = new Proveedores();
            Animaciones.Transicion(this, p);
            CargarDashboard();
       
        }

        private void btnAgregar_Cliente(object sender, RoutedEventArgs e)
        {
            Cliente c = new Cliente(this);
            Animaciones.Transicion(this, c);
            CargarDashboard();         
        }

        private void btnHistorial_Compras(object sender, RoutedEventArgs e)
        {
            Historial_Compras hc = new Historial_Compras();
            Animaciones.Transicion(this, hc);
            CargarDashboard();
        }
    }
}