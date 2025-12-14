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
using Newtonsoft.Json;

namespace ProyectoAV_Back
{
    /// <summary>
    /// Descripción breve de WS_Users
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [ScriptService]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    //[System.Web.Script.Services.ScriptService]
    public class WS_Users : System.Web.Services.WebService
    {
        private string ObtenerConexion()
        {
            // nombre de la cadena de conexión en Web.config
            return ConfigurationManager.ConnectionStrings["CnxProyecto"].ConnectionString;
        }


        //Metodos de REGISTRO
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

        [WebMethod]
        public Resp_Users EditarUsuario(User usuario)
        {
            var resp = new Resp_Users();
            resp.Usuarios = new List<User>();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Editar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetros
                    cmd.Parameters.AddWithValue("@ID_Usuario", usuario.ID_Usuario);
                    cmd.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
                    cmd.Parameters.AddWithValue("@ApellidoUsuario", usuario.ApellidoUsuario);
                    cmd.Parameters.AddWithValue("@Alias", usuario.Alias);
                    cmd.Parameters.AddWithValue("@Email", usuario.Email);
                    cmd.Parameters.AddWithValue("@ID_Rol", usuario.ID_Rol);

                    // Solo agregar la clave si se proporciona
                    if (!string.IsNullOrEmpty(usuario.Clave))
                    {
                        cmd.Parameters.AddWithValue("@Clave", usuario.Clave);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Clave", DBNull.Value);
                    }

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            User usuarioActualizado = new User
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
                                FechaRegistro = dr["FechaRegistro"].ToString()
                            };
                            resp.Usuarios.Add(usuarioActualizado);
                            resp.CodigoError = 1;
                            resp.Mensaje = "Usuario actualizado correctamente";
                        }
                        else
                        {
                            resp.CodigoError = 0;
                            resp.Mensaje = "No se pudo actualizar el usuario";
                        }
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

