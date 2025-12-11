using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class Resp_Users
    {
        public int CodigoError { get; set; }
        public string Mensaje { get; set; }
        public List<User> Usuarios { get; set; }

    }
}