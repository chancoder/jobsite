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
	/// This class is the base class for any <see cref="JobCategoryProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class JobCategoryProviderBaseCore : EntityProviderBase<JobSite.Entities.JobCategory, JobSite.Entities.JobCategoryKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.JobCategoryKey key)
		{
			return Delete(transactionManager, key.JobCategoryId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_jobCategoryId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _jobCategoryId)
		{
			return Delete(null, _jobCategoryId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategoryId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _jobCategoryId);		
		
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
		public override JobSite.Entities.JobCategory Get(TransactionManager transactionManager, JobSite.Entities.JobCategoryKey key, int start, int pageLength)
		{
			return GetByJobCategoryId(transactionManager, key.JobCategoryId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblJobCategory index.
		/// </summary>
		/// <param name="_jobCategoryId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public JobSite.Entities.JobCategory GetByJobCategoryId(System.Int32 _jobCategoryId)
		{
			int count = -1;
			return GetByJobCategoryId(null,_jobCategoryId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobCategory index.
		/// </summary>
		/// <param name="_jobCategoryId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public JobSite.Entities.JobCategory GetByJobCategoryId(System.Int32 _jobCategoryId, int start, int pageLength)
		{
			int count = -1;
			return GetByJobCategoryId(null, _jobCategoryId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobCategory index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategoryId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public JobSite.Entities.JobCategory GetByJobCategoryId(TransactionManager transactionManager, System.Int32 _jobCategoryId)
		{
			int count = -1;
			return GetByJobCategoryId(transactionManager, _jobCategoryId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobCategory index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategoryId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public JobSite.Entities.JobCategory GetByJobCategoryId(TransactionManager transactionManager, System.Int32 _jobCategoryId, int start, int pageLength)
		{
			int count = -1;
			return GetByJobCategoryId(transactionManager, _jobCategoryId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobCategory index.
		/// </summary>
		/// <param name="_jobCategoryId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public JobSite.Entities.JobCategory GetByJobCategoryId(System.Int32 _jobCategoryId, int start, int pageLength, out int count)
		{
			return GetByJobCategoryId(null, _jobCategoryId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblJobCategory index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategoryId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.JobCategory"/> class.</returns>
		public abstract JobSite.Entities.JobCategory GetByJobCategoryId(TransactionManager transactionManager, System.Int32 _jobCategoryId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;JobCategory&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;JobCategory&gt;"/></returns>
		public static TList<JobCategory> Fill(IDataReader reader, TList<JobCategory> rows, int start, int pageLength)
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
				
				JobSite.Entities.JobCategory c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("JobCategory")
					.Append("|").Append((System.Int32)reader[((int)JobCategoryColumn.JobCategoryId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<JobCategory>(
					key.ToString(), // EntityTrackingKey
					"JobCategory",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.JobCategory();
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
					c.JobCategoryId = (System.Int32)reader[((int)JobCategoryColumn.JobCategoryId - 1)];
					c.JobCategoryName = (System.String)reader[((int)JobCategoryColumn.JobCategoryName - 1)];
					c.AlternateName = (reader.IsDBNull(((int)JobCategoryColumn.AlternateName - 1)))?null:(System.String)reader[((int)JobCategoryColumn.AlternateName - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobCategory"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobCategory"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.JobCategory entity)
		{
			if (!reader.Read()) return;
			
			entity.JobCategoryId = (System.Int32)reader[((int)JobCategoryColumn.JobCategoryId - 1)];
			entity.JobCategoryName = (System.String)reader[((int)JobCategoryColumn.JobCategoryName - 1)];
			entity.AlternateName = (reader.IsDBNull(((int)JobCategoryColumn.AlternateName - 1)))?null:(System.String)reader[((int)JobCategoryColumn.AlternateName - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.JobCategory"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.JobCategory"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.JobCategory entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.JobCategoryId = (System.Int32)dataRow["JobCategoryID"];
			entity.JobCategoryName = (System.String)dataRow["JobCategoryName"];
			entity.AlternateName = Convert.IsDBNull(dataRow["AlternateName"]) ? null : (System.String)dataRow["AlternateName"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.JobCategory"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.JobCategory Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.JobCategory entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;

			#region JobCategoryIdSource	
			if (CanDeepLoad(entity, "JobCategory|JobCategoryIdSource", deepLoadType, innerList) 
				&& entity.JobCategoryIdSource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = entity.JobCategoryId;
				JobCategory tmpEntity = EntityManager.LocateEntity<JobCategory>(EntityLocator.ConstructKeyFromPkItems(typeof(JobCategory), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.JobCategoryIdSource = tmpEntity;
				else
					entity.JobCategoryIdSource = DataRepository.JobCategoryProvider.GetByJobCategoryId(transactionManager, entity.JobCategoryId);		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCategoryIdSource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.JobCategoryIdSource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.JobCategoryProvider.DeepLoad(transactionManager, entity.JobCategoryIdSource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion JobCategoryIdSource
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			// Deep load child collections  - Call GetByJobCategoryId methods when available
			
			#region JobCollection
			//Relationship Type One : Many
			if (CanDeepLoad(entity, "List<Job>|JobCollection", deepLoadType, innerList)) 
			{
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCollection' loaded. key " + entity.EntityTrackingKey);
				#endif 

				entity.JobCollection = DataRepository.JobProvider.GetByJobCategory(transactionManager, entity.JobCategoryId);

				if (deep && entity.JobCollection.Count > 0)
				{
					deepHandles.Add("JobCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<Job>) DataRepository.JobProvider.DeepLoad,
						new object[] { transactionManager, entity.JobCollection, deep, deepLoadType, childTypes, innerList }
					));
				}
			}		
			#endregion 
			
			
			#region JobCategory
			// RelationshipType.OneToOne
			if (CanDeepLoad(entity, "JobCategory|JobCategory", deepLoadType, innerList))
			{
				entity.JobCategory = DataRepository.JobCategoryProvider.GetByJobCategoryId(transactionManager, entity.JobCategoryId);
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCategory' loaded. key " + entity.EntityTrackingKey);
				#endif 

				if (deep && entity.JobCategory != null)
				{
					deepHandles.Add("JobCategory",
						new KeyValuePair<Delegate, object>((DeepLoadSingleHandle< JobCategory >) DataRepository.JobCategoryProvider.DeepLoad,
						new object[] { transactionManager, entity.JobCategory, deep, deepLoadType, childTypes, innerList }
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
		/// Deep Save the entire object graph of the JobSite.Entities.JobCategory object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.JobCategory instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.JobCategory Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.JobCategory entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			
			#region JobCategoryIdSource
			if (CanDeepSave(entity, "JobCategory|JobCategoryIdSource", deepSaveType, innerList) 
				&& entity.JobCategoryIdSource != null)
			{
				DataRepository.JobCategoryProvider.Save(transactionManager, entity.JobCategoryIdSource);
				entity.JobCategoryId = entity.JobCategoryIdSource.JobCategoryId;
			}
			#endregion 
			#endregion Composite Parent Properties

			// Save Root Entity through Provider
			if (!entity.IsDeleted)
				this.Save(transactionManager, entity);
			
			//used to hold DeepSave method delegates and fire after all the local children have been saved.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();

			#region JobCategory
			if (CanDeepSave(entity.JobCategory, "JobCategory|JobCategory", deepSaveType, innerList))
			{

				if (entity.JobCategory != null)
				{
					// update each child parent id with the real parent id (mostly used on insert)

					entity.JobCategory.JobCategoryId = entity.JobCategoryId;
					//DataRepository.JobCategoryProvider.Save(transactionManager, entity.JobCategory);
					deepHandles.Add("JobCategory",
						new KeyValuePair<Delegate, object>((DeepSaveSingleHandle< JobCategory >) DataRepository.JobCategoryProvider.DeepSave,
						new object[] { transactionManager, entity.JobCategory, deepSaveType, childTypes, innerList }
					));
				}
			} 
			#endregion 
	
			#region List<Job>
				if (CanDeepSave(entity.JobCollection, "List<Job>|JobCollection", deepSaveType, innerList)) 
				{	
					// update each child parent id with the real parent id (mostly used on insert)
					foreach(Job child in entity.JobCollection)
					{
						if(child.JobCategorySource != null)
						{
							child.JobCategory = child.JobCategorySource.JobCategoryId;
						}
						else
						{
							child.JobCategory = entity.JobCategoryId;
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
	
	#region JobCategoryChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.JobCategory</c>
	///</summary>
	public enum JobCategoryChildEntityTypes
	{
		
		///<summary>
		/// Composite Property for <c>JobCategory</c> at JobCategoryIdSource
		///</summary>
		[ChildEntityType(typeof(JobCategory))]
		JobCategory,
	
		///<summary>
		/// Collection of <c>JobCategory</c> as OneToMany for JobCollection
		///</summary>
		[ChildEntityType(typeof(TList<Job>))]
		JobCollection,
	}
	
	#endregion JobCategoryChildEntityTypes
	
	#region JobCategoryFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;JobCategoryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryFilterBuilder : SqlFilterBuilder<JobCategoryColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilterBuilder class.
		/// </summary>
		public JobCategoryFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobCategoryFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobCategoryFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobCategoryFilterBuilder
	
	#region JobCategoryParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;JobCategoryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryParameterBuilder : ParameterizedSqlFilterBuilder<JobCategoryColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryParameterBuilder class.
		/// </summary>
		public JobCategoryParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobCategoryParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobCategoryParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobCategoryParameterBuilder
	
	#region JobCategorySortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;JobCategoryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class JobCategorySortBuilder : SqlSortBuilder<JobCategoryColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategorySqlSortBuilder class.
		/// </summary>
		public JobCategorySortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion JobCategorySortBuilder
	
} // end namespace
