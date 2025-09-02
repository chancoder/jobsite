<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="TbxInvoiceJobEdit.aspx.cs" Inherits="TbxInvoiceJobEdit" Title="TbxInvoiceJob Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Tbx Invoice Job - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="InvoiceId, JobNo" runat="server" DataSourceID="TbxInvoiceJobDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/TbxInvoiceJobFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/TbxInvoiceJobFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>TbxInvoiceJob not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:TbxInvoiceJobDataSource ID="TbxInvoiceJobDataSource" runat="server"
			SelectMethod="GetByInvoiceIdJobNo"
		>
			<Parameters>
				<asp:QueryStringParameter Name="InvoiceId" QueryStringField="InvoiceId" Type="String" />
<asp:QueryStringParameter Name="JobNo" QueryStringField="JobNo" Type="String" />

			</Parameters>
		</data:TbxInvoiceJobDataSource>
		
		<br />


</asp:Content>

