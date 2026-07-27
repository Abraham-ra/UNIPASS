using System.ComponentModel.DataAnnotations;

namespace UNIPASS.Models
{
    public class Usuario
    {
        public int ID_USUARIO { get; set; }

        public string Matricula { get; set; }

        public string Nombre { get; set; }

        public string Password { get; set; }

        public string Rol { get; set; }
        public int? ID_GRUPO { get; set; }
    }
}