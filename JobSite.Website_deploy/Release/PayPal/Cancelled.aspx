<%@ page language="C#" autoeventwireup="true" masterpagefile="~/MasterPages/Standard.master" inherits="PayPal_Cancelled, JobSite.Website" theme="default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
<asp:Panel runat="server" ID="CompletedPanel" Visible="false">
    <p><strong><asp:Literal ID="VacancyAddedLabel" runat="server" Text="Your payment has been unsuccessful at the moment. It may be due to following reasons," /></strong></p>
    <p><asp:Literal ID="litReason" runat="server" Text="" /></p>
    <p><asp:Literal ID="Literal1" runat="server" Text="Now, do you want to..." /></p>
	<ul>
		<li><asp:HyperLink runat="server" ID="MakePaymentLink" NavigateUrl="/PayPal/Post.aspx?JobNo={0}" Text="Try pay for it again" />.</li>
		<li><asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="/Register.aspx" Text="Post another Job" EnableViewState="False"  /></li>
		<li><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="/Recruiters/ManageJobs.aspx" Text="Manage your Jobs" EnableViewState="False"  /></li>
		<li><asp:HyperLink ID="ReturnMyEteach" runat="server" NavigateUrl="/Recruiter/" Text="Return to 'Recruiter Home'" EnableViewState="False" /></li>
	</ul><br />
    <!--<p><asp:Literal ID="AnyFurtherQueriesLabel" runat="server" Text="If you have any further queries, please consult the" EnableViewState="False" />&nbsp;<asp:HyperLink runat="server" ID="RecruitersHelp" NavigateUrl="#" Text="Help Section" EnableViewState="False" />.</p>-->
</asp:Panel>
</asp:Content>
