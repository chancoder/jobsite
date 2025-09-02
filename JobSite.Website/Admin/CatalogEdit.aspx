<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="CatalogEdit.aspx.cs" Inherits="CatalogEdit" Title="Catalog Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Catalog - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="Keyword, JobCollectiveId" runat="server" DataSourceID="CatalogDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/CatalogFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/CatalogFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>Catalog not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:CatalogDataSource ID="CatalogDataSource" runat="server"
			SelectMethod="GetByKeywordJobCollectiveId"
		>
			<Parameters>
				<asp:QueryStringParameter Name="Keyword" QueryStringField="Keyword" Type="String" />
<asp:QueryStringParameter Name="JobCollectiveId" QueryStringField="JobCollectiveId" Type="String" />

			</Parameters>
		</data:CatalogDataSource>
		
		<br />


</asp:Content>

