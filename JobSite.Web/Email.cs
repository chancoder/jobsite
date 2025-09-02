using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Net.Mail;
using System.IO;
using System.Xml;
using JobSite.Services;
using JobSite.Entities;
using JobSite.Web;

namespace JobSite.Web
{     
    /// <summary>
    /// 
    /// </summary>
    public class Email
    {
        /// <summary>
        /// 
        /// </summary>
	    public enum BadmailTypes
	    {
            /// <summary>
            /// 
            /// </summary>
		    FromAndReply,
		    /// <summary>
		    /// 
		    /// </summary>
            Sender
	    }

	    private string _toAddr = string.Empty;
	    private string _toName = string.Empty;
	    private string _fromAddr = string.Empty;
	    private string _fromName = string.Empty;
	    private string _replyTo = string.Empty;
	    private string _subject = string.Empty;
	    private string _bmCode = string.Empty;
	    private string _bmDomain = string.Empty;
	    private string _bmID = string.Empty;
	    private string _bmUID = string.Empty;
	    private string _textBody = string.Empty;
	    private string _htmlBody = string.Empty;
	    private Dictionary<string, string> _htmlResList = new Dictionary<string, string>();
	    private Dictionary<string, string> _token = new Dictionary<string, string>();
	    private XmlDocument _xmlDoc;
	    private List<string> _attach = new List<string>();
	    private string _smtpHost = string.Empty;
	    private string _tmplName = string.Empty;
	    private bool _isTracked = false;
	    private Guid _trackID = Guid.Empty;
	    private int _siteTypeID = 0;
	    private Dictionary<int, string> _links = new Dictionary<int, string>();
	    private bool _isLoaded = false;
	    private BadmailTypes _badmailType = BadmailTypes.FromAndReply;
	    /// <summary>
	    /// 
	    /// </summary>
        public BadmailTypes BadmailType {
		    get { return _badmailType; }
		    set { _badmailType = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public bool IsTemplateLoaded {
		    get { return _isLoaded; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string TmplName {
		    get { return _tmplName; }
		    set { _tmplName = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public bool IsTracked {
		    get { return _isTracked; }
		    set { _isTracked = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public Guid TrackID {
		    get { return _trackID; }
		    set { _trackID = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public int SiteTypeID {
		    get { return _siteTypeID; }
		    set { _siteTypeID = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public Dictionary<int, string> Links {
		    get { return _links; }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
	    public string TrackedLink(int id) 
        {
	        if (_links.ContainsKey(id)) {
			    return ReplaceTokens(_links[id]);
		    }
		    return string.Empty;	    
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string SmtpHost {
		    get { return _smtpHost; }
		    set { _smtpHost = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string ToAddress {
		    get { return _toAddr; }
		    set {
			    _toAddr = value;
			    if (!string.IsNullOrEmpty(_toAddr)) {
				    _toAddr = _toAddr.Trim();
			    }
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string ToName {
		    get { return _toName; }
		    set { _toName = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string SenderAddress {
		    get {
			    if (!(_trackID == Guid.Empty) && _badmailType == BadmailTypes.Sender) {
				    return GetBadmailAddress("0", "et", _trackID.ToString(), _bmDomain);
			    } else if (!string.IsNullOrEmpty(_bmCode) && _badmailType == BadmailTypes.Sender) {
				    if (!string.IsNullOrEmpty(_bmUID) && !string.IsNullOrEmpty(_bmID)) {
					    return GetBadmailAddress("0", _bmCode, _bmUID, _bmDomain, _bmID);
				    } else if (!string.IsNullOrEmpty(_bmID)) {
					    return GetBadmailAddress("0", _bmCode, _toAddr, _bmDomain, _bmID);
				    } else if (!string.IsNullOrEmpty(_bmUID)) {
					    return GetBadmailAddress("0", _bmCode, _bmUID, _bmDomain);
				    } else {
					    return GetBadmailAddress("0", _bmCode, _toAddr, _bmDomain);
				    }
			    }
			    return string.Empty;
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string FromAddress {
		    get {
                //if (!(_trackID == Guid.Empty) && _badmailType == BadmailTypes.FromAndReply) {
                //    return GetBadmailAddress("0", "et", _trackID.ToString(), _bmDomain);
                //} else if (!string.IsNullOrEmpty(_bmCode) && _badmailType == BadmailTypes.FromAndReply) {
                //    if (!string.IsNullOrEmpty(_bmUID) && !string.IsNullOrEmpty(_bmID)) {
                //        return GetBadmailAddress("0", _bmCode, _bmUID, _bmDomain, _bmID);
                //    } else if (!string.IsNullOrEmpty(_bmID)) {
                //        return GetBadmailAddress("0", _bmCode, _toAddr, _bmDomain, _bmID);
                //    } else if (!string.IsNullOrEmpty(_bmUID)) {
                //        return GetBadmailAddress("0", _bmCode, _bmUID, _bmDomain);
                //    } else {
                //        return GetBadmailAddress("0", _bmCode, _toAddr, _bmDomain);
                //    }
                //} else if (!string.IsNullOrEmpty(_fromAddr)) {
                //    return _fromAddr;
                //} else {
                //    return "noreply@getmmjob.com";
                //}
                if (!string.IsNullOrEmpty(_fromAddr)) 
				    return _fromAddr;
			     else 
				    return "noreply@getmmjob.com";
		    }
		    set { _fromAddr = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string FromName {
		    get { return _fromName; }
		    set { _fromName = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string ReplyTo {
		    get {
                //if (!(_trackID == Guid.Empty) && _badmailType == BadmailTypes.FromAndReply) {
                //    return GetBadmailAddress("1", "et", _trackID.ToString(), _bmDomain);
                //} else if (!string.IsNullOrEmpty(_bmCode) && _badmailType == BadmailTypes.FromAndReply) {
                //    if (!string.IsNullOrEmpty(_bmUID) && !string.IsNullOrEmpty(_bmID)) {
                //        return GetBadmailAddress("1", _bmCode, _bmUID, _bmDomain, _bmID);
                //    } else if (!string.IsNullOrEmpty(_bmID)) {
                //        return GetBadmailAddress("1", _bmCode, _toAddr, _bmDomain, _bmID);
                //    } else if (!string.IsNullOrEmpty(_bmUID)) {
                //        return GetBadmailAddress("1", _bmCode, _bmUID, _bmDomain);
                //    } else {
                //        return GetBadmailAddress("1", _bmCode, _toAddr, _bmDomain);
                //    }
                //} else if (!string.IsNullOrEmpty(_replyTo)) {
                //    return _replyTo;
                //}
			    return string.Empty;
		    }
		    set { _replyTo = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string Subject {
		    get { return _subject; }
		    set { _subject = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string BadmailCode {
		    get { return _bmCode; }
		    set { _bmCode = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string BadmailID {
		    get { return _bmID; }
		    set { _bmID = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string BadmailUID {
		    get { return _bmUID; }
		    set { _bmUID = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string BadmailDomain {
		    get { return _bmDomain; }
		    set { _bmDomain = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string TextBody {
		    get { return _textBody; }
		    set { _textBody = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string HtmlBody {
		    get { return _htmlBody; }
		    set { _htmlBody = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
	    public string getToken(string name)
        {
			if (_token.ContainsKey(name)) 
                return _token[name];
            else 
			    return string.Empty;                
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void setToken(string name, string value)
        {
            _token[name] = value;
        }
        /// <summary>
        /// 
        /// </summary>
	    public XmlDocument XmlDocument {
		    get { return _xmlDoc; }
		    set { _xmlDoc = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string Xml {
		    get {
			    if ((_xmlDoc != null)) {
				    return _xmlDoc.OuterXml;
			    } else {
				    return string.Empty;
			    }
		    }
		    set {
			    _xmlDoc = new XmlDocument();
			    _xmlDoc.LoadXml(value);
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
	    public void AddAttachment(string filePath)
	    {
		    _attach.Add(filePath);
	    }   
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
	    public void LoadTemplate(string fileName)
	    {
		    XmlDocument doc = new XmlDocument();
		    if (File.Exists(fileName)) {
			    doc.Load(fileName);
			    _isLoaded = true;
		    } else {
			    _isLoaded = false;
			    return;
		    }
		    if (doc.DocumentElement.GetElementsByTagName("SMTPHOST").Count > 0) {
			    SmtpHost = doc.DocumentElement.GetElementsByTagName("SMTPHOST").Item(0).InnerText;
		    }
		    if (doc.DocumentElement.GetElementsByTagName("SUBJECT").Count > 0) {
			    Subject = doc.DocumentElement.GetElementsByTagName("SUBJECT").Item(0).InnerText;
		    }
		    if (doc.DocumentElement.GetElementsByTagName("FROM").Count > 0) {
			    XmlElement xFrom = (XmlElement)doc.DocumentElement.GetElementsByTagName("FROM").Item(0);
			    FromAddress = xFrom.InnerText;
			    if (xFrom.HasAttribute("NAME")) {
				    FromName = xFrom.GetAttribute("NAME");
			    }
			    if (xFrom.HasAttribute("BADMAIL")) {
				    BadmailCode = xFrom.GetAttribute("BADMAIL");
			    }
			    if (xFrom.HasAttribute("BMDOMAIN")) {
				    BadmailDomain = xFrom.GetAttribute("BMDOMAIN");
			    }
			    if (xFrom.HasAttribute("TRACKED")) {
				    IsTracked = true;
			    }
		    }
		    if (doc.DocumentElement.GetElementsByTagName("REPLYTO").Count > 0) {
			    XmlElement xReplyTo = (XmlElement)doc.DocumentElement.GetElementsByTagName("REPLYTO").Item(0);
			    ReplyTo = xReplyTo.InnerText;
		    }
		    if (doc.DocumentElement.GetElementsByTagName("HTMLBODY").Count > 0) {
			    XmlElement xHtmlBody = (XmlElement)doc.DocumentElement.GetElementsByTagName("HTMLBODY").Item(0);
			    if (xHtmlBody.HasAttribute("FILE")) {
				    HtmlBody = GetTemplateFile(fileName, xHtmlBody.GetAttribute("FILE"));
			    } else if (xHtmlBody.HasAttribute("XSLT") && (_xmlDoc != null)) {
				    HtmlBody = GetTemplateXslt(fileName, xHtmlBody.GetAttribute("XSLT"));
			    }
		    }
		    if (doc.DocumentElement.GetElementsByTagName("TEXTBODY").Count > 0) {
			    XmlElement xTextBody = (XmlElement)doc.DocumentElement.GetElementsByTagName("TEXTBODY").Item(0);
			    if (xTextBody.HasAttribute("FILE")) {
				    TextBody = GetTemplateFile(fileName, xTextBody.GetAttribute("FILE"));
			    } else if (xTextBody.HasAttribute("XSLT") && (_xmlDoc != null)) {
				    TextBody = GetTemplateXslt(fileName, xTextBody.GetAttribute("XSLT"));
			    }
		    }

		    XmlNodeList elems = doc.DocumentElement.GetElementsByTagName("LINK");
		    for (int i = 0; i <= elems.Count - 1; i++) {
			    XmlElement xLink = (XmlElement)elems.Item(i);
			    int linkID = 0;
			    if (int.TryParse(xLink.GetAttribute("ID"), out linkID)) {
				    Links.Add(linkID, xLink.GetAttribute("URL"));
			    }
		    }
	    }

	    private string GetTemplateFile(string template, string fileName)
	    {
		    string filePath = template.Substring(0, template.Length - Path.GetFileName(template).Length);
		    if (File.Exists(filePath + fileName)) {
			    StreamReader rdr = File.OpenText(filePath + fileName);
			    string str = rdr.ReadToEnd();
			    rdr.Close();
			    return str;
		    } else {
			    return string.Empty;
		    }
	    }

	    private string GetTemplateXslt(string template, string fileName)
	    {
		    string filePath = template.Substring(0, template.Length - Path.GetFileName(template).Length);
		    if (File.Exists(filePath + fileName)) {
			    System.Xml.Xsl.XslCompiledTransform xslt = new System.Xml.Xsl.XslCompiledTransform();
			    xslt.Load(filePath + fileName);

			    System.IO.StringWriter writer = new System.IO.StringWriter();
			    xslt.Transform(_xmlDoc, null, writer);
			    return writer.ToString();
		    }
		    return string.Empty;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mail"></param>
	    public void Fill(MailMessage mail)
	    {
		    if (!ToAddress.Contains("@")) {
			    return;
		    }

		    string delimStr = " ,;";
		    char[] delimiter = delimStr.ToCharArray();

		    var _with1 = mail;
		    if (!string.IsNullOrEmpty(SenderAddress)) {
			    _with1.Sender = new MailAddress(SenderAddress);
		    }

		    if (!string.IsNullOrEmpty(FromName)) {
			    _with1.From = new MailAddress(FromAddress, FromName);
		    } else {
			    _with1.From = new MailAddress(FromAddress);
		    }

		    _with1.To.Clear();
		    string[] rcpt = ToAddress.Split(delimiter);
		    if (rcpt.Length == 1 && !string.IsNullOrEmpty(ToName)) {
			    _with1.To.Add(new MailAddress(ToAddress, ToName));
		    } else {
			    foreach (string s in rcpt) {
				    if (!string.IsNullOrEmpty(s)) {
					    _with1.To.Add(s);
				    }
			    }
		    }

		    if (!string.IsNullOrEmpty(ReplyTo)) {
			    _with1.ReplyTo = new MailAddress(ReplyTo);
		    }

		    _with1.Subject = ReplaceTokens(Subject);

		    _with1.AlternateViews.Clear();
		    if (!string.IsNullOrEmpty(TextBody) && !string.IsNullOrEmpty(HtmlBody)) {
			    AlternateView textView = AlternateView.CreateAlternateViewFromString(ReplaceTokensAndLinks(TextBody), null, "text/plain");
			    _with1.AlternateViews.Add(textView);

			    AlternateView htmlView = GetHtmlView();
			    _with1.AlternateViews.Add(htmlView);
		    } else if (!string.IsNullOrEmpty(HtmlBody)) {
			    _with1.Body = ReplaceTokensAndLinks(HtmlBody);
			    _with1.IsBodyHtml = true;
		    } else {
			    _with1.Body = ReplaceTokensAndLinks(TextBody);
			    _with1.IsBodyHtml = false;
		    }

		    mail.Attachments.Clear();
		    foreach (string fileName in _attach) {
			    System.Net.Mail.Attachment attach = new System.Net.Mail.Attachment(fileName);
			    _with1.Attachments.Add(attach);
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public void Send()
	    {
		    if (!ToAddress.Contains("@")) {
			    return;
		    }

		    MailMessage mail = new MailMessage();
		    Fill(mail);

		    SmtpClient smtp = new SmtpClient();
		    if (!string.IsNullOrEmpty(_smtpHost)) {
			    smtp.Host = _smtpHost;
			    smtp.Port = 25;                
		    }
		    smtp.Send(mail);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="toAddr"></param>
        /// <param name="domain"></param>
        /// <returns></returns>
	    public static string GetBadmailFrom(string type, string toAddr, string domain)
	    {
		    return GetBadmailAddress("0", type, toAddr, domain);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="toAddr"></param>
        /// <param name="domain"></param>
        /// <returns></returns>
	    public static string GetBadmailReplyTo(string type, string toAddr, string domain)
	    {
		    return GetBadmailAddress("1", type, toAddr, domain);
	    }
        
	    private static string GetBadmailAddress(string mode, string type, string toAddr, string domain)
	    {
		    return mode + "_" + EnHex(type) + "_" + EnHex(toAddr) + "@" + domain;
	    }

	    private static string GetBadmailAddress(string mode, string type, string toAddr, string domain, string id)
	    {
		    return mode + "_" + EnHex(type) + "_" + EnHex(toAddr) + "_" + id + "@" + domain;
	    }

	    private static string EnHex(string str)
	    {
		    string outStr = string.Empty;
		    for (int i = 0; i <= str.Length - 1; i++) 
            {
			    //string hexStr = Conversion.Hex(String.Asc(str.Substring(i, 1)));
                string hexStr = ((int)(str[i])).ToString("X");
			    if (hexStr.Length == 1) {
				    outStr += "0";
			    }
			    outStr += hexStr;
		    }
		    return outStr;
	    }

	    private AlternateView GetHtmlView()
	    {
		    AlternateView view = AlternateView.CreateAlternateViewFromString(ReplaceTokensAndLinks(HtmlBody), null, "text/html");

		    Dictionary<string, string>.Enumerator en = _htmlResList.GetEnumerator();
		    while (en.MoveNext()) {
			    LinkedResource img = new LinkedResource(en.Current.Value);
			    img.ContentId = en.Current.Key;
			    view.LinkedResources.Add(img);
		    }
		    en.Dispose();

		    return view;
	    }

	    private string ReplaceTokens(string sourceText)
	    {
		    Dictionary<string, string>.Enumerator en = _token.GetEnumerator();
		    while (en.MoveNext()) {
			    sourceText = sourceText.Replace(en.Current.Key, en.Current.Value);
		    }
		    en.Dispose();
		    return sourceText;
	    }

	    private string ReplaceTokensAndLinks(string sourceText)
	    {
		    sourceText = ReplaceTokens(sourceText);

		    Dictionary<int, string>.Enumerator en = _links.GetEnumerator();
		    while (en.MoveNext()) {
			    if (!(_trackID == Guid.Empty)) {
				    sourceText = sourceText.Replace("[LINK" + en.Current.Key.ToString() + "]", "http://e.getmmjob.com/t" + en.Current.Key.ToString() + "/" + _trackID.ToString("N"));
			    } else {
				    sourceText = sourceText.Replace("[LINK" + en.Current.Key.ToString() + "]", ReplaceTokens(en.Current.Value));
			    }
		    }
		    en.Dispose();

		    if (sourceText.Contains("[_OPENIMG]")) {
			    if (!(_trackID == Guid.Empty)) {
				    sourceText = sourceText.Replace("[_OPENIMG]", "<img src=\"http://e.getmmjob.com/p/" + _trackID.ToString("N") + "\" border=\"0\">");
			    } else {
				    sourceText = sourceText.Replace("[_OPENIMG]", "");
			    }
		    }

		    return sourceText;
	    }        
    }  
    /// <summary>
    /// 
    /// </summary>
    public class Emailer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateName"></param>
        /// <returns></returns>
        public static Email GetEmail(string templateName)
	    {
		    Email email = new Email();
		    email.LoadTemplate(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/") + templateName);
            email.SiteTypeID = Utility.SiteID;
            SetCommon(ref email);
		    return email;
	    }
	    /// <summary>
	    /// 
	    /// </summary>
	    /// <param name="templateName"></param>
	    /// <param name="xmlDoc"></param>
	    /// <returns></returns>
	    public static Email GetEmail(string templateName, System.Xml.XmlDocument xmlDoc)
	    {
		    Email email = new Email();
		    email.XmlDocument = xmlDoc;
		    email.LoadTemplate(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/") + templateName);
		    return email;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateName"></param>
        /// <param name="xml"></param>
        /// <returns></returns>
	    public static Email GetEmail(string templateName, string xml)
	    {
		    Email email = new Email();
		    email.Xml = xml;
		    email.LoadTemplate(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/") + templateName);
		    return email;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="siteType"></param>
        /// <returns></returns>
	    public static Email GetEmail(string name, int siteType)
	    {
		    Email email = new Email();
		    if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/" + siteType.ToString() + "/") + name.Replace("/", "\\") + ".xml")) {
			    email.LoadTemplate(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/" + siteType.ToString() + "/") + name.Replace("/", "\\") + ".xml");
		    } else {
			    email.LoadTemplate(System.Web.HttpContext.Current.Server.MapPath("~/EmailTemplates/Generic/") + name.Replace("/", "\\") + ".xml");
		    }
		    email.TmplName = name;
		    email.SiteTypeID = siteType;
		    SetCommon(ref email);
		    return email;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
	    public static void Send(Email email)
	    {
		    if (email.IsTracked) {
			    email.TrackID = Guid.NewGuid();			
		    }
		    email.Send();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="mail"></param>
	    public static void Fill(Email email, MailMessage mail)
	    {
		    if (email.IsTracked) {
			    email.TrackID = Guid.NewGuid();			
		    }
		    email.Fill(mail);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
	    public static void SetCommon(ref Email email)
	    {
            switch (JobSite.Web.Utility.SiteID)
            {
                case 1:
                    email.setToken("[SITENAME]","Get MM Job");
                    email.setToken("[URLDOMAIN]","www.getmmjob.com");
                    email.setToken("[SUPPORTEMAILADDRESS]","support@getmmjob.com");
                    email.setToken("[SUPPORTPHONE]","");
                    email.FromName = "Get Myanmar Job (getmmjob.com)";
                    email.FromAddress = "support@getmmjob.com";                    
                    //email.BadmailDomain = "reply.getmmjob.com";
                    break;
                case 2:
                    email.setToken("[SITENAME]", "Job Query");
                    email.setToken("[URLDOMAIN]","www.jobquery.co.uk");
                    email.setToken("[SUPPORTEMAILADDRESS]","support@jobquery.co.uk");
                    email.setToken("[SUPPORTPHONE]","");
                    email.FromName = "Job Query (jobquery.co.uk)";
                    email.FromAddress = "support@jobquery.co.uk";
                    //email.BadmailDomain = "reply.jobquery.co.uk";
                    break;

            }	
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
	    protected static string returnYesNo(string s)
	    {
		    if (s == "True" || s == "1") {
			    return "yes";
		    } else if (s == "False" || s == "0") {
			    return "no";
		    } else if (string.IsNullOrEmpty(s)) {
			    return "-";
		    } else {
			    return s;
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="inv"></param>
	    public static void MerchantPaymentRequest(JobSite.Entities.Invoice inv)
	    {
            JobSite.Services.EmployerService empService = new JobSite.Services.EmployerService();
		    JobSite.Entities.Employer emp = empService.GetByEmpNo(inv.InvEmpNo.Value);
		    if (emp == null) 
            {
			    throw new Exception("Unable to load Employer entity for EmpNo " + inv.InvEmpNo);
		    }

		    Email email = GetEmail("Recruiter/PayAdmin/MerchantPaymentRequest", emp.EmpSiteId.Value);
		    email.IsTracked = true;

            JobSite.Services.TbxEmpUserService empUserService = new JobSite.Services.TbxEmpUserService();
            UserService usrService = new UserService();
            TList<TbxEmpUser> empUsers = empUserService.GetByEmpNo(inv.InvEmpNo.Value);
            if (empUsers.Count > 0)
            {
                User usr = usrService.GetByUserId(empUsers[0].UserId);
                if (usr != null)
                {
                    email.ToAddress = usr.UserEmail;
			        email.ToName = usr.FirstName + " " + usr.LastName;
			        email.setToken("[CONTACT]", email.ToName);
                }
            }		   		     			   		    
		    
		    if (string.IsNullOrEmpty(email.getToken("[MGRNAME]"))) {
			    email.setToken("[MGRNAME]",email.getToken("SITENAME"));
		    }
		    if (string.IsNullOrEmpty(email.getToken("[MGREMAIL]"))) {
			    email.setToken("[MGREMAIL]", email.getToken("SUPPORTEMAILADDRESS"));
		    }
		    if (string.IsNullOrEmpty(email.getToken("[MGRPHONE]"))) {
			    email.setToken("[MGRPHONE]", email.getToken("SUPPORTPHONE"));
		    }
		    email.ToAddress += ";" + email.getToken("[MGREMAIL]");
		    email.FromAddress = email.getToken("[MGREMAIL]");
		    email.FromName = email.getToken("[MGRNAME]");

            email.setToken("[MERCHANT]", "PayPal");
		    
		    email.setToken("[EMPNAME]",emp.EmpName);
		    email.setToken("[INVID]" ,inv.InvoiceId.ToString());		    

		    double total = inv.InvTotal.HasValue ? inv.InvTotal.Value : 0.00;
		    //total += JobSite.Web.Utility.GetVAT(inv.Total, emp.VatCode);
		    email.setToken("[TOTAL]", string.Format("{0:F} {1}", total, inv.InvCurrency));

		    if (!string.IsNullOrEmpty(email.ToAddress)) {
			    Send(email);			    
		    }
	    }		
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromAddr"></param>
        /// <param name="recipients"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
        public static void Send(string fromAddr, string recipients, string subject, string body)
	    {
		    SendMail(fromAddr, recipients, subject, body, null);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromAddr"></param>
        /// <param name="recipients"></param>
        /// <param name="subject"></param>
        /// <param name="body"></param>
	    public static void SendHtml(string fromAddr, string recipients, string subject, string body)
	    {
		    SendMail(fromAddr, recipients, subject, null, body);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromAddr"></param>
        /// <param name="recipients"></param>
        /// <param name="subject"></param>
        /// <param name="plainBody"></param>
        /// <param name="htmlBody"></param>
	    public static void SendMultipart(string fromAddr, string recipients, string subject, string plainBody, string htmlBody)
	    {
		    SendMail(fromAddr, recipients, subject, plainBody, htmlBody);
	    }

	    private static void SendMail(string fromAddr, string recipients, string subject, string plainBody, string htmlBody)
	    {
		    string delimStr = " ,;";
		    char[] delimiter = delimStr.ToCharArray();

		    MailMessage mailObj = new MailMessage();
		    var _with1 = mailObj;
		    _with1.From = new MailAddress(fromAddr);
		    _with1.Subject = subject;

		    string[] recipient = recipients.Split(delimiter);
		    foreach (string s in recipient) {
			    _with1.To.Add(s);
		    }

		    if (!string.IsNullOrEmpty(plainBody) && !string.IsNullOrEmpty(htmlBody)) {
			    //first we create the Plain Text part
			    AlternateView plainView = AlternateView.CreateAlternateViewFromString(plainBody, null, "text/plain");
			    //then we create the Html part
			    AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
			    _with1.AlternateViews.Add(plainView);
			    _with1.AlternateViews.Add(htmlView);
		    } else if (!string.IsNullOrEmpty(htmlBody)) {
			    _with1.Body = htmlBody;
			    _with1.IsBodyHtml = true;
		    } else {
			    _with1.Body = plainBody;
			    _with1.IsBodyHtml = false;
		    }

		    SmtpClient smtp = new SmtpClient();
		    smtp.Send(mailObj);
	    }	
    }   
}