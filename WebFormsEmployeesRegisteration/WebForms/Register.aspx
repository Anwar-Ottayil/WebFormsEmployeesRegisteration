<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="WebFormsEmployeesRegisteration.WebForms.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Registration</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-5">
        <div class="card p-4 shadow-lg">
            <h2 class="text-center mb-4">Employee Registration Form</h2>

            <div class="row mb-3">
                <div class="col-md-6">
                    <label>First Name</label>
                    <asp:TextBox ID="txtFirstName" CssClass="form-control" runat="server" />
                </div>
                <div class="col-md-6">
                    <label>Last Name</label>
                    <asp:TextBox ID="txtLastName" CssClass="form-control" runat="server" />
                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-4">
                    <label>Age</label>
                    <asp:TextBox ID="txtAge" CssClass="form-control" TextMode="Number" runat="server" />
                </div>
                <div class="col-md-4">
                    <label>Phone Number</label>
                    <asp:TextBox ID="txtPhone" CssClass="form-control" runat="server" />
                </div>
                <div class="col-md-4">
                    <label>Email</label>
                    <asp:TextBox ID="txtEmail" CssClass="form-control" TextMode="Email" runat="server" />
                </div>
            </div>

            <div class="mb-3">
                <label>Gender</label><br />
                <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal" CssClass="form-check">
                    <asp:ListItem Text=" Male" Value="Male"></asp:ListItem>
                    <asp:ListItem Text=" Female" Value="Female"></asp:ListItem>
                    <asp:ListItem Text=" Other" Value="Other"></asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div class="mb-3">
                <label>Highest Qualification</label>
                <asp:DropDownList ID="ddlQualification" CssClass="form-control" runat="server">
                    <asp:ListItem Text="--Select Qualification--" Value=""></asp:ListItem>
                    <asp:ListItem Text="Graduation" Value="Graduation"></asp:ListItem>
                    <asp:ListItem Text="Post-Graduation" Value="Post-Graduation"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="mb-3">
                <label>Upload Document / Profile Photo</label>
                <asp:FileUpload ID="fuUpload" CssClass="form-control" runat="server" />
            </div>

            <div class="text-center">
    <asp:Button ID="btnSubmit" Text="Register" CssClass="btn btn-success w-25" runat="server" OnClick="btnSubmit_Click" />
    <asp:Button ID="btnViewAll" Text="View All Employees" CssClass="btn btn-primary w-25 ms-2" runat="server" OnClick="btnViewAll_Click" />
    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="d-block mt-3 fw-bold"></asp:Label>
</div>


        </div>
    </form>
</body>
</html>
