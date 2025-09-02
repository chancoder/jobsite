<%@ page language="C#" masterpagefile="~/MasterPages/Standard.master" autoeventwireup="true" inherits="JobSite.Website.User_Login, JobSite.Website" title="Login" theme="default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<meta name="robots" content="noindex, nofollow" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContentHolder" Runat="Server">
    <asp:Login ID="Login1" runat="server" onloggedin="Login1_LoggedIn">
    <LayoutTemplate>
        <div class="formElement">
            <div class="literal"><asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName">User Name:</asp:Label></div>
            <div class="spacerElement">
                <asp:TextBox ID="UserName" runat="server" Width="300px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" 
                    ControlToValidate="UserName" ErrorMessage="User Name is required." 
                    ToolTip="User Name is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="formElement">
            <div class="literal"><asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password">Password:</asp:Label></div>
            <div class="spacerElement">
                <asp:TextBox ID="Password" runat="server" TextMode="Password" Width="300px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" 
                    ControlToValidate="Password" ErrorMessage="Password is required." 
                    ToolTip="Password is required." ValidationGroup="Login1">*</asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="formElement">
            <asp:CheckBox ID="RememberMe" runat="server" Text="Remember me next time." />
        </div>
        <div class="formElement">
        <asp:Button ID="LoginButton" runat="server" CommandName="Login" Text="Login" ValidationGroup="Login1" Width="150px" CssClass="yt-uix-button" />
        <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" Text="Cancel" CausesValidation="false" Width="150px" CssClass="yt-uix-button" OnClick="CancelButton_Click" OnClientClick="javascript: document.location='/';" />
        <div class="clear"></div>
        <span class="mandatory" style="font-size: 1.25em;"><asp:Literal ID="FailureText" runat="server" EnableViewState="False"></asp:Literal></span>
        </div>        
    </LayoutTemplate>
</asp:Login>
</asp:Content>

