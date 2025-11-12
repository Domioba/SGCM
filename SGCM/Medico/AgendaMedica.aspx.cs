using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace SGCM.Medico
{
    public partial class AgendaMedica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar si el usuario ha iniciado sesión y si es médico
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["RolID"]) != 2)
            {
                // Si no es médico, redirigir al login
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblBienvenida.Text = "Dr(a). " + Session["NombreUsuario"].ToString();
                CargarAgenda();
            }
        }

        private void CargarAgenda()
        {
            int medicoID = Convert.ToInt32(Session["UsuarioID"]);
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT C.CitaID, C.FechaHora, C.Estado, C.PacienteID,
                       UP.Nombre + ' ' + UP.Apellido AS Paciente
                FROM Citas C
                INNER JOIN Usuarios UP ON C.PacienteID = UP.UsuarioID
                WHERE C.MedicoID = @MedicoID
                ORDER BY C.FechaHora";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MedicoID", medicoID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        gvAgenda.DataSource = dt;
                        gvAgenda.DataBind();
                    }
                }
            }
        }

        protected void gvAgenda_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RegistrarObservaciones")
            {
                int index = Convert.ToInt32(e.CommandArgument);

                // Obtenemos las claves primarias que definimos en el GridView
                int citaID = Convert.ToInt32(gvAgenda.DataKeys[index].Values["CitaID"]);
                int pacienteID = Convert.ToInt32(gvAgenda.DataKeys[index].Values["PacienteID"]);

                // Redirigimos a la página de observaciones, pasando los IDs por la URL (QueryString)
                Response.Redirect($"~/Medico/RegistrarObservaciones.aspx?CitaID={citaID}&PacienteID={pacienteID}");
            }
        }
    }
}