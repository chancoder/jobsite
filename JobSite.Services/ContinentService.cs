	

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
	/// An component type implementation of the 'tblContinent' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class ContinentService : JobSite.Services.ContinentServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the ContinentService class.
		/// </summary>
		public ContinentService() : base()
		{
		}
		#endregion Constructors
		
	}//End Class

} // end namespace
