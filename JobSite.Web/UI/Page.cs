
using Microsoft.VisualBasic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Globalization;
using System.Threading;
using System.ComponentModel;
using System.Web.UI.HtmlControls;

namespace JobSite.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class Page : System.Web.UI.Page
    {
        #region " Enumerator "
        /// <summary>
        /// 
        /// </summary>
        public enum WebSiteType
        {
            /// <summary>
            /// 
            /// </summary>
            GetMMJob = 1,
            /// <summary>
            /// 
            /// </summary>
            JobQuery = 2
        }

        #endregion
        #region " Properties "
        private string _pageLanguage = "en-GB";
        /// <summary>
        /// 
        /// </summary>
        public string PageLanguage
        {
            get{return _pageLanguage;}
            set{_pageLanguage = value;}
        }
        private WebSiteType _siteType = WebSiteType.JobQuery;
        /// <summary>
        /// 
        /// </summary>
        public WebSiteType SiteType
        {
            get { return _siteType; }
            set { _siteType = value; }
        }

        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPreInit(System.EventArgs e)
        {    
            string language = _pageLanguage;
            if (string.IsNullOrEmpty(language)) 
            {
                language = JobSite.Web.Utility.ToString(Session["language"]);
            }
            if (Request.Url != null)
            {
                if (!string.IsNullOrEmpty(Request.Url.Host))
                {
                    if (Request.Url.Host.Contains("jobquery"))
                    {	    
                        if (language != "en-GB" && System.IO.File.Exists(Server.MapPath("~/MasterPages/jobquery." + language + ".master")))
			                Page.MasterPageFile = "~/MasterPages/jobquery." + language + ".master";
		                else if (System.IO.File.Exists(Server.MapPath("~/MasterPages/jobquery.master")))
			                Page.MasterPageFile = "~/MasterPages/jobquery.master";
                        _siteType = WebSiteType.JobQuery;
                        Page.Theme = "standard";
                    }
                    else if (Request.Url.Host.Contains("getmmjob"))
                    {
                        if (language != "en-GB" && System.IO.File.Exists(Server.MapPath("~/MasterPages/getmmjob." + language + ".master")))
			                Page.MasterPageFile = "~/MasterPages/getmmjob." + language + ".master";
		                else if (System.IO.File.Exists(Server.MapPath("~/MasterPages/getmmjob.master")))
			                Page.MasterPageFile = "~/MasterPages/getmmjob.master";
                        _siteType = WebSiteType.GetMMJob;
                        Page.Theme = "standard";
                    }
                }
            }		
	    }
    }  
}