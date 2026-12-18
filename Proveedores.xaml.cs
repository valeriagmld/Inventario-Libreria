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
    /// Lógica de interacción para Proveedores.xaml
    /// </summary>
    public partial class Proveedores : Window
    {
        private DatabaseManager db = new DatabaseManager();

        public Proveedores()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);

            if (!Sesion.Activa)
            {
                MessageBox.Show("Debes iniciar sesión");
                this.Close();
                return;
            }
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string empresa = txtEmpresa.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            bool guardado = db.InsertProveedor(nombre, empresa, telefono, correo);

            if (guardado)
            {
                MessageBox.Show("Proveedor registrado correctamente");
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al guardar proveedor");
            }

        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtEmpresa.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }
    }
}
