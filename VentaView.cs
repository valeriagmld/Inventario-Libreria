using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Inventario
{
    public class VentaView
    {
        public int IdVenta { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        public string UserNom
        {
            get { return $"{Usuario} ({Nombre})"; }
        }
    }

}
