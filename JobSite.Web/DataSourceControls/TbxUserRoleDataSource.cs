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
	/// Represents the DataRepository.TbxUserRoleProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(TbxUserRoleDataSourceDesigner))]
	public class TbxUserRoleDataSource : ProviderDataSource<TbxUserRole, TbxUserRoleKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleDataSource class.
		/// </summary>
		public TbxUserRoleDataSource() : base(new TbxUserRoleService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the TbxUserRoleDataSourceView used by the TbxUserRoleDataSource.
		/// </summary>
		protected TbxUserRoleDataSourceView TbxUserRoleView
		{
			get { return ( View as TbxUserRoleDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the TbxUserRoleDataSource control invokes to retrieve data.
		/// </summary>
		public TbxUserRoleSelectMethod SelectMethod
		{
			get
			{
				TbxUserRoleSelectMethod selectMethod = TbxUserRoleSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (TbxUserRoleSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the TbxUserRoleDataSourceView class that is to be
		/// used by the TbxUserRoleDataSource.
		/// </summary>
		/// <returns>An instance of the TbxUserRoleDataSourceView class.</returns>
		protected override BaseDataSourceView<TbxUserRole, TbxUserRoleKey> GetNewDataSourceView()
		{
			return new TbxUserRoleDataSourceView(this, DefaultViewName);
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
	/// Supports the TbxUserRoleDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class TbxUserRoleDataSourceView : ProviderDataSourceView<TbxUserRole, TbxUserRoleKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the TbxUserRoleDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public TbxUserRoleDataSourceView(TbxUserRoleDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal TbxUserRoleDataSource TbxUserRoleOwner
		{
			get { return Owner as TbxUserRoleDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal TbxUserRoleSelectMethod SelectMethod
		{
			get { return TbxUserRoleOwner.SelectMethod; }
			set { TbxUserRoleOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal TbxUserRoleService TbxUserRoleProvider
		{
			get { return Provider as TbxUserRoleService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<TbxUserRole> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<TbxUserRole> results = null;
			TbxUserRole item;
			count = 0;
			
			System.Int32 _userId;
			System.Int32 _roleId;

			switch ( SelectMethod )
			{
				case TbxUserRoleSelectMethod.Get:
					TbxUserRoleKey entityKey  = new TbxUserRoleKey();
					entityKey.Load(values);
					item = TbxUserRoleProvider.Get(entityKey);
					results = new TList<TbxUserRole>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case TbxUserRoleSelectMethod.GetAll:
                    results = TbxUserRoleProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case TbxUserRoleSelectMethod.GetPaged:
					results = TbxUserRoleProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case TbxUserRoleSelectMethod.Find:
					if ( FilterParameters != null )
						results = TbxUserRoleProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = TbxUserRoleProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case TbxUserRoleSelectMethod.GetByUserIdRoleId:
					_userId = ( values["UserId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["UserId"], typeof(System.Int32)) : (int)0;
					_roleId = ( values["RoleId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["RoleId"], typeof(System.Int32)) : (int)0;
					item = TbxUserRoleProvider.GetByUserIdRoleId(_userId, _roleId);
					results = new TList<TbxUserRole>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				// IX
				// FK
				case TbxUserRoleSelectMethod.GetByRoleId:
					_roleId = ( values["RoleId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["RoleId"], typeof(System.Int32)) : (int)0;
					results = TbxUserRoleProvider.GetByRoleId(_roleId, this.StartIndex, this.PageSize, out count);
					break;
				case TbxUserRoleSelectMethod.GetByUserId:
					_userId = ( values["UserId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["UserId"], typeof(System.Int32)) : (int)0;
					results = TbxUserRoleProvider.GetByUserId(_userId, this.StartIndex, this.PageSize, out count);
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
			if ( SelectMethod == TbxUserRoleSelectMethod.Get || SelectMethod == TbxUserRoleSelectMethod.GetByUserIdRoleId )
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
				TbxUserRole entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					TbxUserRoleProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<TbxUserRole> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			TbxUserRoleProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region TbxUserRoleDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the TbxUserRoleDataSource class.
	/// </summary>
	public class TbxUserRoleDataSourceDesigner : ProviderDataSourceDesigner<TbxUserRole, TbxUserRoleKey>
	{
		/// <summary>
		/// Initializes a new instance of the TbxUserRoleDataSourceDesigner class.
		/// </summary>
		public TbxUserRoleDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxUserRoleSelectMethod SelectMethod
		{
			get { return ((TbxUserRoleDataSource) DataSource).SelectMethod; }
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
				actions.Add(new TbxUserRoleDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region TbxUserRoleDataSourceActionList

	/// <summary>
	/// Supports the TbxUserRoleDataSourceDesigner class.
	/// </summary>
	internal class TbxUserRoleDataSourceActionList : DesignerActionList
	{
		private TbxUserRoleDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public TbxUserRoleDataSourceActionList(TbxUserRoleDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public TbxUserRoleSelectMethod SelectMethod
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

	#endregion TbxUserRoleDataSourceActionList
	
	#endregion TbxUserRoleDataSourceDesigner
	
	#region TbxUserRoleSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the TbxUserRoleDataSource.SelectMethod property.
	/// </summary>
	public enum TbxUserRoleSelectMethod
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
		/// Represents the GetByUserIdRoleId method.
		/// </summary>
		GetByUserIdRoleId,
		/// <summary>
		/// Represents the GetByRoleId method.
		/// </summary>
		GetByRoleId,
		/// <summary>
		/// Represents the GetByUserId method.
		/// </summary>
		GetByUserId
	}
	
	#endregion TbxUserRoleSelectMethod

	#region TbxUserRoleFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxUserRole"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxUserRoleFilter : SqlFilter<TbxUserRoleColumn>
	{
	}
	
	#endregion TbxUserRoleFilter

	#region TbxUserRoleExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxUserRole"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxUserRoleExpressionBuilder : SqlExpressionBuilder<TbxUserRoleColumn>
	{
	}
	
	#endregion TbxUserRoleExpressionBuilder	

	#region TbxUserRoleProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;TbxUserRoleChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="TbxUserRole"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxUserRoleProperty : ChildEntityProperty<TbxUserRoleChildEntityTypes>
	{
	}
	
	#endregion TbxUserRoleProperty
}

