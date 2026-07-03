<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserForm.aspx.cs" Inherits="Panjim.UserForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Form</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>

    <script type="text/javascript">
        function resetForm() {
            document.getElementById('txtName').value = '';
            document.getElementById('floatingInput').value = '';
            document.getElementById('txtUsername').value = '';
            document.getElementById('floatingPassword').value = '';
            document.getElementById('txtDepartmentType').value = '';
            document.getElementById('DropDownList1').selectedIndex = 0;

            // Reset hidden fields
            document.getElementById('oldName').value = '';
            document.getElementById('oldEmail').value = '';
            document.getElementById('oldUsername').value = '';
            document.getElementById('oldDepartmentType').value = '';
            document.getElementById('oldUdepartment').value = '';
        }

        function editUser(name, email, username, departmentType, department) {
            // Populate the form with the selected user's details for editing
            document.getElementById('txtName').value = name;
            document.getElementById('floatingInput').value = email;
            document.getElementById('txtUsername').value = username;
            document.getElementById('txtDepartmentType').value = departmentType;
            document.getElementById('txtDepartment').value = department;

            // Set the hidden fields with old values for comparison during update
            document.getElementById('oldName').value = name;
            document.getElementById('oldEmail').value = email;
            document.getElementById('oldUsername').value = username;
            document.getElementById('oldDepartmentType').value = departmentType;
            document.getElementById('oldUdepartment').value = department;

            // Set the dropdown list to the correct department
            var dropdown = document.getElementById('DropDownList1');
            for (var i = 0; i < dropdown.options.length; i++) {
                if (dropdown.options[i].text === department) {
                    dropdown.selectedIndex = i;
                    break;
                }
            }
        }

        function deleteUser(name, email, username, departmentType, department) {
            if (confirm('Are you sure you want to delete this user?')) {
                // Call the server-side method to delete the user
                PageMethods.DeleteData(name, email, username, departmentType, department, function (response) {
                    if (response === "Success") {
                        alert('User deleted successfully.');
                        window.location.reload(); // Reload the page to refresh the table
                    } else {
                        alert('Error deleting user.');
                    }
                });
            }
        }
    </script>
    <style type="text/css">
        .btn-primary {
            height: 29px;
        }
    </style>
</head>
<body>
    <div class="container">
        
        <form class="row g-3" runat="server">
            <div class="col-md-6 form-floating">
                <input type="text" runat="server" class="form-control" id="txtName" placeholder="Name" required>
                <label for="txtName">Name</label>
            </div>
            <div class="col-md-6 form-floating">
                <input type="email" runat="server" class="form-control" id="floatingInput" placeholder="Email" required>
                <label for="floatingInput">Email</label>
            </div>
            <div class="col-md-6 form-floating">
                <input type="text" runat="server" class="form-control" id="txtUsername" placeholder="Username" required>
                <label for="txtUsername">Username</label>
            </div>
            <div class="col-md-6 form-floating">
                <input type="password" runat="server" class="form-control" id="floatingPassword" placeholder="Password" required>
                <label for="floatingPassword">Password</label>
            </div>
            <div class="col-md-6 form-floating">
                <input type="text" runat="server" class="form-control" id="txtDepartmentType" placeholder="Department" required>
                <label for="txtDepartmentType">Department</label>
            </div>
            <div class="col-md-4">
                <label for="DropDownList1" class="form-label">Department Type
                </label>
                <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-select" required>
                    <asp:ListItem Text="Select User Type" Value="" />
                    <asp:ListItem Value="Administrator">Administrator</asp:ListItem>
                    <asp:ListItem Value="Indenter">Indenter</asp:ListItem>
                    <asp:ListItem Value="Store">Store</asp:ListItem>
                    <asp:ListItem Value="Purchase">Purchase</asp:ListItem>
                </asp:DropDownList>


            </div>
            <div class="col-12">
                <!-- Hidden fields for holding old data during update -->
                <input type="hidden" runat="server" id="oldName" />
                <input type="hidden" runat="server" id="oldEmail" />
                <input type="hidden" runat="server" id="oldUsername" />
                <input type="hidden" runat="server" id="oldDepartmentType" />
                <input type="hidden" runat="server" id="oldUdepartment" />

                <asp:Button ID="Button2" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="Button2_Click" />
            </div>
        </form>

       
    </div>
</body>
</html>
