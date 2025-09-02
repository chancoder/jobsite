<%@ Page Language="C#" MasterPageFile="~/MasterPages/Standard.master" AutoEventWireup="true" CodeFile="JobList.aspx.cs" Inherits="JobSite.Website.JobList" title="Job Search Results" %>
<%@ OutputCache Duration="100" VaryByParam="Cat;search;page" VaryByCustom="hostheader" %>
<%@ Register src="Controls/Jobs/JobList.ascx" tagname="JobList" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="/styles/datatable.css.ashx" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">    
    <a href="/" title="Back to Home or New Search" class="standoutcolor">Back to Home or New Search</a>
    <br /><br />
    <uc1:JobList ID="JobList1" runat="server" />
    <asp:PlaceHolder runat="server" ID="phOutsideJobs">
    <asp:Repeater runat="server" ID="rptRSSJobList">
        <ItemTemplate>
            <div class="jobcontainer">
                <h2><asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Eval("title")%>' NavigateUrl='<%# Eval("link") %>' /></h2>
                <div class="jobdetails"><%# Eval("description")%></div>
                <div class="clear"></div>
                <div style="float: right;"><asp:HyperLink ID="HyperLink2" runat="server" Text="More..." NavigateUrl='<%# Eval("link") %>' /></div>
                <div class="clear"></div>
            </div><br />
        </ItemTemplate>
        <SeparatorTemplate><hr /></SeparatorTemplate>
    </asp:Repeater>
    </asp:PlaceHolder>
    <br /><br />
    <a href="/" title="Back to Home or New Search" class="standoutcolor">Back to Home or New Search</a>
</asp:Content>

