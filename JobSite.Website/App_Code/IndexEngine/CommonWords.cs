using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Collections.Generic;

namespace JobSite.IndexEngine
{
    /// <summary>
    /// Summary description for CommonWords
    /// </summary>
    public class CommonWords
    {
        private static List<string> CommonWordList = new List<string>();
    /*
        {"and","the","did", "for", "what", "which", "why", "how", "who", "we","you", "your","yourself", "yourselves", 
     "she", "they", "this","them", "there", "their","theirs", "themselves", "our", "ourselves", "can", "with", 
     "within", "out", "but", "div", "have", "from","very", "will", "would", "could", "is", "are", "were","view", 
     "vary", "usually", "use", "too", "into", "not", "more", "all", "about", "above", "after", "before", "atop", 
     "behind", "below", "like", "unlike", "to", "on", "of", "in", "up", "down", "via", "as", "that", "lieu", "so",
     "yes", "no", "true", "false","it", "if", "by", "do", "dont", "don't", "does", "doesnt", "doesn't", "go", "or",
     "be", "been", "an", "at", "am", "pm", "us", "uk", "albeit", "thus", "therefore", "unless", "despite", "big",
     "late", "high", "st", "rd", "th", "mr", "mr.", "mrs.", "miss", "miss."};
        */
        public static bool IsCommonWord(string wrd)
        {
            string[] wordList = null;
            if (System.Configuration.ConfigurationManager.AppSettings["CommonWordsList"] != null)
            {
                string temp = System.Configuration.ConfigurationManager.AppSettings.Get("CommonWordsList");
                if (!string.IsNullOrEmpty(temp))
                {
                    wordList = temp.Split(',');
                    CommonWordList = new List<string>(wordList);
                }
            }
            return CommonWordList.Contains(wrd);
        }        
    }
}