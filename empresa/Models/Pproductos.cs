using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Models
{
    public class produc
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; }
    }
}