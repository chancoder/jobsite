<%@ page language="C#" masterpagefile="~/MasterPages/Standard.master" autoeventwireup="true" inherits="JobSite.Website.JobList, JobSite.Website" title="Job Search Results" theme="default" %>
<%@ OutputCache Duration="300" VaryByParam="Cat,search" VaryByCustom="hostheader" %>
<%@ Register src="Controls/Jobs/JobList.ascx" tagname="JobList" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">    
    <a href="/" title="Back to Home or New Search" class="standoutcolor">Back to Home or New Search</a>
    <br /><hr /><br />
    <uc1:JobList ID="JobList1" runat="server" />
    <asp:PlaceHolder runat="server" ID="phOutsideJobs">
    <asp:Repeater runat="server" ID="rptRSSJobList">
        <ItemTemplate>
            <div class="jobcontainer">
                <h2><asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Eval("title")%>' NavigateUrl='<%# Eval("link") %>' /></h2>
                <div class="jobdetails"><%# Eval("description")%>&nbsp;&nbsp;<asp:HyperLink ID="HyperLink2" runat="server" Text="More..." NavigateUrl='<%# Eval("link") %>' /></div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    </asp:PlaceHolder>
    <br /><hr /><br />
    <a href="/" title="Back to Home or New Search" class="standoutcolor">Back to Home or New Search</a>
</asp:Content>

