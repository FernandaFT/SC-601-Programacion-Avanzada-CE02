using System;
using System.Web;

namespace CE02.Models
{
    public class CasasModel
    {
        public long IdCasa { get; set; }
        public string DescripcionCasa { get; set; }
        public decimal PrecioCasa { get; set; }
        public string UsuarioAlquiler { get; set; }
        public string Estado { get; set; }
        public string FechaAlquiler { get; set; }

    }
}
