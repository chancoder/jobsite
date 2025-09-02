<%@ Control Language="C#" ClassName="JobFields" %>

<asp:FormView ID="FormView1" runat="server">
	<ItemTemplate>
		<table border="0" cellpadding="3" cellspacing="1">
			<tr>
        <td class="literal"><asp:Label ID="lbldataEmpNo" runat="server" Text="Emp No:" AssociatedControlID="dataEmpNo" /></td>
        <td>
					<data:EntityDropDownList runat="server" ID="dataEmpNo" DataSourceID="EmpNoEmployerDataSource" DataTextField="EmpName" DataValueField="EmpNo" SelectedValue='<%# Bind("EmpNo") %>' AppendNullItem="true" Required="true" NullItemText="< Please Choose ...>" ErrorText="Required" />
					<data:EmployerDataSource ID="EmpNoEmployerDataSource" runat="server" SelectMethod="GetAll"  />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobEmpName" runat="server" Text="Job Emp Name:" AssociatedControlID="dataJobEmpName" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobEmpName" Text='<%# Bind("JobEmpName") %>' MaxLength="50"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobTown" runat="server" Text="Job Town:" AssociatedControlID="dataJobTown" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobTown" Text='<%# Bind("JobTown") %>' MaxLength="30"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobPostCode" runat="server" Text="Job Post Code:" AssociatedControlID="dataJobPostCode" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobPostCode" Text='<%# Bind("JobPostCode") %>' MaxLength="10"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobCountry" runat="server" Text="Job Country:" AssociatedControlID="dataJobCountry" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobCountry" Text='<%# Bind("JobCountry") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobCountry" runat="server" Display="Dynamic" ControlToValidate="dataJobCountry" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobLat" runat="server" Text="Job Lat:" AssociatedControlID="dataJobLat" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobLat" Text='<%# Bind("JobLat") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobLat" runat="server" Display="Dynamic" ControlToValidate="dataJobLat" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobLng" runat="server" Text="Job Lng:" AssociatedControlID="dataJobLng" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobLng" Text='<%# Bind("JobLng") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobLng" runat="server" Display="Dynamic" ControlToValidate="dataJobLng" ErrorMessage="Invalid value" MaximumValue="999999999" MinimumValue="-999999999" Type="Double"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobRef" runat="server" Text="Job Ref:" AssociatedControlID="dataJobRef" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobRef" Text='<%# Bind("JobRef") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobTitle" runat="server" Text="Job Title:" AssociatedControlID="dataJobTitle" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobTitle" Text='<%# Bind("JobTitle") %>' MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataJobTitle" runat="server" Display="Dynamic" ControlToValidate="dataJobTitle" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobSummary" runat="server" Text="Job Summary:" AssociatedControlID="dataJobSummary" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobSummary" Text='<%# Bind("JobSummary") %>' MaxLength="200"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobDetails" runat="server" Text="Job Details:" AssociatedControlID="dataJobDetails" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobDetails" Text='<%# Bind("JobDetails") %>'  TextMode="MultiLine"  Width="250px" Rows="5"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobStartDate" runat="server" Text="Job Start Date:" AssociatedControlID="dataJobStartDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobStartDate" Text='<%# Bind("JobStartDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataJobStartDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataJobStartDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataJobStartDate" id="calext_dataJobStartDate" />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobCloseDate" runat="server" Text="Job Close Date:" AssociatedControlID="dataJobCloseDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobCloseDate" Text='<%# Bind("JobCloseDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataJobCloseDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataJobCloseDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataJobCloseDate" id="calext_dataJobCloseDate" />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobExpiryDate" runat="server" Text="Job Expiry Date:" AssociatedControlID="dataJobExpiryDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobExpiryDate" Text='<%# Bind("JobExpiryDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataJobExpiryDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataJobExpiryDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataJobExpiryDate" id="calext_dataJobExpiryDate" />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobSalary" runat="server" Text="Job Salary:" AssociatedControlID="dataJobSalary" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobSalary" Text='<%# Bind("JobSalary") %>' MaxLength="100"></asp:TextBox>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobStatus" runat="server" Text="Job Status:" AssociatedControlID="dataJobStatus" /></td>
        <td>
					<data:EntityDropDownList runat="server" ID="dataJobStatus" DataSourceID="JobStatusJobStatusDataSource" DataTextField="JobStatus" DataValueField="JobStatusId" SelectedValue='<%# Bind("JobStatus") %>' AppendNullItem="true" Required="true" NullItemText="< Please Choose ...>" ErrorText="Required" />
					<data:JobStatusDataSource ID="JobStatusJobStatusDataSource" runat="server" SelectMethod="GetAll"  />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobRank" runat="server" Text="Job Rank:" AssociatedControlID="dataJobRank" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobRank" Text='<%# Bind("JobRank") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobRank" runat="server" Display="Dynamic" ControlToValidate="dataJobRank" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobCategory" runat="server" Text="Job Category:" AssociatedControlID="dataJobCategory" /></td>
        <td>
					<data:EntityDropDownList runat="server" ID="dataJobCategory" DataSourceID="JobCategoryJobCategoryDataSource" DataTextField="JobCategoryName" DataValueField="JobCategoryId" SelectedValue='<%# Bind("JobCategory") %>' AppendNullItem="true" Required="false" NullItemText="< Please Choose ...>" />
					<data:JobCategoryDataSource ID="JobCategoryJobCategoryDataSource" runat="server" SelectMethod="GetAll"  />
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataJobSiteId" runat="server" Text="Job Site Id:" AssociatedControlID="dataJobSiteId" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataJobSiteId" Text='<%# Bind("JobSiteId") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataJobSiteId" runat="server" Display="Dynamic" ControlToValidate="dataJobSiteId" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCreatedBy" runat="server" Text="Created By:" AssociatedControlID="dataCreatedBy" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCreatedBy" Text='<%# Bind("CreatedBy") %>'></asp:TextBox><asp:RequiredFieldValidator ID="ReqVal_dataCreatedBy" runat="server" Display="Dynamic" ControlToValidate="dataCreatedBy" ErrorMessage="Required"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeVal_dataCreatedBy" runat="server" Display="Dynamic" ControlToValidate="dataCreatedBy" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataCreatedDate" runat="server" Text="Created Date:" AssociatedControlID="dataCreatedDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataCreatedDate" Text='<%# Bind("CreatedDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataCreatedDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataCreatedDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataCreatedDate" id="calext_dataCreatedDate" /><asp:RequiredFieldValidator ID="ReqVal_dataCreatedDate" runat="server" Display="Dynamic" ControlToValidate="dataCreatedDate" ErrorMessage="Required"></asp:RequiredFieldValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataChangedBy" runat="server" Text="Changed By:" AssociatedControlID="dataChangedBy" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataChangedBy" Text='<%# Bind("ChangedBy") %>'></asp:TextBox><asp:RangeValidator ID="RangeVal_dataChangedBy" runat="server" Display="Dynamic" ControlToValidate="dataChangedBy" ErrorMessage="Invalid value" MaximumValue="2147483647" MinimumValue="-2147483648" Type="Integer"></asp:RangeValidator>
				</td>
			</tr>
			<tr>
        <td class="literal"><asp:Label ID="lbldataChangedDate" runat="server" Text="Changed Date:" AssociatedControlID="dataChangedDate" /></td>
        <td>
					<asp:TextBox runat="server" ID="dataChangedDate" Text='<%# Bind("ChangedDate", "{0:d}") %>' MaxLength="10"></asp:TextBox><asp:ImageButton ID="cal_dataChangedDate" runat="server" SkinID="CalendarImageButton" OnClientClick="javascript:return false;" /><ajaxToolkit:CalendarExtender runat="server" TargetControlID="dataChangedDate" CssClass="ajaxToolkit-CalendarExtender" Format="dd/MM/yyyy" PopupButtonID="cal_dataChangedDate" id="calext_dataChangedDate" />
				</td>
			</tr>
			
		</table>

	</ItemTemplate>
</asp:FormView>


