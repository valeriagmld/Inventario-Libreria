using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Data.SqlClient;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Collections.Specialized.BitVector32;

namespace Sistema_Inventario
{
    /// <summary>
    /// Lógica de interacción para Ingresar.xaml
    /// </summary>
    public partial class Ingresar : Window
    {
        private DatabaseManager databaseManager;

        public Ingresar()
        {
            InitializeComponent();     
           Loaded += (s, e) => Animaciones.AnimarEntrada(this);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            string password = txtPassword.Password.Trim();

            databaseManager = new DatabaseManager();

            bool isValid = databaseManager.ValidateUser(username, password);

            if (isValid)
            {
                int userId = databaseManager.GetUserId(username);

                if (userId > 0)
                {
                   
                    // Guardar sesión
                    Sesion.UsuarioId = userId;
                    Sesion.Username = username;
                    Sesion.Activa = true;

                    MessageBox.Show("Login exitoso");
                    MainWindow main = new MainWindow();
                    Animaciones.Transicion(this, main);
                }
                else
                {
                    MessageBox.Show("No se pudo obtener el ID del usuario");
                }
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }
        }


        private void btnadduser_Click_1(object sender, RoutedEventArgs e)
        {
            Add_Usuario agregar=new Add_Usuario();
            Animaciones.Transicion(this, agregar);
        }

        private void btncancelar_Click_1(object sender, RoutedEventArgs e)
        {
            Animaciones.AnimarSalida(this);
        }
    }
}
