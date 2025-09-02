<%@ control language="C#" autoeventwireup="true" inherits="Controls_Jobs_ImportDocument, JobSite.Website" %>
<%@ Register src="AddJob.ascx" tagname="AddJob" tagprefix="uc1" %>
<div style="padding: 10px; vertical-align: middle;">
<asp:Label runat="server" ID="lblImportingFile" Text="Please select your excel file to import" style="vertical-align: top;" AssociatedControlID="fuImportingFile" />
<asp:FileUpload runat="server" ID="fuImportingFile" />
<asp:Button runat="server" Text="Preview" ID="btnPreview" Width="100px" OnClick="btnPreview_Click" CssClass="yt-uix-button" />
<br /><div class="clear></div>
<asp:RequiredFieldValidator runat="server" ID="rfvFileUpload" ErrorMessage="Please select an excel file to import" ControlToValidate="fuImportingFile" />
<asp:Label runat="server" ID="lblError" ForeColor="Red" />
</div>
<uc1:AddJob ID="AddJob1" runat="server" Visible="false" />
<asp:Panel runat="server" ID="pnlGrid" style="WIDTH: 900px; HEIGHT: 600px; overflow: auto;">
<asp:GridView runat="server" ID="gvExcelSheet" AutoGenerateColumns="true" 
    Height="100%" Width="100%" onrowdatabound="gvExcelSheet_RowDataBound" GridLines="Both" BorderStyle="Solid" BorderColor="Black" BorderWidth="2px" RowStyle-BorderColor="Black">     
</asp:GridView> 
</asp:Panel>