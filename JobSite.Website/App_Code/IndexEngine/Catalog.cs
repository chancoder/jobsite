using System;
using System.Xml.Serialization;
using System.Collections.Specialized;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections;
using System.Collections.Generic;

//
// http://www.dotnetbips.com/displayarticle.aspx?id=43f
// http://www.microbion.co.uk/developers/csharp/dirlist.htm

// Stripping HTML
// http://www.4guysfromrolla.com/webtech/042501-1.shtml

// Opening a file from ASP.NET
// http://aspnet.4guysfromrolla.com/articles/051802-1.aspx

// Practical parsing in Regular Expressions
// http://weblogs.asp.net/rosherove/articles/6946.aspx
namespace JobSite.IndexEngine
{
    /// <summary>Catalog of words and pages</summary>
    public class Catalog
    {
        /// <summary>Internal datastore of Words referencing Files</summary>
        private System.Collections.Hashtable index;	//TODO: implement collection with faster searching
        //private List<JobSite.Entities.Catalog> index;

        public int Length
        {
            get { return index.Count; }
        }
        /// <summary>Constructor</summary>
        public Catalog()
        {
            index = new System.Collections.Hashtable();            
        }
        /// <summary>Add a new Word/File pair to the Catalog</summary>
        public bool Add(string word, int  job)
        {
            // ### Make sure the Word object is in the index ONCE only
            if (index.ContainsKey(word))
            {
                Word theword = (Word)index[word];	// add this file reference to the Word
                theword.AddCount();
            }
            else
            {
                Word theword = new Word(word, job);	// create a new Word object
                index.Add(word, theword);
            }
            return true;
        }
        /// <summary>Returns all the Files which contain the searchWord</summary>
        /// <returns>Hashtable </returns>
        public Hashtable Search(string searchWord)
        {
            // apply the same 'trim' as when we're building the catalog
            searchWord = searchWord.Trim('?', '\"', ',', '\'', ';', ':', '.', '(', ')').ToLower();
            Hashtable retval = null;
            if (index.ContainsKey(searchWord))
            { // does all the work !!!
                Word thematch = (Word)index[searchWord];
                //retval = thematch.InFiles(); // return the collection of File objects
            }
            return retval;
        }
        /// <summary>Debug string</summary>
        public override string ToString()
        {
            string wordlist = "";
            //foreach (object w in index.Keys) temp += ((Word)w).ToString();	// output ALL words, will take a long time
            return "\nCATALOG :: " + index.Values.Count.ToString() + " words.\n" + wordlist;
        }

        public JobSite.Entities.TList<JobSite.Entities.Catalog> GetDBCatalogItems(int jobNo)
        {
            JobSite.Entities.TList<JobSite.Entities.Catalog> catalogList = new JobSite.Entities.TList<JobSite.Entities.Catalog>();
            JobSite.Entities.Catalog catItem;
            Word[] wordCollection = new Word[index.Count];

            index.Values.CopyTo(wordCollection, 0);

            foreach (Word wrd in wordCollection)
            {
                catItem = new JobSite.Entities.Catalog();
                catItem.JobNo = jobNo;
                catItem.Keyword = wrd.Text;
                catItem.Rank = wrd.TotalOccur;
                catalogList.Add(catItem);
            }
            return catalogList;
        }
    }

    /// <summary>Instance of a word</summary>
    public class Word
    {
        /// <summary>The cataloged word</summary>
        public string Text;
        public int TotalOccur;
        public int JobNo;
        /// <summary>Constructor with first file reference</summary>
        public Word(string text, int job)
        {
            Text = text;
            TotalOccur = 1;
            JobNo = job;
        }
        /// <summary>Add a file referencing this word</summary>
        public void AddCount()
        {
            TotalOccur = TotalOccur + 1;
        }

        /// <summary>Debug string</summary>
        public override string ToString()
        {
            return "\tWORD :: " + Text + "\n\t\t" + JobNo + "\n\t\t" + TotalOccur + "\n";
        }
    }  

} // 