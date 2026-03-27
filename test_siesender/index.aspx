<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Async="true" Inherits="test_siesender.index" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <center>
        <div>
            <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server"></asp:GridView>
          </asp:Panel>
        </div>
        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Enviar" />
            </center>
    </form>
</body>
</html>
