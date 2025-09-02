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
using System.Text.RegularExpressions;
using System.Collections.Generic;

public partial class Controls_Jobs_JobList : System.Web.UI.UserControl
{

#region " Local Variables "	
		
#endregion

    #region " Properties "

    public int TotalNumbers
    {
        get { return JobSite.Web.Utility.ToInt32(ViewState["TotalNumbers"]); }
        set { ViewState["TotalNumbers"] = value; }
    }  

    #endregion

    protected void Page_Init(object sender, EventArgs e)
    {
        
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["search"]))
                InitSearchTerm(Server.UrlDecode(Request.QueryString["search"]));
            if (string.IsNullOrEmpty(Request.QueryString["page"]))
                BindJobs(GlobalProp.CurrentPageIndex);
            else
                BindJobs(JobSite.Web.Utility.ToInt32(Request.QueryString["page"]));
        }                
                     
    }

    private void InitSearchTerm(string searchQuery)
    {
        JobSite.Services.JobService jService = new JobSite.Services.JobService();
        JobSite.IndexEngine.Catalog _catalog = new JobSite.IndexEngine.Catalog();
        List<string> wordCollection = new List<string>();
        bool isPossibleLocation = false;
        int words = 0;
        string pattern = "[a-zA-Z]+";
        string temp = string.Empty;
        Regex _regex = new Regex(pattern);
        JobSite.IndexEngine.PorterStemmer stemmer = new JobSite.IndexEngine.PorterStemmer();
        for (Match match = _regex.Match(searchQuery); match.Success; match = match.NextMatch())
        {
            temp = match.Value.ToLower();
            if (isPossibleLocation)
                GlobalProp.Location = temp;
            else if (temp == "in" || temp == "at")
                isPossibleLocation = true;
            else
            {
                if (temp.Length > 1 && !JobSite.IndexEngine.CommonWords.IsCommonWord(temp))
                {
                    words++;
                    wordCollection.Add(stemmer.stem(temp));
                }
            }
        }

        wordCollection.Sort();

        GlobalProp.Keywords = string.Join("','", wordCollection.ToArray());
        GlobalProp.OrderBy = "";
        GlobalProp.CurrentPageIndex = 0;
    }

    protected string GetJobSummary(object obj)
    {
        if (obj == null)
            return "To see more information regarding this job, please click ";
        else
        {
            if (string.IsNullOrEmpty(obj.ToString()))
                return "To see more information regarding this job, please click ";
            else
                return obj.ToString();
        }
    }

    protected void Paging_PageChanged(int pageNo)
    {
        BindJobs(pageNo);                
    }

    private void BindJobs(int pageNo)
    {
        GlobalProp.CurrentPageIndex = pageNo;
        int startRow = pageNo; //(pageNo - 1) * (GlobalProp.RECORDS_PER_PAGE + 1);
        int totalcount = 0;
        JobSite.Services.JobService jbService = new JobSite.Services.JobService();
        if (string.IsNullOrEmpty(Request.QueryString["Cat"]))
            rptJobListRepeater.DataSource = jbService.SearchJobsPaged(GlobalProp.Keywords, JobSite.Web.Utility.SiteID, GlobalProp.OrderBy, startRow, GlobalProp.RECORDS_PER_PAGE, out totalcount);
        else
            rptJobListRepeater.DataSource = jbService.SearchCategoryJobsPaged(JobSite.Web.Utility.ToInt32(Request.QueryString["Cat"]), JobSite.Web.Utility.SiteID, GlobalProp.OrderBy, startRow, GlobalProp.RECORDS_PER_PAGE, out totalcount);
        rptJobListRepeater.DataBind();
        TotalNumbers = totalcount;

        PagingTop.RecordsPerPage = GlobalProp.RECORDS_PER_PAGE;
        PagingTop.Items = TotalNumbers;
        PagingTop.CurrentPage = GlobalProp.CurrentPageIndex;

        PagingBottom.RecordsPerPage = GlobalProp.RECORDS_PER_PAGE;
        PagingBottom.Items = TotalNumbers;
        PagingBottom.CurrentPage = GlobalProp.CurrentPageIndex;
       
        rptJobListRepeater.Visible = rptJobListRepeater.Items.Count > 0;
        pnlPagingTop.Visible = rptJobListRepeater.Items.Count > 0;
        pnlPagingBottom.Visible = rptJobListRepeater.Items.Count > 0;
        pnlNoRecruiters.Visible = rptJobListRepeater.Items.Count == 0;
    }
}
