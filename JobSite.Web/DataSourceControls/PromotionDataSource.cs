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
	/// Represents the DataRepository.PromotionProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(PromotionDataSourceDesigner))]
	public class PromotionDataSource : ProviderDataSource<Promotion, PromotionKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the PromotionDataSource class.
		/// </summary>
		public PromotionDataSource() : base(new PromotionService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the PromotionDataSourceView used by the PromotionDataSource.
		/// </summary>
		protected PromotionDataSourceView PromotionView
		{
			get { return ( View as PromotionDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the PromotionDataSource control invokes to retrieve data.
		/// </summary>
		public PromotionSelectMethod SelectMethod
		{
			get
			{
				PromotionSelectMethod selectMethod = PromotionSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (PromotionSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the PromotionDataSourceView class that is to be
		/// used by the PromotionDataSource.
		/// </summary>
		/// <returns>An instance of the PromotionDataSourceView class.</returns>
		protected override BaseDataSourceView<Promotion, PromotionKey> GetNewDataSourceView()
		{
			return new PromotionDataSourceView(this, DefaultViewName);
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
	/// Supports the PromotionDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class PromotionDataSourceView : ProviderDataSourceView<Promotion, PromotionKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the PromotionDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the PromotionDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public PromotionDataSourceView(PromotionDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal PromotionDataSource PromotionOwner
		{
			get { return Owner as PromotionDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal PromotionSelectMethod SelectMethod
		{
			get { return PromotionOwner.SelectMethod; }
			set { PromotionOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal PromotionService PromotionProvider
		{
			get { return Provider as PromotionService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<Promotion> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<Promotion> results = null;
			Promotion item;
			count = 0;
			
			System.Int32 _promotionId;

			switch ( SelectMethod )
			{
				case PromotionSelectMethod.Get:
					PromotionKey entityKey  = new PromotionKey();
					entityKey.Load(values);
					item = PromotionProvider.Get(entityKey);
					results = new TList<Promotion>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case PromotionSelectMethod.GetAll:
                    results = PromotionProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case PromotionSelectMethod.GetPaged:
					results = PromotionProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case PromotionSelectMethod.Find:
					if ( FilterParameters != null )
						results = PromotionProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = PromotionProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case PromotionSelectMethod.GetByPromotionId:
					_promotionId = ( values["PromotionId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["PromotionId"], typeof(System.Int32)) : (int)0;
					item = PromotionProvider.GetByPromotionId(_promotionId);
					results = new TList<Promotion>();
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
			if ( SelectMethod == PromotionSelectMethod.Get || SelectMethod == PromotionSelectMethod.GetByPromotionId )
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
				Promotion entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					PromotionProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<Promotion> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			PromotionProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region PromotionDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the PromotionDataSource class.
	/// </summary>
	public class PromotionDataSourceDesigner : ProviderDataSourceDesigner<Promotion, PromotionKey>
	{
		/// <summary>
		/// Initializes a new instance of the PromotionDataSourceDesigner class.
		/// </summary>
		public PromotionDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public PromotionSelectMethod SelectMethod
		{
			get { return ((PromotionDataSource) DataSource).SelectMethod; }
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
				actions.Add(new PromotionDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region PromotionDataSourceActionList

	/// <summary>
	/// Supports the PromotionDataSourceDesigner class.
	/// </summary>
	internal class PromotionDataSourceActionList : DesignerActionList
	{
		private PromotionDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the PromotionDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public PromotionDataSourceActionList(PromotionDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public PromotionSelectMethod SelectMethod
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

	#endregion PromotionDataSourceActionList
	
	#endregion PromotionDataSourceDesigner
	
	#region PromotionSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the PromotionDataSource.SelectMethod property.
	/// </summary>
	public enum PromotionSelectMethod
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
		/// Represents the GetByPromotionId method.
		/// </summary>
		GetByPromotionId
	}
	
	#endregion PromotionSelectMethod

	#region PromotionFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Promotion"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class PromotionFilter : SqlFilter<PromotionColumn>
	{
	}
	
	#endregion PromotionFilter

	#region PromotionExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Promotion"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class PromotionExpressionBuilder : SqlExpressionBuilder<PromotionColumn>
	{
	}
	
	#endregion PromotionExpressionBuilder	

	#region PromotionProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;PromotionChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="Promotion"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class PromotionProperty : ChildEntityProperty<PromotionChildEntityTypes>
	{
	}
	
	#endregion PromotionProperty
}

