using System;
using System.Configuration; // Necesario para leer Web.config
using System.Data.SqlClient; // Necesario para SQL Server
using System.Web.UI;

namespace SGCM.Comun
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Limpiamos el mensaje cada vez que la página se carga
            if (!IsPostBack)
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Obtener la cadena de conexión desde Web.config
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;

            // 2. Crear la consulta SQL con parámetros para evitar inyección SQL
            string query = "SELECT UsuarioID, Nombre, RolID FROM Usuarios WHERE Email = @Email AND Contrasena = @Contrasena AND Activo = 1";

            // 3. Usar 'using' para asegurar que los recursos se cierren automáticamente
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // 4. Añadir los parámetros de forma segura
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    // NOTA: En un sistema real, la contraseña debería estar hasheada (ej. con SHA256)
                    cmd.Parameters.AddWithValue("@Contrasena", txtPassword.Text.Trim());

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read()) // Si se encontró un usuario
                        {
                            // Guardar información en la sesión para usarla en otras páginas
                            Session["UsuarioID"] = reader["UsuarioID"];
                            Session["NombreUsuario"] = reader["Nombre"];
                            Session["RolID"] = reader["RolID"];

                            // Redirigir según el rol del usuario
                            int rolID = Convert.ToInt32(reader["RolID"]);
                            switch (rolID)
                            {
                                case 1: // Paciente
                                    Response.Redirect("~/Paciente/MisCitas.aspx");
                                    break;
                                case 2: // Médico
                                    Response.Redirect("~/Medico/AgendaMedica.aspx");
                                    break;
                                case 3: // Administrativo
                                    Response.Redirect("~/Administrativo/ConfirmarCitas.aspx");
                                    break;
                                default:
                                    lblMensaje.Text = "Rol de usuario no reconocido.";
                                    break;
                            }
                        }
                        else
                        {
                            // Usuario o contraseña incorrectos
                            lblMensaje.Text = "Correo electrónico o contraseña incorrectos.";
                        }
                    }
                    catch (Exception ex)
                    {
                        // Mostrar un error genérico para no exponer detalles técnicos
                        lblMensaje.Text = "Ocurrió un error al intentar iniciar sesión. Inténtelo de nuevo.";
                        // En un entorno real, aquí registrarías el error en un log
                        // ej: Log.Error(ex.Message);
                    }
                }
            }
        }
    }
}