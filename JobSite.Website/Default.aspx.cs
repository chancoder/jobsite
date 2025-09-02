#region Using Directives

using System;
using System.Data;
using System.Collections;
using System.Configuration;
using System.Web;
using System.Web.Caching;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.Collections.Generic;

#endregion

namespace JobSite.Website
{
	public partial class _Default : JobSite.Web.UI.Page 
	{

        protected void Page_Init(object sender, EventArgs e)
        {            
            if (this.SiteType == WebSiteType.GetMMJob)
            {
                pnlGetMMJob.Visible = true;
                Page.Title = "Myanmar Jobs: Search jobs easily or advertise your Recruitment";
                ltTitleMessage.Text = "Jobs for Myanmar people and Jobs in Myanmar";                
            }
            else if (this.SiteType == WebSiteType.JobQuery)
            {
                pnlJobQuery.Visible = true;
                Page.Title = "UK Job Query: Search jobs easily or advertise your Recruitment";
                ltTitleMessage.Text = "Job Query for United Kingdom (Great Britain)";                
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtSearch.Text.Trim())))
                Response.Redirect(string.Format("JobList.aspx?search={0}", Server.UrlEncode(txtSearch.Text.Trim())));
            else
                Response.Redirect("JobList.aspx?Cat=0");
        }

        protected void JobCategoryList_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            DataList dl = (DataList)sender;
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblJobCount = (Label)e.Item.FindControl("JobCountLiteral");
                int jobCategory = JobSite.Web.Utility.ToInt32(dl.DataKeys[e.Item.ItemIndex]);
                int jobCount = 0;
                JobSite.Services.JobService jbService = new JobSite.Services.JobService();
                if (jobCategory > 0)
                {
                    if (Cache[string.Format("JobCategory-{0}-{1}", jobCategory, JobSite.Web.Utility.SiteID)] == null)
                    {
                        jobCount = jbService.GetJobCount(jobCategory, JobSite.Web.Utility.SiteID);
                        Cache.Add(string.Format("JobCategory-{0}-{1}", jobCategory, JobSite.Web.Utility.SiteID), jobCount, null, DateTime.Now.AddMinutes(60), Cache.NoSlidingExpiration, CacheItemPriority.High, null);
                    }
                    else
                        jobCount = JobSite.Web.Utility.ToInt32(Cache[string.Format("JobCategory-{0}-{1}", jobCategory, JobSite.Web.Utility.SiteID)]);                                       
                }
                if (jobCount > 0)
                    lblJobCount.Text = string.Format("({0})", jobCount);               
            }
        }
    }
}
