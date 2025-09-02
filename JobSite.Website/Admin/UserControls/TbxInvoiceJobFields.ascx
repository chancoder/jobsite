<%@ Control Language="C#" ClassName="TbxInvoiceJobFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvoiceId" runat="server" Text="Invoice Id:" AssociatedControlID="dataInvoiceId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvoiceId" Text='<%# Bind("InvoiceId") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataInvoiceId" runat="server" Display="Dynamic" ControlToValidate="dataInvoiceId" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataInvoiceId" runat="server" Display="Dynamic" ControlToValidate="dataInvoiceId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobNo" runat="server" Text="Job No:" AssociatedControlID="dataJobNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobNo" Text='<%# Bind("JobNo") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataJobNo" runat="server" Display="Dynamic" ControlToValidate="dataJobNo" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataJobNo" runat="server" Display="Dynamic" ControlToValidate="dataJobNo" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


