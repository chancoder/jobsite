using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web;

namespace JobSite.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class PayPalJobPaymentForm : PayPalPaymentForm
    {
        private int _jobNo = 0;
        /// <summary>
        /// 
        /// </summary>
        public int JobNo
        {
            get { return _jobNo; }
            set
            {
                _jobNo = value;

                base.Items.Clear();

                PayPalItem pi = new PayPalItem();
                pi.Number = "ITM" + _jobNo;
                pi.Name = "Job Advertisement";
                pi.Amount = 10;               
                base.Items.Add(pi);

                //List<Eteach.Entity.OrderItem> itms = Eteach.Workflow.Vacancy.GetOrderSummary(Eteach.Workflow.Vacancy.GetVacancy(_jobNo, true));
                //foreach (Eteach.Entity.OrderItem itm in itms)
                //{
                //    PayPalItem pi = new PayPalItem();
                //    pi.Number = "ITM" + itm.ID;
                //    pi.Name = itm.Name;
                //    pi.Amount = itm.DiscountedPrice;
                //    base.Items.Add(pi);
                //}               
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected override string ReturnURL
        {
            get
            {
                if (_jobNo > 0)
                {
                    if (Page.Request.IsAuthenticated)
                        return string.Format("http://{0}/Recruiter/Job.aspx?Page=4&JobNo={1}&status={2}", HttpContext.Current.Request.Url.Host, _jobNo, JobSite.Web.Utility.EncryptString(_jobNo.ToString()));
                    else
                        return string.Format("http://{0}/Register.aspx?Page=4&JobNo={1}&status={2}", HttpContext.Current.Request.Url.Host, _jobNo, JobSite.Web.Utility.EncryptString(_jobNo.ToString()));
                }
                else
                    return base.ReturnURL;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        protected override string CancelReturnURL
        {
            get
            {
                if (_jobNo > 0)
                {
                    if(Page.Request.IsAuthenticated)
                        return string.Format("http://{0}/Recruiter/Job.aspx?Page=4&JobNo={1}", HttpContext.Current.Request.Url.Host, _jobNo);
                    else
                        return string.Format("http://{0}/Register.aspx?Page=4&JobNo={1}", HttpContext.Current.Request.Url.Host, _jobNo);
                }
                else
                    return base.CancelReturnURL;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public override string VatCode
        {
            get
            {
                //Eteach.Entity.Vacancy vac = Eteach.Workflow.Vacancy.GetVacancy(_jobNo, true);
                //if ((vac != null))
                //{
                //    Eteach.Entity.Employer emp = Eteach.Workflow.Employer.GetEmployer(vac.EmpNo);
                //    if ((emp != null))
                //    {
                //        return emp.VatCode;
                //    }
                //}
                return base.VatCode;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public override string Currency
        {
            get
            {
                //List<Eteach.Entity.OrderItem> itms = Eteach.Workflow.Vacancy.GetOrderSummary(Eteach.Workflow.Vacancy.GetVacancy(_jobNo, true));
                //if (itms.Count > 0)
                //{
                //    return itms[0].Currency;
                //}
                return base.Currency;
            }
        }
    }
}
