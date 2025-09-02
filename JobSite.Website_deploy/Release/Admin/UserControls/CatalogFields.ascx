<%@ Control Language="C#" ClassName="CatalogFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataKeyword" runat="server" Text="Keyword:" AssociatedControlID="dataKeyword" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataKeyword" Text='<%# Bind("Keyword") %>' MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataKeyword" runat="server" Display="Dynamic" ControlToValidate="dataKeyword" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobCollectiveId" runat="server" Text="Job Collective Id:" AssociatedControlID="dataJobCollectiveId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobCollectiveId" Text='<%# Bind("JobCollectiveId") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataJobCollectiveId" runat="server" Display="Dynamic" ControlToValidate="dataJobCollectiveId" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataJobCollectiveId" runat="server" Display="Dynamic" ControlToValidate="dataJobCollectiveId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataRank" runat="server" Text="Rank:" AssociatedControlID="dataRank" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataRank" Text='<%# Bind("Rank") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataRank" runat="server" Display="Dynamic" ControlToValidate="dataRank" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


