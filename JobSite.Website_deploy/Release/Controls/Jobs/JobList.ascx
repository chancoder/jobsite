<%@ control language="C#" autoeventwireup="true" inherits="Controls_Jobs_JobList, JobSite.Website" %>
<asp:Panel runat="server" ID="pnlPagingTop" CssClass="pagingRecruiterHolder" EnableViewState="true">    
</asp:Panel>							
<div class="clear"></div>
<asp:Repeater runat="server" ID="rptJobListRepeater">
    <ItemTemplate>
        <div class="jobcontainer">
            <h2 class="jobtitle"><asp:HyperLink ID="HyperLink1" runat="server" Text='<%# Eval("JobTitle")%>' NavigateUrl='<%# String.Format("/Job.aspx?JobNo={0}", Eval("JobNo")) %>' /></h2>
            <div class="jobdetails"><%# GetJobSummary(Eval("JobSummary")) %>&nbsp;&nbsp;<asp:HyperLink CssClass="morelink" runat="server" Text="More..." NavigateUrl='<%# String.Format("/Job.aspx?JobNo={0}", Eval("JobNo")) %>' /></div>
        </div>
    </ItemTemplate>
</asp:Repeater>
<asp:Panel runat="server" ID="pnlNoRecruiters">There are no jobs matching the criteria.</asp:Panel>
<div class="clear"></div>
<asp:Panel runat="server" ID="pnlPagingBottom" CssClass="pagingRecruiterHolder" EnableViewState="true" />							