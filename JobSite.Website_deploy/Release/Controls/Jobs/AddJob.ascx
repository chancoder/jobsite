<%@ control language="C#" autoeventwireup="true" inherits="Controls_Jobs_AddJob, JobSite.Website" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<div class="container">
    <div style="padding: 10px; background-color: #FF7F00;color: #ffffff;">
        <strong style="text-decoration: line-through;">Job advertising on our site only cost <asp:Literal runat="server" ID="ltCostMessage" /> per job.</strong>    
        <ul style="text-decoration: line-through;">
            <li>Total of 60 days or less live on our site for maximum exposure.</li>
            <li>No hassle for candidates or recruiters for lengthy and complicated registration.</li>
            <li>Enter your job information, Preview how it look, Pay for it one time.(That's all, we promise.</li>
        </ul>
        <strong>It's FREE FOR ALL limited duration only.</strong>
    </div>
    <asp:PlaceHolder runat="server" ID="EmployerPlaceHolder" >
    <asp:Panel runat="server" ID="pnlEmail" CssClass="formElement">
        <div class="literal">
            <asp:Label ID="lbldataEmail" runat="server" Text="Email Address:" AssociatedControlID="dataEmail" /></div>
        <div class="spacerElement">
            <asp:TextBox runat="server" ID="dataEmail" MaxLength="50" CssClass="datatextcontrol"></asp:TextBox>
            <asp:RequiredFieldValidator ID="EmailAddressRequiredFieldValidator" runat="server" ControlToValidate="dataEmail" ErrorMessage="Required" Display="Dynamic" ValidationGroup="AddJobValidation" />
	        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"	ControlToValidate="dataEmail" ErrorMessage="Invalid" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="AddJobValidation" />	            
            </div>
        <asp:PlaceHolder runat="server" ID="phPassword" Visible="false">
            <div class="literal">
                <asp:Label ID="lbldataPassword" runat="server" Text="Password:" AssociatedControlID="dataPassword" /></div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataPassword" TextMode="Password" MaxLength="50" CssClass="datatextcontrol"></asp:TextBox>                                                
                </div>
                <span style="color: Red;">Forgot your password?&nbsp;</span><br /><asp:LinkButton runat="server" ID="lnkForgotPassword" Text="Click here" OnClick="lnkForgotPassword_Click" /><span>&nbsp;to resend.</span>            
        </asp:PlaceHolder>
        <div class="clear"></div>
        <asp:CustomValidator runat="server" ID="EmailCustomValidator" ControlToValidate="dataEmail" Display="Dynamic" ValidationGroup="AddJobValidation" OnServerValidate="EmailCustomValidator_ServerValidate" />        
        <asp:Label runat="server" ID="lblSentMessage" Text="Your password is being sent to your email address, please check in your inbox(as well as your spam or junk box to be sure)." Visible="false" />
    </asp:Panel>
    <div class="clear"></div>
    <div class="formElement">
        <div class="literal">
            <asp:Label ID="lbldataJobEmpName" runat="server" Text="Employer Name:" AssociatedControlID="dataJobEmpName" /></div>
        <div class="spacerElement">
            <asp:TextBox runat="server" ID="dataJobEmpName" MaxLength="50" Width="475px"></asp:TextBox></div>
    </div>    
    <div class="clear"></div>
    </asp:PlaceHolder>
    <div class="formElement">
        <div class="literal">
            <asp:Label ID="lbldataJobTitle" runat="server" Text="Job Title:" AssociatedControlID="dataJobTitle" /></div>
        <div class="spacerElement">
            <asp:TextBox runat="server" ID="dataJobTitle" MaxLength="100" Width="475px"></asp:TextBox><asp:RequiredFieldValidator
                ID="ReqVal_dataJobTitle" runat="server" Display="Dynamic" ControlToValidate="dataJobTitle" ValidationGroup="AddJobValidation"
                ErrorMessage="Required"></asp:RequiredFieldValidator></div>
    </div>
    <div class="formElement">
        <div class="literal"><asp:Label ID="lbldataJobSummary" runat="server" Text="Job Summary:" AssociatedControlID="dataJobSummary" /></div>
        <div class="spacerElement">
        <asp:TextBox runat="server" ID="dataJobSummary" MaxLength="200" Width="475px"></asp:TextBox>
        </div>
    </div>
    <asp:Panel runat="server" ID="pnlJobCategory" CssClass="formElement">
        <div class="literal"><asp:Label ID="Label1" runat="server" Text="Job Category:" AssociatedControlID="dataJobCategory" /></div>
        <div class="spacerElement">
            <data:EntityDropDownList runat="server" ID="dataJobCategory" DataSourceID="JobCategoryJobCategoryDataSource" DataTextField="JobCategoryName" DataValueField="JobCategoryId" AppendNullItem="true" Required="false" NullItemText="< Please Choose ...>" Width="475px" />
            <data:JobCategoryDataSource ID="JobCategoryJobCategoryDataSource" runat="server" SelectMethod="GetAll"  />            
            <asp:RequiredFieldValidator ID="RequiredFieldValidatorJobCategory" runat="server" ControlToValidate="dataJobCategory" ErrorMessage="Required" Display="Dynamic" ValidationGroup="AddJobValidation" />
        </div>        
    </asp:Panel>        
    <div class="clear">
    </div>
    <div class="formElement"> 
        <div style="padding-left: 10px;">
            <asp:Label ID="lbldataJobDetails" runat="server" Text="Job Details:" AssociatedControlID="dataJobDetails" CssClass="labeltext" />
            <div class="clear"><br /></div>
            <CKEditor:CKEditorControl ID="dataJobDetails" runat="server" Width="100%" Height="300px" EnterMode="BR"></CKEditor:CKEditorControl>                               
        </div>           
    </div>
    <div class="clear">
    </div>  
    <asp:PlaceHolder runat="server" ID="phMoreDetail">
        <div class="formElement">
            <div class="literal">
                <asp:Label ID="lbldataJobTown" runat="server" Text="Town:" AssociatedControlID="dataJobTown" />
            </div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataJobTown" Text='<%# Bind("JobTown") %>' MaxLength="30" CssClass="datatextcontrol"></asp:TextBox>
            </div>
            <div class="literal">
                <asp:Label ID="lbldataJobPostCode" runat="server" Text="Postcode:" AssociatedControlID="dataJobPostCode" />
            </div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataJobPostCode" Text='<%# Bind("JobPostCode") %>' CssClass="datatextcontrol"
                    MaxLength="10"></asp:TextBox>
            </div>            
        </div>
        <div class="formElement">
            <div class="literal">
                <asp:Label ID="lbldataJobCountry" runat="server" Text="Country:" AssociatedControlID="dataJobCountry" /></div>
            <div class="spacerElement">
                <asp:DropDownList runat="server" ID="dataJobCountry" DataSourceID="CountryListSource"
                    DataTextField="CountryName" DataValueField="CountryNo" CssClass="datatextcontrol">
                </asp:DropDownList>
                <data:CountryDataSource runat="server" ID="CountryListSource" SelectMethod="GetAll">
                </data:CountryDataSource>
            </div>
            <div class="literal">
                <asp:Label ID="lbldataJobSalary" runat="server" Text="Job Salary:" AssociatedControlID="dataJobSalary" /></div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataJobSalary" Text='<%# Bind("JobSalary") %>' MaxLength="100" CssClass="datatextcontrol"></asp:TextBox>
            </div>
        </div>
        <div class="clear"></div>
        <div class="formElement">
            <div class="literal">
                <asp:Label ID="lbldataJobStartDate" runat="server" Text="Job Start Date:" AssociatedControlID="dataJobStartDate" /></div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataJobStartDate" Text='<%# Bind("JobStartDate", "{0:d}") %>' Width="140px"
                    MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataJobStartDate" runat="server"
                        SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender
                            runat="server" TargetControlID="dataJobStartDate" CssClass="ajaxToolkit-CalendarExtender"
                            Format="dd/MM/yyyy" PopupButtonID="cal_dataJobStartDate" ID="calext_dataJobStartDate" />
            </div>
            <div class="literal">
                <asp:Label ID="lbldataJobCloseDate" runat="server" Text="Job Close Date:" AssociatedControlID="dataJobCloseDate" /></div>
            <div class="spacerElement">
                <asp:TextBox runat="server" ID="dataJobCloseDate" Text='<%# Bind("JobCloseDate", "{0:d}") %>' Width="140px"
                    MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataJobCloseDate" runat="server"
                        SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender
                            runat="server" TargetControlID="dataJobCloseDate" CssClass="ajaxToolkit-CalendarExtender"
                            Format="dd/MM/yyyy" PopupButtonID="cal_dataJobCloseDate" ID="calext_dataJobCloseDate" />
            </div>
        </div>               
    </asp:PlaceHolder>
    <div class="centerform">
        <asp:Button runat="server" ID="btnNext" Text="Preview" Width="150px" CausesValidation="true" ValidationGroup="AddJobValidation" OnClick="btnNext_Click" CommandName="Preview" CssClass="yt-uix-button" />
        <asp:Button runat="server" CausesValidation="false" ID="btnCancel" Text="Cancel" Width="150px" OnClientClick="javascript: document.location='/Recruiter/';return false;" CssClass="yt-uix-button" />
    </div>
    <div class="clear"></div>    
</div>
