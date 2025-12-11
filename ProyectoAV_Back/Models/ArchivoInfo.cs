using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class ArchivoInfo
    {
        public string NombreArchivo { get; set; }
        public string Categoria { get; set; }
        public string RutaRelativa { get; set; }
        public long Tamaño { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}