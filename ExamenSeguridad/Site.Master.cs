using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ExamenSeguridad
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verifica si el usuario está autenticado para mostrar su nombre
            if (Context.User != null && Context.User.Identity.IsAuthenticated)
            {
                lblUsuario.Text = "Conectado como: " + Context.User.Identity.Name;
            }
            else
            {
                lblUsuario.Text = "Usuario no identificado";
            }
        }
        protected void btnSalir_Click(object sender, EventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }

    }
}