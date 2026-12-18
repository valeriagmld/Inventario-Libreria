using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Inventario
{
    public class ProveedorView
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }

        public string NombreCompleto
        {
            get { return $"{Nombre} - {Empresa}"; }
        }
    }
}
