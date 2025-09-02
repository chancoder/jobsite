#region Using Directives
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI;
using System.Web.UI.Design;

using JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;
using JobSite.Services;
#endregion

namespace JobSite.Web.Data
{
	/// <summary>
	/// Represents the DataRepository.ResourceProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(ResourceDataSourceDesigner))]
	public class ResourceDataSource : ProviderDataSource<Resource, ResourceKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceDataSource class.
		/// </summary>
		public ResourceDataSource() : base(new ResourceService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the ResourceDataSourceView used by the ResourceDataSource.
		/// </summary>
		protected ResourceDataSourceView ResourceView
		{
			get { return ( View as ResourceDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the ResourceDataSource control invokes to retrieve data.
		/// </summary>
		public ResourceSelectMethod SelectMethod
		{
			get
			{
				ResourceSelectMethod selectMethod = ResourceSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (ResourceSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the ResourceDataSourceView class that is to be
		/// used by the ResourceDataSource.
		/// </summary>
		/// <returns>An instance of the ResourceDataSourceView class.</returns>
		protected override BaseDataSourceView<Resource, ResourceKey> GetNewDataSourceView()
		{
			return new ResourceDataSourceView(this, DefaultViewName);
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
	/// Supports the ResourceDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class ResourceDataSourceView : ProviderDataSourceView<Resource, ResourceKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the ResourceDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public ResourceDataSourceView(ResourceDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal ResourceDataSource ResourceOwner
		{
			get { return Owner as ResourceDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal ResourceSelectMethod SelectMethod
		{
			get { return ResourceOwner.SelectMethod; }
			set { ResourceOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal ResourceService ResourceProvider
		{
			get { return Provider as ResourceService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<Resource> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<Resource> results = null;
			Resource item;
			count = 0;
			
			System.String _resourceName;
			System.String _resourceCulture;
			System.Int32 _resourceSiteId;

			switch ( SelectMethod )
			{
				case ResourceSelectMethod.Get:
					ResourceKey entityKey  = new ResourceKey();
					entityKey.Load(values);
					item = ResourceProvider.Get(entityKey);
					results = new TList<Resource>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case ResourceSelectMethod.GetAll:
                    results = ResourceProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case ResourceSelectMethod.GetPaged:
					results = ResourceProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case ResourceSelectMethod.Find:
					if ( FilterParameters != null )
						results = ResourceProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = ResourceProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case ResourceSelectMethod.GetByResourceNameResourceCultureResourceSiteId:
					_resourceName = ( values["ResourceName"] != null ) ? (System.String) EntityUtil.ChangeType(values["ResourceName"], typeof(System.String)) : string.Empty;
					_resourceCulture = ( values["ResourceCulture"] != null ) ? (System.String) EntityUtil.ChangeType(values["ResourceCulture"], typeof(System.String)) : string.Empty;
					_resourceSiteId = ( values["ResourceSiteId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["ResourceSiteId"], typeof(System.Int32)) : (int)0;
					item = ResourceProvider.GetByResourceNameResourceCultureResourceSiteId(_resourceName, _resourceCulture, _resourceSiteId);
					results = new TList<Resource>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				// IX
				// FK
				// M:M
				// Custom
				default:
					break;
			}

			if ( results != null && count < 1 )
			{
				count = results.Count;

				if ( !String.IsNullOrEmpty(CustomMethodRecordCountParamName) )
				{
					object objCustomCount = EntityUtil.ChangeType(customOutput[CustomMethodRecordCountParamName], typeof(Int32));
					
					if ( objCustomCount != null )
					{
						count = (int) objCustomCount;
					}
				}
			}
			
			return results;
		}
		
		/// <summary>
		/// Gets the values of any supplied parameters for internal caching.
		/// </summary>
		/// <param name="values">An IDictionary object of name/value pairs.</param>
		protected override void GetSelectParameters(IDictionary values)
		{
			if ( SelectMethod == ResourceSelectMethod.Get || SelectMethod == ResourceSelectMethod.GetByResourceNameResourceCultureResourceSiteId )
			{
				EntityId = GetEntityKey(values);
			}
		}

		/// <summary>
		/// Performs a DeepLoad operation for the current entity if it has
		/// not already been performed.
		/// </summary>
		internal override void DeepLoad()
		{
			if ( !IsDeepLoaded )
			{
				Resource entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					ResourceProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
					// set loaded flag
					IsDeepLoaded = true;
				}
			}
		}

		/// <summary>
		/// Performs a DeepLoad operation on the specified entity collection.
		/// </summary>
		/// <param name="entityList"></param>
		/// <param name="properties"></param>
		internal override void DeepLoad(TList<Resource> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			ResourceProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region ResourceDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the ResourceDataSource class.
	/// </summary>
	public class ResourceDataSourceDesigner : ProviderDataSourceDesigner<Resource, ResourceKey>
	{
		/// <summary>
		/// Initializes a new instance of the ResourceDataSourceDesigner class.
		/// </summary>
		public ResourceDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public ResourceSelectMethod SelectMethod
		{
			get { return ((ResourceDataSource) DataSource).SelectMethod; }
			set { SetPropertyValue("SelectMethod", value); }
		}

		/// <summary>Gets the designer action list collection for this designer.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.Design.DesignerActionListCollection"/>
		/// associated with this designer.</returns>
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection actions = new DesignerActionListCollection();
				actions.Add(new ResourceDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region ResourceDataSourceActionList

	/// <summary>
	/// Supports the ResourceDataSourceDesigner class.
	/// </summary>
	internal class ResourceDataSourceActionList : DesignerActionList
	{
		private ResourceDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the ResourceDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public ResourceDataSourceActionList(ResourceDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public ResourceSelectMethod SelectMethod
		{
			get { return _designer.SelectMethod; }
			set { _designer.SelectMethod = value; }
		}

		/// <summary>
		/// Returns the collection of <see cref="T:System.ComponentModel.Design.DesignerActionItem"/>
		/// objects contained in the list.
		/// </summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionItem"/>
		/// array that contains the items in this list.</returns>
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection items = new DesignerActionItemCollection();
			items.Add(new DesignerActionPropertyItem("SelectMethod", "Select Method", "Methods"));
			return items;
		}
	}

	#endregion ResourceDataSourceActionList
	
	#endregion ResourceDataSourceDesigner
	
	#region ResourceSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the ResourceDataSource.SelectMethod property.
	/// </summary>
	public enum ResourceSelectMethod
	{
		/// <summary>
		/// Represents the Get method.
		/// </summary>
		Get,
		/// <summary>
		/// Represents the GetAll method.
		/// </summary>
		GetAll,
		/// <summary>
		/// Represents the GetPaged method.
		/// </summary>
		GetPaged,
		/// <summary>
		/// Represents the Find method.
		/// </summary>
		Find,
		/// <summary>
		/// Represents the GetByResourceNameResourceCultureResourceSiteId method.
		/// </summary>
		GetByResourceNameResourceCultureResourceSiteId
	}
	
	#endregion ResourceSelectMethod

	#region ResourceFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceFilter : SqlFilter<ResourceColumn>
	{
	}
	
	#endregion ResourceFilter

	#region ResourceExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceExpressionBuilder : SqlExpressionBuilder<ResourceColumn>
	{
	}
	
	#endregion ResourceExpressionBuilder	

	#region ResourceProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;ResourceChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceProperty : ChildEntityProperty<ResourceChildEntityTypes>
	{
	}
	
	#endregion ResourceProperty
}

