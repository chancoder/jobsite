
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

public partial class JobEdit : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{		
		FormUtil.RedirectAfterInsertUpdate(FormView1, "JobEdit.aspx?{0}", JobDataSource);
		FormUtil.RedirectAfterAddNew(FormView1, "JobEdit.aspx");
		FormUtil.RedirectAfterCancel(FormView1, "Job.aspx");
		FormUtil.SetDefaultMode(FormView1, "JobNo");
	}
	protected void GridViewCatalog1_SelectedIndexChanged(object sender, EventArgs e)
	{
		string urlParams = string.Format("Keyword={0}", GridViewCatalog1.SelectedDataKey.Values[0]);
		Response.Redirect("CatalogEdit.aspx?" + urlParams, true);		
	}	
}


