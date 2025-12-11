using ProyectoAV_Back.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace ProyectoAV_Back
{
    /// <summary>
    /// Descripción breve de WS_Users
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    //[System.Web.Script.Services.ScriptService]
    public class WS_Users : System.Web.Services.WebService
    {
        private string ObtenerConexion()
        {
            // nombre de la cadena de conexión en Web.config
            return ConfigurationManager.ConnectionStrings["CnxProyecto"].ConnectionString;
        }

        [WebMethod]
        public Resp_Simple RegistrarPublico(UserPublic request)
        {
            var resp = new Resp_Simple();

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_RegistrarPublico", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NombreUsuario", request.NombreUsuario);
                    cmd.Parameters.AddWithValue("@ApellidoUsuario", request.ApellidoUsuario);
                    cmd.Parameters.AddWithValue("@Alias", request.Alias);
                    cmd.Parameters.AddWithValue("@Email", request.Email);
                    cmd.Parameters.AddWithValue("@Clave", request.Clave);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            resp.CodigoError = Convert.ToInt32(dr["CodigoError"]);
                            resp.Mensaje = dr["Mensaje"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
            }

            return resp;
        }

        [WebMethod]
        public Resp_Login IniciarSesion(string login, string clave)
        {
            var resp = new Resp_Login();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Login", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Clave", clave);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Usuario encontrado - login exitoso
                            resp.CodigoError = 1;
                            resp.Mensaje = "Inicio de sesión exitoso";
                            resp.Usuario = new User
                            {
                                ID_Usuario = Convert.ToInt32(dr["ID_Usuario"]),
                                NombreUsuario = dr["NombreUsuario"].ToString(),
                                ApellidoUsuario = dr["ApellidoUsuario"].ToString(),
                                Alias = dr["Alias"].ToString(),
                                Email = dr["Email"].ToString(),
                                ID_Rol = Convert.ToInt32(dr["ID_Rol"]),
                                ID_Estado = Convert.ToInt32(dr["ID_Estado"])
                            };
                        }
                        else
                        {
                            // No se encontró el usuario - verificar si existe para dar mensaje específico
                            cn.Close();

                            using (SqlCommand cmdVerificar = new SqlCommand(
                                "SELECT COUNT(*) FROM Usuarios WHERE Email = @Login OR Alias = @Login", cn))
                            {
                                cmdVerificar.Parameters.AddWithValue("@Login", login);
                                cn.Open();
                                int existe = (int)cmdVerificar.ExecuteScalar();

                                if (existe > 0)
                                {
                                    resp.CodigoError = -2;
                                    resp.Mensaje = "Contraseña incorrecta";
                                }
                                else
                                {
                                    resp.CodigoError = -1;
                                    resp.Mensaje = "Usuario no encontrado";
                                }
                                resp.Usuario = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error en el servidor: " + ex.Message;
                resp.Usuario = null;
            }
            return resp;
        }

        [WebMethod]
        public Resp_Simple RegistrarAdmin(User request)  // <-- Usa User en lugar de UserAdmin
        {
            var resp = new Resp_Simple();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_RegistrarAdmin", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreUsuario", request.NombreUsuario);
                    cmd.Parameters.AddWithValue("@ApellidoUsuario", request.ApellidoUsuario);
                    cmd.Parameters.AddWithValue("@Alias", request.Alias);
                    cmd.Parameters.AddWithValue("@Email", request.Email);
                    cmd.Parameters.AddWithValue("@Clave", request.Clave);
                    cmd.Parameters.AddWithValue("@ID_Rol", request.ID_Rol);
                    cmd.Parameters.AddWithValue("@ID_Estado", request.ID_Estado);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            resp.CodigoError = Convert.ToInt32(dr["CodigoError"]);
                            resp.Mensaje = dr["Mensaje"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
            }
            return resp;
        }

        [WebMethod]
        public Resp_Users ObtenerUsuarios()  
        {
            var resp = new Resp_Users();
            resp.Usuarios = new List<User>();

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Obtener", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            User usuario = new User
                            {
                                ID_Usuario = Convert.ToInt32(dr["ID_Usuario"]),
                                NombreUsuario = dr["NombreUsuario"].ToString(),
                                ApellidoUsuario = dr["ApellidoUsuario"].ToString(),
                                Alias = dr["Alias"].ToString(),
                                Email = dr["Email"].ToString(),
                                ID_Rol = Convert.ToInt32(dr["ID_Rol"]),
                                Rol = dr["Rol"].ToString(),
                                ID_Estado = Convert.ToInt32(dr["ID_Estado"]),
                                Estado = dr["Estado"].ToString(),
                            };
                            resp.Usuarios.Add(usuario);
                        }

                        resp.CodigoError = 1;
                        resp.Mensaje = "Usuarios obtenidos correctamente";
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
                resp.Usuarios = new List<User>();
            }

            return resp;
        }

        //AQUÍ COMIENZAN LOS WM DE CATEGORÍA

        [WebMethod]
        public Resp_Simple CrearCategoria(Categoria categoria)
        {
            var resp = new Resp_Simple();
            try
            {
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "El nombre de la categoría es obligatorio";
                    return resp;
                }

                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                {
                    // Verificar si ya existe la categoría
                    using (SqlCommand cmdVerificar = new SqlCommand(
                        "SELECT COUNT(*) FROM Categorias WHERE NombreCategoria = @NombreCategoria", cn))
                    {
                        cmdVerificar.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                        cn.Open();
                        int existe = (int)cmdVerificar.ExecuteScalar();

                        if (existe > 0)
                        {
                            resp.CodigoError = -2;
                            resp.Mensaje = "Ya existe una categoría con ese nombre";
                            return resp;
                        }
                    }

                    // Insertar la categoría en la base de datos
                    using (SqlCommand cmd = new SqlCommand("sp_Categorias_Insertar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                        cmd.ExecuteNonQuery();
                    }

                    // CAMBIO AQUÍ: Obtener ruta desde Web.config
                    string rutaFrontendCategorias = ConfigurationManager.AppSettings["RutaFrontendCategorias"];

                    if (string.IsNullOrEmpty(rutaFrontendCategorias))
                    {
                        resp.CodigoError = -1;
                        resp.Mensaje = "Error: Ruta de categorías no configurada en Web.config";
                        return resp;
                    }

                    // Limpiar el nombre para usar como nombre de carpeta
                    string nombreCarpeta = LimpiarNombreCarpeta(categoria.NombreCategoria);
                    string rutaCompleta = System.IO.Path.Combine(rutaFrontendCategorias, nombreCarpeta);

                    if (!System.IO.Directory.Exists(rutaCompleta))
                    {
                        System.IO.Directory.CreateDirectory(rutaCompleta);
                        resp.CodigoError = 1;
                        resp.Mensaje = "Categoría creada correctamente";
                    }
                    else
                    {
                        resp.CodigoError = 1;
                        resp.Mensaje = "Categoría creada correctamente (la carpeta ya existía)";
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
            }
            return resp;
        }

        private string LimpiarNombreCarpeta(string nombre)
        {
            char[] caracteresInvalidos = System.IO.Path.GetInvalidFileNameChars();
            string nombreLimpio = nombre;
            foreach (char c in caracteresInvalidos)
            {
                nombreLimpio = nombreLimpio.Replace(c, '_');
            }
            nombreLimpio = nombreLimpio.Replace(' ', '_');
            return nombreLimpio;
        }

        //AQUÍ COMIENZAN LOS WM DE AUTORES
        [WebMethod]
        public Resp_Simple CrearAutor(Autor autor)
        {
            var resp = new Resp_Simple();
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(autor.NombreAutor))
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "El nombre del autor es obligatorio";
                    return resp;
                }

                if (string.IsNullOrWhiteSpace(autor.ApellidoAutor))
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "El apellido del autor es obligatorio";
                    return resp;
                }

                if (string.IsNullOrWhiteSpace(autor.Nacionalidad))
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "La nacionalidad es obligatoria";
                    return resp;
                }

                // Validar que la fecha de nacimiento no sea futura
                if (autor.FechaNacimiento > DateTime.Now)
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "La fecha de nacimiento no puede ser futura";
                    return resp;
                }

                // Validar que la fecha de defunción sea posterior a la de nacimiento
                if (autor.FechaDefuncion.HasValue && autor.FechaDefuncion.Value < autor.FechaNacimiento)
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "La fecha de defunción no puede ser anterior a la fecha de nacimiento";
                    return resp;
                }

                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                {
                    // Verificar si ya existe el autor
                    using (SqlCommand cmdVerificar = new SqlCommand(
                        "SELECT COUNT(*) FROM Autores WHERE NombreAutor = @NombreAutor AND ApellidoAutor = @ApellidoAutor", cn))
                    {
                        cmdVerificar.Parameters.AddWithValue("@NombreAutor", autor.NombreAutor);
                        cmdVerificar.Parameters.AddWithValue("@ApellidoAutor", autor.ApellidoAutor);
                        cn.Open();
                        int existe = (int)cmdVerificar.ExecuteScalar();

                        if (existe > 0)
                        {
                            resp.CodigoError = -2;
                            resp.Mensaje = "Ya existe un autor con ese nombre y apellido";
                            return resp;
                        }
                    }

                    // Insertar el autor
                    using (SqlCommand cmd = new SqlCommand("sp_Autores_Insertar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NombreAutor", autor.NombreAutor);
                        cmd.Parameters.AddWithValue("@ApellidoAutor", autor.ApellidoAutor);
                        cmd.Parameters.AddWithValue("@Nacionalidad", autor.Nacionalidad);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", autor.FechaNacimiento);

                        // Manejar fecha de defunción opcional
                        if (autor.FechaDefuncion.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@FechaDefuncion", autor.FechaDefuncion.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@FechaDefuncion", DBNull.Value);
                        }

                        cmd.ExecuteNonQuery();
                    }

                    resp.CodigoError = 1;
                    resp.Mensaje = "Autor creado correctamente";
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
            }
            return resp;
        }
    }
}
