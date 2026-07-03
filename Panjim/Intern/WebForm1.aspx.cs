using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Panjim
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string script = "$('#userModal').modal('show');";
            ClientScript.RegisterStartupScript(this.GetType(), "Popup", script, true);
            string email = floatingInput.Value;
            string password = floatingPassword.Value;
            string fname = txtFname.Value;
            string lname = txtLname.Value;
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-L710K42U\\SQLEXPRESS;Initial Catalog=Intern;Integrated Security=True;TrustServerCertificate=True");
            SqlCommand cmd = new SqlCommand(@"INSERT INTO userreg 
			VALUES('" + email + "', '" + password + "', '" + fname + "', '" + lname + "', '" + txtAdd.Text + "', '" + txtCtry.Text + "', '" + DropDownList1.Text + "', '" + txtPhone.Text + "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Write("<script>alert('Register successfully')</script>");
        }
    }
}