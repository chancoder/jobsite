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
using System.Web.Configuration.Common;

namespace JobSite.Web
{
    /// <summary>
    /// Handler for sending files to the client
    /// </summary>
    public class CachingHandler : IHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public bool IsReusable
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public void ProcessRequest(HttpContext context)
        {
            string file = context.Server.MapPath(context.Request.FilePath.Replace(".ashx", ""));
            string filename = file.Substring(file.LastIndexOf('\\') + 1);
            string extension = file.Substring(file.LastIndexOf('.') + 1);

            CachingSection config = (CachingSection)context.GetSection("JobSite/Caching");
            if (config != null)
            {
                context.Response.Cache.SetExpires(DateTime.Now.Add(config.CachingTimeSpan));
                context.Response.Cache.SetLastModified(new DateTime(2011,6,12));
                if (string.Compare(extension, "css", true) == 0 )
                    context.Response.AppendHeader("Vary", "Accept-Encoding");
                context.Response.Cache.SetCacheability(HttpCacheability.Public);
                context.Response.Cache.SetValidUntilExpires(false);

                FileExtension fileExtension = config.FileExtensions[extension];
                if (fileExtension != null)
                {
                    context.Response.ContentType = fileExtension.ContentType;
                }
            }

            if (string.Compare(extension, "css", true) == 0)
            {
                string strCSS = string.Empty;
                using (StreamReader sr = new StreamReader(file))
                {
                    strCSS += sr.ReadToEnd();
                }

                //strCSS = strCSS.Replace("~/", context.Request.BaseURL);

                strCSS = CompressCSS(strCSS);
                context.Response.Write(strCSS);
            }
            else
            {
                context.Response.AddHeader("content-disposition", "inline; filename=" + filename);
                context.Response.WriteFile(file);
            }
        }

        private static string CompressCSS(string body)
        {
            body = Regex.Replace(body, "/\\*.+?\\*/", "", RegexOptions.Singleline);    
            body = body.Replace("  ", string.Empty);
            body = body.Replace(Environment.NewLine + Environment.NewLine + Environment.NewLine, string.Empty);
            body = body.Replace(Environment.NewLine + Environment.NewLine, Environment.NewLine);
            body = body.Replace(Environment.NewLine, string.Empty);
            body = body.Replace("\\t", string.Empty);
            body = body.Replace(" {", "{"); 
            body = body.Replace(" :", ":");  
            body = body.Replace(": ", ":");
            body = body.Replace(", ", ",");
            body = body.Replace("; ", ";");
            body = body.Replace(";}", "}");

            body = body.Replace(".jpg", ".jpg.ashx");
            body = body.Replace(".gif", ".gif.ashx");
            body = body.Replace(".png", ".png.ashx");

            body = Regex.Replace(body, "/\\*[^\\*]*\\*+([^/\\*]*\\*+)*/", "$1");
            body = Regex.Replace(body, "(?<=[>])\\s{2,}(?=[<])|(?<=[>])\\s{2,}(?=&nbsp;)|(?<=&ndsp;)\\s{2,}(?=[<])", string.Empty);

            return body;
        }
    }
}