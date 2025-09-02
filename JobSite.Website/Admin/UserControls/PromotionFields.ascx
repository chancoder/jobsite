<%@ Control Language="C#" ClassName="PromotionFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataPromotionCode" runat="server" Text="Promotion Code:" AssociatedControlID="dataPromotionCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataPromotionCode" Text='<%# Bind("PromotionCode") %>' MaxLength="20"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataPromotionCode" runat="server" Display="Dynamic" ControlToValidate="dataPromotionCode" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataPromotionDesc" runat="server" Text="Promotion Desc:" AssociatedControlID="dataPromotionDesc" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataPromotionDesc" Text='<%# Bind("PromotionDesc") %>'  TextMode="MultiLine"  Width="250px" Rows="5"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCredit" runat="server" Text="Credit:" AssociatedControlID="dataCredit" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCredit" Text='<%# Bind("Credit") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataCredit" runat="server" Display="Dynamic" ControlToValidate="dataCredit" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataCredit" runat="server" Display="Dynamic" ControlToValidate="dataCredit" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


