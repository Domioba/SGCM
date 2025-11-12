using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Medico
{
    public partial class RegistrarObservaciones : System.Web.UI.Page
    {
        private int citaID;
        private int pacienteID;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario es médico
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["RolID"]) != 2)
            {
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            // Leer los IDs desde la URL (QueryString)
            if (int.TryParse(Request.QueryString["CitaID"], out citaID) && int.TryParse(Request.QueryString["PacienteID"], out pacienteID))
            {
                if (!IsPostBack)
                {
                    CargarDatosCita();
                }
            }
            else
            {
                // Si no vienen los IDs, redirigir a la agenda
                Response.Redirect("AgendaMedica.aspx");
            }
        }

        private void CargarDatosCita()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT C.FechaHora, U.Nombre + ' ' + U.Apellido AS NombrePaciente
                FROM Citas C
                INNER JOIN Usuarios U ON C.PacienteID = U.UsuarioID
                WHERE C.CitaID = @CitaID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CitaID", citaID);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblNombrePaciente.Text = reader["NombrePaciente"].ToString();
                            lblFechaCita.Text = Convert.ToDateTime(reader["FechaHora"]).ToString("dd/MM/yyyy HH:mm");
                        }
                        else
                        {
                            // Si no se encuentra la cita, redirigir
                            Response.Redirect("AgendaMedica.aspx");
                        }
                    }
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
                // Insertamos en el historial médico
                string query = @"
                    INSERT INTO HistorialMedico (PacienteID, MedicoID, CitaID, FechaConsulta, Diagnostico, Tratamiento, Observaciones)
                    VALUES (@PacienteID, @MedicoID, @CitaID, @FechaConsulta, @Diagnostico, @Tratamiento, @Observaciones)";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PacienteID", pacienteID);
                        cmd.Parameters.AddWithValue("@MedicoID", Convert.ToInt32(Session["UsuarioID"]));
                        cmd.Parameters.AddWithValue("@CitaID", citaID);
                        cmd.Parameters.AddWithValue("@FechaConsulta", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Diagnostico", txtDiagnostico.Text.Trim());
                        cmd.Parameters.AddWithValue("@Tratamiento", txtTratamiento.Text.Trim());
                        cmd.Parameters.AddWithValue("@Observaciones", txtObservaciones.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Opcional: Marcar la cita como 'Completada'
                string updateQuery = "UPDATE Citas SET Estado = 'Completada' WHERE CitaID = @CitaID";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@CitaID", citaID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Observaciones guardadas correctamente. Redirigiendo a la agenda...";
                Response.AddHeader("REFRESH", "2;URL=AgendaMedica.aspx");
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("AgendaMedica.aspx");
        }
    }
}