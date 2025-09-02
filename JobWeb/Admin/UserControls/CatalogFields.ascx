<%@ Control Language="C#" ClassName="CatalogFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataKeyword" runat="server" Text="Keyword:" AssociatedControlID="dataKeyword" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataKeyword" Text='<%# Bind("Keyword") %>' MaxLength="20"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataKeyword" runat="server" Display="Dynamic" ControlToValidate="dataKeyword" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobNo" runat="server" Text="Job No:" AssociatedControlID="dataJobNo" /></td>
        <td>
					<data:EntityDropDownList runat="server" ID="dataJobNo" DataSourceID="JobNoJobDataSource" DataTextField="JobEmpName" DataValueField="JobNo" SelectedValue='<%# Bind("JobNo") %>' AppendNullItem="true" Required="true" NullItemText="< Please Choose ...>" ErrorText="Required" />
					<data:JobDataSource ID="JobNoJobDataSource" runat="server" SelectMethod="GetAll"  />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataRank" runat="server" Text="Rank:" AssociatedControlID="dataRank" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataRank" Text='<%# Bind("Rank") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataRank" runat="server" Display="Dynamic" ControlToValidate="dataRank" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataRank" runat="server" Display="Dynamic" ControlToValidate="dataRank" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


