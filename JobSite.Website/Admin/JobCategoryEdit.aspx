<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="JobCategoryEdit.aspx.cs" Inherits="JobCategoryEdit" Title="JobCategory Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Job Category - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="JobCategoryId" runat="server" DataSourceID="JobCategoryDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/JobCategoryFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/JobCategoryFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>JobCategory not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:JobCategoryDataSource ID="JobCategoryDataSource" runat="server"
			SelectMethod="GetByJobCategoryId"
		>
			<Parameters>
				<asp:QueryStringParameter Name="JobCategoryId" QueryStringField="JobCategoryId" Type="String" />

			</Parameters>
		</data:JobCategoryDataSource>
		
		<br />

		<asp:Panel ID="JobPanel2" runat="server" CssClass="collapsePanelHeader"> 
			<div style="padding:5px; cursor: pointer; vertical-align: middle;">
				<div style="float: left; vertical-align: middle;"><asp:Image ID="JobImage" runat="server" ImageUrl="~/images/expand_blue.jpg"/></div>
				<div style="float: left; padding-left: 5px;">Job Details</div>
				<div style="float: left; margin-left: 20px;"><asp:Label ID="JobLabel" runat="server" /></div>
			</div>
		</asp:Panel>	
		<asp:Panel ID="JobPanel1" runat="server" CssClass="collapsePanel" Height="0">
		<data:EntityGridView ID="GridViewJob1" runat="server"
			AutoGenerateColumns="False"	
			OnSelectedIndexChanged="GridViewJob1_SelectedIndexChanged"			 			 
			DataSourceID="JobDataSource1"
			DataKeyNames="JobNo"
			AllowMultiColumnSorting="false"
			DefaultSortColumnName="" 
			DefaultSortDirection="Ascending"	
			ExcelExportFileName="Export_Job.xls"  		
			Visible='<%# (FormView1.DefaultMode == FormViewMode.Insert) ? false : true %>'	
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" />
				<data:HyperLinkField HeaderText="Emp No" DataNavigateUrlFormatString="EmployerEdit.aspx?EmpNo={0}" DataNavigateUrlFields="EmpNo" DataContainer="EmpNoSource" DataTextField="EmpName" />
				<asp:BoundField DataField="JobEmpName" HeaderText="Job Emp Name" SortExpression="[JobEmpName]" />				
				<asp:BoundField DataField="JobTown" HeaderText="Job Town" SortExpression="[JobTown]" />				
				<asp:BoundField DataField="JobPostCode" HeaderText="Job Post Code" SortExpression="[JobPostCode]" />				
				<asp:BoundField DataField="JobCountry" HeaderText="Job Country" SortExpression="[JobCountry]" />				
				<asp:BoundField DataField="JobLat" HeaderText="Job Lat" SortExpression="[JobLat]" />				
				<asp:BoundField DataField="JobLng" HeaderText="Job Lng" SortExpression="[JobLng]" />				
				<asp:BoundField DataField="JobRef" HeaderText="Job Ref" SortExpression="[JobRef]" />				
				<asp:BoundField DataField="JobTitle" HeaderText="Job Title" SortExpression="[JobTitle]" />				
				<asp:BoundField DataField="JobSummary" HeaderText="Job Summary" SortExpression="[JobSummary]" />				
				<asp:BoundField DataField="JobDetails" HeaderText="Job Details" SortExpression="[JobDetails]" />				
				<asp:BoundField DataField="JobStartDate" HeaderText="Job Start Date" SortExpression="[JobStartDate]" />				
				<asp:BoundField DataField="JobCloseDate" HeaderText="Job Close Date" SortExpression="[JobCloseDate]" />				
				<asp:BoundField DataField="JobExpiryDate" HeaderText="Job Expiry Date" SortExpression="[JobExpiryDate]" />				
				<asp:BoundField DataField="JobSalary" HeaderText="Job Salary" SortExpression="[JobSalary]" />				
				<data:HyperLinkField HeaderText="Job Status" DataNavigateUrlFormatString="JobStatusEdit.aspx?JobStatusId={0}" DataNavigateUrlFields="JobStatusId" DataContainer="JobStatusSource" DataTextField="JobStatus" />
				<asp:BoundField DataField="JobRank" HeaderText="Job Rank" SortExpression="[JobRank]" />				
				<data:HyperLinkField HeaderText="Job Category" DataNavigateUrlFormatString="JobCategoryEdit.aspx?JobCategoryId={0}" DataNavigateUrlFields="JobCategoryId" DataContainer="JobCategorySource" DataTextField="JobCategoryName" />
				<asp:BoundField DataField="JobSiteId" HeaderText="Job Site Id" SortExpression="[JobSiteID]" />				
				<asp:BoundField DataField="CreatedBy" HeaderText="Created By" SortExpression="[CreatedBy]" />				
				<asp:BoundField DataField="CreatedDate" HeaderText="Created Date" SortExpression="[CreatedDate]" />				
				<asp:BoundField DataField="ChangedBy" HeaderText="Changed By" SortExpression="[ChangedBy]" />				
				<asp:BoundField DataField="ChangedDate" HeaderText="Changed Date" SortExpression="[ChangedDate]" />				
			</Columns>
			<EmptyDataTemplate>
				<b>No Job Found! </b>
				<asp:HyperLink runat="server" ID="hypJob" NavigateUrl="~/admin/JobEdit.aspx">Add New</asp:HyperLink>
			</EmptyDataTemplate>
		</data:EntityGridView>					
		
		<data:JobDataSource ID="JobDataSource1" runat="server" SelectMethod="Find"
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
				<data:SqlParameter Name="Parameters">
					<Filters>
						<data:JobFilter  Column="JobCategory" QueryStringField="JobCategoryId" /> 
					</Filters>
				</data:SqlParameter>
				<data:CustomParameter Name="OrderByClause" Value="" ConvertEmptyStringToNull="false" /> 
		    </Parameters>
		</data:JobDataSource>		
		
		<br />
		</asp:Panel>
		
<ajaxToolkit:CollapsiblePanelExtender ID="cpeJob" runat="Server" TargetControlID="JobPanel1"
            ExpandControlID="JobPanel2" CollapseControlID="JobPanel2" Collapsed="True"
            TextLabelID="JobLabel" ExpandedText="(Hide Details...)" CollapsedText="(Show Details...)"
            ImageControlID="JobImage" ExpandedImage="~/images/collapse_blue.jpg" CollapsedImage="~/images/expand_blue.jpg"
            SuppressPostBack="true"/>


</asp:Content>

