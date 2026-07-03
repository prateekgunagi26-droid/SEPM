<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VendorForm.aspx.cs" Inherits="Panjim.Intern.VendorForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Vendor Form</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>
<script type="text/javascript">
    function resetForm() {
        document.getElementById('txtName').value = '';
        document.getElementById('oldName').value = '';
    }
</script>

</head>
<body>
    <div class="container">
        <form class="row g-3" runat="server">
            <div class="col-md-6 form-floating">
                <input type="text" runat="server" class="form-control" id="txtName" placeholder="Name" required>
                <label for="txtName">Name</label>
            </div>

              <div class="col-12">
                <input type="hidden" runat="server" class="form-control" id="oldName" placeholder="">
                <label for="oldName"></label>
                 <asp:Button ID="Button3" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="Button3_Click" />
            </div>
        </form>
    </div>

     <div class="row">
         <div class="col-12">
             <asp:Literal ID="ltlTable" runat="server"></asp:Literal>
         </div>
     </div>
</body>
</html>
