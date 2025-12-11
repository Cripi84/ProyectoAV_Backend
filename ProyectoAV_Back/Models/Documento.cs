using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Documento
    {
        public int ID_Documento { get; set; }
        public string Foto { get; set; }
        public string Titulo { get; set; }
        public int ID_Categoria { get; set; }
        public string Sinopsis { get; set; }
        public string RutaFisica { get; set; }
        public string FechaPublicacion { get; set; }
        public int UsuarioSubida { get; set; }
        public string FechaSubida { get; set; }

    }
}