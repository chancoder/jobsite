#region Using Directives

using System;
using System.Data;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

#endregion

namespace JobSite.Website
{
    partial class Job : JobSite.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {            
            if (Request.UrlReferrer != null)
            {
                lnkHeaderBack.NavigateUrl += Request.UrlReferrer.Query;
                lnkFooterBack.NavigateUrl += Request.UrlReferrer.Query;
            }            
        }
    }
}
