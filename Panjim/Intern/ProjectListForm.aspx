<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProjectListForm.aspx.cs" Inherits="Panjim.Intern.ProjectListForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Project List Form</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous"/>

<script type="text/javascript">
    function resetForm() {
        document.getElementById('txtPname').value = '';
        document.getElementById('oldPname').value = '';
    }
</script>
</head>
<body>
    <div class="container">
     <form class="row g-3" runat="server">
         <div class="col-md-6 form-floating">
             <input type="text" runat="server" class="form-control" id="txtPname" placeholder="Project name" required>
             <label for="txtPname">Project Name</label>
         </div>

            <div class="col-12">
            <input type="hidden" runat="server" class="form-control" id="oldPname" placeholder="">
            <label for="oldPname"></label>
     <asp:Button ID="Button4" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="Button4_Click" />
</div>
     </form>
        <div class="row">
    <div class="col-12">
        <asp:Literal ID="ltlTable" runat="server"></asp:Literal>
    </div>
</div>

 </div>
</body>
</html>
