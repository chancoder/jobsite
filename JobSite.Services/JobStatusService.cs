	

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
	/// <summary>
	/// An component type implementation of the 'tblJobStatus' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class JobStatusService : JobSite.Services.JobStatusServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the JobStatusService class.
		/// </summary>
		public JobStatusService() : base()
		{
		}
		#endregion Constructors
		
	}//End Class

} // end namespace
