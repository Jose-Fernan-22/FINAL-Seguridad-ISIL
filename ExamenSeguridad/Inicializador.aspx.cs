using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ExamenSeguridad
{
    public partial class Inicializador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Crear Roles si no existen
            if (!Roles.RoleExists("Admin")) Roles.CreateRole("Admin");
            if (!Roles.RoleExists("Cliente")) Roles.CreateRole("Cliente");

            // 2. Crear Usuario Administrador (Usuario: admin, Clave: 123456)
            if (Membership.GetUser("admin") == null)
            {
                Membership.CreateUser("admin", "123456");
                Roles.AddUserToRole("admin", "Admin");
            }

            // 3. Crear Usuario Cliente (Usuario: cliente, Clave: 123456)
            if (Membership.GetUser("cliente") == null)
            {
                Membership.CreateUser("cliente", "123456");
                Roles.AddUserToRole("cliente", "Cliente");
            }

            Response.Write("<h3>Roles y Usuarios creados correctamente. Ya puedes borrar esta página.</h3>");
        }
    }
}