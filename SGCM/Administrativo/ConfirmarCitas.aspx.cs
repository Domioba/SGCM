using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Administrativo
{
    public partial class ConfirmarCitas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario ha iniciado sesión y si es administrativo
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["RolID"]) != 3)
            {
                // Si no es administrativo, redirigir al login
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblBienvenida.Text = "Panel Administrativo - " + Session["NombreUsuario"].ToString();
                CargarCitas();
            }
        }

        private void CargarCitas()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT C.CitaID, C.FechaHora, C.Estado,
                       UP.Nombre + ' ' + UP.Apellido AS Paciente,
                       UM.Nombre + ' ' + UM.Apellido AS Medico
                FROM Citas C
                INNER JOIN Usuarios UP ON C.PacienteID = UP.UsuarioID
                INNER JOIN Medicos M ON C.MedicoID = M.MedicoID
                INNER JOIN Usuarios UM ON M.UsuarioID = UM.UsuarioID
                ORDER BY C.FechaHora";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        gvCitas.DataSource = dt;
                        gvCitas.DataBind();
                    }
                }
            }
        }

        protected void gvCitas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            // Limpiamos cualquier mensaje anterior cada vez que se hace clic
            lblMensajeAdmin.Text = "";

            try
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int citaID = Convert.ToInt32(gvCitas.DataKeys[index].Value);
                string nuevoEstado = "";
                string mensajeExito = "";

                if (e.CommandName == "ConfirmarCita")
                {
                    nuevoEstado = "Confirmada";
                    mensajeExito = "Cita confirmada correctamente.";
                }
                else if (e.CommandName == "CancelarCita")
                {
                    nuevoEstado = "Cancelada";
                    mensajeExito = "Cita cancelada correctamente.";
                }

                string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
                string query = "UPDATE Citas SET Estado = @Estado WHERE CitaID = @CitaID";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                        cmd.Parameters.AddWithValue("@CitaID", citaID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Mostramos el mensaje de éxito en color verde
                lblMensajeAdmin.ForeColor = System.Drawing.Color.Green;
                lblMensajeAdmin.Text = mensajeExito;

                // Recargamos la tabla para que el cambio se refleje inmediatamente
                CargarCitas();
            }
            catch (Exception ex)
            {
                // Si algo falla, mostramos el error en color rojo
                lblMensajeAdmin.ForeColor = System.Drawing.Color.Red;
                lblMensajeAdmin.Text = "Ocurrió un error al actualizar la cita: " + ex.Message;
            }
        }
    }
}