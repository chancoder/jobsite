<%@ Control Language="C#" AutoEventWireup="true" CodeFile="JobManager.ascx.cs" Inherits="Controls_Recruiter_JobManager" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
	 <data:EntityGridView ID="gvJobs" runat="server"			
		    AutoGenerateColumns="False"							    
		    DataSourceID="JobDataSource"
		    DataKeyNames="JobNo" CssClass="standardgrid"
		    AllowMultiColumnSorting="false"
		    DefaultSortColumnName="" 
		    DefaultSortDirection="Ascending"	
		    ExcelExportFileName="Export_Job.xls"  
		    ExportToExcelText="Export to excel file" AllowExportToExcel="true" 
		    OnRowDataBound="gvJobs_RowDataBound" OnRowCommand="gvJobs_RowCommand"	
	    >
	    <Columns>
		    <asp:TemplateField>
		        <ItemTemplate>
		            <asp:HyperLink ID="EditJobLink" runat="server" Text="Edit" NavigateUrl="/Recruiter/Job.aspx?JobNo={0}" />
		            <asp:HyperLink ID="PayJobLink" runat="server" Text="Pay" NavigateUrl="/PayPal/Post.aspx?JobNo={0}" Visible='<%# Eval("JobStatus").ToString() != "4" && !JobSite.Services.Membership.IsInRole("SuperEmployer") %>' />
		            <asp:LinkButton ID="MakeLiveLink" runat="server" Text="Make LIVE" Visible='<%# Eval("JobStatus").ToString() != "4" && JobSite.Services.Membership.IsInRole("SuperEmployer") %>' CommandArgument='<%# Eval("JobNo") %>' CommandName="MakeLIVE" />
		        </ItemTemplate>
		    </asp:TemplateField>
		    <asp:TemplateField HeaderText="Employer" SortExpression="[JobEmpName]">
		        <ItemTemplate>
		            <asp:Label ID="Label1" runat="server" Text='<%# TrimText(Eval("JobEmpName"),10) %>' ToolTip='<%# Eval("JobEmpName") %>' />
		        </ItemTemplate>
		    </asp:TemplateField>		    
		    <data:HyperLinkField HeaderText="Category" DataContainer="JobCategorySource" DataTextField="JobCategoryName" TrimText="20" SortExpression="[JobCategory]" />		    		    
		    <asp:TemplateField HeaderText="Title" SortExpression="[JobTitle]">
		        <ItemTemplate>
		            <asp:Label ID="Label2" runat="server" Text='<%# TrimText(Eval("JobTitle"),30) %>' ToolTip='<%# Eval("JobTitle") %>' />
		        </ItemTemplate>
		    </asp:TemplateField>
		    <asp:TemplateField HeaderText="Start" SortExpression="[JobStartDate]">
		        <ItemTemplate>
		            <asp:Label ID="Label3" runat="server" Text='<%# GetDateString(Eval("JobStartDate")) %>' ToolTip='<%# Eval("JobStartDate") %>' />
		        </ItemTemplate>
		    </asp:TemplateField>
		    <asp:TemplateField HeaderText="Expiry" SortExpression="[JobExpiryDate]">
		        <ItemTemplate>
		            <asp:Label ID="Label4" runat="server" Text='<%# GetDateString(Eval("JobExpiryDate")) %>' ToolTip='<%# Eval("JobExpiryDate") %>' />
		        </ItemTemplate>
		    </asp:TemplateField>
		    <asp:TemplateField HeaderText="Created" SortExpression="[CreatedDate]">
		        <ItemTemplate>
		            <asp:Label ID="Label5" runat="server" Text='<%# GetDateString(Eval("CreatedDate")) %>' ToolTip='<%# Eval("CreatedDate") %>' />
		        </ItemTemplate>
		    </asp:TemplateField>
		    <data:HyperLinkField HeaderText="Status" DataContainer="JobStatusSource" DataTextField="JobStatus" SortExpression="[JobStatus]" />	    
	    </Columns>
	    <EmptyDataTemplate>
		    <b>No Job Found!</b>
	    </EmptyDataTemplate>
    </data:EntityGridView>
	<br />	
	<asp:HyperLink runat="server" ID="lnkAddJob" Text="Add New Job" NavigateUrl="/Recruiter/Job.aspx" Width="150px" CssClass="yt-uix-button" style="text-decoration: none; text-align: center; font-size: 0.79em; padding-top: 5px;" />
	<asp:HyperLink runat="server" ID="lnkImportJobs" Text="Import Jobs" NavigateUrl="/Recruiter/ImportJob.aspx" Width="150px" CssClass="yt-uix-button" style="text-decoration: none; text-align: center; font-size: 0.79em; padding-top: 5px;" />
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
		<asp:ControlParameter Name="PageIndex" ControlID="gvJobs" PropertyName="PageIndex" Type="Int32" />
		<asp:ControlParameter Name="PageSize" ControlID="gvJobs" PropertyName="PageSize" Type="Int32" />
		<data:CustomParameter Name="RecordCount" Value="0" Type="Int32" />
	</Parameters>
</data:JobDataSource>
</ContentTemplate>
</asp:UpdatePanel>