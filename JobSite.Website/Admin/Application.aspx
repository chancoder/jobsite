
<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="Application.aspx.cs" Inherits="Application" Title="Application List" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Application List</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:UpdatePanel ID="UpdatePanel1" runat="server">
	<ContentTemplate>
		<data:GridViewSearchPanel ID="GridViewSearchPanel1" runat="server" GridViewControlID="GridView1" PersistenceMethod="Session" />
		<br />
		<data:EntityGridView ID="GridView1" runat="server"			
				AutoGenerateColumns="False"					
				OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
				DataSourceID="ApplicationDataSource"
				DataKeyNames="ApplicationId"
				AllowMultiColumnSorting="false"
				DefaultSortColumnName="" 
				DefaultSortDirection="Ascending"	
				ExcelExportFileName="Export_Application.xls"  		
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" ShowEditButton="True" />				
				<asp:BoundField DataField="ApplicationUserId" HeaderText="Application User Id" SortExpression="[ApplicationUserID]"  />
				<asp:BoundField DataField="ApplicationEmpNo" HeaderText="Application Emp No" SortExpression="[ApplicationEmpNo]"  />
				<asp:BoundField DataField="ApplicationJobNo" HeaderText="Application Job No" SortExpression="[ApplicationJobNo]"  />
				<asp:BoundField DataField="ApplicationDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Application Date" SortExpression="[ApplicationDate]"  />
				<asp:BoundField DataField="ApplicationStatus" HeaderText="Application Status" SortExpression="[ApplicationStatus]"  />
				<data:BoundRadioButtonField DataField="IsCompleted" HeaderText="Is Completed" SortExpression="[IsCompleted]"  />
				<asp:BoundField DataField="ApplicatonType" HeaderText="Applicaton Type" SortExpression="[ApplicatonType]"  />
			</Columns>
			<EmptyDataTemplate>
				<b>No Application Found!</b>
			</EmptyDataTemplate>
		</data:EntityGridView>
		<br />
		<asp:Button runat="server" ID="btnApplication" OnClientClick="javascript:location.href='ApplicationEdit.aspx'; return false;" Text="Add New"></asp:Button>
	</ContentTemplate>
	</asp:UpdatePanel>	
		<data:ApplicationDataSource ID="ApplicationDataSource" runat="server"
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
		</data:ApplicationDataSource>
	    		
</asp:Content>



