#region Using Directives
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;
using JobSite.Services;
#endregion

namespace JobSite.Web.Data
{
	/// <summary>
	/// Represents the DataRepository.VwJobsAdminProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[CLSCompliant(true)]
	[Designer(typeof(VwJobsAdminDataSourceDesigner))]
	public class VwJobsAdminDataSource : ReadOnlyDataSource<VwJobsAdmin>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminDataSource class.
		/// </summary>
		public VwJobsAdminDataSource() : base(new VwJobsAdminService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the VwJobsAdminDataSourceView used by the VwJobsAdminDataSource.
		/// </summary>
		protected VwJobsAdminDataSourceView VwJobsAdminView
		{
			get { return ( View as VwJobsAdminDataSourceView ); }
		}
		
		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the VwJobsAdminDataSourceView class that is to be
		/// used by the VwJobsAdminDataSource.
		/// </summary>
		/// <returns>An instance of the VwJobsAdminDataSourceView class.</returns>
		protected override BaseDataSourceView<VwJobsAdmin, Object> GetNewDataSourceView()
		{
			return new VwJobsAdminDataSourceView(this, DefaultViewName);
		}
		
		/// <summary>
        /// Creates a cache hashing key based on the startIndex, pageSize and the SelectMethod being used.
        /// </summary>
        /// <param name="startIndex">The current start row index.</param>
        /// <param name="pageSize">The current page size.</param>
        /// <returns>A string that can be used as a key for caching purposes.</returns>
		protected override string CacheHashKey(int startIndex, int pageSize)
        {
			return String.Format("{0}:{1}:{2}", SelectMethod, startIndex, pageSize);
        }
		
		#endregion Methods
	}
	
	/// <summary>
	/// Supports the VwJobsAdminDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class VwJobsAdminDataSourceView : ReadOnlyDataSourceView<VwJobsAdmin>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the VwJobsAdminDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public VwJobsAdminDataSourceView(VwJobsAdminDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal VwJobsAdminDataSource VwJobsAdminOwner
		{
			get { return Owner as VwJobsAdminDataSource; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal VwJobsAdminService VwJobsAdminProvider
		{
			get { return Provider as VwJobsAdminService; }
		}

		#endregion Properties
		
		#region Methods
		
		#endregion Methods
	}

	#region VwJobsAdminDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the VwJobsAdminDataSource class.
	/// </summary>
	public class VwJobsAdminDataSourceDesigner : ReadOnlyDataSourceDesigner<VwJobsAdmin>
	{
	}

	#endregion VwJobsAdminDataSourceDesigner

	#region VwJobsAdminFilter

	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminFilter : SqlFilter<VwJobsAdminColumn>
	{
	}

	#endregion VwJobsAdminFilter

	#region VwJobsAdminExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminExpressionBuilder : SqlExpressionBuilder<VwJobsAdminColumn>
	{
	}
	
	#endregion VwJobsAdminExpressionBuilder		
}

