<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RaiseIndent.aspx.cs" Inherits="Panjim.Intern.Raise_Indent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title></title>
     <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
        }
        .container {
            max-width: 800px;
            margin: 20px auto;
            padding: 20px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h1 {
            text-align: center;
            font-size: 24px;
            margin-bottom: 20px;
        }
        .grid-container {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
            margin-bottom: 20px;
        }
        .indent-info {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }
        table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
        }
        table th, table td {
            padding: 8px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }
        table th {
            background-color: #f9f9f9;
        }
        .form-group {
            margin-bottom: 20px;
        }
        .form-group label {
            margin-right: 10px;
        }
        .form-group input[type="radio"] {
            margin-right: 5px;
        }
        .submit-btn {
            display: block;
            width: 100px;
            margin: 0 auto;
            padding: 10px 0;
            background-color: #007bff;
            color: #fff;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            text-align: center;
        }
        .submit-btn:hover {
            background-color: #0056b3;
        }
        .dropdown, .add-item-btn, .add-btn, input[type="text"], input[type="date"] {
            width: 100%;
            padding: 8px;
            box-sizing: border-box;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>RAISE INDENT</h1>

            <div class="grid-container">
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="dropdown" required>
                    <asp:ListItem Text="Select Department" Value="" />
                    <asp:ListItem Value="Indenter">Safety</asp:ListItem>
                    <asp:ListItem Value="Store">Pharma</asp:ListItem>
                    <asp:ListItem Value="Purchase">IT</asp:ListItem>
                     <asp:ListItem Value="Purchase">Construction Project</asp:ListItem>
                </asp:DropDownList>
                <div class="indent-info">
                    <div>Indent no.</div>
                    <div>Date: <asp:Label ID="lblDate" runat="server"></asp:Label></div>
                </div>
            </div>

           

            <table>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Name of material</th>
                        <th>Specification</th>
                        <th>Available stock</th>
                        <th>Rate</th>
                        <th>Required Quantity</th>
                        <th>Unit</th>
                        <th>Total price</th>
                        <th>Remarks</th>
                       
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>1</td>
                        <td>
                            <asp:DropDownList ID="ddlMaterial" runat="server" CssClass="dropdown"  required>
                                <asp:ListItem Text="Add" Value="" />
                                <asp:ListItem Value="Indenter">Concrete Bags</asp:ListItem>
                                <asp:ListItem Value="Store">Cement</asp:ListItem>
                                <asp:ListItem Value="Purchase">Roofing Nails</asp:ListItem>
                                 <asp:ListItem Value="Purchase">Adhesive</asp:ListItem>
                                <asp:ListItem Value="Purchase">Insulation Rolls</asp:ListItem>
                                <asp:ListItem Value="Purchase">Steel</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td><asp:TextBox ID="txtSpecification" runat="server"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtAvailableStock" runat="server" Enabled="false"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtRate" runat="server" Enabled="false"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtRequiredQuantity" runat="server"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtUnit" runat="server"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtTotalPrice" runat="server" Enabled="false"  required></asp:TextBox></td>
                        <td><asp:TextBox ID="txtRemarks" runat="server"  required></asp:TextBox></td>
                
                    </tr>
                </tbody>
            </table>

            <div class="form-group">
                <label>Requirement status:</label>
                <asp:RadioButton ID="rbMostUrgent" runat="server" GroupName="Status" Text="Most urgent"/>
                <asp:RadioButton ID="rbUrgent" runat="server" GroupName="Status" Text="Urgent"/><br /><br />
                <label>Required within:<asp:TextBox ID="txtRequiredWithin" runat="server" TextMode="Date" required></asp:TextBox></label>
            </div>

            <div class="form-group">
                <label for="prepared-by">Prepared by:</label>
                <asp:TextBox ID="txtPreparedBy" runat="server" Text="indenter" Enabled="false"  required></asp:TextBox>
            </div>

            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="submit-btn" OnClick="btnSubmit_Click" />
        </div>
    </form>
</body>
</html>
