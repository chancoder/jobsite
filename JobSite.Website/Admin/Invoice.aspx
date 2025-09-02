
<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="Invoice.aspx.cs" Inherits="Invoice" Title="Invoice List" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Invoice List</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:UpdatePanel ID="UpdatePanel1" runat="server">
	<ContentTemplate>
		<data:GridViewSearchPanel ID="GridViewSearchPanel1" runat="server" GridViewControlID="GridView1" PersistenceMethod="Session" />
		<br />
		<data:EntityGridView ID="GridView1" runat="server"			
				AutoGenerateColumns="False"					
				OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
				DataSourceID="InvoiceDataSource"
				DataKeyNames="InvoiceId"
				AllowMultiColumnSorting="false"
				DefaultSortColumnName="" 
				DefaultSortDirection="Ascending"	
				ExcelExportFileName="Export_Invoice.xls"  		
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" ShowEditButton="True" />				
				<asp:BoundField DataField="InvType" HeaderText="Inv Type" SortExpression="[InvType]"  />
				<asp:BoundField DataField="InvDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Inv Date" SortExpression="[InvDate]"  />
				<asp:BoundField DataField="InvEmpNo" HeaderText="Inv Emp No" SortExpression="[InvEmpNo]"  />
				<asp:BoundField DataField="InvStatus" HeaderText="Inv Status" SortExpression="[InvStatus]"  />
				<asp:BoundField DataField="InvTotal" HeaderText="Inv Total" SortExpression="[InvTotal]"  />
				<asp:BoundField DataField="InvCurrency" HeaderText="Inv Currency" SortExpression="[InvCurrency]"  />
				<asp:BoundField DataField="InvMerchantTxId" HeaderText="Inv Merchant Tx Id" SortExpression="[InvMerchantTxID]"  />
				<asp:BoundField DataField="InvMerchantTxStatus" HeaderText="Inv Merchant Tx Status" SortExpression="[InvMerchantTxStatus]"  />
				<asp:BoundField DataField="InvMerchantStatus" HeaderText="Inv Merchant Status" SortExpression="[InvMerchantStatus]"  />
				<asp:BoundField DataField="InvMerchantGross" HeaderText="Inv Merchant Gross" SortExpression="[InvMerchantGross]"  />
				<asp:BoundField DataField="InvMerchantFee" HeaderText="Inv Merchant Fee" SortExpression="[InvMerchantFee]"  />
				<asp:BoundField DataField="InvMerchantExchangeRate" HeaderText="Inv Merchant Exchange Rate" SortExpression="[InvMerchantExchangeRate]"  />
			</Columns>
			<EmptyDataTemplate>
				<b>No Invoice Found!</b>
			</EmptyDataTemplate>
		</data:EntityGridView>
		<br />
		<asp:Button runat="server" ID="btnInvoice" OnClientClick="javascript:location.href='InvoiceEdit.aspx'; return false;" Text="Add New"></asp:Button>
	</ContentTemplate>
	</asp:UpdatePanel>	
		<data:InvoiceDataSource ID="InvoiceDataSource" runat="server"
			SelectMethod="GetPaged"
			EnablePaging="True"
			EnableSorting="True"
		>
			<Parameters>
				<data:CustomParameter Name="WhereClause" Value="" ConvertEmptyStringToNull="false" />
				<data:CustomParameter Name="OrderByClause" Value="" ConvertEmptyStringToNull="false" />
				<asp:ControlParameter Name="PageIndex" ControlID="GridView1" PropertyName="PageIndex" Type="Int32" />
				<asp:ControlParameter Name="PageSize" ControlID="GridView1" PropertyName="PageSize" Type="Int32" />
				<data:CustomParameter Name="RecordCount" Value="0" Type="Int32" />
			</Parameters>
		</data:InvoiceDataSource>
	    		
</asp:Content>



