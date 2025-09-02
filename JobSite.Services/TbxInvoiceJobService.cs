	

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
	/// An component type implementation of the 'tbxInvoiceJob' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class TbxInvoiceJobService : JobSite.Services.TbxInvoiceJobServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobService class.
		/// </summary>
		public TbxInvoiceJobService() : base()
		{
		}
		#endregion Constructors
		
	}//End Class

} // end namespace
