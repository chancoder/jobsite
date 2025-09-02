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
	/// Represents the DataRepository.VwJobsToBeLiveProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[CLSCompliant(true)]
	[Designer(typeof(VwJobsToBeLiveDataSourceDesigner))]
	public class VwJobsToBeLiveDataSource : ReadOnlyDataSource<VwJobsToBeLive>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveDataSource class.
		/// </summary>
		public VwJobsToBeLiveDataSource() : base(new VwJobsToBeLiveService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the VwJobsToBeLiveDataSourceView used by the VwJobsToBeLiveDataSource.
		/// </summary>
		protected VwJobsToBeLiveDataSourceView VwJobsToBeLiveView
		{
			get { return ( View as VwJobsToBeLiveDataSourceView ); }
		}
		
		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the VwJobsToBeLiveDataSourceView class that is to be
		/// used by the VwJobsToBeLiveDataSource.
		/// </summary>
		/// <returns>An instance of the VwJobsToBeLiveDataSourceView class.</returns>
		protected override BaseDataSourceView<VwJobsToBeLive, Object> GetNewDataSourceView()
		{
			return new VwJobsToBeLiveDataSourceView(this, DefaultViewName);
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
	/// Supports the VwJobsToBeLiveDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class VwJobsToBeLiveDataSourceView : ReadOnlyDataSourceView<VwJobsToBeLive>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the VwJobsToBeLiveDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public VwJobsToBeLiveDataSourceView(VwJobsToBeLiveDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal VwJobsToBeLiveDataSource VwJobsToBeLiveOwner
		{
			get { return Owner as VwJobsToBeLiveDataSource; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal VwJobsToBeLiveService VwJobsToBeLiveProvider
		{
			get { return Provider as VwJobsToBeLiveService; }
		}

		#endregion Properties
		
		#region Methods
		
		#endregion Methods
	}

	#region VwJobsToBeLiveDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the VwJobsToBeLiveDataSource class.
	/// </summary>
	public class VwJobsToBeLiveDataSourceDesigner : ReadOnlyDataSourceDesigner<VwJobsToBeLive>
	{
	}

	#endregion VwJobsToBeLiveDataSourceDesigner

	#region VwJobsToBeLiveFilter

	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveFilter : SqlFilter<VwJobsToBeLiveColumn>
	{
	}

	#endregion VwJobsToBeLiveFilter

	#region VwJobsToBeLiveExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveExpressionBuilder : SqlExpressionBuilder<VwJobsToBeLiveColumn>
	{
	}
	
	#endregion VwJobsToBeLiveExpressionBuilder		
}

