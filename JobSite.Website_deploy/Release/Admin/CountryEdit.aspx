<%@ page language="C#" theme="Default" masterpagefile="~/MasterPages/admin.master" autoeventwireup="true" inherits="CountryEdit, JobSite.Website" title="Country Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Country - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="CountryNo" runat="server" DataSourceID="CountryDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/CountryFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/CountryFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>Country not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:CountryDataSource ID="CountryDataSource" runat="server"
			SelectMethod="GetByCountryNo"
		>
			<Parameters>
				<asp:QueryStringParameter Name="CountryNo" QueryStringField="CountryNo" Type="String" />

			</Parameters>
		</data:CountryDataSource>
		
		<br />

		

</asp:Content>

