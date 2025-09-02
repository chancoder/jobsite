<%@ Control Language="C#" ClassName="JobCategoryFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobCategoryName" runat="server" Text="Job Category Name:" AssociatedControlID="dataJobCategoryName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobCategoryName" Text='<%# Bind("JobCategoryName") %>' MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataJobCategoryName" runat="server" Display="Dynamic" ControlToValidate="dataJobCategoryName" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataAlternateName" runat="server" Text="Alternate Name:" AssociatedControlID="dataAlternateName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataAlternateName" Text='<%# Bind("AlternateName") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


