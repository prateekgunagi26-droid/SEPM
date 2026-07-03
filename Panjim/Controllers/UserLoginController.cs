using System;
using System.Linq;
using System.Web.Mvc;
using Panjim.Models;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Security;

namespace Panjim.Controllers
{
    public class UserLoginController : Controller
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        // GET: UserLogin
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(User user)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Use a case-sensitive collation to ensure case sensitivity in the comparison
                    string query = @"
                SELECT username 
                FROM adduser 
                WHERE username COLLATE SQL_Latin1_General_CP1_CS_AS = @Username 
                AND password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Password", user.Password);

                    // Execute the query and get the username if valid
                    string username = (string)cmd.ExecuteScalar();

                    if (username != null)
                    {
                        // Redirect based on username
                        if (username == "admin")
                        {
                            return Redirect("/Intern/Admin.html");
                        }
                        else if (username == "indenter")
                        {
                            return Redirect("/Intern/Indenter.html");
                        }
                        else if (username == "stores")
                        {
                            return Redirect("/Intern/Stores.html");
                        }
                        else
                        {
                            // Default redirection if username does not match any condition
                            return Redirect("/Intern/Purchase.html");
                        }
                    }
                    else
                    {
                        ViewBag.Message = "Invalid username or password.";
                    }

                    conn.Close();
                }
            }

            return View(user);
        }



        [HttpPost]
        public ActionResult Logout()
        {
            // Clear the authentication ticket or session
            Session.Clear();  // Clear the session data
            Session.Abandon(); // Abandon the session
            FormsAuthentication.SignOut(); // Sign out the user

            // Redirect to the login page
            return RedirectToAction("Login");
        }
    }
}
