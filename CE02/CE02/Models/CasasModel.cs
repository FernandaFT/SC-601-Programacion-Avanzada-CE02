using System;
using System.ComponentModel.DataAnnotations;

namespace CE02.Models
{
    public class CasasModel
    {
        [Required(ErrorMessage = "Debe seleccionar una casa")]
        public long IdCasa { get; set; }


    public string DescripcionCasa { get; set; }

        public decimal PrecioCasa { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string UsuarioAlquiler { get; set; }

        public string Estado { get; set; }

        public string FechaAlquiler { get; set; }
    }


}
