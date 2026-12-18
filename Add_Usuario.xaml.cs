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
    /// Lógica de interacción para Add_Usuario.xaml
    /// </summary>
    public partial class Add_Usuario : Window
    {
        private DatabaseManager db = new DatabaseManager();

        public Add_Usuario()
        {
            InitializeComponent();
            Loaded += (s, e) => Animaciones.AnimarEntrada(this);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password.Trim();
            string nombre = txtNombre.Text.Trim();

            if (usuario == "" || password == "" || nombre == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            bool creado = db.InsertUser(usuario, password, nombre);

            if (creado)
            {
                MessageBox.Show("Usuario agregado correctamente");
                txtNombre.Clear();
                txtPassword.Clear();
                txtUsuario.Clear();
            }
            else
            {
                MessageBox.Show("Error al agregar usuario");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Ingresar log=new Ingresar();
            Animaciones.Transicion(this, log);
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
           
        }
    }
}
