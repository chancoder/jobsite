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
	/// Represents the DataRepository.JobStatsProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(JobStatsDataSourceDesigner))]
	public class JobStatsDataSource : ProviderDataSource<JobStats, JobStatsKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsDataSource class.
		/// </summary>
		public JobStatsDataSource() : base(new JobStatsService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the JobStatsDataSourceView used by the JobStatsDataSource.
		/// </summary>
		protected JobStatsDataSourceView JobStatsView
		{
			get { return ( View as JobStatsDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the JobStatsDataSource control invokes to retrieve data.
		/// </summary>
		public JobStatsSelectMethod SelectMethod
		{
			get
			{
				JobStatsSelectMethod selectMethod = JobStatsSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (JobStatsSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the JobStatsDataSourceView class that is to be
		/// used by the JobStatsDataSource.
		/// </summary>
		/// <returns>An instance of the JobStatsDataSourceView class.</returns>
		protected override BaseDataSourceView<JobStats, JobStatsKey> GetNewDataSourceView()
		{
			return new JobStatsDataSourceView(this, DefaultViewName);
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
	/// Supports the JobStatsDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class JobStatsDataSourceView : ProviderDataSourceView<JobStats, JobStatsKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the JobStatsDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public JobStatsDataSourceView(JobStatsDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal JobStatsDataSource JobStatsOwner
		{
			get { return Owner as JobStatsDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal JobStatsSelectMethod SelectMethod
		{
			get { return JobStatsOwner.SelectMethod; }
			set { JobStatsOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal JobStatsService JobStatsProvider
		{
			get { return Provider as JobStatsService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<JobStats> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<JobStats> results = null;
			JobStats item;
			count = 0;
			
			System.Int32 _jobNo;

			switch ( SelectMethod )
			{
				case JobStatsSelectMethod.Get:
					JobStatsKey entityKey  = new JobStatsKey();
					entityKey.Load(values);
					item = JobStatsProvider.Get(entityKey);
					results = new TList<JobStats>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case JobStatsSelectMethod.GetAll:
                    results = JobStatsProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case JobStatsSelectMethod.GetPaged:
					results = JobStatsProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case JobStatsSelectMethod.Find:
					if ( FilterParameters != null )
						results = JobStatsProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = JobStatsProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case JobStatsSelectMethod.GetByJobNo:
					_jobNo = ( values["JobNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobNo"], typeof(System.Int32)) : (int)0;
					item = JobStatsProvider.GetByJobNo(_jobNo);
					results = new TList<JobStats>();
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
			if ( SelectMethod == JobStatsSelectMethod.Get || SelectMethod == JobStatsSelectMethod.GetByJobNo )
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
				JobStats entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					JobStatsProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<JobStats> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			JobStatsProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region JobStatsDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the JobStatsDataSource class.
	/// </summary>
	public class JobStatsDataSourceDesigner : ProviderDataSourceDesigner<JobStats, JobStatsKey>
	{
		/// <summary>
		/// Initializes a new instance of the JobStatsDataSourceDesigner class.
		/// </summary>
		public JobStatsDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobStatsSelectMethod SelectMethod
		{
			get { return ((JobStatsDataSource) DataSource).SelectMethod; }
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
				actions.Add(new JobStatsDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region JobStatsDataSourceActionList

	/// <summary>
	/// Supports the JobStatsDataSourceDesigner class.
	/// </summary>
	internal class JobStatsDataSourceActionList : DesignerActionList
	{
		private JobStatsDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the JobStatsDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public JobStatsDataSourceActionList(JobStatsDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobStatsSelectMethod SelectMethod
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

	#endregion JobStatsDataSourceActionList
	
	#endregion JobStatsDataSourceDesigner
	
	#region JobStatsSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the JobStatsDataSource.SelectMethod property.
	/// </summary>
	public enum JobStatsSelectMethod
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
		/// Represents the GetByJobNo method.
		/// </summary>
		GetByJobNo
	}
	
	#endregion JobStatsSelectMethod

	#region JobStatsFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsFilter : SqlFilter<JobStatsColumn>
	{
	}
	
	#endregion JobStatsFilter

	#region JobStatsExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsExpressionBuilder : SqlExpressionBuilder<JobStatsColumn>
	{
	}
	
	#endregion JobStatsExpressionBuilder	

	#region JobStatsProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;JobStatsChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsProperty : ChildEntityProperty<JobStatsChildEntityTypes>
	{
	}
	
	#endregion JobStatsProperty
}

