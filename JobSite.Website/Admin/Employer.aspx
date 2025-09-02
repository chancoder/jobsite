
<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="Employer.aspx.cs" Inherits="Employer" Title="Employer List" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Employer List</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:UpdatePanel ID="UpdatePanel1" runat="server">
	<ContentTemplate>
		<data:GridViewSearchPanel ID="GridViewSearchPanel1" runat="server" GridViewControlID="GridView1" PersistenceMethod="Session" />
		<br />
		<data:EntityGridView ID="GridView1" runat="server"			
				AutoGenerateColumns="False"					
				OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
				DataSourceID="EmployerDataSource"
				DataKeyNames="EmpNo"
				AllowMultiColumnSorting="false"
				DefaultSortColumnName="" 
				DefaultSortDirection="Ascending"	
				ExcelExportFileName="Export_Employer.xls"  		
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" ShowEditButton="True" />				
				<asp:BoundField DataField="EmpNo" HeaderText="Emp No" SortExpression="[EmpNo]" ReadOnly="True" />
				<asp:BoundField DataField="EmpName" HeaderText="Emp Name" SortExpression="[EmpName]"  />
				<asp:BoundField DataField="EmpAddress1" HeaderText="Emp Address1" SortExpression="[EmpAddress1]"  />
				<asp:BoundField DataField="EmpAddress2" HeaderText="Emp Address2" SortExpression="[EmpAddress2]"  />
				<asp:BoundField DataField="EmpTown" HeaderText="Emp Town" SortExpression="[EmpTown]"  />
				<asp:BoundField DataField="EmpPostCode" HeaderText="Emp Post Code" SortExpression="[EmpPostCode]"  />
				<asp:BoundField DataField="EmpLat" HeaderText="Emp Lat" SortExpression="[EmpLat]"  />
				<asp:BoundField DataField="EmpLng" HeaderText="Emp Lng" SortExpression="[EmpLng]"  />
				<asp:BoundField DataField="EmpCountry" HeaderText="Emp Country" SortExpression="[EmpCountry]"  />
				<asp:BoundField DataField="EmpTelephone" HeaderText="Emp Telephone" SortExpression="[EmpTelephone]"  />
				<asp:BoundField DataField="EmpFax" HeaderText="Emp Fax" SortExpression="[EmpFax]"  />
				<asp:BoundField DataField="EmpEmail" HeaderText="Emp Email" SortExpression="[EmpEmail]"  />
				<asp:BoundField DataField="EmpWebsite" HeaderText="Emp Website" SortExpression="[EmpWebsite]"  />

				<asp:templatefield headertext='Emp Details Preview'>
				<itemtemplate>
					<ajaxToolkit:ModalPopupExtender id='ModalPopupExtender1' runat='server'
						TargetControlID='LinkButton1' 
						PopupControlID='Panel1' 
						OkControlID='Button1'
						BackgroundCssClass='ModalBackground' 
						DynamicControlID='lblPreview'
						DynamicContextKey='<%# DataBinder.Eval(Container.DataItem, "EmpNo") %>'
						DynamicServiceMethod='GetEmpDetailsContent' />
					<asp:LinkButton ID='LinkButton1' runat='server' Text='Preview' />
				</itemtemplate>
				</asp:templatefield>
	
				<asp:BoundField DataField="EmpSiteId" HeaderText="Emp Site Id" SortExpression="[EmpSiteID]"  />
				<asp:BoundField DataField="CreatedBy" HeaderText="Created By" SortExpression="[CreatedBy]"  />
				<asp:BoundField DataField="CreatedDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Created Date" SortExpression="[CreatedDate]"  />
				<asp:BoundField DataField="ChangedBy" HeaderText="Changed By" SortExpression="[ChangedBy]"  />
				<asp:BoundField DataField="ChangedDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Changed Date" SortExpression="[ChangedDate]"  />
			</Columns>
			<EmptyDataTemplate>
				<b>No Employer Found!</b>
			</EmptyDataTemplate>
		</data:EntityGridView>
		<br />
		<asp:Button runat="server" ID="btnEmployer" OnClientClick="javascript:location.href='EmployerEdit.aspx'; return false;" Text="Add New"></asp:Button>
	</ContentTemplate>
	</asp:UpdatePanel>	
	<asp:Panel ID="Panel1" runat="server" CssClass="popup" >
	    <h2>Content Preview <asp:Button ID="Button1" runat="server"  Text="Close Preview"/></h2><hr /> 
	    <asp:Label ID='lblPreview' runat="server" ></asp:Label>
	</asp:Panel>
		<data:EmployerDataSource ID="EmployerDataSource" runat="server"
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
		</data:EmployerDataSource>
	    		
</asp:Content>



