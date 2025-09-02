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
	/// Represents the DataRepository.JobProvider object that provides
	/// data to data-bound controls in multi-tier Web application architectures.
	/// </summary>
	[Designer(typeof(JobDataSourceDesigner))]
	public class JobDataSource : ProviderDataSource<Job, JobKey>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobDataSource class.
		/// </summary>
		public JobDataSource() : base(new JobService())
		{
		}

		#endregion Constructors
		
		#region Properties
		
		/// <summary>
		/// Gets a reference to the JobDataSourceView used by the JobDataSource.
		/// </summary>
		protected JobDataSourceView JobView
		{
			get { return ( View as JobDataSourceView ); }
		}
		
		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the JobDataSource control invokes to retrieve data.
		/// </summary>
		public JobSelectMethod SelectMethod
		{
			get
			{
				JobSelectMethod selectMethod = JobSelectMethod.GetAll;
				Object method = ViewState["SelectMethod"];
				if ( method != null )
				{
					selectMethod = (JobSelectMethod) method;
				}
				return selectMethod;
			}
			set { ViewState["SelectMethod"] = value; }
		}

		#endregion Properties
		
		#region Methods

		/// <summary>
		/// Creates a new instance of the JobDataSourceView class that is to be
		/// used by the JobDataSource.
		/// </summary>
		/// <returns>An instance of the JobDataSourceView class.</returns>
		protected override BaseDataSourceView<Job, JobKey> GetNewDataSourceView()
		{
			return new JobDataSourceView(this, DefaultViewName);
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
	/// Supports the JobDataSource control and provides an interface for
	/// data-bound controls to perform data operations with business and data objects.
	/// </summary>
	public class JobDataSourceView : ProviderDataSourceView<Job, JobKey>
	{
		#region Declarations

		#endregion Declarations
		
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobDataSourceView class.
		/// </summary>
		/// <param name="owner">A reference to the JobDataSource which created this instance.</param>
		/// <param name="viewName">The name of the view.</param>
		public JobDataSourceView(JobDataSource owner, String viewName)
			: base(owner, viewName)
		{
		}
		
		#endregion Constructors
		
		#region Properties

		/// <summary>
		/// Gets a strongly-typed reference to the Owner property.
		/// </summary>
		internal JobDataSource JobOwner
		{
			get { return Owner as JobDataSource; }
		}

		/// <summary>
		/// Gets or sets the name of the method or function that
		/// the DataSource control invokes to retrieve data.
		/// </summary>
		internal JobSelectMethod SelectMethod
		{
			get { return JobOwner.SelectMethod; }
			set { JobOwner.SelectMethod = value; }
		}

		/// <summary>
		/// Gets a strongly typed reference to the Provider property.
		/// </summary>
		internal JobService JobProvider
		{
			get { return Provider as JobService; }
		}

		#endregion Properties
		
		#region Methods
		
		/// <summary>
		/// Gets a collection of Entity objects based on the value of the SelectMethod property.
		/// </summary>
		/// <param name="count">The total number of rows in the DataSource.</param>
		/// <returns>A collection of Entity objects.</returns>
		protected override IList<Job> GetSelectData(out int count)
		{
			Hashtable values = CollectionsUtil.CreateCaseInsensitiveHashtable(GetParameterValues());
			Hashtable customOutput = CollectionsUtil.CreateCaseInsensitiveHashtable();
			IList<Job> results = null;
			Job item;
			count = 0;
			
			System.Int32 _jobNo;
			System.Int32? _jobCategory_nullable;
			System.Int32 _jobStatus;
			System.Int32 _empNo;

			switch ( SelectMethod )
			{
				case JobSelectMethod.Get:
					JobKey entityKey  = new JobKey();
					entityKey.Load(values);
					item = JobProvider.Get(entityKey);
					results = new TList<Job>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				case JobSelectMethod.GetAll:
                    results = JobProvider.GetAll(StartIndex, PageSize, out count);
                    break;
				case JobSelectMethod.GetPaged:
					results = JobProvider.GetPaged(WhereClause, OrderBy, PageIndex, PageSize, out count);
					break;
				case JobSelectMethod.Find:
					if ( FilterParameters != null )
						results = JobProvider.Find(FilterParameters, OrderBy, StartIndex, PageSize, out count);
					else
						results = JobProvider.Find(WhereClause, StartIndex, PageSize, out count);
                    break;
				// PK
				case JobSelectMethod.GetByJobNo:
					_jobNo = ( values["JobNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobNo"], typeof(System.Int32)) : (int)0;
					item = JobProvider.GetByJobNo(_jobNo);
					results = new TList<Job>();
					if ( item != null ) results.Add(item);
					count = results.Count;
					break;
				// IX
				// FK
				case JobSelectMethod.GetByJobCategory:
					_jobCategory_nullable = (System.Int32?) EntityUtil.ChangeType(values["JobCategory"], typeof(System.Int32?));
					results = JobProvider.GetByJobCategory(_jobCategory_nullable, this.StartIndex, this.PageSize, out count);
					break;
				case JobSelectMethod.GetByJobStatus:
					_jobStatus = ( values["JobStatus"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["JobStatus"], typeof(System.Int32)) : (int)0;
					results = JobProvider.GetByJobStatus(_jobStatus, this.StartIndex, this.PageSize, out count);
					break;
				case JobSelectMethod.GetByEmpNo:
					_empNo = ( values["EmpNo"] != null ) ? (System.Int32) EntityUtil.ChangeType(values["EmpNo"], typeof(System.Int32)) : (int)0;
					results = JobProvider.GetByEmpNo(_empNo, this.StartIndex, this.PageSize, out count);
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
			if ( SelectMethod == JobSelectMethod.Get || SelectMethod == JobSelectMethod.GetByJobNo )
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
				Job entity = GetCurrentEntity();
				
				if ( entity != null )
				{
					// init transaction manager
					GetTransactionManager();
					// execute deep load method
					JobProvider.DeepLoad(GetCurrentEntity(), EnableRecursiveDeepLoad);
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
		internal override void DeepLoad(TList<Job> entityList, ProviderDataSourceDeepLoadList properties)
		{
			// init transaction manager
			GetTransactionManager();
			// execute deep load method
			JobProvider.DeepLoad(entityList, properties.Recursive, properties.Method, properties.GetTypes());
		}

		#endregion Select Methods
	}
	
	#region JobDataSourceDesigner

	/// <summary>
	/// Provides design-time support in a design host for the JobDataSource class.
	/// </summary>
	public class JobDataSourceDesigner : ProviderDataSourceDesigner<Job, JobKey>
	{
		/// <summary>
		/// Initializes a new instance of the JobDataSourceDesigner class.
		/// </summary>
		public JobDataSourceDesigner()
		{
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobSelectMethod SelectMethod
		{
			get { return ((JobDataSource) DataSource).SelectMethod; }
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
				actions.Add(new JobDataSourceActionList(this));
				actions.AddRange(base.ActionLists);
				return actions;
			}
		}
	}

	#region JobDataSourceActionList

	/// <summary>
	/// Supports the JobDataSourceDesigner class.
	/// </summary>
	internal class JobDataSourceActionList : DesignerActionList
	{
		private JobDataSourceDesigner _designer;

		/// <summary>
		/// Initializes a new instance of the JobDataSourceActionList class.
		/// </summary>
		/// <param name="designer"></param>
		public JobDataSourceActionList(JobDataSourceDesigner designer) : base(designer.Component)
		{
			_designer = designer;
		}

		/// <summary>
		/// Gets or sets the SelectMethod property.
		/// </summary>
		public JobSelectMethod SelectMethod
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

	#endregion JobDataSourceActionList
	
	#endregion JobDataSourceDesigner
	
	#region JobSelectMethod
	
	/// <summary>
	/// Enumeration of method names available for the JobDataSource.SelectMethod property.
	/// </summary>
	public enum JobSelectMethod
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
		GetByJobNo,
		/// <summary>
		/// Represents the GetByJobCategory method.
		/// </summary>
		GetByJobCategory,
		/// <summary>
		/// Represents the GetByJobStatus method.
		/// </summary>
		GetByJobStatus,
		/// <summary>
		/// Represents the GetByEmpNo method.
		/// </summary>
		GetByEmpNo
	}
	
	#endregion JobSelectMethod

	#region JobFilter
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilter&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobFilter : SqlFilter<JobColumn>
	{
	}
	
	#endregion JobFilter

	#region JobExpressionBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlExpressionBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobExpressionBuilder : SqlExpressionBuilder<JobColumn>
	{
	}
	
	#endregion JobExpressionBuilder	

	#region JobProperty
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ChildEntityProperty&lt;JobChildEntityTypes&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobProperty : ChildEntityProperty<JobChildEntityTypes>
	{
	}
	
	#endregion JobProperty
}

