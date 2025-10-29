using System;
using System.Web.UI;
using WebFormsEmployeesRegisteration.Services;   // <-- Service Layer

namespace WebFormsEmployeesRegisteration.WebForms
{
    public partial class Employees : System.Web.UI.Page
    {
        private readonly IEmployeeService _employeeService;

        public Employees()
        {
            _employeeService = new EmployeeService();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            var employees = _employeeService.GetAll();   // ✅ FIXED
            gvEmployees.DataSource = employees;
            gvEmployees.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string email = txtSearchEmail.Text.Trim();
            string phone = txtSearchPhone.Text.Trim();
            string qualification = ddlSearchQualification.SelectedValue;

            var result = _employeeService.Search(email, phone, qualification);  // ✅ FIXED
            gvEmployees.DataSource = result;
            gvEmployees.DataBind();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchEmail.Text = string.Empty;
            txtSearchPhone.Text = string.Empty;
            ddlSearchQualification.SelectedIndex = 0;
            BindGrid();
        }

        protected override void OnUnload(EventArgs e)
        {
            base.OnUnload(e);
            (_employeeService as IDisposable)?.Dispose();
        }
    }
}
