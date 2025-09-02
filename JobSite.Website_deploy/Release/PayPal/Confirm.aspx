<%@ page language="C#" autoeventwireup="true" inherits="PayPal_Confirm, JobSite.Website" theme="default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
<asp:Panel runat="server" ID="CompletedPanel">
    <h2>Thank you for your payment. An invoice has been sent to your email regarding this transaction.</h2>
    <p><strong><asp:Literal ID="VacancyAddedLabel" runat="server" Text="Your job has now been published live." /></strong></p>
    <p><asp:Literal ID="Literal1" runat="server" Text="Now, do you want to..." /></p>
	<ul>
		<li><asp:HyperLink runat="server" ID="ViewYourVacancy" NavigateUrl="~/Job.aspx?JobNo={0}" Text="View Your Job" /> on the site.</li>
		<li><asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="/Register.aspx" Text="Post another Job" EnableViewState="False"  /></li>
		<li><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="/Recruiters/ManageJobs.aspx" Text="Manage your Jobs" EnableViewState="False"  /></li>
		<li><asp:HyperLink ID="ReturnMyEteach" runat="server" NavigateUrl="/Recruiter/" Text="Return to 'Recruiter Home'" EnableViewState="False" /></li>
	</ul><br />
    <!--<p><asp:Literal ID="AnyFurtherQueriesLabel" runat="server" Text="If you have any further queries, please consult the" EnableViewState="False" />&nbsp;<asp:HyperLink runat="server" ID="RecruitersHelp" NavigateUrl="#" Text="Help Section" EnableViewState="False" />.</p>-->
</asp:Panel>
</asp:Content>