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
	/// Represents the DataRepository.TbxEmpUserProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(TbxEmpUserDataSourceDesigner))]
	public class TbxEmpUserDataSource : ProviderDataSource<TbxEmpUser, TbxEmpUserKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserDataSource class.
		/// </summary>
		public TbxEmpUserDataSource() : base(new TbxEmpUserService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the TbxEmpUserDataSourceView used by the TbxEmpUserDataSource.
		/// </summary>
		protected TbxEmpUserDataSourceView TbxEmpUserView
		{
			get { return ( View as TbxEmpUserDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the TbxEmpUserDataSource control invokes to retrieve data.
		/// </summary>
		public TbxEmpUserSelectMethod SelectMethod
		{
			get
			{
				TbxEmpUserSelectMethod selectMethod = TbxEmpUserSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (TbxEmpUserSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the TbxEmpUserDataSourceView class that is to be
		/// used by the TbxEmpUserDataSource.
		/// </summary>
		/// <returns>An instance of the TbxEmpUserDataSourceView class.</returns>
		protected override BaseDataSourceView<TbxEmpUser, TbxEmpUserKey> GetNewDataSourceView()
		{
			return new TbxEmpUserDataSourceView(this, DefaultViewName);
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
	/// Supports the TbxEmpUserDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class TbxEmpUserDataSourceView : ProviderDataSourceView<TbxEmpUser, TbxEmpUserKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the TbxEmpUserDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public TbxEmpUserDataSourceView(TbxEmpUserDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal TbxEmpUserDataSource TbxEmpUserOwner
		{
			get { return Owner as TbxEmpUserDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal TbxEmpUserSelectMethod SelectMethod
		{
			get { return TbxEmpUserOwner.SelectMethod; }
			set { TbxEmpUserOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal TbxEmpUserService TbxEmpUserProvider
		{
			get { return Provider as TbxEmpUserService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<TbxEmpUser> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<TbxEmpUser> results = null;
			TbxEmpUser item;
			count = 0;
			
			System.Int32 _userId;
			System.Int32 _empNo;

			switch ( SelectMethod )
			{
				case TbxEmpUserSelectMethod.Get:
					TbxEmpUserKey entityKey  = new TbxEmpUserKey();
					entityKey.Load(values);
					item = TbxEmpUserProvider.Get(entityKey);
					results = new TList<TbxEmpUser>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case TbxEmpUserSelectMethod.GetAll:
                    results = TbxEmpUserProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case TbxEmpUserSelectMethod.GetPaged:
					results = TbxEmpUserProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case TbxEmpUserSelectMethod.Find:
					if ( FilterParameters != null )
						results = TbxEmpUserProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = TbxEmpUserProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case TbxEmpUserSelectMethod.GetByUserIdEmpNo:
					_userId = ( values["UserId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["UserId"], typeof(System.Int32)) : (int)0;
					_empNo = ( values["EmpNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["EmpNo"], typeof(System.Int32)) : (int)0;
					item = TbxEmpUserProvider.GetByUserIdEmpNo(_userId, _empNo);
					results = new TList<TbxEmpUser>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				// IX
				// FK
				case TbxEmpUserSelectMethod.GetByUserId:
					_userId = ( values["UserId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["UserId"], typeof(System.Int32)) : (int)0;
					results = TbxEmpUserProvider.GetByUserId(_userId, this.StartIndex, this.PageSize, out count);
					break;
				case TbxEmpUserSelectMethod.GetByEmpNo:
					_empNo = ( values["EmpNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["EmpNo"], typeof(System.Int32)) : (int)0;
					results = TbxEmpUserProvider.GetByEmpNo(_empNo, this.StartIndex, this.PageSize, out count);
					break;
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
			if ( SelectMethod == TbxEmpUserSelectMethod.Get || SelectMethod == TbxEmpUserSelectMethod.GetByUserIdEmpNo )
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
				TbxEmpUser entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					TbxEmpUserProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<TbxEmpUser> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			TbxEmpUserProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region TbxEmpUserDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the TbxEmpUserDataSource class.
	/// </summary>
	public class TbxEmpUserDataSourceDesigner : ProviderDataSourceDesigner<TbxEmpUser, TbxEmpUserKey>
	{
		/// <summary>
		/// Initializes a new instance of the TbxEmpUserDataSourceDesigner class.
		/// </summary>
		public TbxEmpUserDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxEmpUserSelectMethod SelectMethod
		{
			get { return ((TbxEmpUserDataSource) DataSource).SelectMethod; }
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
				actions.Add(new TbxEmpUserDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region TbxEmpUserDataSourceActionList

	/// <summary>
	/// Supports the TbxEmpUserDataSourceDesigner class.
	/// </summary>
	internal class TbxEmpUserDataSourceActionList : DesignerActionList
	{
		private TbxEmpUserDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public TbxEmpUserDataSourceActionList(TbxEmpUserDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxEmpUserSelectMethod SelectMethod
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

	#endregion TbxEmpUserDataSourceActionList
	
	#endregion TbxEmpUserDataSourceDesigner
	
	#region TbxEmpUserSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the TbxEmpUserDataSource.SelectMethod property.
	/// </summary>
	public enum TbxEmpUserSelectMethod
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
		/// Represents the GetByUserIdEmpNo method.
		/// </summary>
		GetByUserIdEmpNo,
		/// <summary>
		/// Represents the GetByUserId method.
		/// </summary>
		GetByUserId,
		/// <summary>
		/// Represents the GetByEmpNo method.
		/// </summary>
		GetByEmpNo
	}
	
	#endregion TbxEmpUserSelectMethod

	#region TbxEmpUserFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserFilter : SqlFilter<TbxEmpUserColumn>
	{
	}
	
	#endregion TbxEmpUserFilter

	#region TbxEmpUserExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserExpressionBuilder : SqlExpressionBuilder<TbxEmpUserColumn>
	{
	}
	
	#endregion TbxEmpUserExpressionBuilder	

	#region TbxEmpUserProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;TbxEmpUserChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserProperty : ChildEntityProperty<TbxEmpUserChildEntityTypes>
	{
	}
	
	#endregion TbxEmpUserProperty
}

