<%@ page language="C#" theme="Default" masterpagefile="~/MasterPages/admin.master" autoeventwireup="true" inherits="ApplicationEdit, JobSite.Website" title="Application Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Application - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="ApplicationId" runat="server" DataSourceID="ApplicationDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/ApplicationFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/ApplicationFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>Application not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:ApplicationDataSource ID="ApplicationDataSource" runat="server"
			SelectMethod="GetByApplicationId"
		>
			<Parameters>
				<asp:QueryStringParameter Name="ApplicationId" QueryStringField="ApplicationId" Type="String" />

			</Parameters>
		</data:ApplicationDataSource>
		
		<br />

		

</asp:Content>

