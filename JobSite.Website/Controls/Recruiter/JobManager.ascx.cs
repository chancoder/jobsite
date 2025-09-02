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
using JobSite.Entities;
using JobSite.Services;
using JobSite.Web.Data;

public partial class Controls_Recruiter_JobManager : System.Web.UI.UserControl
{
    protected void Page_Init(object sender, EventArgs e)
    {
        int empNo = 0;
        JobSite.Services.TbxEmpUserService empUserService = new JobSite.Services.TbxEmpUserService();
        TList<JobSite.Entities.TbxEmpUser> empList = empUserService.GetByUserId(JobSite.Services.Membership.GetUserId());
        if (empList.Count > 0)
            empNo = empList[0].EmpNo;
        CustomParameter p = JobDataSource.Parameters["WhereClause"] as CustomParameter;        
        p.Value = string.Format("JobSiteID={0} AND EmpNo={1}", JobSite.Web.Utility.SiteID, empNo);               
    }
  
    protected void gvJobs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {            
            int jobNo = JobSite.Web.Utility.ToInt32(gvJobs.DataKeys[e.Row.RowIndex].Value);
            HyperLink EditJobLink = (HyperLink)e.Row.FindControl("EditJobLink");
            HyperLink PayJobLink = (HyperLink)e.Row.FindControl("PayJobLink");

            if (jobNo > 0)
            {
                 EditJobLink.NavigateUrl = string.Format(EditJobLink.NavigateUrl, jobNo);
                 PayJobLink.NavigateUrl = string.Format(PayJobLink.NavigateUrl, jobNo);
            }
            e.Row.Cells[0].CssClass = "commandcolumn";

            e.Row.Attributes.Add("onmouseover", "this.className='rowhighlight';");
            e.Row.Attributes.Add("onmouseout", "this.className='rownormal';");
           
        }        
    }

    protected void gvJobs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "MakeLIVE")
        {
            if (JobSite.Services.Membership.IsInRole("SuperEmployer"))
            {
                JobService jbService = new JobService();
                Job jb = jbService.GetByJobNo(JobSite.Web.Utility.ToInt32(e.CommandArgument));
                jb.JobStatus = 4;
                jbService.Update(jb);
                if (jb.JobCategory.HasValue)
                    Cache.Remove(string.Format("JobCategory-{0}-{1}", jb.JobCategory.Value, JobSite.Web.Utility.SiteID));
                JobDataSource.Select();
                gvJobs.DataBind();
            }
        }
    }

    protected string TrimText(object str, int len)
    {
        if (str == null)
            return "";
        else if (string.IsNullOrEmpty(str.ToString()))
            return "";
        else if (str.ToString().Length <= len)
            return str.ToString();
        else
            return str.ToString().Substring(0, len) + "...";
    }

    protected string GetDateString(object str)
    {
        if (str == null)
            return "";
        else if (string.IsNullOrEmpty(str.ToString()))
            return "";

        DateTime dt = DateTime.MinValue;
        if (DateTime.TryParse(str.ToString(), out dt))
        {
            if (DateTime.Compare(GetToday(), dt) <= 0)
                return "Today";
            else if (DateTime.Compare(GetYesterday(), dt) <= 0)
                return "Yesterday";
            else if (DateTime.Compare(GetToday().AddYears(-1), dt) <= 0)
                return dt.ToString("dd/MMM");
            else
                return "Older";
        }
        else
            return "";
    }

    private DateTime GetToday()
    {
        return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
    }

    private DateTime GetYesterday()
    {
        return GetToday().AddDays(-1);
    } 
}
