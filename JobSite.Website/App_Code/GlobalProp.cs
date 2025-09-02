using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

/// <summary>
/// Summary description for GlobalProp
/// </summary>
public class GlobalProp
{
    public GlobalProp(){}

    public const int RECORDS_PER_PAGE = 10;

    public static string Keywords
    {
        get
        {
            if (HttpContext.Current.Session["Keywords"] == null)
                return string.Empty;
            else
                return HttpContext.Current.Session["Keywords"].ToString();
        }
        set { HttpContext.Current.Session["Keywords"] = value; }
    }

    public static string Location
    {
        get
        {
            if (HttpContext.Current.Session["Location"] == null)
                return string.Empty;
            else
                return HttpContext.Current.Session["Location"].ToString();
        }
        set { HttpContext.Current.Session["Location"] = value; }
    }

    public static string OrderBy
    {
        get
        {
            if (HttpContext.Current.Session["OrderBy"] == null)
                return string.Empty;
            else
                return HttpContext.Current.Session["OrderBy"].ToString();
        }
        set { HttpContext.Current.Session["OrderBy"] = value; }
    }

    public static int CurrentPageIndex
    {
        get
        {
            if (HttpContext.Current.Session["CurrentPageIndex"] == null)
                return 0;
            else
                return JobSite.Web.Utility.ToInt32(HttpContext.Current.Session["CurrentPageIndex"]);

        }
        set { HttpContext.Current.Session["CurrentPageIndex"] = value; }
    }
}
