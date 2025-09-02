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
    partial class User_Login: JobSite.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.SiteType == WebSiteType.GetMMJob)
            {
                Page.Title = "Myanmar Jobs: Login";
                imgSiteLogo.ImageUrl = "/images/getmmjob.gif";
                pnlPage.CssClass = "page login soft-purple";
            } 
            else if (this.SiteType == WebSiteType.JobQuery)
            {
                Page.Title = "UK Job Query: Login";
                imgSiteLogo.ImageUrl = "/images/jobquery.gif";
                imgSiteLogo.Width = new Unit("45px");
                imgSiteLogo.Height = new Unit("40px");
                pnlPage.CssClass = "page login crimson-orange";
            }

            if (Request.IsAuthenticated)
                Response.Redirect("/Recruiter/");
        }

        protected void Login1_LoggedIn(object sender, EventArgs e)
        {
            
        }

        protected void CancelButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("/");
        }
    }
}