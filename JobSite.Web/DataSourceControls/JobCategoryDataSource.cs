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
	/// Represents the DataRepository.JobCategoryProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(JobCategoryDataSourceDesigner))]
	public class JobCategoryDataSource : ProviderDataSource<JobCategory, JobCategoryKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryDataSource class.
		/// </summary>
		public JobCategoryDataSource() : base(new JobCategoryService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the JobCategoryDataSourceView used by the JobCategoryDataSource.
		/// </summary>
		protected JobCategoryDataSourceView JobCategoryView
		{
			get { return ( View as JobCategoryDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the JobCategoryDataSource control invokes to retrieve data.
		/// </summary>
		public JobCategorySelectMethod SelectMethod
		{
			get
			{
				JobCategorySelectMethod selectMethod = JobCategorySelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (JobCategorySelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the JobCategoryDataSourceView class that is to be
		/// used by the JobCategoryDataSource.
		/// </summary>
		/// <returns>An instance of the JobCategoryDataSourceView class.</returns>
		protected override BaseDataSourceView<JobCategory, JobCategoryKey> GetNewDataSourceView()
		{
			return new JobCategoryDataSourceView(this, DefaultViewName);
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
	/// Supports the JobCategoryDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class JobCategoryDataSourceView : ProviderDataSourceView<JobCategory, JobCategoryKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the JobCategoryDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public JobCategoryDataSourceView(JobCategoryDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal JobCategoryDataSource JobCategoryOwner
		{
			get { return Owner as JobCategoryDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal JobCategorySelectMethod SelectMethod
		{
			get { return JobCategoryOwner.SelectMethod; }
			set { JobCategoryOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal JobCategoryService JobCategoryProvider
		{
			get { return Provider as JobCategoryService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<JobCategory> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<JobCategory> results = null;
			JobCategory item;
			count = 0;
			
			System.Int32 _jobCategoryId;

			switch ( SelectMethod )
			{
				case JobCategorySelectMethod.Get:
					JobCategoryKey entityKey  = new JobCategoryKey();
					entityKey.Load(values);
					item = JobCategoryProvider.Get(entityKey);
					results = new TList<JobCategory>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case JobCategorySelectMethod.GetAll:
                    results = JobCategoryProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case JobCategorySelectMethod.GetPaged:
					results = JobCategoryProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case JobCategorySelectMethod.Find:
					if ( FilterParameters != null )
						results = JobCategoryProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = JobCategoryProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case JobCategorySelectMethod.GetByJobCategoryId:
					_jobCategoryId = ( values["JobCategoryId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobCategoryId"], typeof(System.Int32)) : (int)0;
					item = JobCategoryProvider.GetByJobCategoryId(_jobCategoryId);
					results = new TList<JobCategory>();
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
			if ( SelectMethod == JobCategorySelectMethod.Get || SelectMethod == JobCategorySelectMethod.GetByJobCategoryId )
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
				JobCategory entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					JobCategoryProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<JobCategory> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			JobCategoryProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region JobCategoryDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the JobCategoryDataSource class.
	/// </summary>
	public class JobCategoryDataSourceDesigner : ProviderDataSourceDesigner<JobCategory, JobCategoryKey>
	{
		/// <summary>
		/// Initializes a new instance of the JobCategoryDataSourceDesigner class.
		/// </summary>
		public JobCategoryDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobCategorySelectMethod SelectMethod
		{
			get { return ((JobCategoryDataSource) DataSource).SelectMethod; }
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
				actions.Add(new JobCategoryDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region JobCategoryDataSourceActionList

	/// <summary>
	/// Supports the JobCategoryDataSourceDesigner class.
	/// </summary>
	internal class JobCategoryDataSourceActionList : DesignerActionList
	{
		private JobCategoryDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the JobCategoryDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public JobCategoryDataSourceActionList(JobCategoryDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobCategorySelectMethod SelectMethod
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

	#endregion JobCategoryDataSourceActionList
	
	#endregion JobCategoryDataSourceDesigner
	
	#region JobCategorySelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the JobCategoryDataSource.SelectMethod property.
	/// </summary>
	public enum JobCategorySelectMethod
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
		/// Represents the GetByJobCategoryId method.
		/// </summary>
		GetByJobCategoryId
	}
	
	#endregion JobCategorySelectMethod

	#region JobCategoryFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryFilter : SqlFilter<JobCategoryColumn>
	{
	}
	
	#endregion JobCategoryFilter

	#region JobCategoryExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryExpressionBuilder : SqlExpressionBuilder<JobCategoryColumn>
	{
	}
	
	#endregion JobCategoryExpressionBuilder	

	#region JobCategoryProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;JobCategoryChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryProperty : ChildEntityProperty<JobCategoryChildEntityTypes>
	{
	}
	
	#endregion JobCategoryProperty
}

