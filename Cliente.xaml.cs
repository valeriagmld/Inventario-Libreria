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
    /// Lógica de interacción para Cliente.xaml
    /// </summary>
    public partial class Cliente : Window
    {
        private DatabaseManager db = new DatabaseManager();
        

        public Cliente(Window anterior)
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

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            bool ok = db.InsertCliente(nombre, telefono, correo);

            if (ok)
            {
                MessageBox.Show("Cliente registrado correctamente");
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al guardar cliente");
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow r=new MainWindow();
            Animaciones.Transicion(this, r);
            
        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }
    }
}
