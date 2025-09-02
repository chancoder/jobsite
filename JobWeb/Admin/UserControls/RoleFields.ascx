<%@ Control Language="C#" ClassName="RoleFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataRoleName" runat="server" Text="Role Name:" AssociatedControlID="dataRoleName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataRoleName" Text='<%# Bind("RoleName") %>' MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataRoleName" runat="server" Display="Dynamic" ControlToValidate="dataRoleName" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
				<td valign="top" class="literal">User:</td>
				<td>
					<asp:CheckBoxList ID="UserList" runat="server"
						DataSourceID="UserReferenceDataSource"
						DataTextField="UserEmail"
						DataValueField="UserId"
						RepeatColumns="4"
					/>				
					<data:UserDataSource ID="UserReferenceDataSource" runat="server" SelectMethod="GetAll"/>
					
					<data:TbxUserRoleDataSource ID="TbxUserRoleDataSource" runat="server" SelectMethod="GetByRoleId" >
						<Parameters>							
							<asp:QueryStringParameter Name="RoleId" QueryStringField="RoleId" Type="String" />
						</Parameters>
					</data:TbxUserRoleDataSource>	
					
					<data:ManyToManyListRelationship ID="TbxUserRoleRelationship" runat="server">
						<PrimaryMember runat="server" DataSourceID="RoleDataSource" EntityKeyName="RoleId" />
						<LinkMember runat="server" DataSourceID="TbxUserRoleDataSource" EntityKeyName="RoleId" ForeignKeyName="UserId" />
						<ReferenceMember runat="server" DataSourceID="UserReferenceDataSource" ListControlID="UserList" EntityKeyName="UserId" />
					</data:ManyToManyListRelationship>					
				</td>
			</tr>			
			
		</table>

	</ItemTemplate>
</asp:FormView>


