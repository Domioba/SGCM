using System;
using System.Web.UI;

namespace SGCM.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AjustarMenu();
            }
        }

        private void AjustarMenu()
        {
            // Por defecto, todo oculto
            menuMisCitas.Visible = false;
            menuReservarCita.Visible = false;
            menuAgendaMedica.Visible = false;
            menuConfirmarCitas.Visible = false;
            menuGestionarHorarios.Visible = false;
            menuLogin.Visible = false;
            menuRegistro.Visible = false;
            menuLogout.Visible = false;

            // Si el usuario ha iniciado sesión
            if (Session["RolID"] != null)
            {
                int rolID = Convert.ToInt32(Session["RolID"]);

                switch (rolID)
                {
                    case 1: // Paciente
                        menuMisCitas.Visible = true;
                        menuReservarCita.Visible = true;
                        break;
                    case 2: // Médico
                        menuAgendaMedica.Visible = true;
                        break;
                    case 3: // Administrativo
                        menuConfirmarCitas.Visible = true;
                        menuGestionarHorarios.Visible = true;
                        break;
                }
                // Mostrar "Cerrar Sesión" para cualquier usuario logueado
                menuLogout.Visible = true;
            }
            else // Si no ha iniciado sesión
            {
                menuLogin.Visible = true;
                menuRegistro.Visible = true;
            }
        }
    }
}