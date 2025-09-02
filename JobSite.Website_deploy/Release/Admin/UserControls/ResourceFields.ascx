<%@ Control Language="C#" ClassName="ResourceFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataResourceName" runat="server" Text="Resource Name:" AssociatedControlID="dataResourceName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataResourceName" Text='<%# Bind("ResourceName") %>' MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataResourceName" runat="server" Display="Dynamic" ControlToValidate="dataResourceName" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataResourceValue" runat="server" Text="Resource Value:" AssociatedControlID="dataResourceValue" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataResourceValue" Text='<%# Bind("ResourceValue") %>'  TextMode="MultiLine"  Width="250px" Rows="5"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataResourceCulture" runat="server" Text="Resource Culture:" AssociatedControlID="dataResourceCulture" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataResourceCulture" Text='<%# Bind("ResourceCulture") %>' MaxLength="5"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataResourceCulture" runat="server" Display="Dynamic" ControlToValidate="dataResourceCulture" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataResourceSiteId" runat="server" Text="Resource Site Id:" AssociatedControlID="dataResourceSiteId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataResourceSiteId" Text='<%# Bind("ResourceSiteId") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataResourceSiteId" runat="server" Display="Dynamic" ControlToValidate="dataResourceSiteId" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataResourceSiteId" runat="server" Display="Dynamic" ControlToValidate="dataResourceSiteId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataResourceTextValue" runat="server" Text="Resource Text Value:" AssociatedControlID="dataResourceTextValue" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataResourceTextValue" Text='<%# Bind("ResourceTextValue") %>'  TextMode="MultiLine"  Width="250px" Rows="5"></asp:TextBox>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


