<%@ Control Language="C#" ClassName="CountryFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataCountryCode" runat="server" Text="Country Code:" AssociatedControlID="dataCountryCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCountryCode" Text='<%# Bind("CountryCode") %>' MaxLength="2"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataReleased" runat="server" Text="Released:" AssociatedControlID="dataReleased" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataReleased" Text='<%# Bind("Released") %>' MaxLength="1"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataReleased" runat="server" Display="Dynamic" ControlToValidate="dataReleased" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCountryName" runat="server" Text="Country Name:" AssociatedControlID="dataCountryName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCountryName" Text='<%# Bind("CountryName") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCountrySort" runat="server" Text="Country Sort:" AssociatedControlID="dataCountrySort" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCountrySort" Text='<%# Bind("CountrySort") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataCountrySort" runat="server" Display="Dynamic" ControlToValidate="dataCountrySort" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataVatCode" runat="server" Text="Vat Code:" AssociatedControlID="dataVatCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataVatCode" Text='<%# Bind("VatCode") %>' MaxLength="1"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataVatCode" runat="server" Display="Dynamic" ControlToValidate="dataVatCode" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCurrency" runat="server" Text="Currency:" AssociatedControlID="dataCurrency" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCurrency" Text='<%# Bind("Currency") %>' MaxLength="10"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataCurrency" runat="server" Display="Dynamic" ControlToValidate="dataCurrency" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataContinent" runat="server" Text="Continent:" AssociatedControlID="dataContinent" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataContinent" Text='<%# Bind("Continent") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataContinent" runat="server" Display="Dynamic" ControlToValidate="dataContinent" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataContinent" runat="server" Display="Dynamic" ControlToValidate="dataContinent" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataDialCode" runat="server" Text="Dial Code:" AssociatedControlID="dataDialCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataDialCode" Text='<%# Bind("DialCode") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataDialCode" runat="server" Display="Dynamic" ControlToValidate="dataDialCode" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataHasPostalCodes" runat="server" Text="Has Postal Codes:" AssociatedControlID="dataHasPostalCodes" /></td>
        <td>
					<asp:RadioButtonList runat="server" ID="dataHasPostalCodes" SelectedValue='<%# Bind("HasPostalCodes") %>' RepeatDirection="Horizontal"><asp:ListItem Value="True" Text="Yes" Selected="True"></asp:ListItem><asp:ListItem Value="False" Text="No"></asp:ListItem></asp:RadioButtonList>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


