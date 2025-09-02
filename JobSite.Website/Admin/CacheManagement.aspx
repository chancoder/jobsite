<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CacheManagement.aspx.cs" Inherits="Admin_CacheManagement" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Literal runat=server ID="ltMessage" />
        <br /><br /><br />
        <asp:Button runat="server" id="btnClear" Text="Clear Cache" OnClick="btnClear_Click" />
    </div>
    </form>
</body>
</html>
