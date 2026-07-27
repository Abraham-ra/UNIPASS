using System;
using System.Collections.Generic;

namespace UNIPASS.Models
{
    public class AsistenciaRegistrarViewModel
    {
        public int ID_MATERIA { get; set; }
        public int ID_GRUPO { get; set; }
        public string NombreMateria { get; set; } = "";
        public string NombreGrupo { get; set; } = "";
        public DateTime Fecha { get; set; } = DateTime.Today;
        public List<Usuario> Alumnos { get; set; } = new();
        public List<int> AlumnosPresentes { get; set; } = new();
    }
}