<%@ Control Language="C#" ClassName="ContinentFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataContinentName" runat="server" Text="Continent Name:" AssociatedControlID="dataContinentName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataContinentName" Text='<%# Bind("ContinentName") %>' MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataContinentName" runat="server" Display="Dynamic" ControlToValidate="dataContinentName" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


