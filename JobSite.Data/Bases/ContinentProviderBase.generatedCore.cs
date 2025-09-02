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
	/// This class is the base class for any <see cref="ContinentProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class ContinentProviderBaseCore : EntityProviderBase<JobSite.Entities.Continent, JobSite.Entities.ContinentKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.ContinentKey key)
		{
			return Delete(transactionManager, key.ContinentId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_continentId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _continentId)
		{
			return Delete(null, _continentId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_continentId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _continentId);		
		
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
		public override JobSite.Entities.Continent Get(TransactionManager transactionManager, JobSite.Entities.ContinentKey key, int start, int pageLength)
		{
			return GetByContinentId(transactionManager, key.ContinentId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblContinent index.
		/// </summary>
		/// <param name="_continentId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public JobSite.Entities.Continent GetByContinentId(System.Int32 _continentId)
		{
			int count = -1;
			return GetByContinentId(null,_continentId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblContinent index.
		/// </summary>
		/// <param name="_continentId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public JobSite.Entities.Continent GetByContinentId(System.Int32 _continentId, int start, int pageLength)
		{
			int count = -1;
			return GetByContinentId(null, _continentId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblContinent index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_continentId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public JobSite.Entities.Continent GetByContinentId(TransactionManager transactionManager, System.Int32 _continentId)
		{
			int count = -1;
			return GetByContinentId(transactionManager, _continentId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblContinent index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_continentId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public JobSite.Entities.Continent GetByContinentId(TransactionManager transactionManager, System.Int32 _continentId, int start, int pageLength)
		{
			int count = -1;
			return GetByContinentId(transactionManager, _continentId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblContinent index.
		/// </summary>
		/// <param name="_continentId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public JobSite.Entities.Continent GetByContinentId(System.Int32 _continentId, int start, int pageLength, out int count)
		{
			return GetByContinentId(null, _continentId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblContinent index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_continentId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Continent"/> class.</returns>
		public abstract JobSite.Entities.Continent GetByContinentId(TransactionManager transactionManager, System.Int32 _continentId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Continent&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Continent&gt;"/></returns>
		public static TList<Continent> Fill(IDataReader reader, TList<Continent> rows, int start, int pageLength)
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
				
				JobSite.Entities.Continent c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Continent")
					.Append("|").Append((System.Int32)reader[((int)ContinentColumn.ContinentId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Continent>(
					key.ToString(), // EntityTrackingKey
					"Continent",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Continent();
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
					c.ContinentId = (System.Int32)reader[((int)ContinentColumn.ContinentId - 1)];
					c.ContinentName = (System.String)reader[((int)ContinentColumn.ContinentName - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Continent"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Continent"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Continent entity)
		{
			if (!reader.Read()) return;
			
			entity.ContinentId = (System.Int32)reader[((int)ContinentColumn.ContinentId - 1)];
			entity.ContinentName = (System.String)reader[((int)ContinentColumn.ContinentName - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Continent"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Continent"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Continent entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.ContinentId = (System.Int32)dataRow["ContinentID"];
			entity.ContinentName = (System.String)dataRow["ContinentName"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Continent"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Continent Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Continent entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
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
		/// Deep Save the entire object graph of the JobSite.Entities.Continent object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Continent instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Continent Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Continent entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region ContinentChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Continent</c>
	///</summary>
	public enum ContinentChildEntityTypes
	{
	}
	
	#endregion ContinentChildEntityTypes
	
	#region ContinentFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;ContinentColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentFilterBuilder : SqlFilterBuilder<ContinentColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentFilterBuilder class.
		/// </summary>
		public ContinentFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ContinentFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ContinentFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ContinentFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ContinentFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ContinentFilterBuilder
	
	#region ContinentParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;ContinentColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentParameterBuilder : ParameterizedSqlFilterBuilder<ContinentColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentParameterBuilder class.
		/// </summary>
		public ContinentParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ContinentParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ContinentParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ContinentParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ContinentParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ContinentParameterBuilder
	
	#region ContinentSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;ContinentColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class ContinentSortBuilder : SqlSortBuilder<ContinentColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentSqlSortBuilder class.
		/// </summary>
		public ContinentSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion ContinentSortBuilder
	
} // end namespace
