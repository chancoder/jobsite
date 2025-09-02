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
	/// This class is the base class for any <see cref="JobStatsProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class JobStatsProviderBaseCore : EntityProviderBase<JobSite.Entities.JobStats, JobSite.Entities.JobStatsKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.JobStatsKey key)
		{
			return Delete(transactionManager, key.JobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _jobNo)
		{
			return Delete(null, _jobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _jobNo);		
		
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
		public override JobSite.Entities.JobStats Get(TransactionManager transactionManager, JobSite.Entities.JobStatsKey key, int start, int pageLength)
		{
			return GetByJobNo(transactionManager, key.JobNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_JobStats index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public JobSite.Entities.JobStats GetByJobNo(System.Int32 _jobNo)
		{
			int count = -1;
			return GetByJobNo(null,_jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_JobStats index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public JobSite.Entities.JobStats GetByJobNo(System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByJobNo(null, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_JobStats index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public JobSite.Entities.JobStats GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo)
		{
			int count = -1;
			return GetByJobNo(transactionManager, _jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_JobStats index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public JobSite.Entities.JobStats GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByJobNo(transactionManager, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_JobStats index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public JobSite.Entities.JobStats GetByJobNo(System.Int32 _jobNo, int start, int pageLength, out int count)
		{
			return GetByJobNo(null, _jobNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_JobStats index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobStats"/> class.</returns>
		public abstract JobSite.Entities.JobStats GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;JobStats&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;JobStats&gt;"/></returns>
		public static TList<JobStats> Fill(IDataReader reader, TList<JobStats> rows, int start, int pageLength)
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
				
				JobSite.Entities.JobStats c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("JobStats")
					.Append("|").Append((System.Int32)reader[((int)JobStatsColumn.JobNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<JobStats>(
					key.ToString(), // EntityTrackingKey
					"JobStats",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.JobStats();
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
					c.JobNo = (System.Int32)reader[((int)JobStatsColumn.JobNo - 1)];
					c.OriginalJobNo = c.JobNo;
					c.JobInResult = (reader.IsDBNull(((int)JobStatsColumn.JobInResult - 1)))?null:(System.Int32?)reader[((int)JobStatsColumn.JobInResult - 1)];
					c.JobView = (reader.IsDBNull(((int)JobStatsColumn.JobView - 1)))?null:(System.Int32?)reader[((int)JobStatsColumn.JobView - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobStats"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobStats"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.JobStats entity)
		{
			if (!reader.Read()) return;
			
			entity.JobNo = (System.Int32)reader[((int)JobStatsColumn.JobNo - 1)];
			entity.OriginalJobNo = (System.Int32)reader["JobNo"];
			entity.JobInResult = (reader.IsDBNull(((int)JobStatsColumn.JobInResult - 1)))?null:(System.Int32?)reader[((int)JobStatsColumn.JobInResult - 1)];
			entity.JobView = (reader.IsDBNull(((int)JobStatsColumn.JobView - 1)))?null:(System.Int32?)reader[((int)JobStatsColumn.JobView - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobStats"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobStats"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.JobStats entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.JobNo = (System.Int32)dataRow["JobNo"];
			entity.OriginalJobNo = (System.Int32)dataRow["JobNo"];
			entity.JobInResult = Convert.IsDBNull(dataRow["JobInResult"]) ? null : (System.Int32?)dataRow["JobInResult"];
			entity.JobView = Convert.IsDBNull(dataRow["JobView"]) ? null : (System.Int32?)dataRow["JobView"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.JobStats"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.JobStats Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.JobStats entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;

			#region JobNoSource	
			if (CanDeepLoad(entity, "Job|JobNoSource", deepLoadType, innerList) 
				&& entity.JobNoSource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = entity.JobNo;
				Job tmpEntity = EntityManager.LocateEntity<Job>(EntityLocator.ConstructKeyFromPkItems(typeof(Job), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.JobNoSource = tmpEntity;
				else
					entity.JobNoSource = DataRepository.JobProvider.GetByJobNo(transactionManager, entity.JobNo);		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobNoSource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.JobNoSource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.JobProvider.DeepLoad(transactionManager, entity.JobNoSource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion JobNoSource
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			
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
		/// Deep Save the entire object graph of the JobSite.Entities.JobStats object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.JobStats instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.JobStats Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.JobStats entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			
			#region JobNoSource
			if (CanDeepSave(entity, "Job|JobNoSource", deepSaveType, innerList) 
				&& entity.JobNoSource != null)
			{
				DataRepository.JobProvider.Save(transactionManager, entity.JobNoSource);
				entity.JobNo = entity.JobNoSource.JobNo;
			}
			#endregion 
			#endregion Composite Parent Properties

			// Save Root Entity through Provider
			if (!entity.IsDeleted)
				this.Save(transactionManager, entity);
			
			//used to hold DeepSave method delegates and fire after all the local children have been saved.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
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
	
	#region JobStatsChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.JobStats</c>
	///</summary>
	public enum JobStatsChildEntityTypes
	{
		
		///<summary>
		/// Composite Property for <c>Job</c> at JobNoSource
		///</summary>
		[ChildEntityType(typeof(Job))]
		Job,
		}
	
	#endregion JobStatsChildEntityTypes
	
	#region JobStatsFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;JobStatsColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsFilterBuilder : SqlFilterBuilder<JobStatsColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsFilterBuilder class.
		/// </summary>
		public JobStatsFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatsFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatsFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatsFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatsFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatsFilterBuilder
	
	#region JobStatsParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;JobStatsColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsParameterBuilder : ParameterizedSqlFilterBuilder<JobStatsColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsParameterBuilder class.
		/// </summary>
		public JobStatsParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatsParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatsParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatsParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatsParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatsParameterBuilder
	
	#region JobStatsSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;JobStatsColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class JobStatsSortBuilder : SqlSortBuilder<JobStatsColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsSqlSortBuilder class.
		/// </summary>
		public JobStatsSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion JobStatsSortBuilder
	
} // end namespace
