<%@ Control Language="C#" ClassName="EmployerFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpNo" runat="server" Text="Emp No:" AssociatedControlID="dataEmpNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpNo" Text='<%# Bind("EmpNo") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataEmpNo" runat="server" Display="Dynamic" ControlToValidate="dataEmpNo" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataEmpNo" runat="server" Display="Dynamic" ControlToValidate="dataEmpNo" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpName" runat="server" Text="Emp Name:" AssociatedControlID="dataEmpName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpName" Text='<%# Bind("EmpName") %>' MaxLength="200"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataEmpName" runat="server" Display="Dynamic" ControlToValidate="dataEmpName" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpAddress1" runat="server" Text="Emp Address1:" AssociatedControlID="dataEmpAddress1" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpAddress1" Text='<%# Bind("EmpAddress1") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpAddress2" runat="server" Text="Emp Address2:" AssociatedControlID="dataEmpAddress2" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpAddress2" Text='<%# Bind("EmpAddress2") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpTown" runat="server" Text="Emp Town:" AssociatedControlID="dataEmpTown" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpTown" Text='<%# Bind("EmpTown") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpPostCode" runat="server" Text="Emp Post Code:" AssociatedControlID="dataEmpPostCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpPostCode" Text='<%# Bind("EmpPostCode") %>' MaxLength="10"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpLat" runat="server" Text="Emp Lat:" AssociatedControlID="dataEmpLat" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpLat" Text='<%# Bind("EmpLat") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataEmpLat" runat="server" Display="Dynamic" ControlToValidate="dataEmpLat" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpLng" runat="server" Text="Emp Lng:" AssociatedControlID="dataEmpLng" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpLng" Text='<%# Bind("EmpLng") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataEmpLng" runat="server" Display="Dynamic" ControlToValidate="dataEmpLng" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpCountry" runat="server" Text="Emp Country:" AssociatedControlID="dataEmpCountry" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpCountry" Text='<%# Bind("EmpCountry") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataEmpCountry" runat="server" Display="Dynamic" ControlToValidate="dataEmpCountry" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpTelephone" runat="server" Text="Emp Telephone:" AssociatedControlID="dataEmpTelephone" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpTelephone" Text='<%# Bind("EmpTelephone") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpFax" runat="server" Text="Emp Fax:" AssociatedControlID="dataEmpFax" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpFax" Text='<%# Bind("EmpFax") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpEmail" runat="server" Text="Emp Email:" AssociatedControlID="dataEmpEmail" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpEmail" Text='<%# Bind("EmpEmail") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpWebsite" runat="server" Text="Emp Website:" AssociatedControlID="dataEmpWebsite" /></td>
        <td>
					<asp:HiddenField runat="server" id="dataEmpWebsite" Value='<%# Bind("EmpWebsite") %>'></asp:HiddenField>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpDetails" runat="server" Text="Emp Details:" AssociatedControlID="dataEmpDetails" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpDetails" Text='<%# Bind("EmpDetails") %>'  TextMode="MultiLine"  Width="250px" Rows="5"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpSiteId" runat="server" Text="Emp Site Id:" AssociatedControlID="dataEmpSiteId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataEmpSiteId" Text='<%# Bind("EmpSiteId") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataEmpSiteId" runat="server" Display="Dynamic" ControlToValidate="dataEmpSiteId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCreatedBy" runat="server" Text="Created By:" AssociatedControlID="dataCreatedBy" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCreatedBy" Text='<%# Bind("CreatedBy") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataCreatedBy" runat="server" Display="Dynamic" ControlToValidate="dataCreatedBy" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataCreatedBy" runat="server" Display="Dynamic" ControlToValidate="dataCreatedBy" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCreatedDate" runat="server" Text="Created Date:" AssociatedControlID="dataCreatedDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCreatedDate" Text='<%# Bind("CreatedDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataCreatedDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataCreatedDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataCreatedDate" id="calext_dataCreatedDate" /><asp:RequiredFieldValidator ID="ReqVal_dataCreatedDate" runat="server" Display="Dynamic" ControlToValidate="dataCreatedDate" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataChangedBy" runat="server" Text="Changed By:" AssociatedControlID="dataChangedBy" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataChangedBy" Text='<%# Bind("ChangedBy") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataChangedBy" runat="server" Display="Dynamic" ControlToValidate="dataChangedBy" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataChangedDate" runat="server" Text="Changed Date:" AssociatedControlID="dataChangedDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataChangedDate" Text='<%# Bind("ChangedDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataChangedDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataChangedDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataChangedDate" id="calext_dataChangedDate" />
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


