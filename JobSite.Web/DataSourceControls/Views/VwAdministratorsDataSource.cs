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
	/// Represents the DataRepository.VwAdministratorsProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[CLSCompliant(true)]
	[Designer(typeof(VwAdministratorsDataSourceDesigner))]
	public class VwAdministratorsDataSource : ReadOnlyDataSource<VwAdministrators>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsDataSource class.
		/// </summary>
		public VwAdministratorsDataSource() : base(new VwAdministratorsService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the VwAdministratorsDataSourceView used by the VwAdministratorsDataSource.
		/// </summary>
		protected VwAdministratorsDataSourceView VwAdministratorsView
		{
			get { return ( View as VwAdministratorsDataSourceView ); }
		}
		
		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the VwAdministratorsDataSourceView class that is to be
		/// used by the VwAdministratorsDataSource.
		/// </summary>
		/// <returns>An instance of the VwAdministratorsDataSourceView class.</returns>
		protected override BaseDataSourceView<VwAdministrators, Object> GetNewDataSourceView()
		{
			return new VwAdministratorsDataSourceView(this, DefaultViewName);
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
	/// Supports the VwAdministratorsDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class VwAdministratorsDataSourceView : ReadOnlyDataSourceView<VwAdministrators>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the VwAdministratorsDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public VwAdministratorsDataSourceView(VwAdministratorsDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal VwAdministratorsDataSource VwAdministratorsOwner
		{
			get { return Owner as VwAdministratorsDataSource; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal VwAdministratorsService VwAdministratorsProvider
		{
			get { return Provider as VwAdministratorsService; }
		}

		#endregion Properties
		
		#region Methods
		
		#endregion Methods
	}

	#region VwAdministratorsDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the VwAdministratorsDataSource class.
	/// </summary>
	public class VwAdministratorsDataSourceDesigner : ReadOnlyDataSourceDesigner<VwAdministrators>
	{
	}

	#endregion VwAdministratorsDataSourceDesigner

	#region VwAdministratorsFilter

	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsFilter : SqlFilter<VwAdministratorsColumn>
	{
	}

	#endregion VwAdministratorsFilter

	#region VwAdministratorsExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsExpressionBuilder : SqlExpressionBuilder<VwAdministratorsColumn>
	{
	}
	
	#endregion VwAdministratorsExpressionBuilder		
}

