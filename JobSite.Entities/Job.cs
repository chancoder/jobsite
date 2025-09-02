#region Using directives

using System;

#endregion

namespace JobSite.Entities
{	
	///<summary>
	/// An object representation of the 'tblJob' table. [No description found the database]	
	///</summary>
	/// <remarks>
	/// This file is generated once and will never be overwritten.
	/// </remarks>	
	[Serializable]
	[CLSCompliant(true)]
	public partial class Job : JobBase
	{		
		#region Constructors

		///<summary>
		/// Creates a new <see cref="Job"/> instance.
		///</summary>
		public Job():base(){}
        /// <summary>
        /// 
        /// </summary>
        private System.String jbCategoryDesc = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        private System.String jbCategoryAltDesc = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public System.String JobCategoryDesc
	    {
		    get
		    {
                return jbCategoryDesc;
		    }
			
		    set
		    {
                if (jbCategoryDesc == value)
				    return;

                jbCategoryDesc = value;			    
		    }
	    }
        /// <summary>
        /// 
        /// </summary>
        public System.String JobCategoryAltDesc
        {
            get
            {
                return jbCategoryAltDesc;
            }

            set
            {
                if (jbCategoryAltDesc == value)
                    return;

                jbCategoryAltDesc = value;
            }
        }
    		
		#endregion
	}
}
