using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Autor
    {
        public int ID_Autor { get; set; }
        public string NombreAutor { get; set; }
        public string ApellidoAutor { get; set; }
        public string Nacionalidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime? FechaDefuncion { get; set; }

    }
}