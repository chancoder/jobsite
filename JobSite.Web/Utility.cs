using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;

namespace JobSite.Web
{
    /// <summary>
    /// 
    /// </summary>
    public class SymmetricKey
    {
        /// <summary>
        /// 
        /// </summary>
        public const string QueryKey = "NweOoZaw";
    }
    /// <summary>
    /// Summary description for Utility
    /// </summary>
    public class Utility
    {
        /// <summary>
        /// 
        /// </summary>
        public Utility(){}
        /// <summary>
        /// 
        /// </summary>
        public static Int32 SiteID
        {
            get
            {
                if (HttpContext.Current.Request.Url.Host.Contains("getmmjob"))
                    return 1;
                else if (HttpContext.Current.Request.Url.Host.Contains("jobquery"))
                    return 2;
                return -1;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static Int32 ToInt32(object obj) 
        {
            return ToInt32(obj, 0);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static Int32 ToInt32(object obj, Int32 def)
        {
            Int32 ret = 0;
            if (obj == null || Convert.IsDBNull(obj) || (!Int32.TryParse(obj.ToString(), out ret)))
                return def;
            else
                return ret;		
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static Double ToDouble(object obj)
        {
            return ToDouble(obj, 0);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static Double ToDouble(object obj, Int32 def)
        {
            Double ret = 0;
            if (obj == null || Convert.IsDBNull(obj) || (!Double.TryParse(obj.ToString(), out ret)))
                return def;
            else
                return ret;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool ToBoolean(object obj)
        {
            return ToBoolean(obj, false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ToString(object obj)
        {
            if (obj == null || Convert.IsDBNull(obj))
                return string.Empty;
            if (string.IsNullOrEmpty(obj.ToString()))
                return string.Empty;
            else
                return obj.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="alternative"></param>
        /// <returns></returns>
        public static bool ToBoolean(object obj, bool alternative)
        {
            if (obj == null || Convert.IsDBNull(obj))            
                return alternative;            
            else if (obj.GetType().FullName == "System.String" | obj.GetType().FullName == "System.Int16" | obj.GetType().FullName == "System.Int32")
            {
                switch (obj.ToString().ToLower())
                {
                    case "true":
                    case "t":
                    case "yes":
                    case "y":
                    case "1":
                        return true;
                    case "false":
                    case "f":
                    case "no":
                    case "n":
                    case "0":
                        return false;
                    default:
                        return alternative;
                }
            }
            else if (obj.GetType().FullName == "System.Boolean")
            {
                bool ret = false;
                if (bool.TryParse(obj.ToString(), out ret))
                {
                    return ret;
                }
                else
                {
                    return alternative;
                }
            }
            else
            {
                return alternative;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static DateTime ToDateTime(object obj)
        {
            return ToDateTime(obj, DateTime.MinValue);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static DateTime ToDateTime(object obj, DateTime def)
        {
            DateTime ret = DateTime.MinValue;
            if (obj == null || Convert.IsDBNull(obj) || (!DateTime.TryParse(obj.ToString(), out ret)))
                return def;
            else
                return ret;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool IsNumeric(object obj)
        {
            Int32 ret = 0;
            if (obj == null || Convert.IsDBNull(obj))
                return false;
            else
                return Int32.TryParse(obj.ToString(), out ret);		
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static int GetNumberOfPages(int items, int pageSize)
		{            
            if (items > 0 && pageSize > 0)
            {
			    int wholePages = items / pageSize;
			    int leftOver = items % pageSize;
                if (leftOver > 0)
                    return wholePages + 1;
                else
                    return wholePages;
			}
            else
			    return 0;		
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static bool IsScriptDetected()
        {
           //return ToBoolean(HttpContext.Current.Session["ScriptDetected"], false);
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="txt"></param>
        /// <param name="isTotal"></param>
        /// <returns></returns>
        public static string RemoveHtmlFormatting(string txt, bool isTotal)
        {
            //change allowed html to formatting codes
            int cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "b", "BOLD") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "strong", "BOLD") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "i", "ITALIC") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "em", "ITALIC") == true)
            {
                cnt = cnt + 1;
            }

            if (isTotal)
            {
                HTML_FormatCode(ref txt, "div", "");
                HTML_FormatCode(ref txt, "p", "");
                HTML_FormatCode(ref txt, "ul", "");
                HTML_FormatCode(ref txt, "li", "");
            }
            
            //remove formatting codes
            txt = txt.Replace("[BOLD]", "");
            txt = txt.Replace("[/BOLD]", "");
            txt = txt.Replace("[ITALIC]", "");
            txt = txt.Replace("[/ITALIC]", "");

            return txt;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="txt"></param>
        /// <returns></returns>
        public static string MakeHTML(string txt)
        {
            return MakeHTML(txt, false, true, true, false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="txt"></param>
        /// <param name="paras"></param>
        /// <returns></returns>
        public static string MakeHTML(string txt, bool paras)
        {
            return MakeHTML(txt, paras, true, true, false);
        }
        /// <summary>
        /// This function converts the inputted string into HTML changing any carrage returns or line feeds
        /// into <br />'s so that it displays correctly, also converts any email addresses to mailto's.
        /// </summary>
        /// <param name="txt">The String which will be converted into HTML</param>
        /// <param name="paras"></param>
        /// <param name="emails"></param>
        /// <param name="webs"></param>
        /// <param name="beacons"></param>
        /// <returns>The converted version of the inputted String</returns>
        public static string MakeHTML(string txt, bool paras, bool emails, bool webs, bool beacons)
        {
            //change allowed html to formatting codes
            int cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "b", "BOLD") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "strong", "BOLD") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "i", "ITALIC") == true)
            {
                cnt = cnt + 1;
            }
            cnt = 0;
            while (cnt < 50 && HTML_FormatCode(ref txt, "em", "ITALIC") == true)
            {
                cnt = cnt + 1;
            }

            //do fixup replacements
            txt = txt.Replace("&amp;#", "&#");
            txt = txt.Replace("<", "&lt;");
            txt = txt.Replace(">", "&gt;");

            //replace formatting codes
            txt = txt.Replace("[BOLD]", "<strong>");
            txt = txt.Replace("[/BOLD]", "</strong>");
            txt = txt.Replace("[ITALIC]", "<em>");
            txt = txt.Replace("[/ITALIC]", "</em>");

            //find beacons (1x1 pixel tracking images)
            cnt = 0;
            while (cnt < 5 && HTML_Beacon(ref txt, beacons) == true)
            {
                cnt = cnt + 1;
            }

            if (emails)
            {
                //find emails and turn into mailto's
                cnt = 0;
                while (cnt < 20 && HTML_Email(ref txt) == true)
                {
                    cnt = cnt + 1;
                }
            }

            if (webs)
            {
                //find web addresses
                cnt = 0;
                while (cnt < 20 && HTML_Web(ref txt) == true)
                {
                    cnt = cnt + 1;
                }
            }

            if (paras && !string.IsNullOrEmpty(txt))
            {
                //add paragraphs
                while (txt.EndsWith("\r\n"))
                {
                    txt = txt.Substring(0, txt.Length - 2);
                }
                while (txt.EndsWith("\r") || txt.EndsWith("\n"))
                {
                    txt = txt.Substring(0, txt.Length - 1);
                }
                if (!string.IsNullOrEmpty(txt))
                {
                    txt = "<p>" + txt + "</p>";
                    txt = txt.Replace("\r\n" + "\r\n" + "\r\n" + "\r\n", "</p><br /><br /><p>");
                    txt = txt.Replace("\r\n" + "\r\n" + "\r\n", "</p><br /><p>");
                    txt = txt.Replace("\r\n" + "\r\n", "</p><p>");
                }
            }

            //do carrage return replacements
            txt = txt.Replace("\r\n", "<br />");
            txt = txt.Replace("\r", "<br />");
            txt = txt.Replace("\n", "<br />");

            return txt;
        }

        /// <summary>
        /// Replaces an email address within the passed in text with hyperlinked versions
        /// and returns a true or false as to whether it did or not.
        /// </summary>
        /// <param name="txt">The string within which email addresses will be found and replaced with hyperlinked versions</param>
        /// <returns>Booleans indicating whether it replaced an email or not</returns>
        private static bool HTML_Email(ref string txt)
        {
            Regex regExp = new Regex("\\b[A-Z0-9._%\\-&']+@[A-Z0-9.-]+\\.[A-Z]{2,4}\\b", RegexOptions.IgnoreCase);
            foreach (Match match in regExp.Matches(txt))
            {
                char beforeChar = ' ';
                if (match.Index > 0)
                {
                    beforeChar = txt[match.Index - 1];
                }

                char afterChar = ' ';
                if ((match.Index + match.Length) < txt.Length)
                {
                    afterChar = txt[match.Index + match.Length];
                }

                if (beforeChar == ':' && afterChar == '>')
                {
                }
                else if (beforeChar == ':' && afterChar == '"')
                {
                }
                else if (beforeChar == ':' && afterChar == '\'')
                {
                }
                else if (beforeChar == '"' && afterChar == '"')
                {
                }
                else if (beforeChar == '\'' && afterChar == '\'')
                {
                }
                else if (beforeChar == '>' && afterChar == '<')
                {
                }
                else if (match.Value.Contains("</a>"))
                {
                }
                else
                {
                    txt = txt.Remove(match.Index, match.Length);
                    txt = txt.Insert(match.Index, "<a href=\"mailto:" + match.Value + "\">" + match.Value + "</a>");
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Replaces an web address within the passed in text with hyperlinked versions
        /// and returns a true or false as to whether it did or not.
        /// </summary>
        /// <param name="txt">The string within which web addresses will be found and replaced with hyperlinked versions</param>
        /// <returns>Booleans indicating whether it replaced a web address or not</returns>
        private static bool HTML_Web(ref string txt)
        {
            Regex regExp = new Regex("((http\\://|https\\://)|(www.))+(([a-zA-Z0-9\\.\\-]+\\.[a-zA-Z]{2,4})|([0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}))(/[a-zA-Z0-9%:/\\-_\\?\\.()@&=+$,'~#]*)?", RegexOptions.IgnoreCase);
            //Dim regExp As New Regex("(?<url>http://(?:[\w-]+\.)+[\w-]+(?:/[\w-./?%&~=]*[^.])?)", Text.RegexOptions.IgnoreCase)
            foreach (Match match in regExp.Matches(txt))
            {
                char beforeChar = ' ';
                if (match.Index > 0)
                {
                    beforeChar = txt[match.Index - 1];
                }

                char afterChar = ' ';
                if ((match.Index + match.Length) < txt.Length)
                {
                    afterChar = txt[match.Index + match.Length];
                }

                if ((beforeChar == '=' || beforeChar == '/') && afterChar == '>')
                {
                }
                else if ((beforeChar == '"' || beforeChar == '/') && afterChar == '"')
                {
                }
                else if ((beforeChar == '\'' || beforeChar == '/') && afterChar == '\'')
                {
                }
                else if (beforeChar == '>' && afterChar == '<')
                {
                }
                else if (match.Value.Contains("</a>"))
                {
                }
                else
                {
                    int endRemove = 0;
                    if (match.Value.EndsWith(".") || match.Value.EndsWith(","))
                    {
                        endRemove = 1;
                    }
                    txt = txt.Remove(match.Index, match.Length - endRemove);
                    if (match.Value.StartsWith("www."))
                    {
                        txt = txt.Insert(match.Index, "<a href=\"http://" + match.Value.Substring(0, match.Length - endRemove) + "\" target=\"_blank\">" + match.Value.Substring(0, match.Length - endRemove) + "</a>");
                    }
                    else
                    {
                        txt = txt.Insert(match.Index, "<a href=\"" + match.Value.Substring(0, match.Length - endRemove) + "\" target=\"_blank\">" + match.Value.Substring(0, match.Length - endRemove) + "</a>");
                    }
                    return true;
                }
            }
            return false;
        }

        private static bool HTML_Beacon(ref string txt, bool enabled)
        {
            Regex regExp = new Regex("\\[BEACON\\]http(.*)\\[/BEACON\\]", RegexOptions.None);
            foreach (Match match in regExp.Matches(txt))
            {
                string url = match.Value;
                url = url.Remove(0, 8);
                url = url.Remove(url.Length - 9, 9);

                if (!enabled || !url.StartsWith("http:"))
                {
                    txt = txt.Remove(match.Index, match.Length);
                    return true;
                }
                else if (!string.IsNullOrEmpty(url))
                {
                    txt = txt.Remove(match.Index, match.Length);
                    txt = txt.Insert(match.Index, "<img src=\"" + url + "\" width=\"1\" height=\"1\">");
                    return true;
                }
            }
            return false;
        }

        private static bool HTML_FormatCode(ref string txt, string elem, string code)
        {
            Regex regExp = new Regex("<" + elem + ">(.*?)</" + elem + ">", RegexOptions.IgnoreCase);
            foreach (Match match in regExp.Matches(txt))
            {
                string str = match.Value;
                str = str.Remove(0, elem.Length + 2);
                str = str.Remove(str.Length - (elem.Length + 3), (elem.Length + 3));

                if (!string.IsNullOrEmpty(str) && string.IsNullOrEmpty(code))
                {
                    txt = txt.Remove(match.Index, match.Length);
                    txt = txt.Insert(match.Index, "[" + code + "]" + str + "[/" + code + "]");
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginCntrl"></param>
        public static void OnLoggedIn(System.Web.UI.WebControls.Login loginCntrl)
        {
            try
            {
                if (HttpContext.Current.User == null || HttpContext.Current.User.Identity == null || !HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    TextBox userName = loginCntrl.FindControl("Username") as TextBox;
                    if ((userName != null))
                    {                        
                        JobSite.Entities.User user = JobSite.Services.Membership.GetUserByUsername(userName.Text);
                        if (user != null)
                        {
                            FormsAuthenticationTicket tkt = new FormsAuthenticationTicket(user.UserEmail, false, 30);
                            FormsIdentity fid = new FormsIdentity(tkt);

                            HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(fid, JobSite.Services.Membership.GetRolesForUser(user.UserId));
                        }                    
                    }
                }
            }
            catch (Exception ex)
            {
                JobSite.Services.Exceptions handler = new JobSite.Services.Exceptions();
                handler.HandleException(ex, HttpContext.Current.Request.Url.Host, true);
            }

            OnLoggedIn();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        public static void OnLoggedIn(int userID)
        {
            try
            {
                if (HttpContext.Current.User == null || HttpContext.Current.User.Identity == null || !HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (userID > 0)
                    {
                        JobSite.Services.UserService usrService = new JobSite.Services.UserService();                        
                        JobSite.Entities.User user = usrService.GetByUserId(userID);
                        if ((user != null))
                        {
                            FormsAuthenticationTicket tkt = new FormsAuthenticationTicket(user.UserEmail, false, 30);
                            FormsIdentity fid = new FormsIdentity(tkt);

                            HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(fid, JobSite.Services.Membership.GetRolesForUser(userID));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                JobSite.Services.Exceptions handler = new JobSite.Services.Exceptions();
                handler.HandleException(ex, HttpContext.Current.Request.Url.Host, true);
            }

            OnLoggedIn();
        }        
        /// <summary>
        /// 
        /// </summary>
        public static void OnLoggedIn()
        {
            //set session expiry to 60 minutes
            HttpContext.Current.Session.Timeout = 30;

            //update last logged in information
            if (Membership.ApplicationName == "JobSiteGeneric")
            {
                try
                {
                    JobSite.Services.Membership.UpdateLastLogin();
                }
                catch (Exception ex)
                {
                    JobSite.Services.Exceptions handler = new JobSite.Services.Exceptions();
                    handler.HandleException(ex, HttpContext.Current.Request.Url.Host, true);
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryName"></param>
        /// <returns></returns>
        public static string GetEncryptQueryString(string queryName)
        {
            if (string.IsNullOrEmpty(queryName))
                return string.Empty;
            else if (string.IsNullOrEmpty(HttpContext.Current.Request[queryName]))
                return string.Empty;
            else
                return Encryption64.Encrypt(HttpContext.Current.Request[queryName], SymmetricKey.QueryKey);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryName"></param>
        /// <returns></returns>
        public static string GetDecryptQueryString(string queryName)
        {
            if (string.IsNullOrEmpty(queryName))
                return string.Empty;
            else if (string.IsNullOrEmpty(HttpContext.Current.Request[queryName]))
                return string.Empty;
            else
                return Encryption64.Decrypt(HttpContext.Current.Request[queryName], SymmetricKey.QueryKey);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="clearstring"></param>
        /// <returns></returns>
        public static string EncryptString(string clearstring)
        {
            if (string.IsNullOrEmpty(clearstring))
                return string.Empty;
            else
                return Encryption64.Encrypt(clearstring, SymmetricKey.QueryKey);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="encryptedstring"></param>
        /// <returns></returns>
        public static string DecryptString(string encryptedstring)
        {
            if (string.IsNullOrEmpty(encryptedstring))
                return string.Empty;
            else
                return Encryption64.Decrypt(encryptedstring, SymmetricKey.QueryKey);
        }
    }
}