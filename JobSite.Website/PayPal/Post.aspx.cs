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
using JobSite.WebControls;

public partial class PayPal_Post : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        if (System.Configuration.ConfigurationManager.AppSettings["PayPalTestMode"] == "true")        
			PayPalJobPaymentForm1.TestMode = true;					
		
		if (JobSite.Web.Utility.ToInt32(Request.QueryString["JobNo"]) > 0)
		{
            JobSite.Services.JobService jbService = new JobSite.Services.JobService();
            JobSite.Entities.Job jb = jbService.GetByJobNo(JobSite.Web.Utility.ToInt32(Request.QueryString["JobNo"]));
			if (jb != null)
            {
				PayPalJobPaymentForm1.JobNo = jb.JobNo;
				if (PayPalJobPaymentForm1.Items.Count > 0)
					PayPalJobPaymentForm1.Visible = true;
			}
        }
        //else if (JobSite.Web.Utility.ToInt32(Request.QueryString["InvID"]) >0)
        //{
        //    JobSite.Services.InvoiceService invService = new JobSite.Services.InvoiceService();
        //    JobSite.Entities.Invoice inv = invService.GetByInvoiceId(JobSite.Web.Utility.ToInt32(Request.QueryString["InvID"]));
            
        //    if (inv != null) Then
        //        PayPalFormInv.Visible = True;
        //        PayPalFormInv.InvID = inv.ID;
        //    else
        //        throw new JobSite.Services.CustomException("Invoice is not awaiting merchant payment", true, true);
        //}
    }   
}
