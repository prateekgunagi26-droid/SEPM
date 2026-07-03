    <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Panjim.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Registration Form</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous">
</head>
<body>
    
    <div class="container">
      <div class="alert alert-success" role="alert">
  <h4 class="alert-heading">Please Sign up Here</h4>
  <p>Please enter your information correct.</p>
  
</div>
        <form class="row g-3" runat="server"> 
  <div class="col-md-6 form-floating">
  <input type="email" runat="server" class="form-control" id="floatingInput" placeholder="name@example.com" required>
      <label for="floatingInput">Email address</label>
  </div>

  <div class="col-md-6 form-floating">
  <input type="password" runat="server" class="form-control" id="floatingPassword" placeholder="Password" required>
  <label for="floatingPassword">Password</label>
  </div>

 <div class="col-md-6 form-floating">
 <input type="text" runat="server" class="form-control" id="txtFname" placeholder="Fardeen" required>
 <label for="txtFname">First Name</label>
 </div>

 <div class="col-md-6 form-floating">
  <input type="text" runat="server" class="form-control" id="txtLname" placeholder="khan" required>
  <label for="txtLname">Last Name</label>
 </div>

  <div class="col-12">
    <label for="<%= txtAdd.ClientID %>" class="form-label">Address</label>
      <asp:TextBox ID="txtAdd" runat="server" CssClass="form-control" required></asp:TextBox>
  </div>
 
  <div class="col-md-4">
    <label for="<%= txtAdd.ClientID %>" class="form-label">Country</label>
      <asp:TextBox ID="txtCtry" runat="server" CssClass="form-control" required></asp:TextBox>
  </div>
  <div class="col-md-4">
    <label for="<%= txtAdd.ClientID %>" class="form-label">Gender</label>
      <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-select" required>

          <asp:ListItem>Select Gender</asp:ListItem>
          <asp:ListItem>Male</asp:ListItem>
          <asp:ListItem>Female</asp:ListItem>
          <asp:ListItem>Other</asp:ListItem>
          <asp:ListItem></asp:ListItem> 
      </asp:DropDownList>
  </div>
  <div class="col-md-4">
    <label for="<%= txtAdd.ClientID %>" class="form-label">Phone</label>
      <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" required></asp:TextBox>
  </div>
 
  <div class="col-12">
      <asp:Button ID="Button1" runat="server" Text="Signup" CssClass="btn btn-primary" OnClick="Button1_Click" />
  </div>
</form>
  </div>

</body>
</html>
