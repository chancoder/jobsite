
#region Imports...
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using JobSite.Web.UI;
#endregion

public partial class EmployerEdit : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{		
		FormUtil.RedirectAfterInsertUpdate(FormView1, "EmployerEdit.aspx?{0}", EmployerDataSource);
		FormUtil.RedirectAfterAddNew(FormView1, "EmployerEdit.aspx");
		FormUtil.RedirectAfterCancel(FormView1, "Employer.aspx");
		FormUtil.SetDefaultMode(FormView1, "EmpNo");
	}
	protected void GridViewJob1_SelectedIndexChanged(object sender, EventArgs e)
	{
		string urlParams = string.Format("JobNo={0}", GridViewJob1.SelectedDataKey.Values[0]);
		Response.Redirect("JobEdit.aspx?" + urlParams, true);		
	}	
}


