<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ItemsForm.aspx.cs" Inherits="Panjim.Intern.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Item Form</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>

    <script type="text/javascript">
        function resetForm() {
            document.getElementById('txtPtNumber').value = '';
            document.getElementById('txtName').value = '';
            document.getElementById('DropDownListUnit').selectedIndex = 0;
            document.getElementById('txtRate').value = '';
            document.getElementById('txtStock').value = '';

            // Reset hidden fields
            document.getElementById('oldNumber').value = '';
            document.getElementById('oldName').value = '';
            document.getElementById('oldDropDownListUnit').value = '';
            document.getElementById('oldRate').value = '';
            document.getElementById('oldStock').value = '';
            
        }

        function editUser(name, email, username, departmentType, department) {
            // Populate the form with the selected user's details for editing
            document.getElementById('txtPtNumber').value = number;
            document.getElementById('txtName').value = name;
            document.getElementById('DropDownListUnit').value = unit;
            document.getElementById('txtRate').value = rate;
            document.getElementById('txtStock').value = stock;
           

            // Set the hidden fields with old values for comparison during update
            document.getElementById('oldNumber').value = number;
            document.getElementById('oldName').value = name;
            document.getElementById('oldDropDownListUnit').value = unit;
            document.getElementById('oldRate').value = rate;
            document.getElementById('oldStock').value = stock;
            

            // Set the dropdown list to the correct department
            var dropdown = document.getElementById('DropDownListUnit');
            for (var i = 0; i < dropdown.options.length; i++) {
                if (dropdown.options[i].text === unit) {
                    dropdown.selectedIndex = i;
                    break;
                }
            }
        }

        function deleteUser(number, name, unit, rate, stock) {
            if (confirm('Are you sure you want to delete this user?')) {
                // Call the server-side method to delete the user
                PageMethods.DeleteData(number, name, unit, rate, stock, function (response) {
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


        <form class="row g-3" runat="server"> 
  <div class="col-md-6 form-floating">
    <input type="text" runat="server" class="form-control" id="txtPtNumber" placeholder="Part Number" required/>
  <label for="txtPtNumber">Part Number</label>
  </div>
  <div class="col-md-6 form-floating">
   <input type="text" runat="server" class="form-control" id="txtName" placeholder="Name" required/>
  <label for="txtName">Name</label>
  </div>
        
  <div class="col-md-4">
    <label for="inputUnit" class="form-label">Unit</label>
      <asp:DropDownList ID="DropDownListUnit" runat="server" CssClass="form-select" required>
          <asp:ListItem>Select Unit</asp:ListItem>
          <asp:ListItem>NOS</asp:ListItem>
          <asp:ListItem>BOX</asp:ListItem>
          <asp:ListItem>PKT</asp:ListItem>
      </asp:DropDownList>
  </div>
<div class="col-md-6 form-floating">
  <input type="text" runat="server" class="form-control" id="txtRate" placeholder="Rate" required/>
<label for="txtRate">Rate</label>
    </div>
      
    <div class="col-md-6 form-floating">
  <input type="text" runat="server" class="form-control" id="txtStock" placeholder="Stock" required/>
<label for="txtStock">Stock</label>
</div>
 
  <div class="col-12">
       <input type="hidden" runat="server" id="oldNumber" />
       <input type="hidden" runat="server" id="oldName" />
       <input type="hidden" runat="server" id="oldDropDownListUnit" />
       <input type="hidden" runat="server" id="oldRate" />
      <input type="hidden" runat="server" id="oldStock" />
     <asp:Button ID="Button3" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="Button3_Click" />
 </div>
</form>
        
</body>
</html>
