<%@ Control Language="C#" AutoEventWireup="true" CodeFile="JobList.ascx.cs" Inherits="Controls_Jobs_JobList" %>
<%@ Register Namespace="JobSite.WebControls" TagPrefix="JSW" %>

<asp:Panel runat="server" ID="pnlPagingTop" CssClass="dataTables_wrapper" style="min-height: 0px;" >    
    <JSW:Paging runat="server" ID="PagingTop" AllowPostBack="false" CssClass="table-bottom" style="height: 28px;" OnPageChanged="Paging_PageChanged" />
    <div class="clear"></div>
</asp:Panel>							
<div class="clear"></div>
<asp:Repeater runat="server" ID="rptJobListRepeater">
    <ItemTemplate>
        <div class="jobcontainer">
            <h2 class="jobtitle"><asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Eval("JobTitle")%>' NavigateUrl='<%# String.Format("/Job.aspx?JobNo={0}", Eval("JobNo")) %>' /></h2>
            <div class="jobdetails"><%# GetJobSummary(Eval("JobSummary")) %></div>
            <div class="clear"></div>
            <div style="float: right;"><asp:HyperLink ID="HyperLink2" CssClass="morelink" runat="server" Text="More..." NavigateUrl='<%# String.Format("/Job.aspx?JobNo={0}", Eval("JobNo")) %>' /></div>
            <div class="clear"></div>            
        </div><br />
    </ItemTemplate>
    <SeparatorTemplate><hr /></SeparatorTemplate>
</asp:Repeater>
<asp:Panel runat="server" ID="pnlNoRecruiters">There are no jobs matching the criteria.</asp:Panel>
<div class="clear"></div>
<asp:Panel runat="server" ID="pnlPagingBottom" CssClass="dataTables_wrapper" style="min-height: 0px;" >
    <JSW:Paging runat="server" ID="PagingBottom" AllowPostBack="false" CssClass="table-bottom" style="height: 28px;" OnPageChanged="Paging_PageChanged" />
    <div class="clear"></div>
</asp:Panel>							