using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.Services;
using System.Web.UI;

namespace Panjim
{
    public partial class UserForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Bind data if necessary
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string name = txtName.Value;
            string email = floatingInput.Value;
            string username = txtUsername.Value;
            string password = floatingPassword.Value;
            string departmentType = txtDepartmentType.Value;
            string department = DropDownList1.SelectedItem.Text;

            // Get old values for updating
            string oldname = oldName.Value;
            string oldemail = oldEmail.Value;
            string oldusername = oldUsername.Value;
            string olddepartmentType = oldDepartmentType.Value;
            string olddepartment = oldUdepartment.Value;

            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand cmd;

                if (!string.IsNullOrEmpty(oldname) && !string.IsNullOrEmpty(oldemail) && !string.IsNullOrEmpty(oldusername))
                {
                    // Update existing user
                    string updateQuery = @"
                UPDATE adduser
                SET name = @newName, email = @newEmail, username = @newUsername, udepartment = @newDepartmentType, department = @newDepartment
                WHERE name = @oldName AND email = @oldEmail AND username = @oldUsername AND udepartment = @oldDepartmentType AND department = @oldDepartment";

                    cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@newName", name);
                    cmd.Parameters.AddWithValue("@newEmail", email);
                    cmd.Parameters.AddWithValue("@newUsername", username);
                    cmd.Parameters.AddWithValue("@newDepartmentType", departmentType);
                    cmd.Parameters.AddWithValue("@newDepartment", department);
                    cmd.Parameters.AddWithValue("@oldName", oldname);
                    cmd.Parameters.AddWithValue("@oldEmail", oldemail);
                    cmd.Parameters.AddWithValue("@oldUsername", oldusername);
                    cmd.Parameters.AddWithValue("@oldDepartmentType", olddepartmentType);
                    cmd.Parameters.AddWithValue("@oldDepartment", olddepartment);
                }
                else
                {
                    // Insert new user
                    string insertQuery = @"
                INSERT INTO adduser (name, email, username, password, udepartment, department)
                VALUES (@name, @email, @username, @password, @departmentType, @department)";

                    cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@departmentType", departmentType);
                    cmd.Parameters.AddWithValue("@department", department);
                }

                cmd.ExecuteNonQuery();
                con.Close();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Saved successfully.'); resetForm();", true);
            }
        }

        [WebMethod]
        public static string GetData()
        {
            DataTable dt = new DataTable();
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM adduser", conn))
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
            html.Append("<table class='table table-bordered'>");
            foreach (DataRow row in dt.Rows)
            {
                html.Append("<tr>");
                html.Append($"<td>{row["name"]}</td>");
                html.Append($"<td>{row["email"]}</td>");
                html.Append($"<td>{row["username"]}</td>");
                html.Append($"<td>{row["udepartment"]}</td>"); // Department Type
                html.Append($"<td>{row["department"]}</td>");
                html.Append("<td>");
                html.Append($"<button class='btn btn-warning btn-sm' onclick='editUser(\"{row["name"]}\", \"{row["email"]}\", \"{row["username"]}\", \"{row["udepartment"]}\", \"{row["department"]}\")'>Edit</button>");
                html.Append("&nbsp;");
                html.Append($"<button class='btn btn-danger btn-sm' onclick='deleteUser(\"{row["name"]}\", \"{row["email"]}\", \"{row["username"]}\", \"{row["udepartment"]}\", \"{row["department"]}\")'>Delete</button>");
                html.Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</table>");

            return html.ToString();
        }

        [WebMethod]
        public static string DeleteData(string name, string email, string username, string departmentType, string department)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM adduser WHERE name = @name AND email = @email AND username = @username AND udepartment = @departmentType AND department = @department", conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@departmentType", departmentType);
                    cmd.Parameters.AddWithValue("@department", department);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }

        [WebMethod]
        public static string EditData(string oldName, string oldEmail, string oldUsername, string oldDepartmentType, string oldDepartment, string newName, string newEmail, string newUsername, string newDepartmentType, string newDepartment)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE adduser 
                      SET name = @newName, email = @newEmail, username = @newUsername, udepartment = @newDepartmentType, department = @newDepartment 
                      WHERE name = @oldName AND email = @oldEmail AND username = @oldUsername AND udepartment = @oldDepartmentType AND department = @oldDepartment", conn))
                {
                    cmd.Parameters.AddWithValue("@newName", newName);
                    cmd.Parameters.AddWithValue("@newEmail", newEmail);
                    cmd.Parameters.AddWithValue("@newUsername", newUsername);
                    cmd.Parameters.AddWithValue("@newDepartmentType", newDepartmentType);
                    cmd.Parameters.AddWithValue("@newDepartment", newDepartment);
                    cmd.Parameters.AddWithValue("@oldName", oldName);
                    cmd.Parameters.AddWithValue("@oldEmail", oldEmail);
                    cmd.Parameters.AddWithValue("@oldUsername", oldUsername);
                    cmd.Parameters.AddWithValue("@oldDepartmentType", oldDepartmentType);
                    cmd.Parameters.AddWithValue("@oldDepartment", oldDepartment);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }
    }
}
