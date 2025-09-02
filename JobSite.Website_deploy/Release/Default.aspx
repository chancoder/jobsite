<%@ page language="C#" masterpagefile="~/MasterPages/standard.master" autoeventwireup="true" inherits="JobSite.Website._Default, JobSite.Website" title="Home" enableviewstate="false" theme="standard" %>
<%@ OutputCache Duration="300"  VaryByParam="none" VaryByCustom="hostheader" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <div style="float: right;">
        <iframe src="http://www.facebook.com/plugins/like.php?app_id=102208833204951&amp;href=www.getmmjob.com&amp;send=false&amp;layout=button_count&amp;width=300&amp;show_faces=false&amp;action=like&amp;colorscheme=dark&amp;font=arial&amp;height=25" scrolling="no" frameborder="0" style="border:none; overflow:hidden; width: 300px; height:25px;" allowTransparency="true"></iframe>
    </div>
    <h2><asp:Literal runat="server" ID="ltTitleMessage" /></h2>
    <div class="banner">Easy to find your job, Easy to add your job<asp:HyperLink runat="server" ID="lnkBrowseAllJob" style="float: right;" NavigateUrl="/JobList.aspx" ToolTip="Browse All Jobs" Text="Browse All Jobs" /></div>
    <br />
    <div class="center"></div>
    <asp:Panel runat="server" ID="pnlJobQuery" CssClass="center" Visible="false">
        <asp:TextBox runat="server" ID="txtSearch" Width="50%" CssClass="homepagecontrol" style="font-size: 1.9em;" />
        <asp:Button runat="server" ID="btnSearch" Text="Search" 
            CssClass="yt-uix-button" onclick="btnSearch_Click"  />
    </asp:Panel>
    <div class="homebrowse">
    <asp:DataList runat="server" ID="JobCategoryList" DataSourceID="JobCategoryDataSource" RepeatColumns="3" RepeatDirection="Vertical" RepeatLayout="Flow" DataKeyField="JobCategoryId" OnItemDataBound="JobCategoryList_ItemDataBound">
        <ItemStyle Width="300px" HorizontalAlign="Left" />
        <ItemTemplate>                
            <a href='<%# String.Format("/JobList.aspx?Cat={0}", Eval("JobCategoryId")) %>'><%# Eval("JobCategoryName")%></a>&nbsp;<asp:Label CssClass="NormalRed" runat="server" ID="JobCountLiteral" Text="" />
        </ItemTemplate>
    </asp:DataList>
    <div class="clear"></div>
    </div>
    <asp:Panel runat="server" ID="pnlGetMMJob" Visible="false" CssClass="homebrowse">                
        <br /><hr /><br />
        <div class="clear"></div>
        <asp:DataList runat="server" ID="JobCategoryListMyanmar" DataSourceID="JobCategoryDataSource" RepeatColumns="3" RepeatDirection="Vertical" RepeatLayout="Flow" DataKeyField="JobCategoryId" OnItemDataBound="JobCategoryList_ItemDataBound">
            <ItemStyle HorizontalAlign="Left" CssClass="myanmar width300" />
            <AlternatingItemStyle HorizontalAlign="Left" CssClass="myanmar width290" />
            <ItemTemplate>                
                <span><a href='<%# String.Format("/JobList.aspx?Cat={0}", Eval("JobCategoryId")) %>'><%# Eval("AlternateName")%></a></span>&nbsp;<asp:Label CssClass="NormalRed" runat="server" ID="JobCountLiteral" Text="" />
            </ItemTemplate>
        </asp:DataList>
        <data:JobCategoryDataSource ID="JobCategoryDataSource" runat="server"
			SelectMethod="GetAll"
			EnableDeepLoad="False"
			>			
		</data:JobCategoryDataSource>
    </asp:Panel>
    <br />
    <div class="clear"></div>
    <br />
    <div class="center">
        <asp:HyperLink runat="server" ID="lnkAddJob" Text="Recruiter: Add a job" CssClass="homepagecontrol" NavigateUrl="~/Register.aspx" />
        |
        <asp:HyperLink runat="server" ID="lnkLoginRecruiter" Text="Recruiter: Login" CssClass="homepagecontrol" NavigateUrl="/User/Login.aspx" />        
    </div>    
</asp:Content>