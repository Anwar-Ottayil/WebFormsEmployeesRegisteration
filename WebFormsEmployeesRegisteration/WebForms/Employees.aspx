<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employees.aspx.cs" Inherits="WebFormsEmployeesRegisteration.WebForms.Employees" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee List</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">
        <h2 class="text-center mb-4">Employee Records</h2>

        <!-- Search / Filter Section -->
        <div class="card mb-4">
            <div class="card-header">Search Employees</div>
            <div class="card-body">
                <div class="row mb-2">
                    <div class="col-md-4">
                        <asp:TextBox ID="txtSearchEmail" CssClass="form-control" placeholder="Search by Email" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtSearchPhone" CssClass="form-control" placeholder="Search by Phone" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:DropDownList ID="ddlSearchQualification" CssClass="form-control" runat="server">
                            <asp:ListItem Text="--Select Qualification--" Value=""></asp:ListItem>
                            <asp:ListItem Text="Graduation" Value="Graduation"></asp:ListItem>
                            <asp:ListItem Text="Post-Graduation" Value="Post-Graduation"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-2">
                        <asp:Button ID="btnSearch" Text="Search" CssClass="btn btn-primary w-100" runat="server" OnClick="btnSearch_Click" />
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnClear" Text="Clear" CssClass="btn btn-secondary w-100" runat="server" OnClick="btnClear_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- GridView -->
        <asp:GridView ID="gvEmployees" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
            <Columns>
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                <asp:BoundField DataField="Age" HeaderText="Age" />
                <asp:BoundField DataField="Phone" HeaderText="Phone Number" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Gender" HeaderText="Gender" />
                <asp:BoundField DataField="Qualification" HeaderText="Highest Qualification" />
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
