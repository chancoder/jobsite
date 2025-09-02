#region Using directives

using System;

#endregion

namespace JobSite.Entities
{	
	///<summary>
	/// An object representation of the 'tblCatalog' table. [No description found the database]	
	///</summary>
	/// <remarks>
	/// This file is generated once and will never be overwritten.
	/// </remarks>	
	[Serializable]
	[CLSCompliant(true)]
	public partial class Catalog : CatalogBase
	{		
		#region Constructors

		///<summary>
		/// Creates a new <see cref="Catalog"/> instance.
		///</summary>
		public Catalog():base(){}	
		
		#endregion

        private int _jobNo = 0;

        /// <summary>
        /// 
        /// </summary>
        public int JobNo
        {
            get { return _jobNo; }
            set { _jobNo = value; }
        }
	}
}
