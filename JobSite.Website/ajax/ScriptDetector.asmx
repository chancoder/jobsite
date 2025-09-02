<%@ WebService Language="C#" Class="ScriptDetector" %>

using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Web.Script.Services;

[WebService(Namespace="http://www.eteach.com/Ajax/ScriptDetector/")]
[WebServiceBinding(ConformsTo=WsiProfiles.BasicProfile1_1)]
[ScriptService()]
public class ScriptDetector: System.Web.Services.WebService
{   	    
	[WebMethod(EnableSession=true)]
	public bool Detected()
    {
        Session["ScriptDetected"] = true;
		return true;
    }
}