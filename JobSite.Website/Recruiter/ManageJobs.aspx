<%@ Page Language="C#" MasterPageFile="~/MasterPages/Standard.master" AutoEventWireup="true" CodeFile="ManageJobs.aspx.cs" Inherits="Recruiter_ManageJobs" Title="Myanmar Jobs Recruiter : Manage your Jobs" %>

<%@ Register src="../Controls/Recruiter/JobManager.ascx" tagname="JobManager" tagprefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <asp:ScriptManager ID="scriptmanager1" EnablePartialRendering="true" runat="Server" />
    <uc:JobManager ID="JobManager1" runat="server" />
       
</asp:Content>