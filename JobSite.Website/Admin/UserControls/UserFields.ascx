<%@ Control Language="C#" ClassName="UserFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataUserEmail" runat="server" Text="User Email:" AssociatedControlID="dataUserEmail" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataUserEmail" Text='<%# Bind("UserEmail") %>' MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataUserEmail" runat="server" Display="Dynamic" ControlToValidate="dataUserEmail" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataUserPassword" runat="server" Text="User Password:" AssociatedControlID="dataUserPassword" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataUserPassword" Text='<%# Bind("UserPassword") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataTitle" runat="server" Text="Title:" AssociatedControlID="dataTitle" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataTitle" Text='<%# Bind("Title") %>' MaxLength="10"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataFirstName" runat="server" Text="First Name:" AssociatedControlID="dataFirstName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataFirstName" Text='<%# Bind("FirstName") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataLastName" runat="server" Text="Last Name:" AssociatedControlID="dataLastName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataLastName" Text='<%# Bind("LastName") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataMobileNo" runat="server" Text="Mobile No:" AssociatedControlID="dataMobileNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataMobileNo" Text='<%# Bind("MobileNo") %>' MaxLength="20"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataTelephoneNo" runat="server" Text="Telephone No:" AssociatedControlID="dataTelephoneNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataTelephoneNo" Text='<%# Bind("TelephoneNo") %>' MaxLength="20"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataAlternateEmail" runat="server" Text="Alternate Email:" AssociatedControlID="dataAlternateEmail" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataAlternateEmail" Text='<%# Bind("AlternateEmail") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCountry" runat="server" Text="Country:" AssociatedControlID="dataCountry" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCountry" Text='<%# Bind("Country") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataCountry" runat="server" Display="Dynamic" ControlToValidate="dataCountry" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataLastLogin" runat="server" Text="Last Login:" AssociatedControlID="dataLastLogin" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataLastLogin" Text='<%# Bind("LastLogin", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataLastLogin" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataLastLogin" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataLastLogin" id="calext_dataLastLogin" />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataLastIpAddress" runat="server" Text="Last Ip Address:" AssociatedControlID="dataLastIpAddress" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataLastIpAddress" Text='<%# Bind("LastIpAddress") %>' MaxLength="20"></asp:TextBox>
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
			<tr>
				<td valign="top" class="literal">Role:</td>
				<td>
					<asp:CheckBoxList ID="RoleList" runat="server"
						DataSourceID="RoleReferenceDataSource"
						DataTextField="RoleName"
						DataValueField="RoleId"
						RepeatColumns="4"
					/>				
					<data:RoleDataSource ID="RoleReferenceDataSource" runat="server" SelectMethod="GetAll"/>
					
					<data:TbxUserRoleDataSource ID="TbxUserRoleDataSource" runat="server" SelectMethod="GetByUserId" >
						<Parameters>							
							<asp:QueryStringParameter Name="UserId" QueryStringField="UserId" Type="String" />
						</Parameters>
					</data:TbxUserRoleDataSource>	
					
					<data:ManyToManyListRelationship ID="TbxUserRoleRelationship" runat="server">
						<PrimaryMember runat="server" DataSourceID="UserDataSource" EntityKeyName="UserId" />
						<LinkMember runat="server" DataSourceID="TbxUserRoleDataSource" EntityKeyName="UserId" ForeignKeyName="RoleId" />
						<ReferenceMember runat="server" DataSourceID="RoleReferenceDataSource" ListControlID="RoleList" EntityKeyName="RoleId" />
					</data:ManyToManyListRelationship>					
				</td>
			</tr>			
			
		</table>

	</ItemTemplate>
</asp:FormView>


