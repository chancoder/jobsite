using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.UI.WebControls;
using System.Web;

partial class Controls_MasterPage_LoginBar : System.Web.UI.UserControl
{
    public bool ShowWelcomeInfo
    {
        set { WelcomePanel.Visible = value; }
    }

    protected void HomePageLogin_LoggedIn(object sender, System.EventArgs e)
    {
        JobSite.Web.Utility.OnLoggedIn((System.Web.UI.WebControls.Login)sender);        
    }

    protected void HomePageLogin_LoginError(object sender, System.EventArgs e)
    {
        PlaceHolder errorBox = (PlaceHolder)HomePageLogin.FindControl("ErrorPlaceHolder");
        if ((errorBox != null))
        {
            errorBox.Visible = true;
        }
        //JobSite.Workflow.LogEvent.LoginError(Eteach.UI.Web.Utility.GetServerName(), HomePageLogin.UserName, HomePageLogin.Password, Eteach.UI.Web.Utility.GetIPForLog());
    }


    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            NotLoggedInPanel.Visible = false;
            LoggedInPanel.Visible = true;
            HomePageLogin.Visible = false;            
        }
        else
        {
            //NotLoggedInPanel.Visible = true;
            LoggedInPanel.Visible = false;
            //updpnlLogin.Visible = true;            
        }        
    }

    protected void Page_PreRender(object sender, System.EventArgs e)
    {
        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            JobSite.Entities.User user = null;
            try
            {
                user = JobSite.Services.Membership.GetUser();
            }
            catch //(Exception ex)
            {
            }

            if ((user != null))
            {
                LoginNameHyperLink.Text = user.UserEmail;
                //MessagesHyperLink.Text = "Messages (" + Eteach.Workflow.Messaging.GetNumberOfNewMessages(user.ID, Eteach.Core.Web.Utility.GetCurrentSiteType()) + ")";

                //if (BasketPanel.Visible)
                //{
                //    Eteach.Entity.VacancyBasket vacancyBasket = Eteach.UI.Web.Utility.GetJobBasket();
                //    if ((vacancyBasket != null))
                //    {
                //        BasketHyperLink.Text = "Saved Jobs  (" + vacancyBasket.Count + ")";
                //    }
                //}

                //ShowLanguagePanel(user.ID);

            }

        }
        else        
            WelcomePanel.Visible = false;                
    }


    //private void ShowLanguagePanel(Guid userId)
    //{
    //    .Entity.JobSeeker jobseeker = Eteach.Workflow.Jobseeker.GetJobseeker(userId);

    //    if (((jobseeker != null)) && jobseeker.UKRegion == 5)
    //    {
    //        //If Eteach.Workflow.Lookup.GetDisplayString("CountyEWSI", jobseeker.CurrentCountyID.ToString) = "W" Then

    //        if (System.Threading.Thread.CurrentThread.CurrentCulture.Name == "en-GB")
    //        {
    //            LanguagePanel.Visible = true;
    //            EnglishHyperlink.Enabled = false;
    //            WelshHyperLink.Enabled = true;


    //        }
    //        else if (System.Threading.Thread.CurrentThread.CurrentCulture.Name == "cy-GB")
    //        {
    //            LanguagePanel.Visible = true;
    //            WelshHyperLink.Enabled = false;
    //            EnglishHyperlink.Enabled = true;

    //        }

    //    }

    //}

}