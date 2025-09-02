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
	/// This class is the base class for any <see cref="CountryProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class CountryProviderBaseCore : EntityProviderBase<JobSite.Entities.Country, JobSite.Entities.CountryKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.CountryKey key)
		{
			return Delete(transactionManager, key.CountryNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_countryNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _countryNo)
		{
			return Delete(null, _countryNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_countryNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _countryNo);		
		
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
		public override JobSite.Entities.Country Get(TransactionManager transactionManager, JobSite.Entities.CountryKey key, int start, int pageLength)
		{
			return GetByCountryNo(transactionManager, key.CountryNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblCountry index.
		/// </summary>
		/// <param name="_countryNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public JobSite.Entities.Country GetByCountryNo(System.Int32 _countryNo)
		{
			int count = -1;
			return GetByCountryNo(null,_countryNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCountry index.
		/// </summary>
		/// <param name="_countryNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public JobSite.Entities.Country GetByCountryNo(System.Int32 _countryNo, int start, int pageLength)
		{
			int count = -1;
			return GetByCountryNo(null, _countryNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCountry index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_countryNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public JobSite.Entities.Country GetByCountryNo(TransactionManager transactionManager, System.Int32 _countryNo)
		{
			int count = -1;
			return GetByCountryNo(transactionManager, _countryNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCountry index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_countryNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public JobSite.Entities.Country GetByCountryNo(TransactionManager transactionManager, System.Int32 _countryNo, int start, int pageLength)
		{
			int count = -1;
			return GetByCountryNo(transactionManager, _countryNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCountry index.
		/// </summary>
		/// <param name="_countryNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public JobSite.Entities.Country GetByCountryNo(System.Int32 _countryNo, int start, int pageLength, out int count)
		{
			return GetByCountryNo(null, _countryNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblCountry index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_countryNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Country"/> class.</returns>
		public abstract JobSite.Entities.Country GetByCountryNo(TransactionManager transactionManager, System.Int32 _countryNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Country&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Country&gt;"/></returns>
		public static TList<Country> Fill(IDataReader reader, TList<Country> rows, int start, int pageLength)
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
				
				JobSite.Entities.Country c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Country")
					.Append("|").Append((System.Int32)reader[((int)CountryColumn.CountryNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Country>(
					key.ToString(), // EntityTrackingKey
					"Country",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Country();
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
					c.CountryNo = (System.Int32)reader[((int)CountryColumn.CountryNo - 1)];
					c.CountryCode = (reader.IsDBNull(((int)CountryColumn.CountryCode - 1)))?null:(System.String)reader[((int)CountryColumn.CountryCode - 1)];
					c.Released = (System.String)reader[((int)CountryColumn.Released - 1)];
					c.CountryName = (reader.IsDBNull(((int)CountryColumn.CountryName - 1)))?null:(System.String)reader[((int)CountryColumn.CountryName - 1)];
					c.CountrySort = (reader.IsDBNull(((int)CountryColumn.CountrySort - 1)))?null:(System.Int32?)reader[((int)CountryColumn.CountrySort - 1)];
					c.VatCode = (System.String)reader[((int)CountryColumn.VatCode - 1)];
					c.Currency = (System.String)reader[((int)CountryColumn.Currency - 1)];
					c.Continent = (System.Int32)reader[((int)CountryColumn.Continent - 1)];
					c.DialCode = (reader.IsDBNull(((int)CountryColumn.DialCode - 1)))?null:(System.Int32?)reader[((int)CountryColumn.DialCode - 1)];
					c.HasPostalCodes = (System.Boolean)reader[((int)CountryColumn.HasPostalCodes - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Country"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Country"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Country entity)
		{
			if (!reader.Read()) return;
			
			entity.CountryNo = (System.Int32)reader[((int)CountryColumn.CountryNo - 1)];
			entity.CountryCode = (reader.IsDBNull(((int)CountryColumn.CountryCode - 1)))?null:(System.String)reader[((int)CountryColumn.CountryCode - 1)];
			entity.Released = (System.String)reader[((int)CountryColumn.Released - 1)];
			entity.CountryName = (reader.IsDBNull(((int)CountryColumn.CountryName - 1)))?null:(System.String)reader[((int)CountryColumn.CountryName - 1)];
			entity.CountrySort = (reader.IsDBNull(((int)CountryColumn.CountrySort - 1)))?null:(System.Int32?)reader[((int)CountryColumn.CountrySort - 1)];
			entity.VatCode = (System.String)reader[((int)CountryColumn.VatCode - 1)];
			entity.Currency = (System.String)reader[((int)CountryColumn.Currency - 1)];
			entity.Continent = (System.Int32)reader[((int)CountryColumn.Continent - 1)];
			entity.DialCode = (reader.IsDBNull(((int)CountryColumn.DialCode - 1)))?null:(System.Int32?)reader[((int)CountryColumn.DialCode - 1)];
			entity.HasPostalCodes = (System.Boolean)reader[((int)CountryColumn.HasPostalCodes - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Country"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Country"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Country entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.CountryNo = (System.Int32)dataRow["CountryNo"];
			entity.CountryCode = Convert.IsDBNull(dataRow["CountryCode"]) ? null : (System.String)dataRow["CountryCode"];
			entity.Released = (System.String)dataRow["Released"];
			entity.CountryName = Convert.IsDBNull(dataRow["CountryName"]) ? null : (System.String)dataRow["CountryName"];
			entity.CountrySort = Convert.IsDBNull(dataRow["CountrySort"]) ? null : (System.Int32?)dataRow["CountrySort"];
			entity.VatCode = (System.String)dataRow["VatCode"];
			entity.Currency = (System.String)dataRow["Currency"];
			entity.Continent = (System.Int32)dataRow["Continent"];
			entity.DialCode = Convert.IsDBNull(dataRow["DialCode"]) ? null : (System.Int32?)dataRow["DialCode"];
			entity.HasPostalCodes = (System.Boolean)dataRow["HasPostalCodes"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Country"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Country Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Country entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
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
		/// Deep Save the entire object graph of the JobSite.Entities.Country object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Country instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Country Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Country entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region CountryChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Country</c>
	///</summary>
	public enum CountryChildEntityTypes
	{
	}
	
	#endregion CountryChildEntityTypes
	
	#region CountryFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;CountryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Country"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CountryFilterBuilder : SqlFilterBuilder<CountryColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CountryFilterBuilder class.
		/// </summary>
		public CountryFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the CountryFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CountryFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CountryFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CountryFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CountryFilterBuilder
	
	#region CountryParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;CountryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Country"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CountryParameterBuilder : ParameterizedSqlFilterBuilder<CountryColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CountryParameterBuilder class.
		/// </summary>
		public CountryParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the CountryParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CountryParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CountryParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CountryParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CountryParameterBuilder
	
	#region CountrySortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;CountryColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Country"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class CountrySortBuilder : SqlSortBuilder<CountryColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CountrySqlSortBuilder class.
		/// </summary>
		public CountrySortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion CountrySortBuilder
	
} // end namespace
