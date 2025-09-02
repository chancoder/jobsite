<%@ page language="C#" masterpagefile="~/MasterPages/Standard.master" autoeventwireup="true" inherits="Recruiter_ImportJob, JobSite.Website" theme="default" %>

<%@ Register src="../Controls/Jobs/ImportDocument.ascx" tagname="ImportDoc" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<meta name="robots" content="noindex, nofollow" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <asp:ScriptManager ID="scriptmanager1" EnablePartialRendering="true" runat="Server" />
    <uc1:ImportDoc ID="ImportDoc1" runat="server" />
 
</asp:Content>