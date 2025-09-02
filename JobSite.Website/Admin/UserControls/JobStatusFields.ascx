<%@ Control Language="C#" ClassName="JobStatusFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobStatus" runat="server" Text="Job Status:" AssociatedControlID="dataJobStatus" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobStatus" Text='<%# Bind("JobStatus") %>' MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataJobStatus" runat="server" Display="Dynamic" ControlToValidate="dataJobStatus" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


