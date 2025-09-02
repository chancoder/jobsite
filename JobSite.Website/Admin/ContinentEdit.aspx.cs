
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

public partial class ContinentEdit : System.Web.UI.Page
{
	protected void Page_Load(object sender, EventArgs e)
	{		
		FormUtil.RedirectAfterInsertUpdate(FormView1, "ContinentEdit.aspx?{0}", ContinentDataSource);
		FormUtil.RedirectAfterAddNew(FormView1, "ContinentEdit.aspx");
		FormUtil.RedirectAfterCancel(FormView1, "Continent.aspx");
		FormUtil.SetDefaultMode(FormView1, "ContinentId");
	}
}


