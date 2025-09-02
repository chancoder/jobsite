<%@ Control Language="C#" ClassName="ApplicationFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicationUserId" runat="server" Text="Application User Id:" AssociatedControlID="dataApplicationUserId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicationUserId" Text='<%# Bind("ApplicationUserId") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataApplicationUserId" runat="server" Display="Dynamic" ControlToValidate="dataApplicationUserId" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataApplicationUserId" runat="server" Display="Dynamic" ControlToValidate="dataApplicationUserId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicationEmpNo" runat="server" Text="Application Emp No:" AssociatedControlID="dataApplicationEmpNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicationEmpNo" Text='<%# Bind("ApplicationEmpNo") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataApplicationEmpNo" runat="server" Display="Dynamic" ControlToValidate="dataApplicationEmpNo" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataApplicationEmpNo" runat="server" Display="Dynamic" ControlToValidate="dataApplicationEmpNo" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicationJobNo" runat="server" Text="Application Job No:" AssociatedControlID="dataApplicationJobNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicationJobNo" Text='<%# Bind("ApplicationJobNo") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataApplicationJobNo" runat="server" Display="Dynamic" ControlToValidate="dataApplicationJobNo" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataApplicationJobNo" runat="server" Display="Dynamic" ControlToValidate="dataApplicationJobNo" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicationDate" runat="server" Text="Application Date:" AssociatedControlID="dataApplicationDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicationDate" Text='<%# Bind("ApplicationDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataApplicationDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataApplicationDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataApplicationDate" id="calext_dataApplicationDate" /><asp:RequiredFieldValidator ID="ReqVal_dataApplicationDate" runat="server" Display="Dynamic" ControlToValidate="dataApplicationDate" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicationStatus" runat="server" Text="Application Status:" AssociatedControlID="dataApplicationStatus" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicationStatus" Text='<%# Bind("ApplicationStatus") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataApplicationStatus" runat="server" Display="Dynamic" ControlToValidate="dataApplicationStatus" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataApplicationStatus" runat="server" Display="Dynamic" ControlToValidate="dataApplicationStatus" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataIsCompleted" runat="server" Text="Is Completed:" AssociatedControlID="dataIsCompleted" /></td>
        <td>
					<asp:RadioButtonList runat="server" ID="dataIsCompleted" SelectedValue='<%# Bind("IsCompleted") %>' RepeatDirection="Horizontal"><asp:ListItem Value="True" Text="Yes" Selected="True"></asp:ListItem><asp:ListItem Value="False" Text="No"></asp:ListItem></asp:RadioButtonList>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataApplicatonType" runat="server" Text="Applicaton Type:" AssociatedControlID="dataApplicatonType" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataApplicatonType" Text='<%# Bind("ApplicatonType") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataApplicatonType" runat="server" Display="Dynamic" ControlToValidate="dataApplicatonType" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


