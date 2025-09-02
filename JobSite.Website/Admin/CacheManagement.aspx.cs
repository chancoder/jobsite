using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

public partial class Admin_CacheManagement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        int i = 0;
        for(i=0;i < 100;i++)
        {
            if (Cache[string.Format("JobCategory-{0}-{1}", i, JobSite.Web.Utility.SiteID)] != null)
                Cache.Remove(string.Format("JobCategory-{0}-{1}", i, JobSite.Web.Utility.SiteID));
        }
    }
}
