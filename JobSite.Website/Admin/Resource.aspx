
<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="Resource.aspx.cs" Inherits="Resource" Title="Resource List" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Resource List</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:UpdatePanel ID="UpdatePanel1" runat="server">
	<ContentTemplate>
		<data:GridViewSearchPanel ID="GridViewSearchPanel1" runat="server" GridViewControlID="GridView1" PersistenceMethod="Session" />
		<br />
		<data:EntityGridView ID="GridView1" runat="server"			
				AutoGenerateColumns="False"					
				OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
				DataSourceID="ResourceDataSource"
				DataKeyNames="ResourceName, ResourceCulture, ResourceSiteId"
				AllowMultiColumnSorting="false"
				DefaultSortColumnName="" 
				DefaultSortDirection="Ascending"	
				ExcelExportFileName="Export_Resource.xls"  		
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" ShowEditButton="True" />				
				<asp:BoundField DataField="ResourceName" HeaderText="Resource Name" SortExpression="[ResourceName]" ReadOnly="True" />
				<asp:BoundField DataField="ResourceValue" HeaderText="Resource Value" SortExpression="[ResourceValue]"  />
				<asp:BoundField DataField="ResourceCulture" HeaderText="Resource Culture" SortExpression="[ResourceCulture]" ReadOnly="True" />
				<asp:BoundField DataField="ResourceSiteId" HeaderText="Resource Site Id" SortExpression="[ResourceSiteID]" ReadOnly="True" />
				<asp:BoundField DataField="ResourceTextValue" HeaderText="Resource Text Value" SortExpression=""  />
			</Columns>
			<EmptyDataTemplate>
				<b>No Resource Found!</b>
			</EmptyDataTemplate>
		</data:EntityGridView>
		<br />
		<asp:Button runat="server" ID="btnResource" OnClientClick="javascript:location.href='ResourceEdit.aspx'; return false;" Text="Add New"></asp:Button>
	</ContentTemplate>
	</asp:UpdatePanel>	
		<data:ResourceDataSource ID="ResourceDataSource" runat="server"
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
		</data:ResourceDataSource>
	    		
</asp:Content>



