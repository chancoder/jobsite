<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Job.ascx.cs" Inherits="Controls_Jobs_Job" %>
<data:MultiFormView ID="FormView1" DataKeyNames="JobNo" runat="server">

	<ItemTemplate>
	    <div style="float: right;">
	        <a target="_blank" href="http://www.facebook.com/dialog/feed?app_id=102208833204951&redirect_uri=http%3A%2F%2Fwww.getmmjob.com&display=popup&message=Check%20this%20out&link=http%3A%2F%2Fwww.getmmjob.com/job.aspx?jobno=<%# Eval("JobNo") %>&locale=en_GB&description=<%# Eval("JobTitle") %>&picture=http%3A%2F%2Fwww.getmmjob.com%2Fimages%2Fgetmmjob.gif" title="Click here to post about this job on your facebook wall">
	            <img alt="Click here to post about this job on your facebook wall" src="/images/facebook-icon.png" width="32px" height="32px" />
	        </a>	        
	        <a target="_blank" href="http://twitter.com/share" data-text="Check out this Job" data-count="none" title="Click here to post about this job on your twitter">
	            <img alt="Click here to post about this job on your twitter" src="/images/twitter-icon.png" width="32px" height="32px" />
	        </a>
	    </div>
		<div class="jobcontainer">
            <h2><%# Page.Title = Eval("JobTitle").ToString() %></h2>
            <div class="jobdetails"><%# MakeHtml(Eval("JobDetails").ToString()) %></div>
        </div>
	</ItemTemplate>
			
	<EmptyDataTemplate>
		<b>Job not found!</b>
	</EmptyDataTemplate>
				
</data:MultiFormView>
<asp:Panel runat="server" CssClass="jobcontainer" ID="pnlPreview" Visible="false">
    <h2><asp:Literal runat="server" ID="JobTitleLiteral" /></h2>
    <div class="jobdetails"><asp:Literal runat="server" ID="JobDetailsLiteral" /></div>        
</asp:Panel>
		
<data:JobDataSource ID="JobDataSource" runat="server" SelectMethod="GetByJobNo">
	<Parameters>
		<asp:QueryStringParameter Name="JobNo" QueryStringField="JobNo" Type="String" />
	</Parameters>
</data:JobDataSource>