using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Paciente
{
    public partial class MisCitas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Verificar si el usuario ha iniciado sesión
            if (Session["UsuarioID"] == null)
            {
                // Si no hay sesión, redirigir al login
                Response.Redirect("~/Comun/Login.aspx");
                return; // Detener la ejecución de la página
            }

            // 2. Mostrar mensaje de bienvenida solo la primera vez que se carga la página
            if (!IsPostBack)
            {
                lblBienvenida.Text = "Bienvenido(a), " + Session["NombreUsuario"].ToString();
                CargarCitas();
            }
        }

        private void CargarCitas()
        {
            int pacienteID = Convert.ToInt32(Session["UsuarioID"]);
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;

            // --- Cargar Citas Futuras ---
            string queryFuturas = @"
                SELECT C.CitaID, C.FechaHora, 
                       U.Nombre + ' ' + U.Apellido AS Medico, 
                       C.Estado
                FROM Citas C
                INNER JOIN Medicos M ON C.MedicoID = M.MedicoID
                INNER JOIN Usuarios U ON M.UsuarioID = U.UsuarioID
                WHERE C.PacienteID = @PacienteID AND C.FechaHora >= GETDATE() AND C.Estado <> 'Cancelada'
                ORDER BY C.FechaHora";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(queryFuturas, con))
                {
                    cmd.Parameters.AddWithValue("@PacienteID", pacienteID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dtFuturas = new DataTable();
                        adapter.Fill(dtFuturas);
                        gvCitasFuturas.DataSource = dtFuturas;
                        gvCitasFuturas.DataBind();
                    }
                }
            }

            // --- Cargar Citas Pasadas ---
            string queryPasadas = @"
                SELECT C.CitaID, C.FechaHora, 
                       U.Nombre + ' ' + U.Apellido AS Medico, 
                       C.Estado
                FROM Citas C
                INNER JOIN Medicos M ON C.MedicoID = M.MedicoID
                INNER JOIN Usuarios U ON M.UsuarioID = U.UsuarioID
                WHERE C.PacienteID = @PacienteID AND (C.FechaHora < GETDATE() OR C.Estado = 'Cancelada')
                ORDER BY C.FechaHora DESC";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(queryPasadas, con))
                {
                    cmd.Parameters.AddWithValue("@PacienteID", pacienteID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dtPasadas = new DataTable();
                        adapter.Fill(dtPasadas);
                        gvCitasPasadas.DataSource = dtPasadas;
                        gvCitasPasadas.DataBind();
                    }
                }
            }
        }

        protected void btnReservarNueva_Click(object sender, EventArgs e)
        {
            // Redirigir a la página para reservar una nueva cita (la crearemos después)
            Response.Redirect("~/Paciente/ReservarCita.aspx");
        }

        protected void gvCitasFuturas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelarCita")
            {
                // Obtener el índice de la fila que provocó el evento
                int index = Convert.ToInt32(e.CommandArgument);
                // Obtener el CitaID de la primera columna de esa fila (DataKeys)
                int citaID = Convert.ToInt32(gvCitasFuturas.DataKeys[index].Value);

                // Actualizar el estado de la cita en la base de datos
                string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
                string query = "UPDATE Citas SET Estado = 'Cancelada' WHERE CitaID = @CitaID";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CitaID", citaID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Recargar las citas para mostrar el cambio
                CargarCitas();
            }
        }

        // --- NUEVO MÉTODO PARA VER HISTORIAL ---
        protected void gvCitasPasadas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerHistorial")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int citaID = Convert.ToInt32(gvCitasPasadas.DataKeys[index].Value);

                // Redirigimos a la página de historial, pasando el CitaID por la URL (QueryString)
                Response.Redirect($"~/Paciente/VerHistorialClinico.aspx?CitaID={citaID}");
            }
        }
    }
}