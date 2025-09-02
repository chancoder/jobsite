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
	/// Represents the DataRepository.VwJobsLiveProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[CLSCompliant(true)]
	[Designer(typeof(VwJobsLiveDataSourceDesigner))]
	public class VwJobsLiveDataSource : ReadOnlyDataSource<VwJobsLive>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveDataSource class.
		/// </summary>
		public VwJobsLiveDataSource() : base(new VwJobsLiveService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the VwJobsLiveDataSourceView used by the VwJobsLiveDataSource.
		/// </summary>
		protected VwJobsLiveDataSourceView VwJobsLiveView
		{
			get { return ( View as VwJobsLiveDataSourceView ); }
		}
		
		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the VwJobsLiveDataSourceView class that is to be
		/// used by the VwJobsLiveDataSource.
		/// </summary>
		/// <returns>An instance of the VwJobsLiveDataSourceView class.</returns>
		protected override BaseDataSourceView<VwJobsLive, Object> GetNewDataSourceView()
		{
			return new VwJobsLiveDataSourceView(this, DefaultViewName);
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
	/// Supports the VwJobsLiveDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class VwJobsLiveDataSourceView : ReadOnlyDataSourceView<VwJobsLive>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the VwJobsLiveDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public VwJobsLiveDataSourceView(VwJobsLiveDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal VwJobsLiveDataSource VwJobsLiveOwner
		{
			get { return Owner as VwJobsLiveDataSource; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal VwJobsLiveService VwJobsLiveProvider
		{
			get { return Provider as VwJobsLiveService; }
		}

		#endregion Properties
		
		#region Methods
		
		#endregion Methods
	}

	#region VwJobsLiveDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the VwJobsLiveDataSource class.
	/// </summary>
	public class VwJobsLiveDataSourceDesigner : ReadOnlyDataSourceDesigner<VwJobsLive>
	{
	}

	#endregion VwJobsLiveDataSourceDesigner

	#region VwJobsLiveFilter

	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveFilter : SqlFilter<VwJobsLiveColumn>
	{
	}

	#endregion VwJobsLiveFilter

	#region VwJobsLiveExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveExpressionBuilder : SqlExpressionBuilder<VwJobsLiveColumn>
	{
	}
	
	#endregion VwJobsLiveExpressionBuilder		
}

