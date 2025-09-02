using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

public partial class Recruiter_ImportJob : JobSite.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.SiteType == WebSiteType.GetMMJob)
            Page.Title = "Myanmar Jobs: Add or Edit your job";
        else if (this.SiteType == WebSiteType.JobQuery)
            Page.Title = "UK Job Query: Add or Edit your job";   
    }
}
