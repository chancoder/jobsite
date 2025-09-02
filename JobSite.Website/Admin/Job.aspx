
<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="Job.aspx.cs" Inherits="Job" Title="Job List" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Job List</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:UpdatePanel ID="UpdatePanel1" runat="server">
	<ContentTemplate>
		<data:GridViewSearchPanel ID="GridViewSearchPanel1" runat="server" GridViewControlID="GridView1" PersistenceMethod="Session" />
		<br />
		<data:EntityGridView ID="GridView1" runat="server"			
				AutoGenerateColumns="False"					
				OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
				DataSourceID="JobDataSource"
				DataKeyNames="JobNo"
				AllowMultiColumnSorting="false"
				DefaultSortColumnName="" 
				DefaultSortDirection="Ascending"	
				ExcelExportFileName="Export_Job.xls"  		
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" ShowEditButton="True" />				
				<data:HyperLinkField HeaderText="Emp No" DataNavigateUrlFormatString="EmployerEdit.aspx?EmpNo={0}" DataNavigateUrlFields="EmpNo" DataContainer="EmpNoSource" DataTextField="EmpName" />
				<asp:BoundField DataField="JobEmpName" HeaderText="Job Emp Name" SortExpression="[JobEmpName]"  />
				<asp:BoundField DataField="JobTown" HeaderText="Job Town" SortExpression="[JobTown]"  />
				<asp:BoundField DataField="JobPostCode" HeaderText="Job Post Code" SortExpression="[JobPostCode]"  />
				<asp:BoundField DataField="JobCountry" HeaderText="Job Country" SortExpression="[JobCountry]"  />
				<asp:BoundField DataField="JobLat" HeaderText="Job Lat" SortExpression="[JobLat]"  />
				<asp:BoundField DataField="JobLng" HeaderText="Job Lng" SortExpression="[JobLng]"  />
				<asp:BoundField DataField="JobRef" HeaderText="Job Ref" SortExpression="[JobRef]"  />
				<asp:BoundField DataField="JobTitle" HeaderText="Job Title" SortExpression="[JobTitle]"  />
				<asp:BoundField DataField="JobSummary" HeaderText="Job Summary" SortExpression="[JobSummary]"  />

				<asp:templatefield headertext='Job Details Preview'>
				<itemtemplate>
					<ajaxToolkit:ModalPopupExtender id='ModalPopupExtender2' runat='server'
						TargetControlID='LinkButton2' 
						PopupControlID='Panel1' 
						OkControlID='Button1'
						BackgroundCssClass='ModalBackground' 
						DynamicControlID='lblPreview'
						DynamicContextKey='<%# DataBinder.Eval(Container.DataItem, "JobNo") %>'
						DynamicServiceMethod='GetJobDetailsContent' />
					<asp:LinkButton ID='LinkButton2' runat='server' Text='Preview' />
				</itemtemplate>
				</asp:templatefield>
	
				<asp:BoundField DataField="JobStartDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Job Start Date" SortExpression="[JobStartDate]"  />
				<asp:BoundField DataField="JobCloseDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Job Close Date" SortExpression="[JobCloseDate]"  />
				<asp:BoundField DataField="JobExpiryDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Job Expiry Date" SortExpression="[JobExpiryDate]"  />
				<asp:BoundField DataField="JobSalary" HeaderText="Job Salary" SortExpression="[JobSalary]"  />
				<data:HyperLinkField HeaderText="Job Status" DataNavigateUrlFormatString="JobStatusEdit.aspx?JobStatusId={0}" DataNavigateUrlFields="JobStatusId" DataContainer="JobStatusSource" DataTextField="JobStatus" />
				<asp:BoundField DataField="JobRank" HeaderText="Job Rank" SortExpression="[JobRank]"  />
				<data:HyperLinkField HeaderText="Job Category" DataNavigateUrlFormatString="JobCategoryEdit.aspx?JobCategoryId={0}" DataNavigateUrlFields="JobCategoryId" DataContainer="JobCategorySource" DataTextField="JobCategoryName" />
				<asp:BoundField DataField="JobSiteId" HeaderText="Job Site Id" SortExpression="[JobSiteID]"  />
				<asp:BoundField DataField="CreatedBy" HeaderText="Created By" SortExpression="[CreatedBy]"  />
				<asp:BoundField DataField="CreatedDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Created Date" SortExpression="[CreatedDate]"  />
				<asp:BoundField DataField="ChangedBy" HeaderText="Changed By" SortExpression="[ChangedBy]"  />
				<asp:BoundField DataField="ChangedDate" DataFormatString="{0:d}" HtmlEncode="False" HeaderText="Changed Date" SortExpression="[ChangedDate]"  />
			</Columns>
			<EmptyDataTemplate>
				<b>No Job Found!</b>
			</EmptyDataTemplate>
		</data:EntityGridView>
		<br />
		<asp:Button runat="server" ID="btnJob" OnClientClick="javascript:location.href='JobEdit.aspx'; return false;" Text="Add New"></asp:Button>
	</ContentTemplate>
	</asp:UpdatePanel>	
	<asp:Panel ID="Panel1" runat="server" CssClass="popup" >
	    <h2>Content Preview <asp:Button ID="Button1" runat="server"  Text="Close Preview"/></h2><hr /> 
	    <asp:Label ID='lblPreview' runat="server" ></asp:Label>
	</asp:Panel>
		<data:JobDataSource ID="JobDataSource" runat="server"
			SelectMethod="GetPaged"
			EnablePaging="True"
			EnableSorting="True"
			EnableDeepLoad="True"
			>
			<DeepLoadProperties Method="IncludeChildren" Recursive="False">
	            <Types>
					<data:JobProperty Name="JobCategory"/> 
					<data:JobProperty Name="JobStatus"/> 
					<data:JobProperty Name="Employer"/> 
					<%--<data:JobProperty Name="JobStats" />--%>
				</Types>
			</DeepLoadProperties>
			<Parameters>
				<data:CustomParameter Name="WhereClause" Value="" ConvertEmptyStringToNull="false" />
				<data:CustomParameter Name="OrderByClause" Value="" ConvertEmptyStringToNull="false" />
				<asp:ControlParameter Name="PageIndex" ControlID="GridView1" PropertyName="PageIndex" Type="Int32" />
				<asp:ControlParameter Name="PageSize" ControlID="GridView1" PropertyName="PageSize" Type="Int32" />
				<data:CustomParameter Name="RecordCount" Value="0" Type="Int32" />
			</Parameters>
		</data:JobDataSource>
	    		
</asp:Content>



