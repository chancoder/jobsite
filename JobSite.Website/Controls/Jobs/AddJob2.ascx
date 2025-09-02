<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AddJob2.ascx.cs" Inherits="Controls_Jobs_AddJob2" %>
<data:MultiFormView ID="FormView1" DataKeyNames="JobNo, JobStatus" runat="server">

	<ItemTemplate>
		<div class="jobcontainer">
            <h2><%# Eval("JobTitle")%></h2>
            <div class="jobdetails"><%# MakeHtml(Eval("JobDetails").ToString()) %></div>
        </div>
	</ItemTemplate>
			
	<EmptyDataTemplate>
		<b>Job not found!</b>
	</EmptyDataTemplate>
				
</data:MultiFormView>
<br /><div class="clear"></div><br />
<div style="padding: 10px; background-color: #FF7F00; color: #ffffff;">
    <strong>Promotion Code:</strong>    
    <asp:TextBox runat="server" ID="txtPromotionCode" Width="150px" />
    <asp:CustomValidator runat="server" ID="PromotionValidator" Text="Invalid promotion code, please leave blank to continue normally." ErrorMessage="Invalid promotion code, please leave blank to continue normally." OnServerValidate="PromotionValidator_ServerValidate" ValidationGroup="PreviewValidation" ForeColor="White" />
</div>
<div style="padding: 10px; background-color: #FF7F00; color: #ffffff;">
    <strong>Type "PROMOLAUNCH" in promotion code and your job advertisement is FREE OF CHARGE.</strong>        
</div>
<br /><div class="clear"></div><br />
<div class="centerform">
    <asp:Button runat="server" CausesValidation="false" ID="btnPrevious" Text="Change or Modify" Width="200px" CssClass="yt-uix-button" OnClick="btnPrevious_Click" />&nbsp;&nbsp;    
    <asp:Button runat="server" ID="btnNext" Text="Pay and Finish" Width="200px" CausesValidation="true" OnClick="btnNext_Click" CommandName="Pay" CssClass="yt-uix-button" ValidationGroup="PreviewValidation" />&nbsp;&nbsp;
    <asp:Button runat="server" CausesValidation="false" ID="btnCancel" Text="Cancel" Width="200px" OnClientClick="javascript: document.location='/Recruiter/';return false;" CssClass="yt-uix-button" />
</div>
<asp:Panel runat="server" CssClass="jobcontainer" ID="pnlPreview" Visible="false">
    <h2><asp:Literal runat="server" ID="JobTitleLiteral" /></h2>
    <div class="jobdetails"><asp:Literal runat="server" ID="JobDetailsLiteral" /></div>        
</asp:Panel>
		
<data:JobDataSource ID="JobDataSource" runat="server" SelectMethod="GetByJobNo">
	<Parameters>
		<asp:QueryStringParameter Name="JobNo" QueryStringField="JobNo" Type="String" />
	</Parameters>
</data:JobDataSource>