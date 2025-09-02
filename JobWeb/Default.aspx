<%@ Page Language="VB" MasterPageFile="~/MasterPages/Standard.master" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="_Default" Title="Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <div class="banner">Easy to find your job, Easy to add your job</div>
    <br />
    <div class="center"></div>
    <div class="center">
        <asp:TextBox runat="server" ID="txtSearch" Width="50%" CssClass="homepagecontrol" />
        <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="homepagecontrol" />
    </div>
    <br />
    <div class="center"></div>
    <br />
    <div class="watermark">Example: "accountant in new york", "nurse in california", "civil engineer in dubai", "english teacher in nigeria", "english teacher in asia"</div>
    <br />
    <br />
    <div class="center"></div>
    <br />
    <br />
    <div class="center">
        <asp:HyperLink runat="server" ID="lnkAddJob" Text="Recruiter: Add a job" CssClass="homepagecontrol" NavigateUrl="~/Register.aspx" />
        |
        <asp:HyperLink runat="server" ID="lnkLoginRecruiter" Text="Recruiter: Login" CssClass="homepagecontrol" NavigateUrl="~/Login.aspx" />        
    </div>
</asp:Content>