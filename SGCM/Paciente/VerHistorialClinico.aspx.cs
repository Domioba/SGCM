using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Paciente
{
    public partial class VerHistorialClinico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario es un paciente
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["RolID"]) != 1)
            {
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            // Leer el CitaID desde la URL
            if (!string.IsNullOrEmpty(Request.QueryString["CitaID"]) && int.TryParse(Request.QueryString["CitaID"], out int citaID))
            {
                if (!IsPostBack)
                {
                    CargarHistorial(citaID);
                }
            }
            else
            {
                // Si no hay CitaID válido, redirigir a Mis Citas
                Response.Redirect("MisCitas.aspx");
            }
        }

        private void CargarHistorial(int citaID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT 
                    H.Diagnostico, H.Tratamiento, H.Observaciones,
                    C.FechaHora AS FechaCita,
                    UP.Nombre + ' ' + UP.Apellido AS NombrePaciente,
                    UM.Nombre + ' ' + UM.Apellido AS NombreMedico
                FROM HistorialMedico H
                INNER JOIN Citas C ON H.CitaID = C.CitaID
                INNER JOIN Medicos M ON H.MedicoID = M.MedicoID
                INNER JOIN Usuarios UP ON H.PacienteID = UP.UsuarioID
                INNER JOIN Usuarios UM ON M.UsuarioID = UM.UsuarioID
                WHERE H.CitaID = @CitaID";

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
                            // Mostrar el panel de datos
                            pnlHistorial.Visible = true;

                            lblNombrePaciente.Text = reader["NombrePaciente"].ToString();
                            lblNombreMedico.Text = reader["NombreMedico"].ToString();
                            lblFechaCita.Text = Convert.ToDateTime(reader["FechaCita"]).ToString("dd/MM/yyyy HH:mm");

                            // Verificar si hay observaciones registradas
                            if (reader["Diagnostico"] != DBNull.Value)
                            {
                                pnlObservaciones.Visible = true;
                                lblDiagnostico.Text = reader["Diagnostico"].ToString();
                                lblTratamiento.Text = reader["Tratamiento"].ToString();
                                lblObservaciones.Text = reader["Observaciones"].ToString();
                            }
                            else
                            {
                                // Si no hay observaciones, mostrar un mensaje
                                lblMensaje.ForeColor = System.Drawing.Color.Orange;
                                lblMensaje.Text = "El médico aún no ha registrado las observaciones de esta consulta.";
                            }
                        }
                        else
                        {
                            // No se encontró historial para esa cita
                            lblMensaje.ForeColor = System.Drawing.Color.Red;
                            lblMensaje.Text = "No se encontró un historial clínico para esta cita.";
                        }
                    }
                }
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("MisCitas.aspx");
        }
    }
}