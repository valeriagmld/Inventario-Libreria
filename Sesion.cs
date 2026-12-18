using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Inventario
{
    public static class Sesion
    {
        public static int UsuarioId { get; set; }
        public static string Username { get; set; }

        public static bool Activa { get; set; } = false;
    }
}
