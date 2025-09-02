<%@ Page Language="C#" Theme="Default" MasterPageFile="~/MasterPages/admin.master" AutoEventWireup="true"  CodeFile="JobEdit.aspx.cs" Inherits="JobEdit" Title="Job Edit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">Job - Add/Edit</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
		<data:MultiFormView ID="FormView1" DataKeyNames="JobNo" runat="server" DataSourceID="JobDataSource">
		
			<EditItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/JobFields.ascx" />
			</EditItemTemplatePaths>
		
			<InsertItemTemplatePaths>
				<data:TemplatePath Path="~/Admin/UserControls/JobFields.ascx" />
			</InsertItemTemplatePaths>
		
			<EmptyDataTemplate>
				<b>Job not found!</b>
			</EmptyDataTemplate>
			
			<FooterTemplate>
				<asp:Button ID="InsertButton" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
				<asp:Button ID="UpdateButton" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
				<asp:Button ID="CancelButton" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
			</FooterTemplate>

		</data:MultiFormView>
		
		<data:JobDataSource ID="JobDataSource" runat="server"
			SelectMethod="GetByJobNo"
		>
			<Parameters>
				<asp:QueryStringParameter Name="JobNo" QueryStringField="JobNo" Type="String" />

			</Parameters>
		</data:JobDataSource>
		
		<br />

		<asp:Panel ID="CatalogPanel2" runat="server" CssClass="collapsePanelHeader"> 
			<div style="padding:5px; cursor: pointer; vertical-align: middle;">
				<div style="float: left; vertical-align: middle;"><asp:Image ID="CatalogImage" runat="server" ImageUrl="~/images/expand_blue.jpg"/></div>
				<div style="float: left; padding-left: 5px;">Catalog Details</div>
				<div style="float: left; margin-left: 20px;"><asp:Label ID="CatalogLabel" runat="server" /></div>
			</div>
		</asp:Panel>	
		<asp:Panel ID="CatalogPanel1" runat="server" CssClass="collapsePanel" Height="0">
		<data:EntityGridView ID="GridViewCatalog1" runat="server"
			AutoGenerateColumns="False"	
			OnSelectedIndexChanged="GridViewCatalog1_SelectedIndexChanged"			 			 
			DataSourceID="CatalogDataSource1"
			DataKeyNames="Keyword"
			AllowMultiColumnSorting="false"
			DefaultSortColumnName="" 
			DefaultSortDirection="Ascending"	
			ExcelExportFileName="Export_Catalog.xls"  		
			Visible='<%# (FormView1.DefaultMode == FormViewMode.Insert) ? false : true %>'	
			>
			<Columns>
				<asp:CommandField ShowSelectButton="True" />
				<data:HyperLinkField HeaderText="Job No" DataNavigateUrlFormatString="JobEdit.aspx?JobNo={0}" DataNavigateUrlFields="JobNo" DataContainer="JobNoSource" DataTextField="JobEmpName" />
				<asp:BoundField DataField="Rank" HeaderText="Rank" SortExpression="[Rank]" />				
			</Columns>
			<EmptyDataTemplate>
				<b>No Catalog Found! </b>
				<asp:HyperLink runat="server" ID="hypCatalog" NavigateUrl="~/admin/CatalogEdit.aspx">Add New</asp:HyperLink>
			</EmptyDataTemplate>
		</data:EntityGridView>					
		
		<data:CatalogDataSource ID="CatalogDataSource1" runat="server" SelectMethod="Find"
			EnableDeepLoad="True"
			>
			<DeepLoadProperties Method="IncludeChildren" Recursive="False">
	            <Types>
					<data:CatalogProperty Name="Job"/> 
				</Types>
			</DeepLoadProperties>
			
		    <Parameters>
				<data:SqlParameter Name="Parameters">
					<Filters>
						<data:CatalogFilter  Column="JobNo" QueryStringField="JobNo" /> 
					</Filters>
				</data:SqlParameter>
				<data:CustomParameter Name="OrderByClause" Value="" ConvertEmptyStringToNull="false" /> 
		    </Parameters>
		</data:CatalogDataSource>		
		
		<br />
		</asp:Panel>
		
<ajaxToolkit:CollapsiblePanelExtender ID="cpeCatalog" runat="Server" TargetControlID="CatalogPanel1"
            ExpandControlID="CatalogPanel2" CollapseControlID="CatalogPanel2" Collapsed="True"
            TextLabelID="CatalogLabel" ExpandedText="(Hide Details...)" CollapsedText="(Show Details...)"
            ImageControlID="CatalogImage" ExpandedImage="~/images/collapse_blue.jpg" CollapsedImage="~/images/expand_blue.jpg"
            SuppressPostBack="true"/>


</asp:Content>

