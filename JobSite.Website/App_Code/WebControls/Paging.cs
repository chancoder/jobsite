using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using JobSite.Web;

namespace JobSite.WebControls
{
    public class Paging : WebControl
    {

        public event PageChangedEventHandler PageChanged;
        public delegate void PageChangedEventHandler(int pageNo);

        private int _size = 5;
        private int _pageSize = 10;
        private int _curPage = 0;
        private int _curPageDefault = 0;
        private int _items = 0;
        private string _baseUrl = string.Empty;
        private string _infoCss = "dataTables_info";
        private string _pagingCss = "dataTables_paginate paging_full_numbers";

        private bool _allowPostBack = false;
        private LinkButton _prevLink = null;
        private LinkButton _nextLink = null;
        private LinkButton _lastLink = null;
        private LinkButton _firstLink = null;
        private List<Control> _numSep = new List<Control>();
        private List<LinkButton> _numLink = new List<LinkButton>();        

        private bool _includeGoTopScript = false;
        public bool AllowPostBack
        {
            get { return _allowPostBack; }
            set { _allowPostBack = value; }
        }

        public int Items
        {
            get { return _items; }
            set { _items = value; }
        }

        public int RecordsPerPage
        {
            get { return _pageSize; }
            set { _pageSize = value; }
        }

