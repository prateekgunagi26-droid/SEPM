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
    public partial class MyIndents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetData();
            }
        }
        [WebMethod]
        public static List<dynamic> GetData()
        {
            DataTable dt = new DataTable();
            string connString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
        SELECT 
            ri.Id, 
            ri.Department, 
            ri.Material, 
            ri.DateRaised, 
            ri.RequiredQuantity,
            ai.rate,
            (ri.RequiredQuantity * ai.rate) AS TotalCost
        FROM 
            raiseindent ri
        INNER JOIN 
            additems ai ON ri.Material = ai.name;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        sda.Fill(dt);
                        conn.Close();
                    }
                }
            }

            List<dynamic> result = new List<dynamic>();

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new
                {
                    Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                    Department = row["Department"] != DBNull.Value ? row["Department"].ToString() : string.Empty,
                    Material = row["Material"] != DBNull.Value ? row["Material"].ToString() : string.Empty,
                    DateRaised = row["DateRaised"] != DBNull.Value ? Convert.ToDateTime(row["DateRaised"]).ToString("yyyy-MM-dd") : string.Empty,
                    TotalCost = row["TotalCost"] != DBNull.Value ? Convert.ToDecimal(row["TotalCost"]).ToString("C") : "0"
                });
            }

            return result;
        }
    }
}