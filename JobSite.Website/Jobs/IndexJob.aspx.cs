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

public partial class Jobs_IndexJob : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
            {
                DateTime dtStart = DateTime.Now;
                JobSite.Services.JobService _jobService = new JobSite.Services.JobService();
                JobSite.Entities.TList<JobSite.Entities.Job> jobs = _jobService.GetAll();
                foreach (JobSite.Entities.Job job in jobs)
                {
                    BuildCatalog(job.JobNo);
                }
                DateTime dtEnd = DateTime.Now;
                Response.Write(new TimeSpan(dtEnd.Subtract(dtStart).Ticks).TotalSeconds);
                //BuildCatalog(Convert.ToInt32(Request.QueryString["JobNo"]));
            }

        }
    }

    private void BuildCatalog(int jobNo)
    {
        JobSite.Services.JobService _jobService = new JobSite.Services.JobService();
        JobSite.Entities.Job _job = _jobService.GetByJobNo(jobNo);

        if (_job != null)
        {
            JobSite.IndexEngine.Catalog _catalog = new JobSite.IndexEngine.Catalog();
            List<string> wordCollection = new List<string>();
            int words = 0;
            string pattern = "[a-zA-Z]+";
            string temp = string.Empty;
            string additionalWords = string.Empty;
            additionalWords = _job.JobTitle;
            if (!string.IsNullOrEmpty(_job.JobSummary))
                additionalWords += " " + _job.JobSummary;
            if (!string.IsNullOrEmpty(_job.JobEmpName))
                additionalWords += " " + _job.JobEmpName;
            Regex _regex = new Regex(pattern);
            JobSite.IndexEngine.PorterStemmer stemmer = new JobSite.IndexEngine.PorterStemmer();
            for (Match match = _regex.Match(additionalWords); match.Success; match = match.NextMatch())
            {
                temp = match.Value.ToLower();
                if (temp.Length > 2 && !JobSite.IndexEngine.CommonWords.IsCommonWord(temp))
                {
                    words++;
                    wordCollection.Add(stemmer.stem(temp));
                }
                else if (temp.Length > 1 && !JobSite.IndexEngine.CommonWords.IsCommonWord(temp))
                {
                    words++;
                    wordCollection.Add(temp);
                }
            }
            for (Match match = _regex.Match(_job.JobDetails); match.Success; match = match.NextMatch())
            {
                temp = match.Value.ToLower();
                if (temp.Length > 2 && !JobSite.IndexEngine.CommonWords.IsCommonWord(temp))
                {
                    words++;
                    wordCollection.Add(stemmer.stem(temp));
                }
                else if (temp.Length > 1 && !JobSite.IndexEngine.CommonWords.IsCommonWord(temp))
                {
                    words++;
                    wordCollection.Add(temp);
                }
            }
            //if (!string.IsNullOrEmpty(_job.JobTown))
            //    wordCollection.Add(_job.JobTown);
            
            wordCollection.Sort();

            foreach (string str in wordCollection)
            {
                _catalog.Add(str, jobNo);
            }

            JobSite.Services.CatalogService catService = new JobSite.Services.CatalogService();
            catService.AddCatalog(_catalog.GetDBCatalogItems(jobNo));
        }
    }
}
