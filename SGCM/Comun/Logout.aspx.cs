using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SGCM.Comun
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Elimina toda la información de la sesión del usuario
            Session.Abandon();

            // 2. Redirige al usuario a la página de inicio de sesión
            Response.Redirect("~/Comun/Login.aspx");
        }
    }
}