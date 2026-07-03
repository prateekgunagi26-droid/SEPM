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
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Bind data if necessary
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {

            string number = txtPtNumber.Value;
            string name = txtName.Value;
            string unit = DropDownListUnit.SelectedItem.Text;
            string rate = txtRate.Value;
            string stock = txtStock.Value;

            // Get old values for updating
            string oldnumber = oldNumber.Value;
            string oldname = oldName.Value;
            string oldunit = oldDropDownListUnit.Value;
            string oldrate = oldRate.Value;
            string oldstock = oldStock.Value;

            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                SqlCommand cmd;

                if (!string.IsNullOrEmpty(oldnumber) && !string.IsNullOrEmpty(oldname) && !string.IsNullOrEmpty(oldrate))
                {
                    // Update existing user
                    string updateQuery = @"
                UPDATE additems
                SET ptnumber = @newNumber, name = @newName, unit = @newUnit, rate = @newRate, stock = @newStock
                WHERE ptnumber = @oldNumber AND name = @oldName AND unit = @oldDropDownListUnit AND rate = @oldRate AND stock = @oldStock";

                    cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@newNumber", number);
                    cmd.Parameters.AddWithValue("@newName", name);
                    cmd.Parameters.AddWithValue("@newUnit", unit);
                    cmd.Parameters.AddWithValue("@newRate", rate);
                    cmd.Parameters.AddWithValue("@newStock", stock);

                    cmd.Parameters.AddWithValue("@oldNumber", oldnumber);
                    cmd.Parameters.AddWithValue("@oldName", oldname);
                    cmd.Parameters.AddWithValue("@oldDropDownListUnit", oldunit);
                    cmd.Parameters.AddWithValue("@oldRate", oldrate);
                    cmd.Parameters.AddWithValue("@oldStock", oldstock);

                }
                else
                {
                    // Insert new user
                    string insertQuery = @"
                INSERT INTO additems (ptnumber, name, unit, rate, stock)
                VALUES (@number, @name, @unit, @rate, @stock)";

                    cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@number", number);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@rate", rate);
                    cmd.Parameters.AddWithValue("@stock", stock);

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
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM additems", conn))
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
                html.Append($"<td>{row["ptnumber"]}</td>");
                html.Append($"<td>{row["name"]}</td>");
                html.Append($"<td>{row["unit"]}</td>");
                html.Append($"<td>{row["rate"]}</td>"); // Department Type
                html.Append($"<td>{row["stock"]}</td>");
                html.Append("<td>");
                html.Append($"<button class='btn btn-warning btn-sm' onclick='editUser(\"{row["ptnumber"]}\", \"{row["name"]}\", \"{row["unit"]}\", \"{row["rate"]}\",  \"{row["stock"]}\")'>Edit</button>");
                html.Append("&nbsp;");
                html.Append($"<button class='btn btn-danger btn-sm' onclick='deleteUser(\"{row["ptnumber"]}\", \"{row["name"]}\", \"{row["unit"]}\", \"{row["rate"]}\", \"{row["stock"]}\")'>Delete</button>");
                html.Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</table>");

            return html.ToString();
        }

        [WebMethod]
        public static string DeleteData(string number, string name, string unit, string rate, string stock)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM additems WHERE ptnumber = @number AND name = @name AND unit = @unit AND rate = @rate AND stock = @stock", conn))
                {
                    cmd.Parameters.AddWithValue("@number", number);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@rate", rate);
                    cmd.Parameters.AddWithValue("@stock", stock);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }

        [WebMethod]
        public static string EditData(string oldNumber, string oldName, string oldUnit, string oldRate, string oldStock, string newNumber, string newName, string newUnit, string newRate, string newStock)
        {
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE additems
                      SET ptnumber = @newNumber, name = @newName, unit = @newUnit, rate = @newRatet, stock = @newStock
                      WHERE ptnumber = @oldNumber AND name = @oldName AND unit = @oldDropDownListUnit AND rate = @oldRate  AND stock = @oldStock", conn))
                {
                    cmd.Parameters.AddWithValue("@newNumber", newNumber);
                    cmd.Parameters.AddWithValue("@newName", newName);
                    cmd.Parameters.AddWithValue("@newUnit", newUnit);
                    cmd.Parameters.AddWithValue("@newRate", newRate);
                    cmd.Parameters.AddWithValue("@newStock", newStock);
                    cmd.Parameters.AddWithValue("@oldNumber", oldNumber);
                    cmd.Parameters.AddWithValue("@oldName", oldName);
                    cmd.Parameters.AddWithValue("@oldDropDownListUnit", oldUnit);
                    cmd.Parameters.AddWithValue("@oldRate", oldRate);
                    cmd.Parameters.AddWithValue("@oldStock", oldStock);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            return "Success";
        }
    }
}
