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

public partial class Controls_Jobs_AddJob2 : System.Web.UI.UserControl
{
    private bool isPromotion = false;
    public string NextUrl
    {
        get { if (ViewState["PreviewNextUrl"] != null) return ViewState["PreviewNextUrl"].ToString(); else return string.Empty; }
        set { ViewState["PreviewNextUrl"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
        {
            FormView1.DataSourceID = JobDataSource.ID;
            FormView1.Visible = true;
        }
        else if (Session["TempJob"] != null)
        {
            LoadPreviewJob((JobSite.Entities.Job)Session["TempJob"]);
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

    protected void btnPrevious_Click(object sender, System.EventArgs e)
    {
        if (string.IsNullOrEmpty(NextUrl))
            Response.Redirect(string.Format("/Recruiter/Job.aspx?Page=1&JobNo={0}", Request.QueryString["JobNo"]));
        else
            Response.Redirect(string.Format("/Register.aspx?Page=1&JobNo={0}", Request.QueryString["JobNo"]));
    }

    protected void btnNext_Click(object sender, System.EventArgs e)
    {
        if (Page.IsValid)
        {
            string urlString = "/Recruiter/Job.aspx?Page=4&JobNo={0}&status={1}";
            if (!string.IsNullOrEmpty(NextUrl))
                urlString = NextUrl;

            if (FormView1.DataKey.Values["JobStatus"].ToString() == "4" || isPromotion)
                Response.Redirect(string.Format(urlString, Request.QueryString["JobNo"], JobSite.Web.Utility.GetEncryptQueryString("JobNo")));
            else
            {
                if (Request.IsAuthenticated)
                {
                    if (JobSite.Services.Membership.IsInRole("SuperEmployer"))
                    {
                        JobService jbService = new JobService();
                        Job jb = jbService.GetByJobNo(JobSite.Web.Utility.ToInt32(Request.QueryString["JobNo"]));
                        jb.JobStatus = 4;
                        jbService.Update(jb);
                        if (jb.JobCategory.HasValue)
                            Cache.Remove(string.Format("JobCategory-{0}-{1}", jb.JobCategory.Value, JobSite.Web.Utility.SiteID));
                        Response.Redirect(string.Format(NextUrl, Request.QueryString["JobNo"], JobSite.Web.Utility.GetEncryptQueryString("JobNo")));
                    }
                    else
                        Response.Redirect(string.Format("/PayPal/Post.aspx?JobNo={0}", Request.QueryString["JobNo"]));
                }
                else if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
                    Response.Redirect(string.Format("/PayPal/Post.aspx?JobNo={0}", Request.QueryString["JobNo"]));
            }
        }
    }

    protected void PromotionValidator_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = string.IsNullOrEmpty(txtPromotionCode.Text.Trim());

        if (!string.IsNullOrEmpty(txtPromotionCode.Text.Trim()))
        {
            string promoCode = txtPromotionCode.Text.Trim();
            promoCode = promoCode.Replace("--", "");
            promoCode = promoCode.Replace("-", "");
            promoCode = promoCode.Replace("%", "");
            promoCode = promoCode.Replace("'", "");
            promoCode = promoCode.Replace(";", "");
            PromotionService promoService = new PromotionService();
            JobService jbService = new JobService();
            Promotion promo = null;
            TList<Promotion> promoList = promoService.Find(string.Format("PromotionCode = '{0}'", promoCode));
            args.IsValid = false;
            if (promoList.Count == 1)
            {
                args.IsValid = false;
                if (string.Compare(promoList[0].PromotionCode, promoCode, true) == 0 && promoList[0].Credit > 0)
                {
                    int jobNo = JobSite.Web.Utility.ToInt32(Request.QueryString["JobNo"]);
                    promo = promoList[0];
                    promo.Credit -= 1;
                    promoService.Update(promo);
                    Job jb = jbService.GetByJobNo(jobNo);
                    jb.JobStatus = 4;
                    jb.JobRef = promoCode;
                    jbService.Update(jb);
                    isPromotion = true;
                    args.IsValid = true;
                }
            }        
        }
    }
}
