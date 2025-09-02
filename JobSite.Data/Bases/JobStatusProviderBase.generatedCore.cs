#region Using directives

using System;
using System.Data;
using System.Data.Common;
using System.Collections;
using System.Collections.Generic;

using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="JobStatusProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class JobStatusProviderBaseCore : EntityProviderBase<JobSite.Entities.JobStatus, JobSite.Entities.JobStatusKey>
	{		
		#region Get from Many To Many Relationship Functions
		#endregion	
		
		#region Delete Methods

		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to delete.</param>
		/// <returns>Returns true if operation suceeded.</returns>
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.JobStatusKey key)
		{
			return Delete(transactionManager, key.JobStatusId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_jobStatusId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _jobStatusId)
		{
			return Delete(null, _jobStatusId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatusId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _jobStatusId);		
		
		#endregion Delete Methods
		
		#region Get By Foreign Key Functions
		#endregion

		#region Get By Index Functions
		
		/// <summary>
		/// 	Gets a row from the DataSource based on its primary key.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to retrieve.</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <returns>Returns an instance of the Entity class.</returns>
		public override JobSite.Entities.JobStatus Get(TransactionManager transactionManager, JobSite.Entities.JobStatusKey key, int start, int pageLength)
		{
			return GetByJobStatusId(transactionManager, key.JobStatusId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblJobStatus index.
		/// </summary>
		/// <param name="_jobStatusId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public JobSite.Entities.JobStatus GetByJobStatusId(System.Int32 _jobStatusId)
		{
			int count = -1;
			return GetByJobStatusId(null,_jobStatusId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobStatus index.
		/// </summary>
		/// <param name="_jobStatusId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public JobSite.Entities.JobStatus GetByJobStatusId(System.Int32 _jobStatusId, int start, int pageLength)
		{
			int count = -1;
			return GetByJobStatusId(null, _jobStatusId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobStatus index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatusId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public JobSite.Entities.JobStatus GetByJobStatusId(TransactionManager transactionManager, System.Int32 _jobStatusId)
		{
			int count = -1;
			return GetByJobStatusId(transactionManager, _jobStatusId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobStatus index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatusId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public JobSite.Entities.JobStatus GetByJobStatusId(TransactionManager transactionManager, System.Int32 _jobStatusId, int start, int pageLength)
		{
			int count = -1;
			return GetByJobStatusId(transactionManager, _jobStatusId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobStatus index.
		/// </summary>
		/// <param name="_jobStatusId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public JobSite.Entities.JobStatus GetByJobStatusId(System.Int32 _jobStatusId, int start, int pageLength, out int count)
		{
			return GetByJobStatusId(null, _jobStatusId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobStatus index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatusId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStatus"/> class.</returns>
		public abstract JobSite.Entities.JobStatus GetByJobStatusId(TransactionManager transactionManager, System.Int32 _jobStatusId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;JobStatus&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;JobStatus&gt;"/></returns>
		public static TList<JobStatus> Fill(IDataReader reader, TList<JobStatus> rows, int start, int pageLength)
		{
			NetTiersProvider currentProvider = DataRepository.Provider;
            bool useEntityFactory = currentProvider.UseEntityFactory;
            bool enableEntityTracking = currentProvider.EnableEntityTracking;
            LoadPolicy currentLoadPolicy = currentProvider.CurrentLoadPolicy;
			Type entityCreationFactoryType = currentProvider.EntityCreationalFactoryType;
			
			// advance to the starting row
			for (int i = 0; i < start; i++)
			{
				if (!reader.Read())
				return rows; // not enough rows, just return
			}
			for (int i = 0; i < pageLength; i++)
			{
				if (!reader.Read())
					break; // we are done
					
				string key = null;
				
				JobSite.Entities.JobStatus c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("JobStatus")
					.Append("|").Append((System.Int32)reader[((int)JobStatusColumn.JobStatusId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<JobStatus>(
					key.ToString(), // EntityTrackingKey
					"JobStatus",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.JobStatus();
				}
				
				if (!enableEntityTracking ||
					c.EntityState == EntityState.Added ||
					(enableEntityTracking &&
					
						(
							(currentLoadPolicy == LoadPolicy.PreserveChanges && c.EntityState == EntityState.Unchanged) ||
							(currentLoadPolicy == LoadPolicy.DiscardChanges && c.EntityState != EntityState.Unchanged)
						)
					))
				{
					c.SuppressEntityEvents = true;
					c.JobStatusId = (System.Int32)reader[((int)JobStatusColumn.JobStatusId - 1)];
					c.JobStatus = (System.String)reader[((int)JobStatusColumn.JobStatus - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobStatus"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobStatus"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.JobStatus entity)
		{
			if (!reader.Read()) return;
			
			entity.JobStatusId = (System.Int32)reader[((int)JobStatusColumn.JobStatusId - 1)];
			entity.JobStatus = (System.String)reader[((int)JobStatusColumn.JobStatus - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobStatus"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobStatus"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.JobStatus entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.JobStatusId = (System.Int32)dataRow["JobStatusID"];
			entity.JobStatus = (System.String)dataRow["JobStatus"];
			entity.AcceptChanges();
		}
		#endregion 
		
		#region DeepLoad Methods
		/// <summary>
		/// Deep Loads the <see cref="IEntity"/> object with criteria based of the child 
		/// property collections only N Levels Deep based on the <see cref="DeepLoadType"/>.
		/// </summary>
		/// <remarks>
		/// Use this method with caution as it is possible to DeepLoad with Recursion and traverse an entire object graph.
		/// </remarks>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobStatus"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.JobStatus Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.JobStatus entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			// Deep load child collections  - Call GetByJobStatusId methods when available
			
			#region JobCollection
			//Relationship Type One : Many
			if (CanDeepLoad(entity, "List<Job>|JobCollection", deepLoadType, innerList)) 
			{
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCollection' loaded. key " + entity.EntityTrackingKey);
				#endif 

				entity.JobCollection = DataRepository.JobProvider.GetByJobStatus(transactionManager, entity.JobStatusId);

				if (deep && entity.JobCollection.Count > 0)
				{
					deepHandles.Add("JobCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<Job>) DataRepository.JobProvider.DeepLoad,
						new object[] { transactionManager, entity.JobCollection, deep, deepLoadType, childTypes, innerList }
					));
				}
			}		
			#endregion 
			
			
			//Fire all DeepLoad Items
			foreach(KeyValuePair<Delegate, object> pair in deepHandles.Values)
		    {
                pair.Key.DynamicInvoke((object[])pair.Value);
		    }
			deepHandles = null;
		}
		
		#endregion 
		
		#region DeepSave Methods

		/// <summary>
		/// Deep Save the entire object graph of the JobSite.Entities.JobStatus object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.JobStatus instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.JobStatus Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.JobStatus entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			#endregion Composite Parent Properties

			// Save Root Entity through Provider
			if (!entity.IsDeleted)
				this.Save(transactionManager, entity);
			
			//used to hold DeepSave method delegates and fire after all the local children have been saved.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
	
			#region List<Job>
				if (CanDeepSave(entity.JobCollection, "List<Job>|JobCollection", deepSaveType, innerList)) 
				{	
					// update each child parent id with the real parent id (mostly used on insert)
					foreach(Job child in entity.JobCollection)
					{
						if(child.JobStatusSource != null)
						{
							child.JobStatus = child.JobStatusSource.JobStatusId;
						}
						else
						{
							child.JobStatus = entity.JobStatusId;
						}

					}

					if (entity.JobCollection.Count > 0 || entity.JobCollection.DeletedItems.Count > 0)
					{
						//DataRepository.JobProvider.Save(transactionManager, entity.JobCollection);
						
						deepHandles.Add("JobCollection",
						new KeyValuePair<Delegate, object>((DeepSaveHandle< Job >) DataRepository.JobProvider.DeepSave,
							new object[] { transactionManager, entity.JobCollection, deepSaveType, childTypes, innerList }
						));
					}
				} 
			#endregion 
				
			//Fire all DeepSave Items
			foreach(KeyValuePair<Delegate, object> pair in deepHandles.Values)
		    {
                pair.Key.DynamicInvoke((object[])pair.Value);
		    }
			
			// Save Root Entity through Provider, if not already saved in delete mode
			if (entity.IsDeleted)
				this.Save(transactionManager, entity);
				

			deepHandles = null;
						
			return true;
		}
		#endregion
	} // end class
	
	#region JobStatusChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.JobStatus</c>
	///</summary>
	public enum JobStatusChildEntityTypes
	{

		///<summary>
		/// Collection of <c>JobStatus</c> as OneToMany for JobCollection
		///</summary>
		[ChildEntityType(typeof(TList<Job>))]
		JobCollection,
	}
	
	#endregion JobStatusChildEntityTypes
	
	#region JobStatusFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;JobStatusColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusFilterBuilder : SqlFilterBuilder<JobStatusColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusFilterBuilder class.
		/// </summary>
		public JobStatusFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatusFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatusFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatusFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatusFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatusFilterBuilder
	
	#region JobStatusParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;JobStatusColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusParameterBuilder : ParameterizedSqlFilterBuilder<JobStatusColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusParameterBuilder class.
		/// </summary>
		public JobStatusParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatusParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatusParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatusParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatusParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatusParameterBuilder
	
	#region JobStatusSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;JobStatusColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class JobStatusSortBuilder : SqlSortBuilder<JobStatusColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusSqlSortBuilder class.
		/// </summary>
		public JobStatusSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion JobStatusSortBuilder
	
} // end namespace
