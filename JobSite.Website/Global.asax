<%@ Application Language="C#" %>
<%@ Import Namespace="System.Net.Mail" %>
<script runat="server">

    void Application_Start(object sender, EventArgs e) 
    {
        //application start email		
		MailMessage msg = new MailMessage("support@getmmjob.com", "cnzbusiness@gmail.com");
        msg.Subject = string.Format(" *STARTUP* {0}", Server.MapPath(HttpContext.Current.Request.ApplicationPath));
		msg.IsBodyHtml = false;
        msg.Body = string.Format("Application {1} has started at {0} ", DateTime.Now.ToString(), Server.MapPath(HttpContext.Current.Request.ApplicationPath));
		
        try
        {
            SmtpClient client = new SmtpClient();
            client.Send(msg);
        }
        catch { }
        
    }
    
    void Application_End(object sender, EventArgs e) 
    {
        MailMessage msg = new MailMessage("support@getmmjob.com", "cnzbusiness@gmail.com");
        msg.Subject = string.Format(" *SHUTDOWN* {0}", Server.MapPath(HttpContext.Current.Request.ApplicationPath));
        msg.IsBodyHtml = false;
        msg.Body = string.Format("Application {1} has shutdown at {0} ", DateTime.Now.ToString(), Server.MapPath(HttpContext.Current.Request.ApplicationPath));

        try
        {
            SmtpClient client = new SmtpClient();
            client.Send(msg);
        }
        catch { }
    }
        
    void Application_Error(object sender, EventArgs e) 
    { 
        System.Exception ex = Server.GetLastError();
		string redirUrl = String.Empty;
		bool reportErr = true;

		if (string.Compare(ex.GetType().ToString(), "System.Web.HttpException", true) == 0)
        { 
			if (ex.Message.StartsWith("The file '") && ex.Message.EndsWith("' does not exist."))
            {
				if (Request.ApplicationPath.Length > 1)
					redirUrl = Request.ApplicationPath;
				
				redirUrl = redirUrl + "/Error404.aspx?404;" + Request.Url.AbsoluteUri;
			}
            else if (string.Compare(ex.Message,"Maximum request length exceeded.", true) == 0)
            {			
                JobSite.Services.CustomException customEx = new JobSite.Services.CustomException("The file you are trying to upload is too large.", ex);
				ex = customEx;
            }
			else if (string.Compare(ex.Message, "Path 'OPTIONS' is forbidden.", true) == 0)
				reportErr = false;
            else if (string.Compare(ex.Message, "Path 'PROPFIND' is forbidden.", true) == 0)
				reportErr = false;
            else if (string.Compare(ex.Message, "Path 'LOCK' is forbidden.", true) == 0)
				reportErr = false;
            else if (string.Compare(ex.Message, "Path 'PUT' is forbidden.", true) == 0)
				reportErr = false;			
		}

		if (!String.IsNullOrEmpty(redirUrl))
        {		
            Server.ClearError();
			Response.Redirect(redirUrl);
        }
		else if (!reportErr)
			Server.ClearError();
		else
        {	
            JobSite.Services.Exceptions handler = new JobSite.Services.Exceptions();
			handler.HandleException(ex, Request.Url.Host);
			//Session("Error500_DisplayToUser") = handler.DisplayToUser();
        }
    }

    void Session_Start(object sender, EventArgs e) 
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e) 
    {
       
    }

    public override string GetVaryByCustomString(HttpContext context, string arg)
    {
        if (arg == "hostheader")
        {
            return "Host=" + JobSite.Web.Utility.SiteID;
        }
        return base.GetVaryByCustomString(context, arg);
    }
       
</script>
