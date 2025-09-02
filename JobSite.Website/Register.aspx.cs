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
    partial class Register : JobSite.Web.UI.Page
    {
        /// <summary>
        /// 
        /// </summary>
        public int PageNo
        {
            get { return JobSite.Web.Utility.ToInt32(Request.QueryString["Page"]); }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (this.SiteType == WebSiteType.GetMMJob)
                Page.Title = "Myanmar Jobs: Add New job and Register with us";                            
            else if (this.SiteType == WebSiteType.JobQuery)
                Page.Title = "UK Job Query: Add New job and Register with us";                                    
        }

        protected void Page_Load(object sender, System.EventArgs e)
        {
            switch (PageNo)
            {
                case 1:
                    AddJob1.Visible = true;
                    AddJobPreview1.Visible = false;
                    pnlIncomplete.Visible = false;
                    pnlCompleted.Visible = false;
                    break;
                case 2:
                    AddJob1.Visible = false;
                    AddJobPreview1.Visible = true;
                    pnlIncomplete.Visible = false;
                    pnlCompleted.Visible = false;
                    break;
                case 3:
                    AddJob1.Visible = false;
                    AddJobPreview1.Visible = false;
                    pnlIncomplete.Visible = true;
                    pnlCompleted.Visible = false;
                    break;
                case 4:
                    string tmp = JobSite.Web.Utility.GetDecryptQueryString("status");
                    if (tmp == Request.QueryString["JobNo"])
                    {
                        if (this.SiteType == WebSiteType.JobQuery && (!string.IsNullOrEmpty(Request.QueryString["JobNo"])))
                            Server.Execute(string.Format("/Jobs/IndexJob.aspx?JobNo={0}", Request.QueryString["JobNo"]));
                        AddJob1.Visible = false;
                        AddJobPreview1.Visible = false;
                        pnlIncomplete.Visible = false;
                        pnlCompleted.Visible = true;
                        ViewYourVacancy.NavigateUrl = string.Format(ViewYourVacancy.NavigateUrl, Request.QueryString["JobNo"]);
                    }
                    else
                    {
                        AddJob1.Visible = false;
                        AddJobPreview1.Visible = false;
                        pnlIncomplete.Visible = true;
                        pnlCompleted.Visible = false;
                    }
                    break;
                default:
                    //Response.Redirect("/");
                    AddJob1.Visible = true;
                    AddJobPreview1.Visible = false;
                    pnlIncomplete.Visible = false;
                    pnlCompleted.Visible = false;
                    break;
            }
        }     
   }
}