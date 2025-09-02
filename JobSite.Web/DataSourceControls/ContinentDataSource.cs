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
	/// Represents the DataRepository.ContinentProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(ContinentDataSourceDesigner))]
	public class ContinentDataSource : ProviderDataSource<Continent, ContinentKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentDataSource class.
		/// </summary>
		public ContinentDataSource() : base(new ContinentService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the ContinentDataSourceView used by the ContinentDataSource.
		/// </summary>
		protected ContinentDataSourceView ContinentView
		{
			get { return ( View as ContinentDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the ContinentDataSource control invokes to retrieve data.
		/// </summary>
		public ContinentSelectMethod SelectMethod
		{
			get
			{
				ContinentSelectMethod selectMethod = ContinentSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (ContinentSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the ContinentDataSourceView class that is to be
		/// used by the ContinentDataSource.
		/// </summary>
		/// <returns>An instance of the ContinentDataSourceView class.</returns>
		protected override BaseDataSourceView<Continent, ContinentKey> GetNewDataSourceView()
		{
			return new ContinentDataSourceView(this, DefaultViewName);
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
	/// Supports the ContinentDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class ContinentDataSourceView : ProviderDataSourceView<Continent, ContinentKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the ContinentDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public ContinentDataSourceView(ContinentDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal ContinentDataSource ContinentOwner
		{
			get { return Owner as ContinentDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal ContinentSelectMethod SelectMethod
		{
			get { return ContinentOwner.SelectMethod; }
			set { ContinentOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal ContinentService ContinentProvider
		{
			get { return Provider as ContinentService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<Continent> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<Continent> results = null;
			Continent item;
			count = 0;
			
			System.Int32 _continentId;

			switch ( SelectMethod )
			{
				case ContinentSelectMethod.Get:
					ContinentKey entityKey  = new ContinentKey();
					entityKey.Load(values);
					item = ContinentProvider.Get(entityKey);
					results = new TList<Continent>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case ContinentSelectMethod.GetAll:
                    results = ContinentProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case ContinentSelectMethod.GetPaged:
					results = ContinentProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case ContinentSelectMethod.Find:
					if ( FilterParameters != null )
						results = ContinentProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = ContinentProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case ContinentSelectMethod.GetByContinentId:
					_continentId = ( values["ContinentId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["ContinentId"], typeof(System.Int32)) : (int)0;
					item = ContinentProvider.GetByContinentId(_continentId);
					results = new TList<Continent>();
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
			if ( SelectMethod == ContinentSelectMethod.Get || SelectMethod == ContinentSelectMethod.GetByContinentId )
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
				Continent entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					ContinentProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<Continent> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			ContinentProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region ContinentDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the ContinentDataSource class.
	/// </summary>
	public class ContinentDataSourceDesigner : ProviderDataSourceDesigner<Continent, ContinentKey>
	{
		/// <summary>
		/// Initializes a new instance of the ContinentDataSourceDesigner class.
		/// </summary>
		public ContinentDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public ContinentSelectMethod SelectMethod
		{
			get { return ((ContinentDataSource) DataSource).SelectMethod; }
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
				actions.Add(new ContinentDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region ContinentDataSourceActionList

	/// <summary>
	/// Supports the ContinentDataSourceDesigner class.
	/// </summary>
	internal class ContinentDataSourceActionList : DesignerActionList
	{
		private ContinentDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the ContinentDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public ContinentDataSourceActionList(ContinentDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public ContinentSelectMethod SelectMethod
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

	#endregion ContinentDataSourceActionList
	
	#endregion ContinentDataSourceDesigner
	
	#region ContinentSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the ContinentDataSource.SelectMethod property.
	/// </summary>
	public enum ContinentSelectMethod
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
		/// Represents the GetByContinentId method.
		/// </summary>
		GetByContinentId
	}
	
	#endregion ContinentSelectMethod

	#region ContinentFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentFilter : SqlFilter<ContinentColumn>
	{
	}
	
	#endregion ContinentFilter

	#region ContinentExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentExpressionBuilder : SqlExpressionBuilder<ContinentColumn>
	{
	}
	
	#endregion ContinentExpressionBuilder	

	#region ContinentProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;ContinentChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentProperty : ChildEntityProperty<ContinentChildEntityTypes>
	{
	}
	
	#endregion ContinentProperty
}

