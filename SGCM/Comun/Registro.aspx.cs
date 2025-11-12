using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Comun
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnRegistrarse_Click(object sender, EventArgs e)
        {
            // La propiedad Page.IsValid es true si toda la validación de los controles fue exitosa.
            if (Page.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;

                // Nota: RolID = 1 es para 'Paciente'. Activo = 1 para que la cuenta esté habilitada.
                string query = "INSERT INTO Usuarios (Nombre, Apellido, Email, DNI, Contrasena, RolID, Activo) VALUES (@Nombre, @Apellido, @Email, @DNI, @Contrasena, 1, 1)";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Apellido", txtApellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@DNI", txtDNI.Text.Trim());
                        // NOTA: En un sistema real, la contraseña debería estar hasheada.
                        cmd.Parameters.AddWithValue("@Contrasena", txtPassword.Text.Trim());

                        try
                        {
                            con.Open();
                            cmd.ExecuteNonQuery(); // Ejecuta el INSERT

                            lblMensaje.ForeColor = System.Drawing.Color.Green;
                            lblMensaje.Text = "¡Registro exitoso! Redirigiendo al inicio de sesión...";

                            // Redirigir al login después de 2 segundos
                            Response.AddHeader("REFRESH", "2;URL=Login.aspx");
                        }
                        catch (SqlException ex)
                        {
                            // El error 2627 es para violación de constraint (clave única, como el email)
                            if (ex.Number == 2627)
                            {
                                lblMensaje.ForeColor = System.Drawing.Color.Red;
                                lblMensaje.Text = "El correo electrónico o DNI ya está registrado.";
                            }
                            else
                            {
                                lblMensaje.ForeColor = System.Drawing.Color.Red;
                                lblMensaje.Text = "Ocurrió un error al registrar el usuario. Inténtelo de nuevo.";
                            }
                        }
                        catch (Exception)
                        {
                            lblMensaje.ForeColor = System.Drawing.Color.Red;
                            lblMensaje.Text = "Ocurrió un error inesperado.";
                        }
                    }
                }
            }
        }
    }
}