        [WebMethod]
        public Resp_Users EliminarUsuario(int ID_Usuario)
        {
            var resp = new Resp_Users();
            resp.Usuarios = new List<User>();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Desactivar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetro
                    cmd.Parameters.AddWithValue("@ID_Usuario", ID_Usuario);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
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
                                FechaRegistro = dr["FechaRegistro"].ToString()
                            };
                            resp.Usuarios.Add(usuario);
                            resp.CodigoError = 1;
                            resp.Mensaje = "Usuario desactivado correctamente";
                        }
                        else
                        {
                            resp.CodigoError = 0;
                            resp.Mensaje = "Usuario no encontrado";
                        }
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

        [WebMethod]
        public Resp_Users ReactivarUsuario(int ID_Usuario)
        {
            var resp = new Resp_Users();
            resp.Usuarios = new List<User>();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Reactivar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar parámetro
                    cmd.Parameters.AddWithValue("@ID_Usuario", ID_Usuario);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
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
                                FechaRegistro = dr["FechaRegistro"].ToString()
                            };
                            resp.Usuarios.Add(usuario);
                            resp.CodigoError = 1;
                            resp.Mensaje = "Usuario reactivado correctamente";
                        }
                        else
                        {
                            resp.CodigoError = 0;
                            resp.Mensaje = "Usuario no encontrado";
                        }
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


        //AQUÍ COMIENZAN LOS WM DE CATEGORIA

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

        [WebMethod]
        public Resp_Categoria ObtenerCategoriaPorID(int idCategoria)
        {
            var resp = new Resp_Categoria();
            resp.Categorias = new List<Categoria>();

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Categorias_ObtenerPorID", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Categoria", idCategoria);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            Categoria categoria = new Categoria
                            {
                                ID_Categoria = Convert.ToInt32(dr["ID_Categoria"]),
                                NombreCategoria = dr["NombreCategoria"].ToString()
                            };
                            resp.Categorias.Add(categoria);
                            resp.CodigoError = 1;
                            resp.Mensaje = "Categoría encontrada";
                        }
                        else
                        {
                            resp.CodigoError = -1;
                            resp.Mensaje = "Categoría no encontrada";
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
        public Resp_Simple ActualizarCategoria(Categoria categoria)
        {
            var resp = new Resp_Simple();
            string nombreAnterior = "";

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
                    // Obtener el nombre anterior para renombrar la carpeta
                    using (SqlCommand cmdObtener = new SqlCommand(
                        "SELECT NombreCategoria FROM Categorias WHERE ID_Categoria = @ID_Categoria", cn))
                    {
                        cmdObtener.Parameters.AddWithValue("@ID_Categoria", categoria.ID_Categoria);
                        cn.Open();

                        object resultado = cmdObtener.ExecuteScalar();
                        if (resultado != null)
                        {
                            nombreAnterior = resultado.ToString();
                        }
                        else
                        {
                            resp.CodigoError = -1;
                            resp.Mensaje = "La categoría no existe";
                            return resp;
                        }
                    }

                    // Actualizar en la base de datos
                    using (SqlCommand cmd = new SqlCommand("sp_Categorias_Actualizar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Categoria", categoria.ID_Categoria);
                        cmd.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int codigoError = Convert.ToInt32(dr["CodigoError"]);
                                string mensaje = dr["Mensaje"].ToString();

                                if (codigoError == 1)
                                {
                                    // Actualización exitosa en BD, ahora renombrar la carpeta
                                    try
                                    {
                                        string rutaFrontendCategorias = ConfigurationManager.AppSettings["RutaFrontendCategorias"];

                                        if (!string.IsNullOrEmpty(rutaFrontendCategorias))
                                        {
                                            string carpetaAnterior = LimpiarNombreCarpeta(nombreAnterior);
                                            string carpetaNueva = LimpiarNombreCarpeta(categoria.NombreCategoria);

                                            string rutaAnterior = System.IO.Path.Combine(rutaFrontendCategorias, carpetaAnterior);
                                            string rutaNueva = System.IO.Path.Combine(rutaFrontendCategorias, carpetaNueva);

                                            // Solo renombrar si los nombres son diferentes
                                            if (carpetaAnterior != carpetaNueva)
                                            {
                                                if (System.IO.Directory.Exists(rutaAnterior))
                                                {
                                                    // Verificar que la carpeta nueva no exista
                                                    if (!System.IO.Directory.Exists(rutaNueva))
                                                    {
                                                        System.IO.Directory.Move(rutaAnterior, rutaNueva);
                                                        resp.CodigoError = 1;
                                                        resp.Mensaje = "Categoría y carpeta actualizadas correctamente";
                                                    }
                                                    else
                                                    {
                                                        resp.CodigoError = 1;
                                                        resp.Mensaje = "Categoría actualizada, pero la carpeta destino ya existe";
                                                    }
                                                }
                                                else
                                                {
                                                    // Si no existe la carpeta, crearla con el nuevo nombre
                                                    System.IO.Directory.CreateDirectory(rutaNueva);
                                                    resp.CodigoError = 1;
                                                    resp.Mensaje = "Categoría actualizada y carpeta creada";
                                                }
                                            }
                                            else
                                            {
                                                resp.CodigoError = 1;
                                                resp.Mensaje = "Categoría actualizada correctamente";
                                            }
                                        }
                                        else
                                        {
                                            resp.CodigoError = 1;
                                            resp.Mensaje = "Categoría actualizada en BD (advertencia: ruta de carpetas no configurada)";
                                        }
                                    }
                                    catch (Exception exCarpeta)
                                    {
                                        resp.CodigoError = 1;
                                        resp.Mensaje = "Categoría actualizada en BD, pero error al renombrar carpeta: " + exCarpeta.Message;
                                    }
                                }
                                else
                                {
                                    resp.CodigoError = codigoError;
                                    resp.Mensaje = mensaje;
                                }
                            }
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
        public Resp_Categoria ObtenerCategorias()
        {
            var resp = new Resp_Categoria();
            resp.Categorias = new List<Categoria>();

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Categorias_Obtener", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Categoria categoria = new Categoria
                            {
                                ID_Categoria = Convert.ToInt32(dr["ID_Categoria"]),
                                NombreCategoria = dr["NombreCategoria"].ToString()
                            };
                            resp.Categorias.Add(categoria);
                        }

                        resp.CodigoError = 1;
                        resp.Mensaje = "Categorías obtenidas correctamente";
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
                resp.Categorias = new List<Categoria>();
            }

            return resp;
        }

        [WebMethod]
        public Resp_Simple EliminarCategoria(int idCategoria)
        {
            var resp = new Resp_Simple();
            string nombreCarpeta = "";

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                {
                    // Primero obtener el nombre de la categoría para eliminar la carpeta
                    using (SqlCommand cmdObtener = new SqlCommand(
                        "SELECT NombreCategoria FROM Categorias WHERE ID_Categoria = @ID_Categoria", cn))
                    {
                        cmdObtener.Parameters.AddWithValue("@ID_Categoria", idCategoria);
                        cn.Open();

                        object resultado = cmdObtener.ExecuteScalar();
                        if (resultado != null)
                        {
                            nombreCarpeta = resultado.ToString();
                        }
                        else
                        {
                            resp.CodigoError = -1;
                            resp.Mensaje = "La categoría no existe";
                            return resp;
                        }
                    }

                    // Eliminar de la base de datos
                    using (SqlCommand cmd = new SqlCommand("sp_Categorias_Eliminar", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID_Categoria", idCategoria);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int codigoError = Convert.ToInt32(dr["CodigoError"]);
                                string mensaje = dr["Mensaje"].ToString();

                                if (codigoError == 1)
                                {
                                    // Eliminación exitosa en BD, ahora eliminar la carpeta
                                    try
                                    {
                                        string rutaFrontendCategorias = ConfigurationManager.AppSettings["RutaFrontendCategorias"];

                                        if (!string.IsNullOrEmpty(rutaFrontendCategorias))
                                        {
                                            string nombreCarpetaLimpio = LimpiarNombreCarpeta(nombreCarpeta);
                                            string rutaCompleta = System.IO.Path.Combine(rutaFrontendCategorias, nombreCarpetaLimpio);

                                            if (System.IO.Directory.Exists(rutaCompleta))
                                            {
                                                // Eliminar carpeta y todo su contenido (archivos e imágenes)
                                                System.IO.Directory.Delete(rutaCompleta, true);
                                                resp.CodigoError = 1;
                                                resp.Mensaje = "Categoría y carpeta eliminadas correctamente";
                                            }
                                            else
                                            {
                                                resp.CodigoError = 1;
                                                resp.Mensaje = "Categoría eliminada (la carpeta no existía)";
                                            }
                                        }
                                        else
                                        {
                                            resp.CodigoError = 1;
                                            resp.Mensaje = "Categoría eliminada de BD (advertencia: ruta de carpetas no configurada)";
                                        }
                                    }
                                    catch (Exception exCarpeta)
                                    {
                                        resp.CodigoError = 1;
                                        resp.Mensaje = "Categoría eliminada de BD, pero error al eliminar carpeta: " + exCarpeta.Message;
                                    }
                                }
                                else
                                {
                                    // Error: probablemente hay documentos asociados (-2)
                                    resp.CodigoError = codigoError;
                                    resp.Mensaje = mensaje;
                                }
                            }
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

        [WebMethod]
        public Resp_Autor ObtenerAutores()
        {
            var resp = new Resp_Autor();
            resp.Autores = new List<Autor>();
            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Autores_Obtener", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Autor autor = new Autor
                            {
                                ID_Autor = Convert.ToInt32(dr["ID_Autor"]),
                                NombreAutor = dr["NombreAutor"].ToString(),
                                ApellidoAutor = dr["ApellidoAutor"].ToString(),
                                Nacionalidad = dr["Nacionalidad"].ToString(),
                                FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                                FechaDefuncion = dr["FechaDefuncion"] != DBNull.Value
                                    ? Convert.ToDateTime(dr["FechaDefuncion"])
                                    : (DateTime?)null
                            };
                            resp.Autores.Add(autor);
                        }
                        resp.CodigoError = 1;
                        resp.Mensaje = "Autores obtenidos correctamente";
                    }
                }
            }
            catch (Exception ex)
            {
                resp.CodigoError = -1;
                resp.Mensaje = "Error: " + ex.Message;
                resp.Autores = new List<Autor>();
            }
            return resp;
        }

        [WebMethod]
        public Resp_Simple ActualizarAutor(Autor autor)
        {
            var resp = new Resp_Simple();
            try
            {
                // Validaciones
                if (autor.ID_Autor <= 0)
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "ID de autor inválido";
                    return resp;
                }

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
                using (SqlCommand cmd = new SqlCommand("sp_Autores_Actualizar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Autor", autor.ID_Autor);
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
        public Resp_Autor ObtenerAutorPorID(int idAutor)
        {
            var resp = new Resp_Autor();
            resp.Autores = new List<Autor>();

            try
            {
                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Autores_ObtenerPorID", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Autor", idAutor);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            Autor autor = new Autor
                            {
                                ID_Autor = Convert.ToInt32(dr["ID_Autor"]),
                                NombreAutor = dr["NombreAutor"].ToString(),
                                ApellidoAutor = dr["ApellidoAutor"].ToString(),
                                Nacionalidad = dr["Nacionalidad"].ToString(),
                                FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]),
                                FechaDefuncion = dr["FechaDefuncion"] != DBNull.Value
                                    ? Convert.ToDateTime(dr["FechaDefuncion"])
                                    : (DateTime?)null
                            };
                            resp.Autores.Add(autor);
                            resp.CodigoError = 1;
                            resp.Mensaje = "Autor obtenido correctamente";
                        }
                        else
                        {
                            resp.CodigoError = -1;
                            resp.Mensaje = "Autor no encontrado";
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
        public Resp_Simple EliminarAutor(int idAutor)
        {
            var resp = new Resp_Simple();
            try
            {
                if (idAutor <= 0)
                {
                    resp.CodigoError = -1;
                    resp.Mensaje = "ID de autor inválido";
                    return resp;
                }

                using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
                using (SqlCommand cmd = new SqlCommand("sp_Autores_Eliminar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_Autor", idAutor);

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


        // INICIA DOCUMENTOS WM
        [WebMethod]
        public string ListarDocumentos()
        {
            List<Documento> documentos = new List<Documento>();

            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    documentos.Add(new Documento
                    {
                        ID_Documento = Convert.ToInt32(reader["ID_Documento"]),
                        Titulo = Convert.ToString(reader["Titulo"]),
                        Foto = reader["Foto"] == DBNull.Value ? null : Convert.ToString(reader["Foto"]),
                        ID_Categoria = Convert.ToInt32(reader["ID_Categoria"]),
                        NombreCategoria = Convert.ToString(reader["NombreCategoria"]),

                        // NTEXT → string
                        Autor = reader["Autores"] == DBNull.Value ? null : Convert.ToString(reader["Autores"]),

                        RutaFisica = reader["RutaFisica"] == DBNull.Value ? null : Convert.ToString(reader["RutaFisica"]),

                        // NVARCHAR → DateTime?
                        FechaPublicacion = reader["FechaPublicacion"] == DBNull.Value
                            ? (DateTime?)null
                            : DateTime.Parse(Convert.ToString(reader["FechaPublicacion"])),

                        ID_UsuarioSubida = Convert.ToInt32(reader["ID_UsuarioSubida"]),
                        NombreUsuario = Convert.ToString(reader["NombreUsuario"]),
                        FechaSubida = Convert.ToDateTime(reader["FechaSubida"])
                    });

                }
            }

            var retorno = new
            {
                Documentos = documentos
            };

            return JsonConvert.SerializeObject(retorno);

        }

        [WebMethod]
        public Documento ObtenerDocumento(int idDocumento)
        {
            Documento doc = null;

            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_ObtenerPorID", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_Documento", idDocumento);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    doc = new Documento
                    {
                        ID_Documento = reader.GetInt32(0),
                        Titulo = reader.GetString(1),
                        Foto = reader.IsDBNull(2) ? null : reader.GetString(2),
                        ID_Categoria = reader.GetInt32(3),
                        NombreCategoria = reader.GetString(4),
                        RutaFisica = reader.IsDBNull(5) ? null : reader.GetString(5),
                        FechaPublicacion = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                        ID_UsuarioSubida = reader.GetInt32(7),
                        NombreUsuario = reader.GetString(8),
                        FechaSubida = reader.GetDateTime(9)
                    };
                }
            }

            return doc;
        }

        [WebMethod]

        public Documento CrearDocumento(Documento doc)
        {
            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Titulo", doc.Titulo);
                cmd.Parameters.AddWithValue("@Foto", (object)doc.Foto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Categoria", doc.ID_Categoria);
                cmd.Parameters.AddWithValue("@RutaFisica", (object)doc.RutaFisica ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaPublicacion", (object)doc.FechaPublicacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_UsuarioSubida", doc.ID_UsuarioSubida);


                cn.Open();
                int nuevoID = Convert.ToInt32(cmd.ExecuteScalar());

                // Asignar el nuevo ID al objeto
                doc.ID_Documento = nuevoID;
                doc.FechaSubida = DateTime.Now;

                return doc;
            }
        }

        [WebMethod]
        public bool ActualizarDocumento(Documento doc)
        {
            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ID_Documento", doc.ID_Documento);
                cmd.Parameters.AddWithValue("@Titulo", doc.Titulo);
                cmd.Parameters.AddWithValue("@Foto", (object)doc.Foto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Categoria", doc.ID_Categoria);
                cmd.Parameters.AddWithValue("@RutaFisica", (object)doc.RutaFisica ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaPublicacion", (object)doc.FechaPublicacion ?? DBNull.Value);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int filasAfectadas = 0;
                if (reader.Read())
                {
                    filasAfectadas = reader.GetInt32(0);
                }

                return filasAfectadas > 0;
            }
        }

        [WebMethod]
        public bool EliminarDocumento(int idDocumento)
        {
            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_Eliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_Documento", idDocumento);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                int filasAfectadas = 0;
                if (reader.Read())
                {
                    filasAfectadas = reader.GetInt32(0);
                }

                return filasAfectadas > 0;
            }
        }


        [WebMethod]
        public List<Documento> ListarDocumentosPorCategoria(int idCategoria)
        {
            List<Documento> documentos = new List<Documento>();

            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_ListarPorCategoria", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_Categoria", idCategoria);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    documentos.Add(new Documento
                    {
                        ID_Documento = reader.GetInt32(0),
                        Titulo = reader.GetString(1),
                        Foto = reader.IsDBNull(2) ? null : reader.GetString(2),
                        ID_Categoria = reader.GetInt32(3),
                        NombreCategoria = reader.GetString(4),
                        RutaFisica = reader.IsDBNull(5) ? null : reader.GetString(5),
                        FechaPublicacion = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                        ID_UsuarioSubida = reader.GetInt32(7),
                        NombreUsuario = reader.GetString(8),
                        FechaSubida = reader.GetDateTime(9)
                    });
                }
            }

            return documentos;
        }


        [WebMethod]
        public List<Documento> ListarDocumentosPorAutor(int idAutor)
        {
            List<Documento> documentos = new List<Documento>();

            using (SqlConnection cn = new SqlConnection(ObtenerConexion()))
            using (SqlCommand cmd = new SqlCommand("sp_Documentos_ListarPorAutor", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID_Autor", idAutor);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    documentos.Add(new Documento
                    {
                        ID_Documento = reader.GetInt32(0),
                        Titulo = reader.GetString(1),
                        Foto = reader.IsDBNull(2) ? null : reader.GetString(2),
                        ID_Categoria = reader.GetInt32(3),
                        NombreCategoria = reader.GetString(4),
                        RutaFisica = reader.IsDBNull(5) ? null : reader.GetString(5),
                        FechaPublicacion = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                        ID_UsuarioSubida = reader.GetInt32(7),
                        NombreUsuario = reader.GetString(8),
                        FechaSubida = reader.GetDateTime(9)
                    });
                }
            }

            return documentos;
        }
    }
}

