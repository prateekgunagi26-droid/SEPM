using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Panjim.Intern
{
    public partial class Raise_Indent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Set the current date
                lblDate.Text = DateTime.Now.ToString("dd-MM-yyyy");
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string department = ddlDepartment.SelectedItem.Text;
            string material = ddlMaterial.SelectedItem.Text;
            string specification = txtSpecification.Text;
            decimal availableStock = string.IsNullOrEmpty(txtAvailableStock.Text) ? 0 : Convert.ToDecimal(txtAvailableStock.Text);
            decimal rate = string.IsNullOrEmpty(txtRate.Text) ? 0 : Convert.ToDecimal(txtRate.Text);
            int requiredQuantity = string.IsNullOrEmpty(txtRequiredQuantity.Text) ? 0 : Convert.ToInt32(txtRequiredQuantity.Text);
            string unit = txtUnit.Text;
            decimal totalPrice = string.IsNullOrEmpty(txtTotalPrice.Text) ? 0 : Convert.ToDecimal(txtTotalPrice.Text);
            string remarks = txtRemarks.Text;
            string requirementStatus = rbMostUrgent.Checked ? "Most urgent" : "Urgent";
            DateTime? requiredWithin = string.IsNullOrEmpty(txtRequiredWithin.Text) ? (DateTime?)null : Convert.ToDateTime(txtRequiredWithin.Text);
            string preparedBy = txtPreparedBy.Text;
            DateTime dateRaised = DateTime.Now.Date;

            // Connection string from Web.config
            string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

            // SQL to insert data
            string query = "INSERT INTO raiseindent (Department, Material, Specification, AvailableStock, Rate, RequiredQuantity, Unit, TotalPrice, Remarks, RequirementStatus, RequiredWithin, PreparedBy, DateRaised) " +
                           "VALUES (@Department, @Material, @Specification, @AvailableStock, @Rate, @RequiredQuantity, @Unit, @TotalPrice, @Remarks, @RequirementStatus, @RequiredWithin, @PreparedBy, @DateRaised)";

            // Insert data into the database
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Department", department);
                    cmd.Parameters.AddWithValue("@Material", material);
                    cmd.Parameters.AddWithValue("@Specification", specification);
                    cmd.Parameters.AddWithValue("@AvailableStock", availableStock);
                    cmd.Parameters.AddWithValue("@Rate", rate);
                    cmd.Parameters.AddWithValue("@RequiredQuantity", requiredQuantity);
                    cmd.Parameters.AddWithValue("@Unit", unit);
                    cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    cmd.Parameters.AddWithValue("@Remarks", remarks);
                    cmd.Parameters.AddWithValue("@RequirementStatus", requirementStatus);
                    cmd.Parameters.AddWithValue("@RequiredWithin", requiredWithin.HasValue ? (object)requiredWithin.Value.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("@PreparedBy", preparedBy);
                    cmd.Parameters.AddWithValue("@DateRaised", dateRaised);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        Response.Write("<script>alert('Saved successfully');</script>");

                        // Reset the form fields
                        ResetForm();
                    }
                    catch (Exception ex)
                    {
                        // Handle the error
                        Response.Write($"<script>alert('An error occurred: {ex.Message}');</script>");
                    }
                }
            }
        }

        private void ResetForm()
        {
            ddlDepartment.SelectedIndex = 0;  // Reset dropdown to default item
            ddlMaterial.SelectedIndex = 0;    // Reset dropdown to default item
            txtSpecification.Text = string.Empty;
            txtAvailableStock.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtRequiredQuantity.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtTotalPrice.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            rbMostUrgent.Checked = false;
            rbUrgent.Checked = false;
            txtRequiredWithin.Text = string.Empty;
            txtPreparedBy.Text = string.Empty;
        }
    }
}
