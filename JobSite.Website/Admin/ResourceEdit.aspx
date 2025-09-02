<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="ResourceEdit.aspx.cs" Inherits="ResourceEdit" Title="Resource Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Resource - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="ResourceName, ResourceCulture, ResourceSiteId" runat="server" DataSourceID="ResourceDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/ResourceFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/ResourceFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>Resource not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:ResourceDataSource ID="ResourceDataSource" runat="server"
			SelectMethod="GetByResourceNameResourceCultureResourceSiteId"
		>
			<Parameters>
				<asp:QueryStringParameter Name="ResourceName" QueryStringField="ResourceName" Type="String" />
<asp:QueryStringParameter Name="ResourceCulture" QueryStringField="ResourceCulture" Type="String" />
<asp:QueryStringParameter Name="ResourceSiteId" QueryStringField="ResourceSiteId" Type="String" />

			</Parameters>
		</data:ResourceDataSource>
		
		<br />


</asp:Content>

