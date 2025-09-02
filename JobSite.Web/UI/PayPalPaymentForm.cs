using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Web;

namespace JobSite.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class PayPalItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name;
        /// <summary>
        /// 
        /// </summary>
        public string Number;
        /// <summary>
        /// 
        /// </summary>
        public double Amount;
    }    

    /// <summary>
    /// 
    /// </summary>
    public class PayPalPaymentForm : System.Web.UI.HtmlControls.HtmlForm
    {        
        private bool _testMode = false;

        private List<PayPalItem> _items = new List<PayPalItem>();
        /// <summary>
        /// 
        /// </summary>
        public bool TestMode
        {
            get { return _testMode; }
            set { _testMode = value; }
        }
        /// <summary>
        /// 
        /// </summary>
        protected string PostURL
        {
            get
            {
                if (_testMode)
                {
                    return "https://www.sandbox.paypal.com/cgi-bin/webscr";
                }
                else
                {
                    return "https://www.paypal.com/cgi-bin/webscr";
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected string Business
        {
            get
            {
                if (_testMode)
                {
                    return "czaw@eteach.com";
                }
                else if (JobSite.Web.Utility.SiteID == (int)JobSite.Web.UI.Page.WebSiteType.JobQuery)
                {
                    return "account@jobquery.co.uk";
                }
                else if (JobSite.Web.Utility.SiteID == (int)JobSite.Web.UI.Page.WebSiteType.GetMMJob)
                {
                    return "account@getmmjob.com";
                }
                else
                {
                    return "account@getmmjob.com";
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected virtual string ReturnURL
        {
            get
            {
                if (_testMode)
                {
                    return "http://dev.getmmjob.com/PayPal/Confirm.aspx";
                }
                else
                {
                    return "http://" + HttpContext.Current.Request.Url.Host + "/PayPal/Confirm.aspx";
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected virtual string CancelReturnURL
        {
            get
            {
                if (_testMode)
                {
                    return "http://dev.getmmjob.com/PayPal/Cancelled.aspx";
                }
                else
                {
                    return "http://" + HttpContext.Current.Request.Url.Host + "/PayPal/Cancelled.aspx";                    
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected string NotifyURL
        {
            get
            {
                if (_testMode)
                {
                    return "http://dev.getmmjob.com/Api/PayPal/IPN.ashx";
                }
                else
                {
                    return "http://" + HttpContext.Current.Request.Url.Host + "/PayPal/IPN.ashx";                    
                }
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected string PageStyle
        {
            get
            {
                return "MyStyle";                
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual List<PayPalItem> Items
        {
            get { return _items; }
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual string VatCode
        {
            get { return "S"; }
        }

        //Public ReadOnly Property Tax() As Double
        //	Get
        //		Dim amt As Double = 0
        //		For Each itm As PayPalItem In Items
        //			amt += itm.Amount
        //		Next
        //		Return CalculateTax(amt)
        //	End Get
        //End Property
        /// <summary>
        /// 
        /// </summary>
        /// <param name="amt"></param>
        /// <returns></returns>
        public virtual double CalculateTax(double amt)
        {
            return 0;
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual string Currency
        {
            get 
            {
                if (JobSite.Web.Utility.SiteID == (int)JobSite.Web.UI.Page.WebSiteType.JobQuery)
                    return "GBP";
                else if (JobSite.Web.Utility.SiteID == (int)JobSite.Web.UI.Page.WebSiteType.GetMMJob)
                    return "USD";
                else
                    return "USD";
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public virtual string Custom
        {
            get { return string.Empty; }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="output"></param>
        protected override void Render(System.Web.UI.HtmlTextWriter output)
        {
            output.AddAttribute("id", "payPalForm");
            output.AddAttribute("method", "post");
            output.AddAttribute("action", PostURL);
            output.RenderBeginTag(HtmlTextWriterTag.Form);

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "cmd");
            output.AddAttribute("value", "_cart");
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "upload");
            output.AddAttribute("value", "1");
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "business");
            output.AddAttribute("value", Business);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            int i = 1;
            foreach (PayPalItem itm in Items)
            {
                output.AddAttribute("type", "hidden");
                output.AddAttribute("name", "item_name_" + i);
                output.AddAttribute("value", itm.Name);
                output.RenderBeginTag(HtmlTextWriterTag.Input);
                output.RenderEndTag();

                output.AddAttribute("type", "hidden");
                output.AddAttribute("name", "item_number_" + i);
                output.AddAttribute("value", itm.Number);
                output.RenderBeginTag(HtmlTextWriterTag.Input);
                output.RenderEndTag();

                output.AddAttribute("type", "hidden");
                output.AddAttribute("name", "quantity_" + i);
                output.AddAttribute("value", "1");
                output.RenderBeginTag(HtmlTextWriterTag.Input);
                output.RenderEndTag();

                output.AddAttribute("type", "hidden");
                output.AddAttribute("name", "amount_" + i);
                output.AddAttribute("value", itm.Amount.ToString());
                output.RenderBeginTag(HtmlTextWriterTag.Input);
                output.RenderEndTag();

                output.AddAttribute("type", "hidden");
                output.AddAttribute("name", "tax_" + i);
                output.AddAttribute("value", CalculateTax(itm.Amount).ToString());
                output.RenderBeginTag(HtmlTextWriterTag.Input);
                output.RenderEndTag();

                i += 1;
            }

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "no_shipping");
            output.AddAttribute("value", "1");
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "return");
            output.AddAttribute("value", ReturnURL);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "rm");
            output.AddAttribute("value", "2");
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "page_style");
            output.AddAttribute("value", PageStyle);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "notify_url");
            output.AddAttribute("value", NotifyURL);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "cancel_return");
            output.AddAttribute("value", CancelReturnURL);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "currency_code");
            output.AddAttribute("value", Currency);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.AddAttribute("type", "hidden");
            output.AddAttribute("name", "custom");
            output.AddAttribute("value", Custom);
            output.RenderBeginTag(HtmlTextWriterTag.Input);
            output.RenderEndTag();

            output.RenderEndTag();
        }
    }
}
