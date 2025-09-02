
#region Using Directives
using System;
using System.ComponentModel;
using System.Collections;
using System.Xml.Serialization;
using System.Data;

using JobSite.Entities;
using JobSite.Entities.Validation;

using JobSite.Data;
using Microsoft.Practices.EnterpriseLibrary.Logging;

#endregion

namespace JobSite.Services
{		
	
	///<summary>
	/// An component type implementation of the 'vwJobsLIVE' table.
	///</summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class VwJobsLiveService : JobSite.Services.VwJobsLiveServiceBase
	{
		/// <summary>
		/// Initializes a new instance of the VwJobsLiveService class.
		/// </summary>
		public VwJobsLiveService() : base()
		{
		}
		
	}//End Class


} // end namespace
