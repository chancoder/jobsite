	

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
	/// An component type implementation of the 'tblJobCategory' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class JobCategoryService : JobSite.Services.JobCategoryServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the JobCategoryService class.
		/// </summary>
		public JobCategoryService() : base()
		{
		}
		#endregion Constructors
		
	}//End Class

} // end namespace
