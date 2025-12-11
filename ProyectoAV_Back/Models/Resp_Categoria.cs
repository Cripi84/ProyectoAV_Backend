using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Resp_Categoria
    {
        public int CodigoError { get; set; }
        public string Mensaje { get; set; }
        public List<Categoria> Categorias { get; set; }

    }
}