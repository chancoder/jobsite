
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Web.Configuration;
using System.Net.Mail;

namespace JobSite.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class CoreExceptions
    {
	    private const string _rootException = "System.Web.HttpUnhandledException";

	    private const string _rootWsException = "System.Web.Services.Protocols.SoapException";
	    private string _exception = string.Empty;
	    private string _exceptionType = string.Empty;
	    private bool _sendEmail = true;
	    private string _displayToUser = string.Empty;
	    private bool _logSilently = false;

        private string _reportEmail = "cnzbusiness@gmail.com";
        /// <summary>
        /// 
        /// </summary>
	    public string DisplayToUser {
		    get { return _displayToUser; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string Exception {
		    get { return _exception; }
		    set { _exception = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string ExceptionType {
		    get { return _exceptionType; }
		    set { _exceptionType = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public bool LogSilently {
		    get { return _logSilently; }
		    set { _logSilently = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
	    public string ReportEmail {
		    get { return _reportEmail; }
		    set { _reportEmail = value; }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="hostName"></param>
        public void HandleException(System.Exception ex, string hostName)
        {
            HandleException(ex, hostName, false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="hostName"></param>
        /// <param name="logSilently"></param>
	    public void HandleException(System.Exception ex, string hostName, bool logSilently)
	    {
		    if (logSilently) {
			    _logSilently = true;
		    }

		    // turn the exception into an informative string
		    try {
			    _exception = ExceptionToString(ex);
			    _exceptionType = ex.GetType().FullName;
			    // ignore root exceptions
			    if (_exceptionType == _rootException | _exceptionType == _rootWsException) {
				    if ((ex.InnerException != null)) {
					    _exceptionType = ex.InnerException.GetType().FullName;
				    }
			    }
		    } catch (System.Exception e) {
			    _exception = "Error '" + e.Message + "' while generating exception string.";
		    }

		    if (_sendEmail) 
            {
			    try 
                {
				    ExceptionToEmail();
			    } 
                catch //(System.Exception e) 
			    {
                }
		    }

		    //If m_blnLogToUI And Not logSilently Then
		    //	' do we need to display error message?
		    //	ExceptionToPage()
		    //End If
	    }
        /// <summary>
        /// 
        /// </summary>
	    private void ExceptionToEmail()
	    {
		    try {
                MailMessage msg = new MailMessage("support@getmmjob.com", _reportEmail);
			    msg.Subject = GetComputerName() + " *500* " + _exceptionType;
			    if (_logSilently) {
				    msg.Subject += " (SILENT)";
			    }
			    msg.IsBodyHtml = false;
			    msg.Body = _exception;

			    System.Net.Mail.SmtpClient client = new System.Net.Mail.SmtpClient();
			    client.Send(msg);
		    } 
            catch //(System.Exception ex) {
		    {
            }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
	    protected virtual string GetComputerName()
	    {
		    string computerName = string.Empty;

            //RegistryKey keyLM = Registry.LocalMachine;
            //RegistryKey keyPC = keyLM.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\ComputerName\\ActiveComputerName", false);
            //computerName = keyPC.GetValue("ComputerName").ToString();
            //keyPC.Close();
            //keyLM.Close();

		    return computerName;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
	    private string CurrentWindowsIdentity()
	    {
		    try {
			    return System.Security.Principal.WindowsIdentity.GetCurrent().Name;
		    } catch //(System.Exception ex) 
            {
			    return "";
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
	    private string CurrentEnvironmentIdentity()
	    {
		    try 
            {
			    return System.Environment.UserDomainName + "\\" + System.Environment.UserName;
		    } 
            catch //(System.Exception ex) 
            {
			    return "";
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
	    private string ProcessIdentity()
	    {
		    string strTemp = null;
		    strTemp = CurrentWindowsIdentity();
		    if (string.IsNullOrEmpty(strTemp)) {
			    strTemp = CurrentEnvironmentIdentity();
		    }
		    return strTemp;
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
	    protected virtual string ExceptionToString(System.Exception ex)
	    {
		    System.Text.StringBuilder sb = new System.Text.StringBuilder();

		    var _with1 = sb;
		    _with1.Append(ExceptionToStringPrivate(ex));
		    _with1.Append(Environment.NewLine);

		    return sb.ToString();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual string SysInfoToString()
        {
            return SysInfoToString(false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="blnIncludeStackTrace"></param>
        /// <returns></returns>
	    protected virtual string SysInfoToString(bool blnIncludeStackTrace)
	    {
		    System.Text.StringBuilder sb = new System.Text.StringBuilder();

		    var _with2 = sb;
		    _with2.Append("Date and Time:         ");
		    _with2.Append(System.DateTime.Now);
		    _with2.Append(Environment.NewLine);

		    _with2.Append("Machine Name:          ");
		    try {
			    _with2.Append(Environment.MachineName);
		    } catch (System.Exception e) {
			    _with2.Append(e.Message);
		    }
		    _with2.Append(Environment.NewLine);

		    _with2.Append("Process User:          ");
		    _with2.Append(ProcessIdentity());
		    _with2.Append(Environment.NewLine);

		    _with2.Append("NET Runtime version:   ");
		    _with2.Append(System.Environment.Version.ToString());
		    _with2.Append(Environment.NewLine);

		    _with2.Append("Application Domain:    ");
		    try {
			    _with2.Append(System.AppDomain.CurrentDomain.FriendlyName);
		    } catch (System.Exception e) {
			    _with2.Append(e.Message);
		    }
		    _with2.Append(Environment.NewLine);

		    if (blnIncludeStackTrace) {
			    _with2.Append(EnhancedStackTrace());
		    }

		    return sb.ToString();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
	    private bool IsTypeOf(Type type, string typeName)
	    {
		    if (type.ToString() == typeName) {
			    return true;
		    //ElseIf Not type.ToString = "System.Object" AndAlso Not type.BaseType.ToString = "System.Object" AndAlso Not type.BaseType Is Nothing Then
		    //	Return IsTypeOf(type.BaseType, typeName)
		    } else {
			    return false;
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        protected string ExceptionToStringPrivate(System.Exception ex)
        {
            return ExceptionToStringPrivate(ex, true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="blnIncludeSysInfo"></param>
        /// <returns></returns>
	    protected string ExceptionToStringPrivate(System.Exception ex, bool blnIncludeSysInfo)
	    {
		    System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (IsTypeOf(ex.GetType(), "JobSite.Services.CustomException"))
            {
			    _sendEmail = ((JobSite.Services.CustomException)ex).ReportByEmail;
                if (((JobSite.Services.CustomException)ex).DisplayToUser)
                {
				    _displayToUser = ex.Message;
			    }
		    }


		    if ((ex.InnerException != null)) {
			    // sometimes the original exception is wrapped in a more relevant outer exception
			    // the detail exception is the "inner" exception
			    // see http://msdn.microsoft.com/library/default.asp?url=/library/en-us/dnbda/html/exceptdotnet.asp
			    // don't return the outer root ASP exception; it is redundant.
			    if (ex.GetType().ToString() == _rootException | ex.GetType().ToString() == _rootWsException) {
				    return ExceptionToStringPrivate(ex.InnerException);
			    } else {
				    var _with3 = sb;
				    _with3.Append(ExceptionToStringPrivate(ex.InnerException, false));
				    _with3.Append(Environment.NewLine);
				    _with3.Append("(Outer Exception)");
				    _with3.Append(Environment.NewLine);
			    }
		    }

		    var _with4 = sb;
		    // get exception-specific information
		    _with4.Append("Exception Type:        ");
		    try {
			    _with4.Append(ex.GetType().FullName);
		    } catch (System.Exception e) {
			    _with4.Append(e.Message);
		    }
		    _with4.Append(Environment.NewLine);

		    _with4.Append("Exception Message:     ");
		    try {
			    _with4.Append(ex.Message);
		    } catch (System.Exception e) {
			    _with4.Append(e.Message);
		    }
		    _with4.Append(Environment.NewLine);

		    _with4.Append("Exception Source:      ");
		    try {
			    _with4.Append(ex.Source);
		    } catch (System.Exception e) {
			    _with4.Append(e.Message);
		    }
		    _with4.Append(Environment.NewLine);

		    _with4.Append("Exception Target Site: ");
		    try {
			    _with4.Append(ex.TargetSite.Name);
		    } catch (System.Exception e) {
			    _with4.Append(e.Message);
		    }
		    _with4.Append(Environment.NewLine);

		    // get general system and app information
		    // we only really want to do this on the outermost exception in the stack
		    if (blnIncludeSysInfo) {
			    _with4.Append(SysInfoToString());
			    _with4.Append(AssemblyInfoToString(ex));
			    _with4.Append(Environment.NewLine);
		    }

		    //get stack trace
		    try {
			    _with4.Append(EnhancedStackTrace(ex));
		    } catch (System.Exception e) {
			    _with4.Append(e.Message);
		    }
		    _with4.Append(Environment.NewLine);

		    return sb.ToString();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="strKey"></param>
        /// <param name="strValue"></param>
	    protected void AppendLine(System.Text.StringBuilder sb, string strKey, string strValue)
	    {
		    sb.Append(string.Format("    {0, -30}{1}", strKey, strValue));
		    sb.Append(Environment.NewLine);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="StackFrame"></param>
        /// <returns></returns>
	    private string StackFrameToString(System.Diagnostics.StackFrame StackFrame)
	    {
		    System.Text.StringBuilder sb = new System.Text.StringBuilder();
		    int intParam = 0;
		    MemberInfo mi = StackFrame.GetMethod();

		    var _with5 = sb;
		    // build method name
		    _with5.Append("   ");
		    _with5.Append(mi.DeclaringType.Namespace);
		    _with5.Append(".");
		    _with5.Append(mi.DeclaringType.Name);
		    _with5.Append(".");
		    _with5.Append(mi.Name);

		    // build method params
		    ParameterInfo[] parames = StackFrame.GetMethod().GetParameters();		    
		    _with5.Append("(");
		    intParam = 0;
            foreach (ParameterInfo param in parames)
            {
			    intParam += 1;
			    if (intParam > 1)
				    _with5.Append(", ");
			    _with5.Append(param.Name);
			    _with5.Append(" As ");
			    _with5.Append(param.ParameterType.Name);
		    }
		    _with5.Append(")");
		    _with5.Append(Environment.NewLine);

		    // if source code is available, append location info
		    _with5.Append("       ");
		    if (StackFrame.GetFileName() == null || StackFrame.GetFileName().Length == 0) {
			    _with5.Append("(unknown file)");
			    // native code offset is always available
			    _with5.Append(": N ");
			    _with5.Append(string.Format("{0:#00000}", StackFrame.GetNativeOffset()));

		    } else {
			    _with5.Append(System.IO.Path.GetFileName(StackFrame.GetFileName()));
			    _with5.Append(": line ");
			    _with5.Append(string.Format("{0:#0000}", StackFrame.GetFileLineNumber()));
			    _with5.Append(", col ");
			    _with5.Append(string.Format("{0:#00}", StackFrame.GetFileColumnNumber()));
			    // if IL is available, append IL location info
			    if (StackFrame.GetILOffset() != StackFrame.OFFSET_UNKNOWN) {
				    _with5.Append(", IL ");
				    _with5.Append(string.Format("{0:#0000}", StackFrame.GetILOffset()));
			    }
		    }
		    _with5.Append(Environment.NewLine);

		    return sb.ToString();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="st"></param>
        /// <returns></returns>
        private string EnhancedStackTrace(System.Diagnostics.StackTrace st)
        {
            return EnhancedStackTrace(st, "");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="StackTrace"></param>
        /// <param name="strSkipClassName"></param>
        /// <returns></returns>
	    private string EnhancedStackTrace(System.Diagnostics.StackTrace StackTrace, string strSkipClassName)
	    {
		    int intFrame = 0;
		    System.Text.StringBuilder sb = new System.Text.StringBuilder();

		    sb.Append(Environment.NewLine);
		    sb.Append("---- Stack Trace ----");
		    sb.Append(Environment.NewLine);

		    for (intFrame = 0; intFrame <= StackTrace.FrameCount - 1; intFrame++) {
			    StackFrame sf = StackTrace.GetFrame(intFrame);
			    MemberInfo mi = sf.GetMethod();

			    if (!string.IsNullOrEmpty(strSkipClassName) && mi.DeclaringType.Name.IndexOf(strSkipClassName) > -1) {
			    // don't include frames with this name
			    } else {
				    sb.Append(StackFrameToString(sf));
			    }
		    }
		    sb.Append(Environment.NewLine);

		    return sb.ToString();
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
	    private string EnhancedStackTrace(System.Exception ex)
	    {
		    StackTrace st = new StackTrace(ex, true);
		    return EnhancedStackTrace(st);
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
	    protected string EnhancedStackTrace()
	    {
		    StackTrace st = new StackTrace(true);
		    return EnhancedStackTrace(st, "ASPUnhandledExceptionManager");
	    }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string AssemblyInfoToString(System.Exception ex)
        {
	        // ex.source USUALLY contains the name of the assembly that generated the exception
	        // at least, according to the MSDN documentation..
	        System.Reflection.Assembly a = GetAssemblyFromName(ex.Source);
	        if (a == null) {
		        return AllAssemblyDetailsToString();
	        } else {
		        return AssemblyDetailsToString(a);
	        }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="AssemblyName"></param>
        /// <returns></returns>
        public static string ApplicationName(string AssemblyName)
        {
	        System.Reflection.Assembly a = GetAssemblyFromName(AssemblyName);
	        System.Collections.Specialized.NameValueCollection nvc = new System.Collections.Specialized.NameValueCollection();
	        nvc = AssemblyAttribs(a);

	        try 
            {
		        return nvc["Title"];
	        } 
            catch //(System.Exception e) 
            {
		        return "";
	        }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="AssemblyName"></param>
        /// <returns></returns>
        public static System.Version AssemblyVersion(string AssemblyName)
        {
	        System.Reflection.Assembly a = GetAssemblyFromName(AssemblyName);

	        if ((a != null)) {
		        return a.GetName().Version;
	        }

	        return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strAssemblyName"></param>
        /// <returns></returns>
        private static System.Reflection.Assembly GetAssemblyFromName(string strAssemblyName)
        {
	        Assembly[] objAssemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (Assembly a in objAssemblies)
            {
		        if (a.GetName().Name == strAssemblyName) {
			        return a;
		        }
	        }

	        return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        private static string AssemblyDetailsToString(System.Reflection.Assembly a)
        {
	        System.Text.StringBuilder sb = new System.Text.StringBuilder();
	        System.Collections.Specialized.NameValueCollection nvc = new System.Collections.Specialized.NameValueCollection();
	        nvc = AssemblyAttribs(a);

	        var _with1 = sb;
	        _with1.Append("Assembly Codebase:     ");
	        try {
		        _with1.Append(nvc["CodeBase"]);
	        } catch (System.Exception e) {
		        _with1.Append(e.Message);
	        }
	        _with1.Append(Environment.NewLine);

	        _with1.Append("Assembly Full Name:    ");
	        try {
		        _with1.Append(nvc["FullName"]);
	        } catch (System.Exception e) {
		        _with1.Append(e.Message);
	        }
	        _with1.Append(Environment.NewLine);

	        _with1.Append("Assembly Version:      ");
	        try {
		        _with1.Append(nvc["Version"]);
	        } catch (System.Exception e) {
		        _with1.Append(e.Message);
	        }
	        _with1.Append(Environment.NewLine);

	        _with1.Append("Assembly Build Date:   ");
	        try {
		        _with1.Append(nvc["BuildDate"]);
	        } catch (System.Exception e) {
		        _with1.Append(e.Message);
	        }
	        _with1.Append(Environment.NewLine);

	        return sb.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static string AllAssemblyDetailsToString()
        {
	        System.Text.StringBuilder sb = new System.Text.StringBuilder();
	        System.Collections.Specialized.NameValueCollection nvc = null;
	        Assembly[] objAssemblies = AppDomain.CurrentDomain.GetAssemblies();
	        const string strLineFormat = "    {0, -35} {1, -15} {2}";

	        sb.Append(Environment.NewLine);
	        sb.Append(string.Format(strLineFormat, "Assembly", "Version", "BuildDate"));
	        sb.Append(Environment.NewLine);
	        sb.Append(string.Format(strLineFormat, "--------", "-------", "---------"));
	        sb.Append(Environment.NewLine);

	        System.Reflection.Assembly a = null;
	        foreach (System.Reflection.Assembly a_loopVariable in objAssemblies) {
		        a = a_loopVariable;
		        nvc = AssemblyAttribs(a);
		        // assemblies without versions are weird (dynamic?)
		        if (nvc["Version"] != "0.0.0.0") {
			        sb.Append(string.Format(strLineFormat, System.IO.Path.GetFileName(nvc["CodeBase"]), nvc["Version"], nvc["BuildDate"]));
			        sb.Append(Environment.NewLine);
		        }
	        }

	        return sb.ToString();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        private static System.Collections.Specialized.NameValueCollection AssemblyAttribs(System.Reflection.Assembly a)
        {
	        object[] attribs = null;
	        object attrib = null;
	        string strAttribName = null;
	        string strAttribValue = null;
	        System.Collections.Specialized.NameValueCollection nvc = new System.Collections.Specialized.NameValueCollection();

	        attribs = a.GetCustomAttributes(false);
	        foreach (object attrib_loopVariable in attribs) {
		        attrib = attrib_loopVariable;
		        strAttribName = attrib.GetType().ToString();
		        strAttribValue = "";
		        switch (strAttribName) {
			        case "System.Diagnostics.DebuggableAttribute":
				        strAttribName = "Debuggable";
				        strAttribValue = ((System.Diagnostics.DebuggableAttribute)attrib).IsJITTrackingEnabled.ToString();
				        break;
			        case "System.CLSCompliantAttribute":
				        strAttribName = "CLSCompliant";
				        strAttribValue = ((System.CLSCompliantAttribute)attrib).IsCompliant.ToString();
				        break;
			        case "System.Runtime.InteropServices.GuidAttribute":
				        strAttribName = "GUID";
				        strAttribValue = ((System.Runtime.InteropServices.GuidAttribute)attrib).Value.ToString();
				        break;
			        case "System.Reflection.AssemblyTrademarkAttribute":
				        strAttribName = "Trademark";
				        strAttribValue = ((System.Reflection.AssemblyTrademarkAttribute)attrib).Trademark.ToString();
				        break;
			        case "System.Reflection.AssemblyProductAttribute":
				        strAttribName = "Product";
				        strAttribValue = ((System.Reflection.AssemblyProductAttribute)attrib).Product.ToString();
				        break;
			        case "System.Reflection.AssemblyCopyrightAttribute":
				        strAttribName = "Copyright";
				        strAttribValue = ((System.Reflection.AssemblyCopyrightAttribute)attrib).Copyright.ToString();
				        break;
			        case "System.Reflection.AssemblyCompanyAttribute":
				        strAttribName = "Company";
				        strAttribValue = ((System.Reflection.AssemblyCompanyAttribute)attrib).Company.ToString();
				        break;
			        case "System.Reflection.AssemblyTitleAttribute":
				        strAttribName = "Title";
				        strAttribValue = ((System.Reflection.AssemblyTitleAttribute)attrib).Title.ToString();
				        break;
			        case "System.Reflection.AssemblyDescriptionAttribute":
				        strAttribName = "Description";
				        strAttribValue = ((System.Reflection.AssemblyDescriptionAttribute)attrib).Description.ToString();
				        break;
			        default:
				        break;
			        //Console.WriteLine(strAttribName)
		        }
		        if (!string.IsNullOrEmpty(strAttribValue)) {
			        if (string.IsNullOrEmpty(nvc[strAttribName])) {
				        nvc.Add(strAttribName, strAttribValue);
			        }
		        }
	        }

	        // add some extra values that are not in the AssemblyInfo, but nice to have
	        var _with2 = nvc;
	        try {
		        _with2.Add("CodeBase", a.CodeBase.Replace("file:///", ""));
	        } catch //(System.Exception ex) 
            {
	        }
	        try {
		        _with2.Add("BuildDate", AssemblyBuildDate(a).ToString());
	        } catch //(System.Exception ex) 
            {
	        }
	        try {
		        _with2.Add("Version", a.GetName().Version.ToString());
	        } catch //(System.Exception ex) 
            {
	        }
	        try {
		        _with2.Add("FullName", a.FullName);
	        } catch //(System.Exception ex) 
            {
	        }

	        // we must have certain assembly keys to proceed.
	        if (nvc["Product"] == null) {
		        nvc.Add("Product", "AssemblyProduct not specified in AssemblyInfo file");
	        }
	        if (nvc["Company"] == null) {
		        nvc.Add("Company", "AssemblyCompany not specified in AssemblyInfo file");
	        }

	        return nvc;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objAssembly"></param>
        /// <returns></returns>
        private static System.DateTime AssemblyFileTime(System.Reflection.Assembly objAssembly)
        {
	        try {
		        return System.IO.File.GetLastWriteTime(objAssembly.Location);
	        } 
            catch //(System.Exception ex) 
            {
		        return System.DateTime.MaxValue;
	        }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objAssembly"></param>
        /// <returns></returns>
        private static System.DateTime AssemblyBuildDate(System.Reflection.Assembly objAssembly)
        {
            return AssemblyBuildDate(objAssembly, false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objAssembly"></param>
        /// <param name="blnForceFileDate"></param>
        /// <returns></returns>
        private static System.DateTime AssemblyBuildDate(System.Reflection.Assembly objAssembly, bool blnForceFileDate)
        {
	        System.Version objVersion = objAssembly.GetName().Version;
	        System.DateTime dtBuild = default(System.DateTime);

	        if (blnForceFileDate) {
		        dtBuild = AssemblyFileTime(objAssembly);
	        } else {
		        dtBuild = Convert.ToDateTime("01/01/2000").AddDays(objVersion.Build).AddSeconds(objVersion.Revision * 2);
		        if (TimeZone.IsDaylightSavingTime(dtBuild, TimeZone.CurrentTimeZone.GetDaylightChanges(dtBuild.Year))) {
			        dtBuild = dtBuild.AddHours(1);
		        }
		        if (dtBuild > System.DateTime.Now | objVersion.Build < 730 | objVersion.Revision == 0) {
			        dtBuild = AssemblyFileTime(objAssembly);
		        }
	        }

	        return dtBuild;
        }
    }
}