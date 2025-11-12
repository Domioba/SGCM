using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SGCM.Paciente
{
    public partial class ReservarCita : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] == null)
            {
                Response.Redirect("~/Comun/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarEspecialidades();
            }
        }

        private void CargarEspecialidades()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = "SELECT EspecialidadID, Nombre FROM Especialidades ORDER BY Nombre";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        ddlEspecialidades.DataSource = dt;
                        ddlEspecialidades.DataTextField = "Nombre";
                        ddlEspecialidades.DataValueField = "EspecialidadID";
                        ddlEspecialidades.DataBind();
                    }
                }
            }
        }

        protected void ddlEspecialidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEspecialidades.SelectedValue != "")
            {
                CargarMedicos(Convert.ToInt32(ddlEspecialidades.SelectedValue));
                ddlMedicos.Enabled = true;
            }
            else
            {
                ddlMedicos.Items.Clear();
                ddlMedicos.Items.Add(new ListItem("-- Primero seleccione una especialidad --", ""));
                ddlMedicos.Enabled = false;
            }
            // Limpiar controles dependientes
            ddlHorasDisponibles.Items.Clear();
            ddlHorasDisponibles.Items.Add(new ListItem("-- Seleccione médico y fecha --", ""));
            ddlHorasDisponibles.Enabled = false;
        }

        private void CargarMedicos(int especialidadID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
            string query = @"
                SELECT M.MedicoID, U.Nombre + ' ' + U.Apellido AS NombreCompleto 
                FROM Medicos M
                INNER JOIN Usuarios U ON M.UsuarioID = U.UsuarioID
                WHERE M.EspecialidadID = @EspecialidadID
                ORDER BY NombreCompleto";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EspecialidadID", especialidadID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        ddlMedicos.DataSource = dt;
                        ddlMedicos.DataTextField = "NombreCompleto";
                        ddlMedicos.DataValueField = "MedicoID";
                        ddlMedicos.DataBind();
                    }
                }
            }
            ddlMedicos.Items.Insert(0, new ListItem("-- Seleccione un médico --", ""));
        }

        protected void ddlMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Habilitar el calendario solo si se seleccionó un médico
            calFechaCita.Enabled = (ddlMedicos.SelectedValue != "");
            // Limpiar horas al cambiar de médico
            ddlHorasDisponibles.Items.Clear();
            ddlHorasDisponibles.Items.Add(new ListItem("-- Seleccione una fecha --", ""));
            ddlHorasDisponibles.Enabled = false;
        }

        protected void calFechaCita_SelectionChanged(object sender, EventArgs e)
        {
            if (ddlMedicos.SelectedValue != "")
            {
                CargarHorasDisponibles(Convert.ToInt32(ddlMedicos.SelectedValue), calFechaCita.SelectedDate);
                ddlHorasDisponibles.Enabled = true;
            }
        }

        private void CargarHorasDisponibles(int medicoID, DateTime fecha)
        {
            // Lógica compleja: obtener horarios del médico y quitar las citas ya tomadas.
            // Para simplificar, generaremos horas de ejemplo y quitaremos las ocupadas.
            List<string> horasOcupadas = new List<string>();
            string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;

            // 1. Obtener las horas ya ocupadas para ese médico y esa fecha
            string queryOcupadas = "SELECT FechaHora FROM Citas WHERE MedicoID = @MedicoID AND CAST(FechaHora AS DATE) = @Fecha AND Estado <> 'Cancelada'";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(queryOcupadas, con))
                {
                    cmd.Parameters.AddWithValue("@MedicoID", medicoID);
                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            horasOcupadas.Add(Convert.ToDateTime(reader["FechaHora"]).ToString("HH:mm"));
                        }
                    }
                }
            }

            // 2. Generar todas las horas posibles del día (ej. de 09:00 a 17:00 cada 30 min)
            List<string> horasPosibles = new List<string>();
            for (int hora = 9; hora <= 16; hora++)
            {
                for (int min = 0; min < 60; min += 30)
                {
                    horasPosibles.Add($"{hora:D2}:{min:D2}");
                }
            }

            // 3. Llenar el DropDownList solo con las horas que NO están ocupadas
            ddlHorasDisponibles.Items.Clear();
            foreach (string hora in horasPosibles)
            {
                if (!horasOcupadas.Contains(hora))
                {
                    ddlHorasDisponibles.Items.Add(new ListItem(hora, hora));
                }
            }

            if (ddlHorasDisponibles.Items.Count == 0)
            {
                ddlHorasDisponibles.Items.Add(new ListItem("No hay horas disponibles", ""));
            }
        }

        protected void btnReservar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid && ddlMedicos.SelectedValue != "" && ddlHorasDisponibles.SelectedValue != "")
            {
                int pacienteID = Convert.ToInt32(Session["UsuarioID"]);
                int medicoID = Convert.ToInt32(ddlMedicos.SelectedValue);
                DateTime fechaCita = calFechaCita.SelectedDate;
                string horaCita = ddlHorasDisponibles.SelectedValue;
                DateTime fechaHoraCompleta = DateTime.Parse($"{fechaCita:yyyy-MM-dd} {horaCita}:00");
                string motivo = txtMotivo.Text.Trim();

                string connectionString = ConfigurationManager.ConnectionStrings["SGCMConnectionString"].ConnectionString;
                string query = "INSERT INTO Citas (PacienteID, MedicoID, FechaHora, Estado, Motivo) VALUES (@PacienteID, @MedicoID, @FechaHora, 'Programada', @Motivo)";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PacienteID", pacienteID);
                        cmd.Parameters.AddWithValue("@MedicoID", medicoID);
                        cmd.Parameters.AddWithValue("@FechaHora", fechaHoraCompleta);
                        cmd.Parameters.AddWithValue("@Motivo", motivo);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "¡Cita reservada con éxito! Serás redirigido a tus citas.";
                Response.AddHeader("REFRESH", "2;URL=MisCitas.aspx");
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Por favor, complete todos los campos para reservar.";
            }
        }
    }
}