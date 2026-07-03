using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Panjim.Intern
{
    public partial class TestForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Populate the Literal control with the HTML table
                
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string name = txtName.Value;
            string oldname = oldName.Value;

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-L710K42U\\SQLEXPRESS;Initial Catalog=Intern;Integrated Security=True;TrustServerCertificate=True");

            if (!string.IsNullOrEmpty(oldname))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Test SET name = @newName WHERE name = @oldName", con);
                cmd.Parameters.AddWithValue("@newName", name);
                cmd.Parameters.AddWithValue("@oldName", oldname);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Updated successfully'); resetForm();", true);
            }
            else
            {
                SqlCommand cmd = new SqlCommand(@"INSERT INTO Test VALUES(@name)", con);
                cmd.Parameters.AddWithValue("@name", name);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Saved successfully'); resetForm();", true);
            }

            // Trigger JavaScript function to reset the form
            Response.Write("<script>window.parent.resetForm();</script>");
        }

        [WebMethod]
        public static string GetData()
        {
            DataTable dt = new DataTable();
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Test", conn))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        sda.Fill(dt);
                        conn.Close();
                    }
                }
            }


            // Generate HTML table
            StringBuilder html = new StringBuilder();
            html.Append("<table class='table table-bordered'><tr><th>Name</th><th>Actions</th></tr>");
            foreach (DataRow row in dt.Rows)
            {
                html.Append("<tr>");
                html.Append($"<td>{row["name"]}</td>");
                html.Append("<td>");
                html.Append($"<button class='btn btn-warning btn-sm' onclick='editProject(\"{row["name"]}\")'>Edit</button>");
                html.Append("&nbsp;");
                html.Append($"<button class='btn btn-danger btn-sm' onclick='deleteProject(\"{row["name"]}\")'>Delete</button>");
                html.Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</table>");

            return html.ToString();
        }

        [WebMethod]
        public static string DeleteData(string name)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Test WHERE name = @name", conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }

        [WebMethod]
        public static string EditData(string oldName, string newName)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE Test SET name = @newName WHERE name = @oldName", conn))
                {
                    cmd.Parameters.AddWithValue("@newName", newName);
                    cmd.Parameters.AddWithValue("@oldName", oldName);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }
    }
}