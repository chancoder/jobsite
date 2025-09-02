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
	/// Represents the DataRepository.TbxInvoiceJobProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(TbxInvoiceJobDataSourceDesigner))]
	public class TbxInvoiceJobDataSource : ProviderDataSource<TbxInvoiceJob, TbxInvoiceJobKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobDataSource class.
		/// </summary>
		public TbxInvoiceJobDataSource() : base(new TbxInvoiceJobService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the TbxInvoiceJobDataSourceView used by the TbxInvoiceJobDataSource.
		/// </summary>
		protected TbxInvoiceJobDataSourceView TbxInvoiceJobView
		{
			get { return ( View as TbxInvoiceJobDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the TbxInvoiceJobDataSource control invokes to retrieve data.
		/// </summary>
		public TbxInvoiceJobSelectMethod SelectMethod
		{
			get
			{
				TbxInvoiceJobSelectMethod selectMethod = TbxInvoiceJobSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (TbxInvoiceJobSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the TbxInvoiceJobDataSourceView class that is to be
		/// used by the TbxInvoiceJobDataSource.
		/// </summary>
		/// <returns>An instance of the TbxInvoiceJobDataSourceView class.</returns>
		protected override BaseDataSourceView<TbxInvoiceJob, TbxInvoiceJobKey> GetNewDataSourceView()
		{
			return new TbxInvoiceJobDataSourceView(this, DefaultViewName);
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
	/// Supports the TbxInvoiceJobDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class TbxInvoiceJobDataSourceView : ProviderDataSourceView<TbxInvoiceJob, TbxInvoiceJobKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the TbxInvoiceJobDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public TbxInvoiceJobDataSourceView(TbxInvoiceJobDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal TbxInvoiceJobDataSource TbxInvoiceJobOwner
		{
			get { return Owner as TbxInvoiceJobDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal TbxInvoiceJobSelectMethod SelectMethod
		{
			get { return TbxInvoiceJobOwner.SelectMethod; }
			set { TbxInvoiceJobOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal TbxInvoiceJobService TbxInvoiceJobProvider
		{
			get { return Provider as TbxInvoiceJobService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<TbxInvoiceJob> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<TbxInvoiceJob> results = null;
			TbxInvoiceJob item;
			count = 0;
			
			System.Int32 _invoiceId;
			System.Int32 _jobNo;

			switch ( SelectMethod )
			{
				case TbxInvoiceJobSelectMethod.Get:
					TbxInvoiceJobKey entityKey  = new TbxInvoiceJobKey();
					entityKey.Load(values);
					item = TbxInvoiceJobProvider.Get(entityKey);
					results = new TList<TbxInvoiceJob>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case TbxInvoiceJobSelectMethod.GetAll:
                    results = TbxInvoiceJobProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case TbxInvoiceJobSelectMethod.GetPaged:
					results = TbxInvoiceJobProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case TbxInvoiceJobSelectMethod.Find:
					if ( FilterParameters != null )
						results = TbxInvoiceJobProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = TbxInvoiceJobProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case TbxInvoiceJobSelectMethod.GetByInvoiceIdJobNo:
					_invoiceId = ( values["InvoiceId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["InvoiceId"], typeof(System.Int32)) : (int)0;
					_jobNo = ( values["JobNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobNo"], typeof(System.Int32)) : (int)0;
					item = TbxInvoiceJobProvider.GetByInvoiceIdJobNo(_invoiceId, _jobNo);
					results = new TList<TbxInvoiceJob>();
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
			if ( SelectMethod == TbxInvoiceJobSelectMethod.Get || SelectMethod == TbxInvoiceJobSelectMethod.GetByInvoiceIdJobNo )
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
				TbxInvoiceJob entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					TbxInvoiceJobProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<TbxInvoiceJob> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			TbxInvoiceJobProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region TbxInvoiceJobDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the TbxInvoiceJobDataSource class.
	/// </summary>
	public class TbxInvoiceJobDataSourceDesigner : ProviderDataSourceDesigner<TbxInvoiceJob, TbxInvoiceJobKey>
	{
		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobDataSourceDesigner class.
		/// </summary>
		public TbxInvoiceJobDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxInvoiceJobSelectMethod SelectMethod
		{
			get { return ((TbxInvoiceJobDataSource) DataSource).SelectMethod; }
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
				actions.Add(new TbxInvoiceJobDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region TbxInvoiceJobDataSourceActionList

	/// <summary>
	/// Supports the TbxInvoiceJobDataSourceDesigner class.
	/// </summary>
	internal class TbxInvoiceJobDataSourceActionList : DesignerActionList
	{
		private TbxInvoiceJobDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public TbxInvoiceJobDataSourceActionList(TbxInvoiceJobDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxInvoiceJobSelectMethod SelectMethod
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

	#endregion TbxInvoiceJobDataSourceActionList
	
	#endregion TbxInvoiceJobDataSourceDesigner
	
	#region TbxInvoiceJobSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the TbxInvoiceJobDataSource.SelectMethod property.
	/// </summary>
	public enum TbxInvoiceJobSelectMethod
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
		/// Represents the GetByInvoiceIdJobNo method.
		/// </summary>
		GetByInvoiceIdJobNo
	}
	
	#endregion TbxInvoiceJobSelectMethod

	#region TbxInvoiceJobFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobFilter : SqlFilter<TbxInvoiceJobColumn>
	{
	}
	
	#endregion TbxInvoiceJobFilter

	#region TbxInvoiceJobExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobExpressionBuilder : SqlExpressionBuilder<TbxInvoiceJobColumn>
	{
	}
	
	#endregion TbxInvoiceJobExpressionBuilder	

	#region TbxInvoiceJobProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;TbxInvoiceJobChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobProperty : ChildEntityProperty<TbxInvoiceJobChildEntityTypes>
	{
	}
	
	#endregion TbxInvoiceJobProperty
}

