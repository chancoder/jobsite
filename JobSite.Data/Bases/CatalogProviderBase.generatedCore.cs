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
	/// This class is the base class for any <see cref="CatalogProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class CatalogProviderBaseCore : EntityProviderBase<JobSite.Entities.Catalog, JobSite.Entities.CatalogKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.CatalogKey key)
		{
			return Delete(transactionManager, key.Keyword, key.JobCollectiveId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_keyword">. Primary Key.</param>
		/// <param name="_jobCollectiveId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.String _keyword, System.Int32 _jobCollectiveId)
		{
			return Delete(null, _keyword, _jobCollectiveId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_keyword">. Primary Key.</param>
		/// <param name="_jobCollectiveId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.String _keyword, System.Int32 _jobCollectiveId);		
		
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
		public override JobSite.Entities.Catalog Get(TransactionManager transactionManager, JobSite.Entities.CatalogKey key, int start, int pageLength)
		{
			return GetByKeywordJobCollectiveId(transactionManager, key.Keyword, key.JobCollectiveId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public JobSite.Entities.Catalog GetByKeywordJobCollectiveId(System.String _keyword, System.Int32 _jobCollectiveId)
		{
			int count = -1;
			return GetByKeywordJobCollectiveId(null,_keyword, _jobCollectiveId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public JobSite.Entities.Catalog GetByKeywordJobCollectiveId(System.String _keyword, System.Int32 _jobCollectiveId, int start, int pageLength)
		{
			int count = -1;
			return GetByKeywordJobCollectiveId(null, _keyword, _jobCollectiveId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public JobSite.Entities.Catalog GetByKeywordJobCollectiveId(TransactionManager transactionManager, System.String _keyword, System.Int32 _jobCollectiveId)
		{
			int count = -1;
			return GetByKeywordJobCollectiveId(transactionManager, _keyword, _jobCollectiveId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public JobSite.Entities.Catalog GetByKeywordJobCollectiveId(TransactionManager transactionManager, System.String _keyword, System.Int32 _jobCollectiveId, int start, int pageLength)
		{
			int count = -1;
			return GetByKeywordJobCollectiveId(transactionManager, _keyword, _jobCollectiveId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public JobSite.Entities.Catalog GetByKeywordJobCollectiveId(System.String _keyword, System.Int32 _jobCollectiveId, int start, int pageLength, out int count)
		{
			return GetByKeywordJobCollectiveId(null, _keyword, _jobCollectiveId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCatalog_1 index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_keyword"></param>
		/// <param name="_jobCollectiveId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Catalog"/> class.</returns>
		public abstract JobSite.Entities.Catalog GetByKeywordJobCollectiveId(TransactionManager transactionManager, System.String _keyword, System.Int32 _jobCollectiveId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Catalog&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Catalog&gt;"/></returns>
		public static TList<Catalog> Fill(IDataReader reader, TList<Catalog> rows, int start, int pageLength)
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
				
				JobSite.Entities.Catalog c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Catalog")
					.Append("|").Append((System.String)reader[((int)CatalogColumn.Keyword - 1)])
					.Append("|").Append((System.Int32)reader[((int)CatalogColumn.JobCollectiveId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Catalog>(
					key.ToString(), // EntityTrackingKey
					"Catalog",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Catalog();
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
					c.Keyword = (System.String)reader[((int)CatalogColumn.Keyword - 1)];
					c.OriginalKeyword = c.Keyword;
					c.JobCollectiveId = (System.Int32)reader[((int)CatalogColumn.JobCollectiveId - 1)];
					c.OriginalJobCollectiveId = c.JobCollectiveId;
					c.Rank = (reader.IsDBNull(((int)CatalogColumn.Rank - 1)))?null:(System.Int32?)reader[((int)CatalogColumn.Rank - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Catalog"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Catalog"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Catalog entity)
		{
			if (!reader.Read()) return;
			
			entity.Keyword = (System.String)reader[((int)CatalogColumn.Keyword - 1)];
			entity.OriginalKeyword = (System.String)reader["Keyword"];
			entity.JobCollectiveId = (System.Int32)reader[((int)CatalogColumn.JobCollectiveId - 1)];
			entity.OriginalJobCollectiveId = (System.Int32)reader["JobCollectiveID"];
			entity.Rank = (reader.IsDBNull(((int)CatalogColumn.Rank - 1)))?null:(System.Int32?)reader[((int)CatalogColumn.Rank - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Catalog"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Catalog"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Catalog entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.Keyword = (System.String)dataRow["Keyword"];
			entity.OriginalKeyword = (System.String)dataRow["Keyword"];
			entity.JobCollectiveId = (System.Int32)dataRow["JobCollectiveID"];
			entity.OriginalJobCollectiveId = (System.Int32)dataRow["JobCollectiveID"];
			entity.Rank = Convert.IsDBNull(dataRow["Rank"]) ? null : (System.Int32?)dataRow["Rank"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Catalog"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Catalog Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Catalog entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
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
		/// Deep Save the entire object graph of the JobSite.Entities.Catalog object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Catalog instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Catalog Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Catalog entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region CatalogChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Catalog</c>
	///</summary>
	public enum CatalogChildEntityTypes
	{
	}
	
	#endregion CatalogChildEntityTypes
	
	#region CatalogFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;CatalogColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogFilterBuilder : SqlFilterBuilder<CatalogColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogFilterBuilder class.
		/// </summary>
		public CatalogFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the CatalogFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CatalogFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CatalogFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CatalogFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CatalogFilterBuilder
	
	#region CatalogParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;CatalogColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogParameterBuilder : ParameterizedSqlFilterBuilder<CatalogColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogParameterBuilder class.
		/// </summary>
		public CatalogParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the CatalogParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CatalogParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CatalogParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CatalogParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CatalogParameterBuilder
	
	#region CatalogSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;CatalogColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class CatalogSortBuilder : SqlSortBuilder<CatalogColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogSqlSortBuilder class.
		/// </summary>
		public CatalogSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion CatalogSortBuilder
	
} // end namespace
