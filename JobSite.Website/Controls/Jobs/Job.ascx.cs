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

public partial class Controls_Jobs_Job : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
        {
            FormView1.DataSourceID = JobDataSource.ID;
            FormView1.Visible = true;
        }
    }

    public void LoadPreviewJob(JobSite.Entities.Job jb)
    {
        FormView1.Visible = false;
        pnlPreview.Visible = true;
        JobTitleLiteral.Text = jb.JobTitle;
        JobDetailsLiteral.Text = jb.JobDetails; //JobSite.Utility.MakeHTML(jb.JobDetails);        
    }

    protected string MakeHtml(string str)
    {
        //if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
        //    return Server.HtmlDecode(str);
        //else
        return Server.HtmlDecode(str);
    }
}
