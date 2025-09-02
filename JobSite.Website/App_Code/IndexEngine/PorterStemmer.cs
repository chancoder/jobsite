using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace JobSite.IndexEngine
{
    public class PorterStemmer
    {

        public String stem(String str)
        {
            // check for zero length
            if (str.Length > 0)
            {
                // all characters must be letters
                char[] c = str.ToCharArray();
                for (int i = 0; i < c.Length; i++)
                {
                    if (!Char.IsLetter(c[i]))
                        return "Invalid term";
                }
            }
            else
            {
                return "No term entered";
            }
            str = step1a(str);
            str = step1b(str);
            str = step1c(str);
            str = step2(str);
            str = step3(str);
            str = step4(str);
            str = step5a(str);
            str = step5b(str);
            return str;
        } // end stem

        protected String step1a(String str)
        {
            // SSES -> SS
            if (str.EndsWith("sses"))
            {
                return str.Substring(0, str.Length - 2);
                // IES -> I
            }
            else if (str.EndsWith("ies"))
            {
                return str.Substring(0, str.Length - 2);
                // SS -> S
            }
            else if (str.EndsWith("ss"))
            {
                return str;
                // S ->
            }
            else if (str.EndsWith("s"))
            {
                return str.Substring(0, str.Length - 1);
            }
            else
            {
                return str;
            }
        } // end step1a

        protected String step1b(String str)
        {
            // (m > 0) EED -> EE
            if (str.EndsWith("eed"))
            {
                if (stringMeasure(str.Substring(0, str.Length - 3)) > 0)
                    return str.Substring(0, str.Length - 1);
                else
                    return str;
                // (*v*) ED ->
            }
            else if ((str.EndsWith("ed")) &&
                       (containsVowel(str.Substring(0, str.Length - 2))))
            {
                return step1b2(str.Substring(0, str.Length - 2));
                // (*v*) ING ->
            }
            else if ((str.EndsWith("ing")) &&
                     (containsVowel(str.Substring(0, str.Length - 3))))
            {
                return step1b2(str.Substring(0, str.Length - 3));
            } // end if
            return str;
        } // end step1b

        protected String step1b2(String str)
        {
            // AT -> ATE
            if (str.EndsWith("at") ||
                str.EndsWith("bl") ||
                str.EndsWith("iz"))
            {
                return str + "e";
            }
            else if ((EndsWithDoubleConsonent(str)) &&
                       (!(str.EndsWith("l") || str.EndsWith("s") || str.EndsWith("z"))))
            {
                return str.Substring(0, str.Length - 1);
            }
            else if ((stringMeasure(str) == 1) &&
                     (EndsWithCVC(str)))
            {
                return str + "e";
            }
            else
            {
                return str;
            }
        } // end step1b2

        protected String step1c(String str)
        {
            // (*v*) Y -> I
            if (str.EndsWith("y"))
            {
                if (containsVowel(str.Substring(0, str.Length - 1)))
                    return str.Substring(0, str.Length - 1) + "i";
            } // end if
            return str;
        } // end step1c

        protected String step2(String str)
        {
            // (m > 0) ATIONAL -> ATE
            if ((str.EndsWith("ational")) &&
                (stringMeasure(str.Substring(0, str.Length - 5)) > 0))
            {
                return str.Substring(0, str.Length - 5) + "e";
                // (m > 0) TIONAL -> TION
            }
            else if ((str.EndsWith("tional")) &&
                (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) ENCI -> ENCE
            }
            else if ((str.EndsWith("enci")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) ANCI -> ANCE
            }
            else if ((str.EndsWith("anci")) &&
              (stringMeasure(str.Substring(0, str.Length - 1)) > 0))
            {
                return str.Substring(0, str.Length - 1) + "e";
                // (m > 0) IZER -> IZE
            }
            else if ((str.EndsWith("izer")) &&
              (stringMeasure(str.Substring(0, str.Length - 1)) > 0))
            {
                return str.Substring(0, str.Length - 1);
                // (m > 0) ABLI -> ABLE
            }
            else if ((str.EndsWith("abli")) &&
              (stringMeasure(str.Substring(0, str.Length - 1)) > 0))
            {
                return str.Substring(0, str.Length - 1) + "e";
                // (m > 0) ENTLI -> ENT
            }
            else if ((str.EndsWith("alli")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) ELI -> E
            }
            else if ((str.EndsWith("entli")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) OUSLI -> OUS
            }
            else if ((str.EndsWith("eli")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) IZATION -> IZE
            }
            else if ((str.EndsWith("ousli")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) IZATION -> IZE
            }
            else if ((str.EndsWith("ization")) &&
              (stringMeasure(str.Substring(0, str.Length - 5)) > 0))
            {
                return str.Substring(0, str.Length - 5) + "e";
                // (m > 0) ATION -> ATE
            }
            else if ((str.EndsWith("ation")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3) + "e";
                // (m > 0) ATOR -> ATE
            }
            else if ((str.EndsWith("ator")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2) + "e";
                // (m > 0) ALISM -> AL
            }
            else if ((str.EndsWith("alism")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) IVENESS -> IVE
            }
            else if ((str.EndsWith("iveness")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 0))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 0) FULNESS -> FUL
            }
            else if ((str.EndsWith("fulness")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 0))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 0) OUSNESS -> OUS
            }
            else if ((str.EndsWith("ousness")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 0))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 0) ALITII -> AL
            }
            else if ((str.EndsWith("aliti")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) IVITI -> IVE
            }
            else if ((str.EndsWith("iviti")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3) + "e";
                // (m > 0) BILITI -> BLE
            }
            else if ((str.EndsWith("biliti")) &&
              (stringMeasure(str.Substring(0, str.Length - 5)) > 0))
            {
                return str.Substring(0, str.Length - 5) + "le";
            } // end if
            return str;
        } // end step2


        protected String step3(String str)
        {
            // (m > 0) ICATE -> IC
            if ((str.EndsWith("icate")) &&
                (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) ATIVE ->
            }
            else if ((str.EndsWith("ative")) &&
                (stringMeasure(str.Substring(0, str.Length - 5)) > 0))
            {
                return str.Substring(0, str.Length - 5);
                // (m > 0) ALIZE -> AL
            }
            else if ((str.EndsWith("alize")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) ICITI -> IC
            }
            else if ((str.EndsWith("iciti")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) ICAL -> IC
            }
            else if ((str.EndsWith("ical")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 0))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 0) FUL ->
            }
            else if ((str.EndsWith("ful")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 0))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 0) NESS ->
            }
            else if ((str.EndsWith("ness")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 0))
            {
                return str.Substring(0, str.Length - 4);
            } // end if
            return str;
        } // end step3


        protected String step4(String str)
        {
            if ((str.EndsWith("al")) &&
                (stringMeasure(str.Substring(0, str.Length - 2)) > 1))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 1) ANCE ->
            }
            else if ((str.EndsWith("ance")) &&
                (stringMeasure(str.Substring(0, str.Length - 4)) > 1))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 1) ENCE ->
            }
            else if ((str.EndsWith("ence")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 1))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 1) ER ->
            }
            else if ((str.EndsWith("er")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 1))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 1) IC ->
            }
            else if ((str.EndsWith("ic")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 1))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 1) ABLE ->
            }
            else if ((str.EndsWith("able")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 1))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 1) IBLE ->
            }
            else if ((str.EndsWith("ible")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 1))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 1) ANT ->
            }
            else if ((str.EndsWith("ant")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) EMENT ->
            }
            else if ((str.EndsWith("ement")) &&
              (stringMeasure(str.Substring(0, str.Length - 5)) > 1))
            {
                return str.Substring(0, str.Length - 5);
                // (m > 1) MENT ->
            }
            else if ((str.EndsWith("ment")) &&
              (stringMeasure(str.Substring(0, str.Length - 4)) > 1))
            {
                return str.Substring(0, str.Length - 4);
                // (m > 1) ENT ->
            }
            else if ((str.EndsWith("ent")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) and (*S or *T) ION ->
            }
            else if ((str.EndsWith("sion") || str.EndsWith("tion")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) OU ->
            }
            else if ((str.EndsWith("ou")) &&
              (stringMeasure(str.Substring(0, str.Length - 2)) > 1))
            {
                return str.Substring(0, str.Length - 2);
                // (m > 1) ISM ->
            }
            else if ((str.EndsWith("ism")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) ATE ->
            }
            else if ((str.EndsWith("ate")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) ITI ->
            }
            else if ((str.EndsWith("iti")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) OUS ->
            }
            else if ((str.EndsWith("ous")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) IVE ->
            }
            else if ((str.EndsWith("ive")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
                // (m > 1) IZE ->
            }
            else if ((str.EndsWith("ize")) &&
              (stringMeasure(str.Substring(0, str.Length - 3)) > 1))
            {
                return str.Substring(0, str.Length - 3);
            } // end if
            return str;
        } // end step4


        protected String step5a(String str)
        {
            // (m > 1) E ->
            if ((stringMeasure(str.Substring(0, str.Length - 1)) > 1) &&
                str.EndsWith("e"))
                return str.Substring(0, str.Length - 1);
            // (m = 1 and not *0) E ->
            else if ((stringMeasure(str.Substring(0, str.Length - 1)) == 1) &&
                     (!EndsWithCVC(str.Substring(0, str.Length - 1))) &&
                     (str.EndsWith("e")))
                return str.Substring(0, str.Length - 1);
            else
                return str;
        } // end step5a


        protected String step5b(String str)
        {
            // (m > 1 and *d and *L) ->
            if (str.EndsWith("l") &&
                EndsWithDoubleConsonent(str) &&
                (stringMeasure(str.Substring(0, str.Length - 1)) > 1))
            {
                return str.Substring(0, str.Length - 1);
            }
            else
            {
                return str;
            }
        } // end step5b


        /*
           -------------------------------------------------------
           The following are functions to help compute steps 1 - 5
           -------------------------------------------------------
        */

        // does string end with 's'?
        protected bool EndsWithS(String str)
        {
            return str.EndsWith("s");
        } // end function

        // does string contain a vowel?
        protected bool containsVowel(String str)
        {
            char[] strchars = str.ToCharArray();
            for (int i = 0; i < strchars.Length; i++)
            {
                if (isVowel(strchars[i]))
                    return true;
            }
            // no aeiou but there is y
            if (str.IndexOf('y') > -1)
                return true;
            else
                return false;
        } // end function

        // is char a vowel?
        public bool isVowel(char c)
        {
            if ((c == 'a') ||
                (c == 'e') ||
                (c == 'i') ||
                (c == 'o') ||
                (c == 'u'))
                return true;
            else
                return false;
        } // end function

        // does string end with a double consonent?
        protected bool EndsWithDoubleConsonent(String str)
        {
            char c = str[str.Length - 1];
            if (c == str[str.Length - 2])
                if (!containsVowel(str.Substring(str.Length - 2)))
                {
                    return true;
                }
            return false;
        } // end function

        // returns a CVC measure for the string
        protected int stringMeasure(String str)
        {
            int count = 0;
            bool vowelSeen = false;
            char[] strchars = str.ToCharArray();

            for (int i = 0; i < strchars.Length; i++)
            {
                if (isVowel(strchars[i]))
                {
                    vowelSeen = true;
                }
                else if (vowelSeen)
                {
                    count++;
                    vowelSeen = false;
                }
            } // end for
            return count;
        } // end function

        // does stem end with CVC?
        protected bool EndsWithCVC(String str)
        {
            char c, v, c2 = ' ';
            if (str.Length >= 3)
            {
                c = str[str.Length - 1];
                v = str[str.Length - 2];
                c2 = str[str.Length - 3];
            }
            else
            {
                return false;
            }

            if ((c == 'w') || (c == 'x') || (c == 'y'))
            {
                return false;
            }
            else if (isVowel(c))
            {
                return false;
            }
            else if (!isVowel(v))
            {
                return false;
            }
            else if (isVowel(c2))
            {
                return false;
            }
            else
            {
                return true;
            }
        } // end function
    } // end class
}