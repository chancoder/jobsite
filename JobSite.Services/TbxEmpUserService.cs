	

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
	/// An component type implementation of the 'tbxEmpUser' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class TbxEmpUserService : JobSite.Services.TbxEmpUserServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the TbxEmpUserService class.
		/// </summary>
		public TbxEmpUserService() : base()
		{
		}
		#endregion Constructors
		
	}//End Class

} // end namespace
