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
	/// Represents the DataRepository.VwUserRolesProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[CLSCompliant(true)]
	[Designer(typeof(VwUserRolesDataSourceDesigner))]
	public class VwUserRolesDataSource : ReadOnlyDataSource<VwUserRoles>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesDataSource class.
		/// </summary>
		public VwUserRolesDataSource() : base(new VwUserRolesService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the VwUserRolesDataSourceView used by the VwUserRolesDataSource.
		/// </summary>
		protected VwUserRolesDataSourceView VwUserRolesView
		{
			get { return ( View as VwUserRolesDataSourceView ); }
		}
		
		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the VwUserRolesDataSourceView class that is to be
		/// used by the VwUserRolesDataSource.
		/// </summary>
		/// <returns>An instance of the VwUserRolesDataSourceView class.</returns>
		protected override BaseDataSourceView<VwUserRoles, Object> GetNewDataSourceView()
		{
			return new VwUserRolesDataSourceView(this, DefaultViewName);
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
	/// Supports the VwUserRolesDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class VwUserRolesDataSourceView : ReadOnlyDataSourceView<VwUserRoles>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the VwUserRolesDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public VwUserRolesDataSourceView(VwUserRolesDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal VwUserRolesDataSource VwUserRolesOwner
		{
			get { return Owner as VwUserRolesDataSource; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal VwUserRolesService VwUserRolesProvider
		{
			get { return Provider as VwUserRolesService; }
		}

		#endregion Properties
		
		#region Methods
		
		#endregion Methods
	}

	#region VwUserRolesDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the VwUserRolesDataSource class.
	/// </summary>
	public class VwUserRolesDataSourceDesigner : ReadOnlyDataSourceDesigner<VwUserRoles>
	{
	}

	#endregion VwUserRolesDataSourceDesigner

	#region VwUserRolesFilter

	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesFilter : SqlFilter<VwUserRolesColumn>
	{
	}

	#endregion VwUserRolesFilter

	#region VwUserRolesExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesExpressionBuilder : SqlExpressionBuilder<VwUserRolesColumn>
	{
	}
	
	#endregion VwUserRolesExpressionBuilder		
}

