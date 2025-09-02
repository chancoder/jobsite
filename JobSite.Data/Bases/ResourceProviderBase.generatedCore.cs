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
	/// This class is the base class for any <see cref="ResourceProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class ResourceProviderBaseCore : EntityProviderBase<JobSite.Entities.Resource, JobSite.Entities.ResourceKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.ResourceKey key)
		{
			return Delete(transactionManager, key.ResourceName, key.ResourceCulture, key.ResourceSiteId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_resourceName">. Primary Key.</param>
		/// <param name="_resourceCulture">. Primary Key.</param>
		/// <param name="_resourceSiteId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId)
		{
			return Delete(null, _resourceName, _resourceCulture, _resourceSiteId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_resourceName">. Primary Key.</param>
		/// <param name="_resourceCulture">. Primary Key.</param>
		/// <param name="_resourceSiteId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId);		
		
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
		public override JobSite.Entities.Resource Get(TransactionManager transactionManager, JobSite.Entities.ResourceKey key, int start, int pageLength)
		{
			return GetByResourceNameResourceCultureResourceSiteId(transactionManager, key.ResourceName, key.ResourceCulture, key.ResourceSiteId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblResource index.
		/// </summary>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId)
		{
			int count = -1;
			return GetByResourceNameResourceCultureResourceSiteId(null,_resourceName, _resourceCulture, _resourceSiteId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblResource index.
		/// </summary>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId, int start, int pageLength)
		{
			int count = -1;
			return GetByResourceNameResourceCultureResourceSiteId(null, _resourceName, _resourceCulture, _resourceSiteId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblResource index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(TransactionManager transactionManager, System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId)
		{
			int count = -1;
			return GetByResourceNameResourceCultureResourceSiteId(transactionManager, _resourceName, _resourceCulture, _resourceSiteId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblResource index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(TransactionManager transactionManager, System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId, int start, int pageLength)
		{
			int count = -1;
			return GetByResourceNameResourceCultureResourceSiteId(transactionManager, _resourceName, _resourceCulture, _resourceSiteId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblResource index.
		/// </summary>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId, int start, int pageLength, out int count)
		{
			return GetByResourceNameResourceCultureResourceSiteId(null, _resourceName, _resourceCulture, _resourceSiteId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblResource index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_resourceName"></param>
		/// <param name="_resourceCulture"></param>
		/// <param name="_resourceSiteId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Resource"/> class.</returns>
		public abstract JobSite.Entities.Resource GetByResourceNameResourceCultureResourceSiteId(TransactionManager transactionManager, System.String _resourceName, System.String _resourceCulture, System.Int32 _resourceSiteId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Resource&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Resource&gt;"/></returns>
		public static TList<Resource> Fill(IDataReader reader, TList<Resource> rows, int start, int pageLength)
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
				
				JobSite.Entities.Resource c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Resource")
					.Append("|").Append((System.String)reader[((int)ResourceColumn.ResourceName - 1)])
					.Append("|").Append((System.String)reader[((int)ResourceColumn.ResourceCulture - 1)])
					.Append("|").Append((System.Int32)reader[((int)ResourceColumn.ResourceSiteId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Resource>(
					key.ToString(), // EntityTrackingKey
					"Resource",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Resource();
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
					c.ResourceName = (System.String)reader[((int)ResourceColumn.ResourceName - 1)];
					c.OriginalResourceName = c.ResourceName;
					c.ResourceValue = (reader.IsDBNull(((int)ResourceColumn.ResourceValue - 1)))?null:(System.String)reader[((int)ResourceColumn.ResourceValue - 1)];
					c.ResourceCulture = (System.String)reader[((int)ResourceColumn.ResourceCulture - 1)];
					c.OriginalResourceCulture = c.ResourceCulture;
					c.ResourceSiteId = (System.Int32)reader[((int)ResourceColumn.ResourceSiteId - 1)];
					c.OriginalResourceSiteId = c.ResourceSiteId;
					c.ResourceTextValue = (reader.IsDBNull(((int)ResourceColumn.ResourceTextValue - 1)))?null:(System.String)reader[((int)ResourceColumn.ResourceTextValue - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Resource"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Resource"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Resource entity)
		{
			if (!reader.Read()) return;
			
			entity.ResourceName = (System.String)reader[((int)ResourceColumn.ResourceName - 1)];
			entity.OriginalResourceName = (System.String)reader["ResourceName"];
			entity.ResourceValue = (reader.IsDBNull(((int)ResourceColumn.ResourceValue - 1)))?null:(System.String)reader[((int)ResourceColumn.ResourceValue - 1)];
			entity.ResourceCulture = (System.String)reader[((int)ResourceColumn.ResourceCulture - 1)];
			entity.OriginalResourceCulture = (System.String)reader["ResourceCulture"];
			entity.ResourceSiteId = (System.Int32)reader[((int)ResourceColumn.ResourceSiteId - 1)];
			entity.OriginalResourceSiteId = (System.Int32)reader["ResourceSiteID"];
			entity.ResourceTextValue = (reader.IsDBNull(((int)ResourceColumn.ResourceTextValue - 1)))?null:(System.String)reader[((int)ResourceColumn.ResourceTextValue - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Resource"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Resource"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Resource entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.ResourceName = (System.String)dataRow["ResourceName"];
			entity.OriginalResourceName = (System.String)dataRow["ResourceName"];
			entity.ResourceValue = Convert.IsDBNull(dataRow["ResourceValue"]) ? null : (System.String)dataRow["ResourceValue"];
			entity.ResourceCulture = (System.String)dataRow["ResourceCulture"];
			entity.OriginalResourceCulture = (System.String)dataRow["ResourceCulture"];
			entity.ResourceSiteId = (System.Int32)dataRow["ResourceSiteID"];
			entity.OriginalResourceSiteId = (System.Int32)dataRow["ResourceSiteID"];
			entity.ResourceTextValue = Convert.IsDBNull(dataRow["ResourceTextValue"]) ? null : (System.String)dataRow["ResourceTextValue"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Resource"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Resource Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Resource entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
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
		/// Deep Save the entire object graph of the JobSite.Entities.Resource object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Resource instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Resource Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Resource entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region ResourceChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Resource</c>
	///</summary>
	public enum ResourceChildEntityTypes
	{
	}
	
	#endregion ResourceChildEntityTypes
	
	#region ResourceFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;ResourceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceFilterBuilder : SqlFilterBuilder<ResourceColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceFilterBuilder class.
		/// </summary>
		public ResourceFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ResourceFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ResourceFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ResourceFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ResourceFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ResourceFilterBuilder
	
	#region ResourceParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;ResourceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceParameterBuilder : ParameterizedSqlFilterBuilder<ResourceColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceParameterBuilder class.
		/// </summary>
		public ResourceParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ResourceParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ResourceParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ResourceParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ResourceParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ResourceParameterBuilder
	
	#region ResourceSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;ResourceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class ResourceSortBuilder : SqlSortBuilder<ResourceColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceSqlSortBuilder class.
		/// </summary>
		public ResourceSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion ResourceSortBuilder
	
} // end namespace
