<%@ Control Language="C#" ClassName="JobStatsFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobNo" runat="server" Text="Job No:" AssociatedControlID="dataJobNo" /></td>
        <td>
					<data:EntityDropDownList runat="server" ID="dataJobNo" DataSourceID="JobNoJobDataSource" DataTextField="JobEmpName" DataValueField="JobNo" SelectedValue='<%# Bind("JobNo") %>' AppendNullItem="true" Required="true" NullItemText="< Please Choose ...>" ErrorText="Required" />
					<data:JobDataSource ID="JobNoJobDataSource" runat="server" SelectMethod="GetAll"  />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobInResult" runat="server" Text="Job In Result:" AssociatedControlID="dataJobInResult" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobInResult" Text='<%# Bind("JobInResult") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobInResult" runat="server" Display="Dynamic" ControlToValidate="dataJobInResult" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobView" runat="server" Text="Job View:" AssociatedControlID="dataJobView" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobView" Text='<%# Bind("JobView") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobView" runat="server" Display="Dynamic" ControlToValidate="dataJobView" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


