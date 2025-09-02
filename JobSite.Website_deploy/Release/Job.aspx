<%@ page language="C#" masterpagefile="~/MasterPages/Standard.master" autoeventwireup="true" inherits="JobSite.Website.Job, JobSite.Website" title="Job" enableviewstate="false" theme="default" %>
<%@ OutputCache Duration="300" VaryByParam="JobNo" VaryByCustom="hostheader" %>

<%@ Register src="Controls/Jobs/Job.ascx" tagname="Job" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <asp:HyperLink runat="server" ID="lnkHeaderBack" ToolTip="Back to Job List" Text="Back to Job List" CssClass="standoutcolor" NavigateUrl="/JobList.aspx" />
    <br /><hr />
    <uc1:Job ID="Job1" runat="server" />    
    <br /><hr /><br />
    <asp:HyperLink runat="server" ID="lnkFooterBack" ToolTip="Back to Job List" Text="Back to Job List" CssClass="standoutcolor" NavigateUrl="/JobList.aspx" />
    <script defer="defer" type="text/javascript" src="http://platform.twitter.com/widgets.js"></script>
</asp:Content>