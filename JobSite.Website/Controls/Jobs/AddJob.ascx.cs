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

public partial class Controls_Jobs_AddJob : System.Web.UI.UserControl
{
    //public event Action<JobSite.Entities.Job> nextPressed;
    private bool _loginOK = false;    

    public bool ShowPassword
    {
		get {return JobSite.Web.Utility.ToBoolean(ViewState["ShowPassword"]);}		
		set {ViewState["ShowPassword"] = value;}		
    }

    public string NextUrl
    {
        get { if (ViewState["NextUrl"] != null) return ViewState["NextUrl"].ToString(); else return string.Empty; }
        set { ViewState["NextUrl"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["JobNo"]))
                SetJobValues(Request.QueryString["JobNo"]);

            if (Request.IsAuthenticated)                            
                pnlEmail.Visible = false;
            
            dataJobStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            dataJobCloseDate.Text = DateTime.Now.AddDays(60).ToString("dd/MM/yyyy");
            
            JobSite.Web.UI.Page p = (JobSite.Web.UI.Page)this.Page;
            if (p.SiteType == JobSite.Web.UI.Page.WebSiteType.GetMMJob)
            {
                dataJobCountry.SelectedValue = "89";
                //pnlJobCategory.Visible = true;
                ltCostMessage.Text = "10 USD";
            }
            else if (p.SiteType == JobSite.Web.UI.Page.WebSiteType.JobQuery)
            {
                dataJobCountry.SelectedValue = "1";
                //pnlJobCategory.Visible = false;
                ltCostMessage.Text = "10 GBP";
            }       
        }
        else
            lblSentMessage.Visible = false;
    }

    private void SetJobValues(string strJobNo)
    {
        int jobNo = JobSite.Web.Utility.ToInt32(strJobNo);
        JobSite.Entities.Job jb = new JobSite.Entities.Job();
        JobSite.Services.JobService jbService = new JobSite.Services.JobService();

        jb = jbService.GetByJobNo(jobNo);

        if (jb != null)
        {
            dataJobEmpName.Text = jb.JobEmpName;
            dataJobTitle.Text = jb.JobTitle;
            dataJobSummary.Text = jb.JobSummary;
            if (jb.JobCategory.HasValue)
                dataJobCategory.SelectedValue = jb.JobCategory.Value.ToString();
            dataJobDetails.Text = jb.JobDetails;
            dataJobTown.Text = jb.JobTown;
            dataJobPostCode.Text = jb.JobPostCode;
            if (jb.JobCountry.HasValue)
                dataJobCountry.SelectedValue = jb.JobCountry.Value.ToString();
            dataJobSalary.Text = jb.JobSalary;
            if (jb.JobStartDate.HasValue)
                dataJobStartDate.Text = jb.JobStartDate.Value.ToString("dd/MM/yyyy");
            if (jb.JobCloseDate.HasValue)
                dataJobCloseDate.Text = jb.JobCloseDate.Value.ToString("dd/MM/yyyy");

            if (jb.JobStatus == 4)  //When the job is live don't let some field change
            {
                dataJobCountry.Enabled = false;
                dataJobStartDate.Enabled = false;
                calext_dataJobStartDate.Enabled = false;
                dataJobCloseDate.Enabled = false;
                calext_dataJobCloseDate.Enabled = false;
            }
            ViewState["EmpNo"] = jb.EmpNo;
            ViewState["JobNo"] = jb.JobNo;
        }
    }

    public void SetupJob(string jobTitle, string jobDetails)
    {
        dataJobTitle.Text = jobTitle;
        if (jobDetails.Length > 200)
            dataJobSummary.Text = jobDetails.Substring(0, 200);
        else
            dataJobSummary.Text = jobDetails;
        dataJobSummary.Text = dataJobSummary.Text.Replace("<br />","");        
        dataJobDetails.Text = jobDetails;
    }

    public void DoProcessPreviewJob()
    {
        if (Page.IsValid)
        {
            JobSite.Services.TbxEmpUserService empUserService = new JobSite.Services.TbxEmpUserService();
            JobSite.Services.UserService usrService = new JobSite.Services.UserService();
            JobSite.Entities.TbxEmpUser entity = null;
            JobSite.Entities.User user = JobSite.Services.Membership.GetUserByUsername(dataEmail.Text);
            if (Request.IsAuthenticated)
            {
                TList<JobSite.Entities.TbxEmpUser> list = empUserService.GetByUserId(JobSite.Services.Membership.GetUserId());
                if (list != null)
                {
                    if (list.Count == 1)
                        entity = list[0];
                }

            }
            else if (user == null)
            {
                user = new JobSite.Entities.User();
                if (dataJobCountry.SelectedIndex > 0)
                    user.Country = JobSite.Web.Utility.ToInt32(dataJobCountry.SelectedValue);
                else
                    user.Country = 0;
                user.FirstName = "";
                user.LastName = "";
                user.UserEmail = dataEmail.Text;
                user.UserPassword = JobSite.Services.Membership.GeneratePassword();
                if (!string.IsNullOrEmpty(Request.ServerVariables["REMOTE_ADDR"]))
                    user.LastIpAddress = Request.ServerVariables["REMOTE_ADDR"];
                user.LastLogin = DateTime.Now;

                user.CreatedBy = 0;
                user.CreatedDate = DateTime.Now;
                usrService.Insert(user);

                JobSite.Services.EmployerService empService = new JobSite.Services.EmployerService();
                JobSite.Entities.Employer emp = GetEmployer();
                empService.Insert(emp);

                entity = new JobSite.Entities.TbxEmpUser();
                entity.EmpNo = emp.EmpNo;
                entity.UserId = user.UserId;
                entity.CreatedBy = 0;
                entity.CreatedDate = DateTime.Now;
                empUserService.Insert(entity);

                JobSite.Services.Membership.AddRole(user.UserId, 2); //Employer Role
                
                FormsAuthentication.SetAuthCookie(user.UserEmail, false);
                JobSite.Web.Utility.OnLoggedIn(user.UserId);
                NotifyEmployer(user.UserEmail, user.UserPassword);
            }
            else if (_loginOK)
            {
                if (user != null && System.Web.Security.Membership.ValidateUser(user.UserEmail, user.UserPassword))
                {
                    FormsAuthentication.SetAuthCookie(user.UserEmail, false);
                    JobSite.Web.Utility.OnLoggedIn(user.UserId);

                    usrService.Save(user);
                    TList<JobSite.Entities.TbxEmpUser> list = empUserService.GetByUserId(user.UserId);
                    if (list != null)
                    {
                        if (list.Count == 1)
                            entity = list[0];
                    }
                }
            }

            if (entity != null)
                ViewState["EmpNo"] = entity.EmpNo;                        
        }        
    }

    public int Save()
    {
        JobSite.Services.JobService jbService = new JobSite.Services.JobService();
        JobSite.Entities.Job jb = GetJobValues();       

        if (ViewState["EmpNo"] != null)
        {
            jb.EmpNo = JobSite.Web.Utility.ToInt32(ViewState["EmpNo"]);
            if (ViewState["JobNo"] == null)
                jbService.Insert(jb);
            else
            {
                int jobNo = JobSite.Web.Utility.ToInt32(ViewState["JobNo"]);
                jb = jbService.GetByJobNo(jobNo);
                jb.JobEmpName = dataJobEmpName.Text;
                jb.JobTitle = dataJobTitle.Text;
                jb.JobDetails = dataJobDetails.Text;
                if (string.IsNullOrEmpty(dataJobSummary.Text))
                    jb.JobSummary = GetSummary(dataJobDetails.Text);
                else
                    jb.JobSummary = dataJobSummary.Text;
                jb.JobTown = dataJobTown.Text;
                jb.JobPostCode = dataJobPostCode.Text;
                jb.JobSalary = dataJobSalary.Text;
                if (dataJobCategory.SelectedIndex > 0)
                    jb.JobCategory = JobSite.Web.Utility.ToInt32(dataJobCategory.SelectedValue);
                jbService.Update(jb);
            }
        }
        return jb.JobNo;
    }

    public JobSite.Entities.Job GetJobValues()
    {
        JobSite.Entities.Job jb = new JobSite.Entities.Job();
        
        jb.JobNo = 0;

        //jb.EmpNo = 0;
        jb.JobEmpName = dataJobEmpName.Text;
       
        jb.JobStartDate = JobSite.Web.Utility.ToDateTime(dataJobStartDate.Text);
        jb.JobCloseDate = JobSite.Web.Utility.ToDateTime(dataJobCloseDate.Text);
        jb.JobExpiryDate = DateTime.Now.AddDays(60);     
        if (jb.JobCloseDate.HasValue)
        {
            if (DateTime.Compare(jb.JobCloseDate.Value, DateTime.Now.AddDays(60)) <= 0)
                jb.JobExpiryDate = jb.JobCloseDate.Value;
        }           
        jb.JobTitle = dataJobTitle.Text;        
        jb.JobDetails = dataJobDetails.Text;        
        if (string.IsNullOrEmpty(dataJobSummary.Text))
            jb.JobSummary = GetSummary(dataJobDetails.Text);
        else
            jb.JobSummary = dataJobSummary.Text;
        jb.JobTown = dataJobTown.Text;
        jb.JobPostCode = dataJobPostCode.Text;
        jb.JobLat = 0;
        jb.JobLng = 0;                     
        jb.JobSalary = dataJobSalary.Text;
        if (dataJobCategory.SelectedIndex > 0)
            jb.JobCategory = JobSite.Web.Utility.ToInt32(dataJobCategory.SelectedValue);
        if (dataJobCountry.SelectedIndex > 0)
            jb.JobCountry = JobSite.Web.Utility.ToInt32(dataJobCountry.SelectedValue);
        jb.JobSiteId = JobSite.Web.Utility.SiteID;
        jb.CreatedBy = 0;
        jb.CreatedDate = DateTime.Now;
        jb.JobStatus = 1;
        
        return jb;
    }

    private JobSite.Entities.Employer GetEmployer()
    {
        JobSite.Entities.Employer emp = new JobSite.Entities.Employer();

        emp.EmpName = dataJobEmpName.Text;
        emp.EmpEmail = dataEmail.Text;
        emp.EmpTown = dataJobTown.Text;
        emp.EmpPostCode = dataJobPostCode.Text;
        emp.EmpSiteId = JobSite.Web.Utility.SiteID;
        if (dataJobCountry.SelectedIndex > 0)
            emp.EmpCountry = JobSite.Web.Utility.ToInt32(dataJobCountry.SelectedValue);
        emp.CreatedBy = 0;
        emp.CreatedDate = DateTime.Now;      

        return emp;
    }

    protected void EmailCustomValidator_ServerValidate(object source, ServerValidateEventArgs args)
    {
        args.IsValid = true;

		if ((!Page.Request.IsAuthenticated) && JobSite.Services.Membership.IsExistingUser(args.Value.ToLower())) 
        {
            if (ShowPassword)
            {
                 if (String.IsNullOrEmpty(dataPassword.Text))
                {
                    args.IsValid = false;
                    EmailCustomValidator.ErrorMessage = "Password is required";
                }
                else
                {
                    JobSite.Entities.User user = JobSite.Services.Membership.GetUserByUsername(args.Value);
                    if (user != null && (user.UserPassword.ToLower() == dataPassword.Text.ToLower()))
                        _loginOK = true;
                    else
                    {
                        args.IsValid = false;
                        EmailCustomValidator.ErrorMessage = "Password is incorrect, please input correct password";
                    }
                }
            }
            else
            {
                args.IsValid = false;
                EmailCustomValidator.ErrorMessage = "Email address is already registered, please enter your password below to login";

                ShowPassword = true;
                phPassword.Visible = true;
            }
		}
    }

    private string GetSummary(string strDetails)
    {
        string tmp = JobSite.Web.Utility.RemoveHtmlFormatting(strDetails, true);

        if (tmp.Length > 200)
            tmp = tmp.Substring(0, 199);

        return tmp;
    }

    protected void btnNext_Click(object sender, System.EventArgs e)
    {
        if (Page.IsValid)
        {
            DoProcessPreviewJob();
            int jobno = Save();
            if (string.IsNullOrEmpty(NextUrl))
                Response.Redirect(string.Format("/Recruiter/Job.aspx?Page=2&JobNo={0}", jobno));
            else
                Response.Redirect(string.Format(NextUrl, jobno));
            //Session["TempJob"] = GetJobValues();                    
        } 
    }

    protected void lnkForgotPassword_Click(object sender, EventArgs e)
    {
        UserService usrService = new UserService();
        User usr = usrService.GetByUserEmail(dataEmail.Text);
        if (usr != null)
        {
            NotifyEmployer(usr.UserEmail, usr.UserPassword);
            lblSentMessage.Visible = true;
        }
    }

    private void NotifyEmployer(string emailAddress, string passwd)
    {
        JobSite.Web.Email emailObj = JobSite.Web.Emailer.GetEmail("\\Recruiter\\Welcome.xml");
        
        emailObj.ToAddress = emailAddress;        
        
        emailObj.setToken("[PASSWORD]", passwd);
        emailObj.setToken("[EMAIL]",emailAddress);

        emailObj.SmtpHost = "auth.smtp.1and1.co.uk";                
        emailObj.Send();
    }
}
