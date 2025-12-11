using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class UserPublic
    {
        public string NombreUsuario { get; set; }
        public string ApellidoUsuario { get; set; }
        public string Alias { get; set; }
        public string Email { get; set; }
        public string Clave { get; set; }

    }
}