        public int CurrentPage
        {
            get
            {
                if (_curPage == 0)
                {
                    if (_curPageDefault > 0)
                    {
                        _curPage = _curPageDefault;
                    }
                    else if (Utility.ToInt32(this.ViewState["CurrentPage"]) > 0)
                    {
                        _curPage = Utility.ToInt32(this.ViewState["CurrentPage"]);
                    }
                    else if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["page"]) & Utility.IsNumeric(HttpContext.Current.Request.QueryString["page"]))
                    {
                        _curPage = int.Parse(HttpContext.Current.Request.QueryString["page"]);
                        if (_curPage < 1)
                        {
                            _curPage = 1;
                        }
                        else if (_curPage > Pages)
                        {
                            _curPage = Pages;
                        }
                    }
                    else
                    {
                        _curPage = 1;
                    }
                    this.ViewState["CurrentPage"] = _curPage;
                }
                return _curPage;
            }
            set
            {
                if (_curPage == 0)
                {
                    _curPageDefault = value;
                }
                else
                {
                    _curPage = value;
                    if (_curPage < 1)
                    {
                        _curPage = 1;
                    }
                    else if (_curPage > Pages)
                    {
                        _curPage = Pages;
                    }
                    this.ViewState["CurrentPage"] = _curPage;
                    RefreshControls();
                }
            }
        }

        public int Pages
        {
            get { return Utility.GetNumberOfPages(_items, _pageSize); }
        }

        public bool HasPrevious
        {
            get
            {
                if (_curPage > 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool HasNext
        {
            get
            {
                if (_curPage < Pages)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public string BaseURL
        {
            get { return _baseUrl; }
            set { _baseUrl = value; }
        }
        
        public bool IncludeGoTopScript
        {
            get { return _includeGoTopScript; }
            set { _includeGoTopScript = value; }
        }

        public static string GetBaseURL()
        {
            string url = HttpContext.Current.Request.Url.AbsolutePath;

            string qs = string.Empty;
            for (int i = 0; i <= HttpContext.Current.Request.QueryString.Count - 1; i++)
            {
                string key = HttpContext.Current.Request.QueryString.GetKey(i);
                if (!string.IsNullOrEmpty(key) && key.ToLower() != "page")
                {
                    if (qs.Length > 0)
                    {
                        qs += "&";
                    }
                    qs += key;
                    if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString[i]))
                    {
                        qs += "=" + HttpContext.Current.Server.UrlEncode(HttpContext.Current.Request.QueryString[i]);
                    }
                }
            }
            if (!string.IsNullOrEmpty(qs))
            {
                url += "?" + qs;
            }

            return url;
        }

        public Paging()
            : base()
        {
            if (_baseUrl.Length == 0)
            {
                BaseURL = GetBaseURL();
            }
        }

        public Paging Clone()
        {
            Paging pager = new Paging();
            pager.AllowPostBack = AllowPostBack;
            pager.RecordsPerPage = RecordsPerPage;
            pager.Items = Items;
            pager.BaseURL = BaseURL;
            pager.CurrentPage = CurrentPage;
            return pager;
        }

        protected override System.Web.UI.HtmlTextWriterTag TagKey
        {
            get { return HtmlTextWriterTag.Div; }
        }

        protected override void AddAttributesToRender(System.Web.UI.HtmlTextWriter writer)
        {
            base.AddAttributesToRender(writer);
            if (string.IsNullOrEmpty(this.CssClass))
                writer.AddAttribute(HtmlTextWriterAttribute.Class, "paging");
            else
                writer.AddAttribute(HtmlTextWriterAttribute.Class, this.CssClass);
        }

        protected override void CreateChildControls()
        {
            int nPages = Pages;
            int nCurPage = CurrentPage;
            int nStart = 0;

            if (nCurPage <= ((_size - 1) / 2) | nPages <= _size)
            {
                nStart = 1;
            }
            else if (nCurPage > (nPages - ((_size - 1) / 2)))
            {
                nStart = nPages - (_size - 1);
            }
            else
            {
                nStart = nCurPage - Convert.ToInt32(((_size - 1) / 2));
            }

            if (_baseUrl.Length == 0)
            {
                BaseURL = GetBaseURL();
            }
            
            HtmlGenericControl divTotalText = new HtmlGenericControl("div");
            if (string.IsNullOrEmpty(_infoCss))
                divTotalText.Attributes.Add("class", "dataTables_info");
            else
                divTotalText.Attributes.Add("class", _infoCss);
                
            divTotalText.Controls.Add(new LiteralControl(_items + "&nbsp;Results"));

            divTotalText.Controls.Add(new LiteralControl("&nbsp;<span class='pagingdivider'>|</span>&nbsp;"));

            divTotalText.Controls.Add(new LiteralControl("Page&nbsp;" + nCurPage + "&nbsp;of&nbsp;" + nPages));
            Controls.Add(divTotalText);

            HtmlGenericControl divPaging = new HtmlGenericControl("div");
            if (string.IsNullOrEmpty(_pagingCss))
                divPaging.Attributes.Add("class", "dataTables_paging");
            else
                divPaging.Attributes.Add("class", _pagingCss);
            if (HasPrevious || (_allowPostBack && Utility.IsScriptDetected()))
            {
                if (_allowPostBack && Utility.IsScriptDetected())
                {
                    _firstLink = new LinkButton();
                    _firstLink.ID = this.ID + "PageFIRST";                    
                    _firstLink.Visible = HasPrevious;
                    _firstLink.CommandName = "PAGE";
                    _firstLink.CommandArgument = "0";
                    _firstLink.Text = "First";
                    _firstLink.Click += PageButton_Click;
                    divPaging.Controls.Add(_firstLink);

                    _prevLink = new LinkButton();
                    _prevLink.ID = this.ID + "PagePrev";
                    _prevLink.Visible = HasPrevious;
                    _prevLink.CommandName = "PAGE";
                    _prevLink.CommandArgument = (nCurPage - 1).ToString();

                    if (_includeGoTopScript)
                    {
                        _prevLink.OnClientClick = "javascript: window.scrollTo(0,0);";
                    }
                    _prevLink.Text = "Previous";

                    _prevLink.Click += PageButton_Click;
                    divPaging.Controls.Add(_prevLink);
                }
                else
                {
                    HtmlAnchor Firstcntrl = new HtmlAnchor();
                    Firstcntrl.HRef = PageURL(0);
                    Firstcntrl.InnerText = "First";
                    divPaging.Controls.Add(Firstcntrl);

                    HtmlAnchor cntrl = new HtmlAnchor();
                    cntrl.HRef = PageURL(nCurPage - 1);
                    cntrl.InnerText = "Previous";
                    divPaging.Controls.Add(cntrl);
                }
            }

            for (int i = 0; i <= _size - 1; i++)
            {
                if ((nStart + i) > nPages && !(_allowPostBack && Utility.IsScriptDetected()))
                {
                    break; // TODO: might not be correct. Was : Exit For
                }
 
                if (_allowPostBack && Utility.IsScriptDetected())
                {
                    LinkButton cntrl = new LinkButton();
                    _numLink.Add(cntrl);
                    cntrl.ID = this.ID + "Page" + i.ToString();
                    cntrl.CommandName = "PAGE";
                    cntrl.CommandArgument = (nStart + i).ToString();
                    cntrl.Visible = !((nStart + i) > nPages);
                    cntrl.Text = (nStart + i).ToString();
                    
                    if (_includeGoTopScript)
                    {
                        cntrl.OnClientClick = "javascript: window.scrollTo(0,0);";
                    }
                    cntrl.CssClass = "mainNum";
                
                    cntrl.Click += PageButton_Click;

                    if ((nStart + i) == nCurPage)
                    {
                        HtmlGenericControl cntrlb = new HtmlGenericControl("strong");
                        cntrlb.InnerText = (nStart + i).ToString();
                        divPaging.Controls.Add(cntrlb);
                    }
                    else
                    {
                        divPaging.Controls.Add(cntrl);
                    }
                }
                else
                {
                    if ((nStart + i) == nCurPage)
                    {
                        HtmlGenericControl cntrl = new HtmlGenericControl("strong");
                        cntrl.InnerText = (nStart + i).ToString();
                        divPaging.Controls.Add(cntrl);
                    }
                    else
                    {
                        HtmlAnchor cntrl = new HtmlAnchor();
                        cntrl.HRef = PageURL(nStart + i);
                        cntrl.InnerText = (nStart + i).ToString();
                        divPaging.Controls.Add(cntrl);
                    }
                }
            }


            if (HasNext || (_allowPostBack && Utility.IsScriptDetected()))
            {                
                if (_allowPostBack && Utility.IsScriptDetected())
                {
                    _nextLink = new LinkButton();
                    _nextLink.ID = this.ID + "PageNext";
                    _nextLink.Visible = HasNext;
                    _nextLink.CommandName = "PAGE";
                    _nextLink.CommandArgument = (nCurPage + 1).ToString();
                
                    if (_includeGoTopScript)
                    {
                        _nextLink.OnClientClick = "javascript: window.scrollTo(0,0);";
                    }
                    _nextLink.Text = "Next";               
                    _nextLink.Click += PageButton_Click;
                    divPaging.Controls.Add(_nextLink);

                    _lastLink = new LinkButton();
                    _lastLink.ID = this.ID + "PageLAST";
                    _lastLink.CssClass = "last";
                    _lastLink.Visible = HasNext;
                    _lastLink.CommandName = "PAGE";
                    _lastLink.CommandArgument = nPages.ToString();
                    _lastLink.Text = "Last";
                    _lastLink.Click += PageButton_Click;
                    divPaging.Controls.Add(_lastLink);
                }
                else
                {
                    HtmlAnchor cntrl = new HtmlAnchor();
                    cntrl.HRef = PageURL(nCurPage + 1);
                    cntrl.InnerText = "Next";
                    divPaging.Controls.Add(cntrl);

                    HtmlAnchor Lastcntrl = new HtmlAnchor();
                    Lastcntrl.HRef = PageURL(nPages);
                    Lastcntrl.InnerText = "Last";
                    Lastcntrl.Attributes.Add("class", "last");
                    divPaging.Controls.Add(Lastcntrl);
                }
            }
            Controls.Add(divPaging);
            //Controls.Add(New LiteralControl("&nbsp;&nbsp;&nbsp;"))
            //Controls.Add(New LiteralControl("Page " & nCurPage & " of " & nPages & " (I:" & _items & " S:" & _pageSize & ")"))
        }

        private void RefreshControls()
        {
            if (!(_allowPostBack && Utility.IsScriptDetected()))
            {
                return;
            }
            else if (_prevLink == null)
            {
                return;
            }

            int nPages = Pages;
            int nCurPage = CurrentPage;
            int nStart = 0;

            Controls.Clear();

            if (nCurPage <= ((_size - 1) / 2) | nPages <= _size)
            {
                nStart = 1;
            }
            else if (nCurPage > (nPages - ((_size - 1) / 2)))
            {
                nStart = nPages - (_size - 1);
            }
            else
            {
                nStart = nCurPage - Convert.ToInt32(((_size - 1) / 2));
            }

            HtmlGenericControl divTotalText = new HtmlGenericControl("div");
            if (string.IsNullOrEmpty(_infoCss))
                divTotalText.Attributes.Add("class", "dataTables_info");
            else
                divTotalText.Attributes.Add("class", _infoCss);
            divTotalText.Controls.Add(new LiteralControl(_items + "&nbsp;Results"));

            divTotalText.Controls.Add(new LiteralControl("&nbsp;<span class='pagingdivider'>|</span>&nbsp;"));

            divTotalText.Controls.Add(new LiteralControl("Page&nbsp;" + nCurPage + "&nbsp;of&nbsp;" + nPages));
            Controls.Add(divTotalText);

            HtmlGenericControl divPaging = new HtmlGenericControl("div");
            if (string.IsNullOrEmpty(_pagingCss))
                divPaging.Attributes.Add("class", "dataTables_paging");
            else
                divPaging.Attributes.Add("class", _pagingCss);

            _firstLink.Visible = HasPrevious;
            _firstLink.CommandArgument = "0";
            divPaging.Controls.Add(_firstLink);

            _prevLink.Visible = HasPrevious;
            _prevLink.CommandArgument = (nCurPage - 1).ToString();
            divPaging.Controls.Add(_prevLink);
            
            for (int i = 0; i <= _size - 1; i++)
            {
                _numLink[i].Visible = !((nStart + i) > nPages);
                _numLink[i].CommandArgument = (nStart + i).ToString();
                _numLink[i].Text = (nStart + i).ToString();
                _numLink[i].Enabled = !((nStart + i) == nCurPage);

                if ((nStart + i) == nCurPage)
                {
                    HtmlGenericControl cntrlb = new HtmlGenericControl("strong");
                    cntrlb.InnerText = (nStart + i).ToString();
                    divPaging.Controls.Add(cntrlb);
                }
                else
                {
                    divPaging.Controls.Add(_numLink[i]);
                }
            }
            
            _nextLink.Visible = HasNext;
            _nextLink.CommandArgument = (nCurPage + 1).ToString();
            divPaging.Controls.Add(_nextLink);

            _lastLink.Visible = HasNext;
            _lastLink.CommandArgument = nPages.ToString();
            divPaging.Controls.Add(_lastLink);
        }

        private string PageURL(int page)
        {
            string url = _baseUrl;
            if (url.Contains("?"))
            {
                url += "&page=" + page;
            }
            else
            {
                url += "?page=" + page;
            }
            return url;
        }

        protected override void LoadViewState(object savedState)
        {
            base.LoadViewState(savedState);

            if (Utility.ToInt32(this.ViewState["CurrentPage"]) > 0)
            {
                _curPage = Utility.ToInt32(this.ViewState["CurrentPage"]);
            }

            this.EnsureChildControls();
        }

        protected void PageButton_Click(object sender, System.EventArgs e)
        {
            LinkButton link = (LinkButton)sender;
            CurrentPage = int.Parse(link.CommandArgument);
            if (PageChanged != null)
            {
                PageChanged(CurrentPage);
            }            
        }

    }
}