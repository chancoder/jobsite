<%@ Control Language="C#" ClassName="InvoiceFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvType" runat="server" Text="Inv Type:" AssociatedControlID="dataInvType" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvType" Text='<%# Bind("InvType") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataInvType" runat="server" Display="Dynamic" ControlToValidate="dataInvType" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataInvType" runat="server" Display="Dynamic" ControlToValidate="dataInvType" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvDate" runat="server" Text="Inv Date:" AssociatedControlID="dataInvDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvDate" Text='<%# Bind("InvDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataInvDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataInvDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataInvDate" id="calext_dataInvDate" /><asp:RequiredFieldValidator ID="ReqVal_dataInvDate" runat="server" Display="Dynamic" ControlToValidate="dataInvDate" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvEmpNo" runat="server" Text="Inv Emp No:" AssociatedControlID="dataInvEmpNo" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvEmpNo" Text='<%# Bind("InvEmpNo") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataInvEmpNo" runat="server" Display="Dynamic" ControlToValidate="dataInvEmpNo" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvStatus" runat="server" Text="Inv Status:" AssociatedControlID="dataInvStatus" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvStatus" Text='<%# Bind("InvStatus") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataInvStatus" runat="server" Display="Dynamic" ControlToValidate="dataInvStatus" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataInvStatus" runat="server" Display="Dynamic" ControlToValidate="dataInvStatus" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvTotal" runat="server" Text="Inv Total:" AssociatedControlID="dataInvTotal" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvTotal" Text='<%# Bind("InvTotal") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataInvTotal" runat="server" Display="Dynamic" ControlToValidate="dataInvTotal" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvCurrency" runat="server" Text="Inv Currency:" AssociatedControlID="dataInvCurrency" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvCurrency" Text='<%# Bind("InvCurrency") %>' MaxLength="3"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantTxId" runat="server" Text="Inv Merchant Tx Id:" AssociatedControlID="dataInvMerchantTxId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantTxId" Text='<%# Bind("InvMerchantTxId") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantTxStatus" runat="server" Text="Inv Merchant Tx Status:" AssociatedControlID="dataInvMerchantTxStatus" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantTxStatus" Text='<%# Bind("InvMerchantTxStatus") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantStatus" runat="server" Text="Inv Merchant Status:" AssociatedControlID="dataInvMerchantStatus" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantStatus" Text='<%# Bind("InvMerchantStatus") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantGross" runat="server" Text="Inv Merchant Gross:" AssociatedControlID="dataInvMerchantGross" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantGross" Text='<%# Bind("InvMerchantGross") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataInvMerchantGross" runat="server" Display="Dynamic" ControlToValidate="dataInvMerchantGross" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantFee" runat="server" Text="Inv Merchant Fee:" AssociatedControlID="dataInvMerchantFee" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantFee" Text='<%# Bind("InvMerchantFee") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataInvMerchantFee" runat="server" Display="Dynamic" ControlToValidate="dataInvMerchantFee" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataInvMerchantExchangeRate" runat="server" Text="Inv Merchant Exchange Rate:" AssociatedControlID="dataInvMerchantExchangeRate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataInvMerchantExchangeRate" Text='<%# Bind("InvMerchantExchangeRate") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataInvMerchantExchangeRate" runat="server" Display="Dynamic" ControlToValidate="dataInvMerchantExchangeRate" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


