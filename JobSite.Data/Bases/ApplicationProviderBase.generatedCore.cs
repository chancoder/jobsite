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
	/// This class is the base class for any <see cref="ApplicationProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class ApplicationProviderBaseCore : EntityProviderBase<JobSite.Entities.Application, JobSite.Entities.ApplicationKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.ApplicationKey key)
		{
			return Delete(transactionManager, key.ApplicationId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_applicationId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _applicationId)
		{
			return Delete(null, _applicationId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_applicationId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _applicationId);		
		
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
		public override JobSite.Entities.Application Get(TransactionManager transactionManager, JobSite.Entities.ApplicationKey key, int start, int pageLength)
		{
			return GetByApplicationId(transactionManager, key.ApplicationId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblApplication index.
		/// </summary>
		/// <param name="_applicationId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public JobSite.Entities.Application GetByApplicationId(System.Int32 _applicationId)
		{
			int count = -1;
			return GetByApplicationId(null,_applicationId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblApplication index.
		/// </summary>
		/// <param name="_applicationId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public JobSite.Entities.Application GetByApplicationId(System.Int32 _applicationId, int start, int pageLength)
		{
			int count = -1;
			return GetByApplicationId(null, _applicationId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblApplication index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_applicationId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public JobSite.Entities.Application GetByApplicationId(TransactionManager transactionManager, System.Int32 _applicationId)
		{
			int count = -1;
			return GetByApplicationId(transactionManager, _applicationId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblApplication index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_applicationId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public JobSite.Entities.Application GetByApplicationId(TransactionManager transactionManager, System.Int32 _applicationId, int start, int pageLength)
		{
			int count = -1;
			return GetByApplicationId(transactionManager, _applicationId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblApplication index.
		/// </summary>
		/// <param name="_applicationId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public JobSite.Entities.Application GetByApplicationId(System.Int32 _applicationId, int start, int pageLength, out int count)
		{
			return GetByApplicationId(null, _applicationId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblApplication index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_applicationId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Application"/> class.</returns>
		public abstract JobSite.Entities.Application GetByApplicationId(TransactionManager transactionManager, System.Int32 _applicationId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Application&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Application&gt;"/></returns>
		public static TList<Application> Fill(IDataReader reader, TList<Application> rows, int start, int pageLength)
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
				
				JobSite.Entities.Application c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Application")
					.Append("|").Append((System.Int32)reader[((int)ApplicationColumn.ApplicationId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Application>(
					key.ToString(), // EntityTrackingKey
					"Application",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Application();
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
					c.ApplicationId = (System.Int32)reader[((int)ApplicationColumn.ApplicationId - 1)];
					c.ApplicationUserId = (System.Int32)reader[((int)ApplicationColumn.ApplicationUserId - 1)];
					c.ApplicationEmpNo = (System.Int32)reader[((int)ApplicationColumn.ApplicationEmpNo - 1)];
					c.ApplicationJobNo = (System.Int32)reader[((int)ApplicationColumn.ApplicationJobNo - 1)];
					c.ApplicationDate = (System.DateTime)reader[((int)ApplicationColumn.ApplicationDate - 1)];
					c.ApplicationStatus = (System.Int32)reader[((int)ApplicationColumn.ApplicationStatus - 1)];
					c.IsCompleted = (System.Boolean)reader[((int)ApplicationColumn.IsCompleted - 1)];
					c.ApplicatonType = (reader.IsDBNull(((int)ApplicationColumn.ApplicatonType - 1)))?null:(System.Int32?)reader[((int)ApplicationColumn.ApplicatonType - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Application"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Application"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Application entity)
		{
			if (!reader.Read()) return;
			
			entity.ApplicationId = (System.Int32)reader[((int)ApplicationColumn.ApplicationId - 1)];
			entity.ApplicationUserId = (System.Int32)reader[((int)ApplicationColumn.ApplicationUserId - 1)];
			entity.ApplicationEmpNo = (System.Int32)reader[((int)ApplicationColumn.ApplicationEmpNo - 1)];
			entity.ApplicationJobNo = (System.Int32)reader[((int)ApplicationColumn.ApplicationJobNo - 1)];
			entity.ApplicationDate = (System.DateTime)reader[((int)ApplicationColumn.ApplicationDate - 1)];
			entity.ApplicationStatus = (System.Int32)reader[((int)ApplicationColumn.ApplicationStatus - 1)];
			entity.IsCompleted = (System.Boolean)reader[((int)ApplicationColumn.IsCompleted - 1)];
			entity.ApplicatonType = (reader.IsDBNull(((int)ApplicationColumn.ApplicatonType - 1)))?null:(System.Int32?)reader[((int)ApplicationColumn.ApplicatonType - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Application"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Application"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Application entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.ApplicationId = (System.Int32)dataRow["ApplicationID"];
			entity.ApplicationUserId = (System.Int32)dataRow["ApplicationUserID"];
			entity.ApplicationEmpNo = (System.Int32)dataRow["ApplicationEmpNo"];
			entity.ApplicationJobNo = (System.Int32)dataRow["ApplicationJobNo"];
			entity.ApplicationDate = (System.DateTime)dataRow["ApplicationDate"];
			entity.ApplicationStatus = (System.Int32)dataRow["ApplicationStatus"];
			entity.IsCompleted = (System.Boolean)dataRow["IsCompleted"];
			entity.ApplicatonType = Convert.IsDBNull(dataRow["ApplicatonType"]) ? null : (System.Int32?)dataRow["ApplicatonType"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Application"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Application Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Application entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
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
		/// Deep Save the entire object graph of the JobSite.Entities.Application object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Application instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Application Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Application entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region ApplicationChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Application</c>
	///</summary>
	public enum ApplicationChildEntityTypes
	{
	}
	
	#endregion ApplicationChildEntityTypes
	
	#region ApplicationFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;ApplicationColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Application"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ApplicationFilterBuilder : SqlFilterBuilder<ApplicationColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ApplicationFilterBuilder class.
		/// </summary>
		public ApplicationFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ApplicationFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ApplicationFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ApplicationFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ApplicationFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ApplicationFilterBuilder
	
	#region ApplicationParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;ApplicationColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Application"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ApplicationParameterBuilder : ParameterizedSqlFilterBuilder<ApplicationColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ApplicationParameterBuilder class.
		/// </summary>
		public ApplicationParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the ApplicationParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ApplicationParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ApplicationParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ApplicationParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ApplicationParameterBuilder
	
	#region ApplicationSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;ApplicationColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Application"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class ApplicationSortBuilder : SqlSortBuilder<ApplicationColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ApplicationSqlSortBuilder class.
		/// </summary>
		public ApplicationSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion ApplicationSortBuilder
	
} // end namespace
