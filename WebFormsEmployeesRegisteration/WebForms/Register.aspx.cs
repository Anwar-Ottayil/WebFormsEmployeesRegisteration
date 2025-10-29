using System;
using System.IO;
using System.Web.UI;
using WebFormsEmployeesRegisteration.Models;
using WebFormsEmployeesRegisteration.Services;

namespace WebFormsEmployeesRegisteration.WebForms
{
    public partial class Register : System.Web.UI.Page
    {
        private readonly IEmployeeService _employeeService;

        public Register()
        {
            _employeeService = new EmployeeService();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    ShowMessage("First Name and Last Name are required.", false);
                    return;
                }

                int? age = null;
                if (int.TryParse(txtAge.Text.Trim(), out int parsedAge))
                    age = parsedAge;

                string gender = rblGender.SelectedValue;

                string filePath = null;
                if (fuUpload.HasFile)   // ✅ Corrected
                {
                    string uploadsFolder = Server.MapPath("~/Uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff")
                                            + Path.GetExtension(fuUpload.FileName); // ✅ Corrected

                    string fullPath = Path.Combine(uploadsFolder, uniqueFileName);
                    fuUpload.SaveAs(fullPath);  // ✅ Corrected

                    filePath = "~/Uploads/" + uniqueFileName;
                }

                var employee = new Employee
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Age = age,
                    Phone = txtPhone.Text.Trim(),
                    Gender = gender,
                    Email = txtEmail.Text.Trim(),
                    Qualification = ddlQualification.SelectedValue,
                    FilePath = filePath
                };

                var savedEmployee = _employeeService.Add(employee);

                if (savedEmployee != null && savedEmployee.Id > 0)
                {
                    ShowMessage("Employee Registered Successfully " , true);
                }
                else
                {
                    ShowMessage("Failed to save employee details.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.ForeColor = isSuccess ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            Response.Redirect("Employees.aspx");
        }

    }
}
