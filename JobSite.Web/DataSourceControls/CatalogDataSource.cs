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
	/// Represents the DataRepository.CatalogProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(CatalogDataSourceDesigner))]
	public class CatalogDataSource : ProviderDataSource<Catalog, CatalogKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogDataSource class.
		/// </summary>
		public CatalogDataSource() : base(new CatalogService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the CatalogDataSourceView used by the CatalogDataSource.
		/// </summary>
		protected CatalogDataSourceView CatalogView
		{
			get { return ( View as CatalogDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the CatalogDataSource control invokes to retrieve data.
		/// </summary>
		public CatalogSelectMethod SelectMethod
		{
			get
			{
				CatalogSelectMethod selectMethod = CatalogSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (CatalogSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the CatalogDataSourceView class that is to be
		/// used by the CatalogDataSource.
		/// </summary>
		/// <returns>An instance of the CatalogDataSourceView class.</returns>
		protected override BaseDataSourceView<Catalog, CatalogKey> GetNewDataSourceView()
		{
			return new CatalogDataSourceView(this, DefaultViewName);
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
	/// Supports the CatalogDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class CatalogDataSourceView : ProviderDataSourceView<Catalog, CatalogKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the CatalogDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public CatalogDataSourceView(CatalogDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal CatalogDataSource CatalogOwner
		{
			get { return Owner as CatalogDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal CatalogSelectMethod SelectMethod
		{
			get { return CatalogOwner.SelectMethod; }
			set { CatalogOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal CatalogService CatalogProvider
		{
			get { return Provider as CatalogService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<Catalog> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<Catalog> results = null;
			Catalog item;
			count = 0;
			
			System.String _keyword;
			System.Int32 _jobCollectiveId;

			switch ( SelectMethod )
			{
				case CatalogSelectMethod.Get:
					CatalogKey entityKey  = new CatalogKey();
					entityKey.Load(values);
					item = CatalogProvider.Get(entityKey);
					results = new TList<Catalog>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case CatalogSelectMethod.GetAll:
                    results = CatalogProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case CatalogSelectMethod.GetPaged:
					results = CatalogProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case CatalogSelectMethod.Find:
					if ( FilterParameters != null )
						results = CatalogProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = CatalogProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case CatalogSelectMethod.GetByKeywordJobCollectiveId:
					_keyword = ( values["Keyword"] != null ) ? (System.String) EntityUtil.ChangeType(values["Keyword"], typeof(System.String)) : string.Empty;
					_jobCollectiveId = ( values["JobCollectiveId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobCollectiveId"], typeof(System.Int32)) : (int)0;
					item = CatalogProvider.GetByKeywordJobCollectiveId(_keyword, _jobCollectiveId);
					results = new TList<Catalog>();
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
			if ( SelectMethod == CatalogSelectMethod.Get || SelectMethod == CatalogSelectMethod.GetByKeywordJobCollectiveId )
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
				Catalog entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					CatalogProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<Catalog> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			CatalogProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region CatalogDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the CatalogDataSource class.
	/// </summary>
	public class CatalogDataSourceDesigner : ProviderDataSourceDesigner<Catalog, CatalogKey>
	{
		/// <summary>
		/// Initializes a new instance of the CatalogDataSourceDesigner class.
		/// </summary>
		public CatalogDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public CatalogSelectMethod SelectMethod
		{
			get { return ((CatalogDataSource) DataSource).SelectMethod; }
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
				actions.Add(new CatalogDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region CatalogDataSourceActionList

	/// <summary>
	/// Supports the CatalogDataSourceDesigner class.
	/// </summary>
	internal class CatalogDataSourceActionList : DesignerActionList
	{
		private CatalogDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the CatalogDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public CatalogDataSourceActionList(CatalogDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public CatalogSelectMethod SelectMethod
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

	#endregion CatalogDataSourceActionList
	
	#endregion CatalogDataSourceDesigner
	
	#region CatalogSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the CatalogDataSource.SelectMethod property.
	/// </summary>
	public enum CatalogSelectMethod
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
		/// Represents the GetByKeywordJobCollectiveId method.
		/// </summary>
		GetByKeywordJobCollectiveId
	}
	
	#endregion CatalogSelectMethod

	#region CatalogFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogFilter : SqlFilter<CatalogColumn>
	{
	}
	
	#endregion CatalogFilter

	#region CatalogExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogExpressionBuilder : SqlExpressionBuilder<CatalogColumn>
	{
	}
	
	#endregion CatalogExpressionBuilder	

	#region CatalogProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;CatalogChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogProperty : ChildEntityProperty<CatalogChildEntityTypes>
	{
	}
	
	#endregion CatalogProperty
}

