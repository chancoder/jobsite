using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace JobSite.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class Exceptions : CoreExceptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        protected override string ExceptionToString(System.Exception ex)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            var _with1 = sb;
            _with1.Append(ExceptionToStringPrivate(ex));

            // get ASP specific settings
            try
            {
                sb.Append(GetASPSettings());
            }
            catch (System.Exception e)
            {
                sb.Append(e.Message);
            }

            _with1.Append(Environment.NewLine);

            return sb.ToString();
        }

        private string GetASPSettings()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            var _with2 = sb;
            _with2.Append("---- Collections ----");
            _with2.Append(Environment.NewLine);
            _with2.Append(Environment.NewLine);
            _with2.Append(GetHttpVars(System.Web.HttpContext.Current.Request.QueryString, "QueryString"));
            _with2.Append(GetHttpVars(System.Web.HttpContext.Current.Request.Form, "Form"));
            _with2.Append(GetSessionVars());
            _with2.Append(GetHttpCookieVars());
            _with2.Append(GetBrowserVars());
            _with2.Append(GetHttpVars(System.Web.HttpContext.Current.Request.ServerVariables, "ServerVariables", true, "^ALL_HTTP|^ALL_RAW"));

            return sb.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string SysInfoToString()
        {
            return SysInfoToString(false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="blnIncludeStackTrace"></param>
        /// <returns></returns>
        protected override string SysInfoToString(bool blnIncludeStackTrace)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            var _with3 = sb;
            _with3.Append(base.SysInfoToString(false));

            _with3.Append("Remote User:           ");
            _with3.Append(System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_USER"]);
            _with3.Append(Environment.NewLine);

            _with3.Append("Remote Address:        ");
            _with3.Append(System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]);
            _with3.Append(Environment.NewLine);

            _with3.Append("Remote Host:           ");
            _with3.Append(System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_HOST"]);
            _with3.Append(Environment.NewLine);

            _with3.Append("URL:                   ");
            _with3.Append(WebCurrentUrl());
            _with3.Append(Environment.NewLine);
            _with3.Append(Environment.NewLine);

            if (blnIncludeStackTrace)
            {
                _with3.Append(EnhancedStackTrace());
            }

            return sb.ToString();
        }

        private string GetHttpVars(System.Collections.Specialized.NameValueCollection NameValueCollection, string strTitle)
        {
            return GetHttpVars(NameValueCollection, strTitle, false, "");
        }

        private string GetHttpVars(System.Collections.Specialized.NameValueCollection NameValueCollection, string strTitle, bool blnSuppressEmptyValues)
        {
            return GetHttpVars(NameValueCollection, strTitle, blnSuppressEmptyValues, "");
        }

        private string GetHttpVars(System.Collections.Specialized.NameValueCollection NameValueCollection, string strTitle, string strSuppressKeyRegex)
        {
            return GetHttpVars(NameValueCollection, strTitle, false, strSuppressKeyRegex);
        }

        private string GetHttpVars(System.Collections.Specialized.NameValueCollection NameValueCollection, string strTitle, bool blnSuppressEmptyValues, string strSuppressKeyRegex)
        {
            // do we have data in the collection?
            if (!NameValueCollection.HasKeys())
                return string.Empty;

            // if so format the data
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(strTitle);
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);

            bool blnDisplay = false;
            string strItem = null;

            // loop through each item in the name value collection
            foreach (string strItem_loopVariable in NameValueCollection)
            {
                strItem = strItem_loopVariable;
                blnDisplay = true;

                // if we need to suppress empty values set display flag based on if we have data
                if (blnSuppressEmptyValues)
                {
                    blnDisplay = NameValueCollection[strItem] != string.Empty;
                }

                // check to see if our regex does not match 
                if (blnDisplay && strSuppressKeyRegex != string.Empty)
                {
                    blnDisplay = !Regex.IsMatch(strItem, strSuppressKeyRegex);
                }

                // if conditions where met render item
                if (blnDisplay)
                {
                    AppendLine(sb, strItem, NameValueCollection[strItem]);
                }
            }

            sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        private string GetSessionVars()
        {
            try
            {
                // do we have a session?
                if (System.Web.HttpContext.Current.Session.Count == 0)
                    return string.Empty;
            }
            catch //(System.Exception ex)
            {
                return string.Empty;
            }

            // build formatted cookie information
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Session");
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);

            try
            {
                for (int i = 0; i <= System.Web.HttpContext.Current.Session.Count - 1; i++)
                {
                    AppendLine(sb, System.Web.HttpContext.Current.Session.Keys.Get(i), System.Web.HttpContext.Current.Session[i].ToString());
                }
            }
            catch //(System.Exception ex)
            {
                sb.AppendLine("*** Error Reading Session ***");
            }

            sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        private string GetBrowserVars()
        {
            try
            {
                if (System.Web.HttpContext.Current.Request.Browser.Capabilities.Count == 0)
                    return string.Empty;
            }
            catch //(System.Exception ex)
            {
                return string.Empty;
            }

            // build formatted cookie information
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Browser");
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);

            try
            {
                IDictionary dic = System.Web.HttpContext.Current.Request.Browser.Capabilities;
                IDictionaryEnumerator en = dic.GetEnumerator();
                en.Reset();
                while (en.MoveNext())
                {
                    string key = string.Empty;
                    try
                    {
                        if (en.Key == null)
                        {
                            key = string.Empty;
                        }
                        else if (string.IsNullOrEmpty(en.Key.ToString()))
                        {
                            key = string.Empty;
                        }
                        else
                        {
                            key = en.Key.ToString();
                        }
                    }
                    catch //(System.Exception ex)
                    {
                    }

                    string val = string.Empty;
                    try
                    {
                        if (en.Value == null)
                        {
                            val = string.Empty;
                        }
                        else if (string.IsNullOrEmpty(en.Value.ToString()))
                        {
                            val = string.Empty;
                        }
                        else
                        {
                            val = en.Value.ToString();
                        }
                    }
                    catch// (System.Exception ex)
                    {
                    }

                    if (!string.IsNullOrEmpty(key) || !string.IsNullOrEmpty(val))
                    {
                        AppendLine(sb, key, val);
                    }
                }
            }
            catch //(System.Exception ex)
            {
                sb.AppendLine("*** Error Reading Browser ***");
            }

            sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        private string GetHttpCookieVars()
        {
            // do we have cookies?
            if (System.Web.HttpContext.Current.Request.Cookies.Count == 0)
                return string.Empty;

            // build formatted cookie information
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Cookies");
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);
            string strItem = null;
            foreach (string strItem_loopVariable in System.Web.HttpContext.Current.Request.Cookies)
            {
                strItem = strItem_loopVariable;
                AppendLine(sb, strItem, System.Web.HttpContext.Current.Request.Cookies[strItem].Value);
            }

            sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        private string WebCurrentUrl()
        {
            string strUrl = null;
            var _with4 = System.Web.HttpContext.Current.Request.ServerVariables;
            if (System.Web.HttpContext.Current.Request.IsSecureConnection)
            {
                strUrl = "https://";
            }
            else
            {
                strUrl = "http://";
            }
            strUrl += _with4["server_name"];
            if (_with4["server_port"] != "80" && _with4["server_port"] != "443")
            {
                strUrl += ":" + _with4["server_port"];
            }
            strUrl += _with4["url"];
            if (_with4["query_string"].Length > 0)
            {
                strUrl += "?" + _with4["query_string"];
            }
            return strUrl;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetComputerName()
        {
            string computerName = string.Empty;//System.Web.HttpContext.Current.Application["ComputerName"].ToString();
            if (string.IsNullOrEmpty(computerName))
            {
                computerName = base.GetComputerName();
                if (string.IsNullOrEmpty(computerName))
                {
                    System.Web.HttpContext.Current.Application["ComputerName"] = "???";
                }
                else
                {
                    System.Web.HttpContext.Current.Application["ComputerName"] = computerName;
                }
            }
            return computerName;
        }

        //Public Function HandleWebServiceException(ByVal SoapMessage As System.Web.Services.Protocols.SoapMessage) As String
        //	m_blnLogToUI = False
        //	HandleException(SoapMessage.Exception, SoapMessage.Url)

        //	Dim doc As New System.Xml.XmlDocument
        //	Dim DetailNode As System.Xml.XmlNode = doc.CreateNode(XmlNodeType.Element, _
        //	SoapException.DetailElementName.Name, SoapException.DetailElementName.Namespace)

        //	Dim TypeNode As System.Xml.XmlNode = doc.CreateNode(XmlNodeType.Element, "ExceptionType", SoapException.DetailElementName.Namespace)
        //	TypeNode.InnerText = _exceptionType
        //	DetailNode.AppendChild(TypeNode)

        //	Dim MessageNode As System.Xml.XmlNode = doc.CreateNode(XmlNodeType.Element, "ExceptionMessage", SoapException.DetailElementName.Namespace)
        //	MessageNode.InnerText = SoapMessage.Exception.Message
        //	DetailNode.AppendChild(MessageNode)

        //	Dim InfoNode As System.Xml.XmlNode = doc.CreateNode(XmlNodeType.Element, "ExceptionInfo", SoapException.DetailElementName.Namespace)
        //	InfoNode.InnerText = _exception
        //	DetailNode.AppendChild(InfoNode)

        //	Return DetailNode.OuterXml.ToString()
        //End Function
    }
}