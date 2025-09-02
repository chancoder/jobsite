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
	/// Represents the DataRepository.JobStatusProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(JobStatusDataSourceDesigner))]
	public class JobStatusDataSource : ProviderDataSource<JobStatus, JobStatusKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusDataSource class.
		/// </summary>
		public JobStatusDataSource() : base(new JobStatusService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the JobStatusDataSourceView used by the JobStatusDataSource.
		/// </summary>
		protected JobStatusDataSourceView JobStatusView
		{
			get { return ( View as JobStatusDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the JobStatusDataSource control invokes to retrieve data.
		/// </summary>
		public JobStatusSelectMethod SelectMethod
		{
			get
			{
				JobStatusSelectMethod selectMethod = JobStatusSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (JobStatusSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the JobStatusDataSourceView class that is to be
		/// used by the JobStatusDataSource.
		/// </summary>
		/// <returns>An instance of the JobStatusDataSourceView class.</returns>
		protected override BaseDataSourceView<JobStatus, JobStatusKey> GetNewDataSourceView()
		{
			return new JobStatusDataSourceView(this, DefaultViewName);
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
	/// Supports the JobStatusDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class JobStatusDataSourceView : ProviderDataSourceView<JobStatus, JobStatusKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the JobStatusDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public JobStatusDataSourceView(JobStatusDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal JobStatusDataSource JobStatusOwner
		{
			get { return Owner as JobStatusDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal JobStatusSelectMethod SelectMethod
		{
			get { return JobStatusOwner.SelectMethod; }
			set { JobStatusOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal JobStatusService JobStatusProvider
		{
			get { return Provider as JobStatusService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<JobStatus> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<JobStatus> results = null;
			JobStatus item;
			count = 0;
			
			System.Int32 _jobStatusId;

			switch ( SelectMethod )
			{
				case JobStatusSelectMethod.Get:
					JobStatusKey entityKey  = new JobStatusKey();
					entityKey.Load(values);
					item = JobStatusProvider.Get(entityKey);
					results = new TList<JobStatus>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case JobStatusSelectMethod.GetAll:
                    results = JobStatusProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case JobStatusSelectMethod.GetPaged:
					results = JobStatusProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case JobStatusSelectMethod.Find:
					if ( FilterParameters != null )
						results = JobStatusProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = JobStatusProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case JobStatusSelectMethod.GetByJobStatusId:
					_jobStatusId = ( values["JobStatusId"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobStatusId"], typeof(System.Int32)) : (int)0;
					item = JobStatusProvider.GetByJobStatusId(_jobStatusId);
					results = new TList<JobStatus>();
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
			if ( SelectMethod == JobStatusSelectMethod.Get || SelectMethod == JobStatusSelectMethod.GetByJobStatusId )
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
				JobStatus entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					JobStatusProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<JobStatus> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			JobStatusProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region JobStatusDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the JobStatusDataSource class.
	/// </summary>
	public class JobStatusDataSourceDesigner : ProviderDataSourceDesigner<JobStatus, JobStatusKey>
	{
		/// <summary>
		/// Initializes a new instance of the JobStatusDataSourceDesigner class.
		/// </summary>
		public JobStatusDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobStatusSelectMethod SelectMethod
		{
			get { return ((JobStatusDataSource) DataSource).SelectMethod; }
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
				actions.Add(new JobStatusDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region JobStatusDataSourceActionList

	/// <summary>
	/// Supports the JobStatusDataSourceDesigner class.
	/// </summary>
	internal class JobStatusDataSourceActionList : DesignerActionList
	{
		private JobStatusDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the JobStatusDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public JobStatusDataSourceActionList(JobStatusDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobStatusSelectMethod SelectMethod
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

	#endregion JobStatusDataSourceActionList
	
	#endregion JobStatusDataSourceDesigner
	
	#region JobStatusSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the JobStatusDataSource.SelectMethod property.
	/// </summary>
	public enum JobStatusSelectMethod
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
		/// Represents the GetByJobStatusId method.
		/// </summary>
		GetByJobStatusId
	}
	
	#endregion JobStatusSelectMethod

	#region JobStatusFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusFilter : SqlFilter<JobStatusColumn>
	{
	}
	
	#endregion JobStatusFilter

	#region JobStatusExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusExpressionBuilder : SqlExpressionBuilder<JobStatusColumn>
	{
	}
	
	#endregion JobStatusExpressionBuilder	

	#region JobStatusProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;JobStatusChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusProperty : ChildEntityProperty<JobStatusChildEntityTypes>
	{
	}
	
	#endregion JobStatusProperty
}

