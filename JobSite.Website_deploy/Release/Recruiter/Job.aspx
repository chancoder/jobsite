<%@ page language="C#" masterpagefile="~/MasterPages/Standard.master" autoeventwireup="true" inherits="Recruiter_Job, JobSite.Website" title="Myanmar Jobs Recruiter: Add or Modify your Job" theme="default" %>
<%@ Register src="~/Controls/Jobs/AddJob.ascx" tagname="AddJob" tagprefix="uc" %>
<%@ Register src="~/Controls/Jobs/AddJob2.ascx" tagname="AddJobPreview" tagprefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<meta name="robots" content="noindex, nofollow" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <asp:ScriptManager ID="scriptmanager1" EnablePartialRendering="true" runat="Server" />
    <asp:UpdatePanel runat="server" ID="EmployerUpdatePanel">    
        <ContentTemplate>    
            <uc:AddJob ID="AddJob1" runat="server" />        
            <uc:AddJobPreview ID="AddJobPreview1" runat="server" Visible="false" />
            <asp:Panel runat="server" ID="pnlCompleted" Visible="false">
                <p><strong><asp:Literal ID="VacancyAddedLabel" runat="server" Text="Your job has now been added and It is LIVE on our web site." /></strong></p>
                <p><asp:Literal ID="Literal1" runat="server" Text="Now, do you want to..." /></p>
				<ul>
					<li><asp:HyperLink runat="server" ID="ViewYourVacancy" NavigateUrl="~/Job.aspx?JobNo={0}" Text="View Your Job" /> on the site.</li>
					<li><asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="/Recruiter/Job.aspx" Text="Post another Job" EnableViewState="False"  /></li>
					<li><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="/Recruiter/ManageJobs.aspx" Text="Manage your Jobs" EnableViewState="False"  /></li>
					<li><asp:HyperLink ID="ReturnMyEteach" runat="server" NavigateUrl="/Recruiter/" Text="Return to 'Recruiter Home'" EnableViewState="False" /></li>
				</ul><br />
                <!--<p><asp:Literal ID="AnyFurtherQueriesLabel" runat="server" Text="If you have any further queries, please consult the" EnableViewState="False" />&nbsp;<asp:HyperLink runat="server" ID="RecruitersHelp" NavigateUrl="#" Text="Help Section" EnableViewState="False" />.</p>-->
            </asp:Panel>     
            <asp:Panel runat="server" ID="pnlIncomplete" Visible="false">
                <p><strong><asp:Literal ID="Literal2" runat="server" Text="Your job has been saved in Pending status. Please go to 'Manage your Jobs' to make a payment online or contact us." /></strong></p>
                <p><asp:Literal ID="Literal3" runat="server" Text="Now, do you want to..." /></p>
				<ul>
					<li><asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="/Recruiter/Job.aspx" Text="Post another Job" EnableViewState="False"  /></li>
					<li><asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="/Recruiter/ManageJobs.aspx" Text="Manage your Jobs" EnableViewState="False"  /></li>
					<li><asp:HyperLink ID="HyperLink6" runat="server" NavigateUrl="/Recruiter/" Text="Return to 'Recruiter Home'" EnableViewState="False" /></li>
				</ul><br />                
            </asp:Panel>            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>