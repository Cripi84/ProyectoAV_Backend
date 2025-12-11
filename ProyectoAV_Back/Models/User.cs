using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoAV_Back.Models
{
    public class User
    {
        public int ID_Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string ApellidoUsuario { get; set; }
        public string Alias { get; set; }
        public string Email { get; set; }
        public int ID_Rol { get; set; }
        public string Rol { get; set; }
        public int ID_Estado { get; set; }
        public string FechaRegistro { get; set; }
        public string Clave { get; set; }
        public string Estado { get; set; }
    }
}