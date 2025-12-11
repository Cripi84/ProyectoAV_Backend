using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Resp_Simple
    {
        public int CodigoError { get; set; }  // 1 OK, -1 error
        public string Mensaje { get; set; }

    }
}