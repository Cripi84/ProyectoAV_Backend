using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Resp_Doc
    {
        public int CodigoError { get; set; }
        public string Mensaje { get; set; }
        public List<Documento> Documentos { get; set; }

    }
}