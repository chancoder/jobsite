#region Using Directives

using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Net;
using System.Xml;

#endregion

namespace JobSite.Website
{
    partial class JobList:JobSite.Web.UI.Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (this.SiteType == WebSiteType.GetMMJob)
                Page.Title = "Myanmar Jobs : Job Search Results";
            else if (this.SiteType == WebSiteType.JobQuery)
                Page.Title = "Job Query : Job Search Results";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string strLink = string.Empty;

            if (this.SiteType == WebSiteType.GetMMJob)
                strLink = ConfigurationManager.AppSettings.Get("GetMMJobRSSlink");
            else if (this.SiteType == WebSiteType.JobQuery)            
                strLink = ConfigurationManager.AppSettings.Get("JobQueryRSSlink");

            if (!string.IsNullOrEmpty(strLink))
            {
                WebRequest rssReq = WebRequest.Create(strLink);
                WebProxy px = new WebProxy(strLink);
                rssReq.Proxy = px;
                rssReq.Timeout = 5000;
                try
                {
                    WebResponse rep = rssReq.GetResponse();
                    XmlTextReader xtr = new XmlTextReader(rep.GetResponseStream());
                    DataSet ds = new DataSet();
                    ds.ReadXml(xtr);
                    if (ds.Tables.Count >= 4)
                    {
                        if (ds.Tables[3].Rows.Count > 0)
                        {
                            rptRSSJobList.DataSource = ds.Tables[3];
                            rptRSSJobList.DataBind();
                        }
                    }                    
                }
                catch{}
            }

                        
        }
    }
}