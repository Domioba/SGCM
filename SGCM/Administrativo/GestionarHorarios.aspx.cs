using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SGCM.Administrativo
{
    public partial class GestionarHorarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["RolID"]) != 3)
            {
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblBienvenida.Text = "Panel Administrativo - " + Session["NombreUsuario"].ToString();
                CargarHorarios();
                CargarDiasSemana();
            }
        }

        private void CargarHorarios()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT H.HorarioID, U.Nombre + ' ' + U.Apellido AS Medico, H.DiaSemana,
                       CASE H.DiaSemana
                           WHEN 1 THEN 'Lunes' WHEN 2 THEN 'Martes' WHEN 3 THEN 'Miércoles'
                           WHEN 4 THEN 'Jueves' WHEN 5 THEN 'Viernes' WHEN 6 THEN 'Sábado'
                           WHEN 7 THEN 'Domingo' ELSE 'N/A'
                       END AS DiaSemanaNombre,
                       CAST(H.HoraInicio AS DATETIME) AS HoraInicio, 
                       CAST(H.HoraFin AS DATETIME) AS HoraFin, 
                       H.IntervaloMinutos
                FROM HorariosMedicos H
                INNER JOIN Medicos M ON H.MedicoID = M.MedicoID
                INNER JOIN Usuarios U ON M.UsuarioID = U.UsuarioID
                ORDER BY Medico, DiaSemana";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        gvHorarios.DataSource = dt;
                        gvHorarios.DataBind();
                    }
                }
            }
        }

        private void CargarMedicos(DropDownList ddl)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = "SELECT M.MedicoID, U.Nombre + ' ' + U.Apellido AS NombreCompleto FROM Medicos M INNER JOIN Usuarios U ON M.UsuarioID = U.UsuarioID ORDER BY NombreCompleto";
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    adapter.Fill(dt);
                }
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "NombreCompleto";
            ddl.DataValueField = "MedicoID";
            ddl.DataBind();
        }

        private void CargarDiasSemana()
        {
            var dias = new List<ListItem>
            {
                new ListItem("Lunes", "1"), new ListItem("Martes", "2"), new ListItem("Miércoles", "3"),
                new ListItem("Jueves", "4"), new ListItem("Viernes", "5"), new ListItem("Sábado", "6"),
                new ListItem("Domingo", "7")
            };
            ddlDiaNuevo.DataSource = dias;
            ddlDiaNuevo.DataTextField = "Text";
            ddlDiaNuevo.DataValueField = "Value";
            ddlDiaNuevo.DataBind();
        }

        // --- Eventos para AÑADIR horario ---
        protected void btnMostrarPanelNuevo_Click(object sender, EventArgs e)
        {
            pnlNuevoHorario.Visible = true;
            CargarMedicos(ddlMedicoNuevo);
        }

        protected void btnCancelarNuevo_Click(object sender, EventArgs e)
        {
            pnlNuevoHorario.Visible = false;
        }

        protected void btnGuardarNuevo_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = "INSERT INTO HorariosMedicos (MedicoID, DiaSemana, HoraInicio, HoraFin, IntervaloMinutos) VALUES (@MedicoID, @DiaSemana, @HoraInicio, @HoraFin, @IntervaloMinutos)";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MedicoID", ddlMedicoNuevo.SelectedValue);
                    cmd.Parameters.AddWithValue("@DiaSemana", ddlDiaNuevo.SelectedValue);
                    cmd.Parameters.AddWithValue("@HoraInicio", txtHoraInicioNuevo.Text);
                    cmd.Parameters.AddWithValue("@HoraFin", txtHoraFinNuevo.Text);
                    cmd.Parameters.AddWithValue("@IntervaloMinutos", txtIntervaloNuevo.Text);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            pnlNuevoHorario.Visible = false;
            CargarHorarios();
        }

        // --- Eventos para EDITAR y ELIMINAR en el GridView ---
        protected void gvHorarios_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvHorarios.EditIndex = e.NewEditIndex;
            CargarHorarios();

            DropDownList ddlDiaEditar = (DropDownList)gvHorarios.Rows[e.NewEditIndex].FindControl("ddlDiaEditar");

            string diaSemana = gvHorarios.DataKeys[e.NewEditIndex].Values["DiaSemana"].ToString();

            CargarDiasSemana();
            ddlDiaEditar.SelectedValue = diaSemana;
        }

        protected void gvHorarios_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvHorarios.EditIndex = -1;
            CargarHorarios();
        }

        protected void gvHorarios_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int horarioID = Convert.ToInt32(gvHorarios.DataKeys[e.RowIndex].Value);
            DropDownList ddlDiaEditar = (DropDownList)gvHorarios.Rows[e.RowIndex].FindControl("ddlDiaEditar");
            TextBox txtHoraInicio = (TextBox)gvHorarios.Rows[e.RowIndex].FindControl("txtHoraInicioEditar");
            TextBox txtHoraFin = (TextBox)gvHorarios.Rows[e.RowIndex].FindControl("txtHoraFinEditar");

            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = "UPDATE HorariosMedicos SET DiaSemana = @DiaSemana, HoraInicio = @HoraInicio, HoraFin = @HoraFin WHERE HorarioID = @HorarioID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@DiaSemana", ddlDiaEditar.SelectedValue);
                    cmd.Parameters.AddWithValue("@HoraInicio", txtHoraInicio.Text);
                    cmd.Parameters.AddWithValue("@HoraFin", txtHoraFin.Text);
                    cmd.Parameters.AddWithValue("@HorarioID", horarioID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            gvHorarios.EditIndex = -1;
            CargarHorarios();
        }

        protected void gvHorarios_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int horarioID = Convert.ToInt32(gvHorarios.DataKeys[e.RowIndex].Value);
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = "DELETE FROM HorariosMedicos WHERE HorarioID = @HorarioID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@HorarioID", horarioID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            CargarHorarios();
        }
    }
}