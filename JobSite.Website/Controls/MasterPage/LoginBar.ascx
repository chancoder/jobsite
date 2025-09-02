<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LoginBar.ascx.cs" Inherits="Controls_MasterPage_LoginBar" %>

<div class="top-login-strip-container">
  <div class="top-login-strip-outer">
    <div class="top-login-strip-lhs">
        <asp:PlaceHolder ID="WelcomePanel" runat="server">
            <asp:Literal ID="Literal1" runat="server" Text="Welcome" meta:resourceKey="Welcome" />&nbsp;&nbsp;&nbsp;<asp:hyperLink ID="LoginNameHyperLink" runat="server" NavigateUrl="~/Recruiter/" />
        </asp:PlaceHolder>		  
        <asp:PlaceHolder ID="LanguagePanel" runat="server" Visible="false">
				&nbsp;|&nbsp;<asp:HyperLink ID="EnglishHyperlink" runat="server" Text="English" NavigateUrl="~/My/MyPage.aspx?Language=en-GB"/>&nbsp;|&nbsp;<asp:HyperLink ID="SecondLanguageHyperLink" runat="server" Text="" NavigateUrl="~/My/MyPage.aspx?Language=cy-GB" ></asp:HyperLink>    
		</asp:PlaceHolder>    
    </div>
    <div class="top-login-strip-rhs">			
            <asp:PlaceHolder ID="NotLoggedInPanel" runat="server" Visible="false">                            
                <asp:Panel runat="server" ID="HomePageLoginPanel" DefaultButton="HomePageLogin$LoginButton">
                <asp:Login ID="HomePageLogin" runat="server" DestinationPageUrl="~/My/MyPage.aspx" CssClass="floatLeft" UserNameLabelText="Username" PasswordLabelText="Password" UserNameRequiredErrorMessage="Email Address is required." DisplayRememberMe="False" LoginButtonText="Submit" LoginButtonType="Button">
                    <LayoutTemplate>
                        <asp:Panel runat="server" ID="pnlSubmitOnEnter" DefaultButton="LoginButton" >                            
                            <div class="top-login-description">
                                <asp:Label ID="UsernameLabel" runat="server" Text="Login" AssociatedControlID="Username" meta:resourceKey="EmailAddress" />
                                <asp:RequiredFieldValidator id="UsernameRequiredfieldvalidator" runat="server" ControlToValidate="Username" ErrorMessage="Email Address Required" Text="*" ValidationGroup="Login" Display="Dynamic"  ForeColor="" CssClass="mandatory" SetFocusOnError="true" />
                            </div>
                            <div class="top-login-field">              
                                <asp:TextBox ID="Username" runat="server" Height="15" ValidationGroup="Login" CssClass="top-login-text-field" />
                            </div>
                            <div class="top-login-description">
                                <asp:Label ID="PasswordLiteral" runat="server" Text="Password" AssociatedControlID="Password" meta:resourcekey="Password" />
                                <asp:RequiredFieldValidator id="PasswordRequired" runat="server" ControlToValidate="Password" ErrorMessage="Password Required" Text="*" ValidationGroup="Login" Display="Dynamic" ForeColor="" CssClass="mandatory" SetFocusOnError="true" />
                            </div>
                            <div class="top-login-field">              
                                <asp:TextBox ID="Password" runat="server" TextMode="Password" Height="15" ValidationGroup="Login" CssClass="top-login-text-field" />
                            </div>                            
                            <div class="top-login-description">
                                <asp:Button ID="LoginButton" runat="server" CommandName="Login" ValidationGroup="Login" Text="Go" meta:resourceKey="Go" style="float: left;display: block;border: none; background: none; padding: 0px; margin: 6px 0 0 0; text-decoration: underline; color: #666666; cursor: hand;" />!&nbsp;|&nbsp;<asp:HyperLink ID="HelpHyperLink" NavigateUrl="~/Help.aspx" runat="server" Text="Help" EnableViewState="false" meta:resourceKey="HelpLink" style="text-decoration: underline;" />
                                &nbsp;|&nbsp;<a style="text-decoration: underline;" href="/User/ForgotPassword.aspx"><asp:Literal ID="Literal2" runat="server" Text="Forgotten password?" meta:resourceKey="ForgottenYourPassword" /></a>
                            </div>
                            <asp:PlaceHolder runat="server" ID="ErrorPlaceHolder" Visible="false">
                            <br /><div class="clear"></div>
                            <div class="top-login-description" style="color: #f2913c;" ><asp:Literal ID="FailureText" runat="server" /></div>
                            </asp:PlaceHolder>
								</asp:Panel>
                    </LayoutTemplate>
                </asp:Login>
                </asp:Panel>                
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="LoggedInPanel" runat="server">
            <asp:HyperLink ID="LogoutHyperLink" NavigateUrl="~/User/Logout.aspx" runat="server" Text="Logout" />
            </asp:PlaceHolder>                            
        </div>
    </div>
</div>