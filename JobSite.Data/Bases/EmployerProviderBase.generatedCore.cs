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
	/// This class is the base class for any <see cref="EmployerProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class EmployerProviderBaseCore : EntityProviderBase<JobSite.Entities.Employer, JobSite.Entities.EmployerKey>
	{		
		#region Get from Many To Many Relationship Functions
		#region GetByUserIdFromTbxEmpUser
		
		/// <summary>
		///		Gets tblEmployer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="_userId"></param>
		/// <returns>Returns a typed collection of Employer objects.</returns>
		public TList<Employer> GetByUserIdFromTbxEmpUser(System.Int32 _userId)
		{
			int count = -1;
			return GetByUserIdFromTbxEmpUser(null,_userId, 0, int.MaxValue, out count);
			
		}
		
		/// <summary>
		///		Gets JobSite.Entities.Employer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of Employer objects.</returns>
		public TList<Employer> GetByUserIdFromTbxEmpUser(System.Int32 _userId, int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdFromTbxEmpUser(null, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets Employer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblEmployer objects.</returns>
		public TList<Employer> GetByUserIdFromTbxEmpUser(TransactionManager transactionManager, System.Int32 _userId)
		{
			int count = -1;
			return GetByUserIdFromTbxEmpUser(transactionManager, _userId, 0, int.MaxValue, out count);
		}
		
		
		/// <summary>
		///		Gets Employer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblEmployer objects.</returns>
		public TList<Employer> GetByUserIdFromTbxEmpUser(TransactionManager transactionManager, System.Int32 _userId,int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdFromTbxEmpUser(transactionManager, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets Employer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblEmployer objects.</returns>
		public TList<Employer> GetByUserIdFromTbxEmpUser(System.Int32 _userId,int start, int pageLength, out int count)
		{
			
			return GetByUserIdFromTbxEmpUser(null, _userId, start, pageLength, out count);
		}


		/// <summary>
		///		Gets tblEmployer objects from the datasource by UserID in the
		///		tbxEmpUser table. Table tblEmployer is related to table tblUser
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of Employer objects.</returns>
		public abstract TList<Employer> GetByUserIdFromTbxEmpUser(TransactionManager transactionManager,System.Int32 _userId, int start, int pageLength, out int count);
		
		#endregion GetByUserIdFromTbxEmpUser
		
		#endregion	
		
		#region Delete Methods

		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to delete.</param>
		/// <returns>Returns true if operation suceeded.</returns>
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.EmployerKey key)
		{
			return Delete(transactionManager, key.EmpNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_empNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _empNo)
		{
			return Delete(null, _empNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _empNo);		
		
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
		public override JobSite.Entities.Employer Get(TransactionManager transactionManager, JobSite.Entities.EmployerKey key, int start, int pageLength)
		{
			return GetByEmpNo(transactionManager, key.EmpNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_Employer index.
		/// </summary>
		/// <param name="_empNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public JobSite.Entities.Employer GetByEmpNo(System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(null,_empNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Employer index.
		/// </summary>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public JobSite.Entities.Employer GetByEmpNo(System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNo(null, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Employer index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public JobSite.Entities.Employer GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Employer index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public JobSite.Entities.Employer GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Employer index.
		/// </summary>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public JobSite.Entities.Employer GetByEmpNo(System.Int32 _empNo, int start, int pageLength, out int count)
		{
			return GetByEmpNo(null, _empNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Employer index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Employer"/> class.</returns>
		public abstract JobSite.Entities.Employer GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Employer&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Employer&gt;"/></returns>
		public static TList<Employer> Fill(IDataReader reader, TList<Employer> rows, int start, int pageLength)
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
				
				JobSite.Entities.Employer c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Employer")
					.Append("|").Append((System.Int32)reader[((int)EmployerColumn.EmpNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Employer>(
					key.ToString(), // EntityTrackingKey
					"Employer",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Employer();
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
					c.EmpNo = (System.Int32)reader[((int)EmployerColumn.EmpNo - 1)];
					c.OriginalEmpNo = c.EmpNo;
					c.EmpName = (System.String)reader[((int)EmployerColumn.EmpName - 1)];
					c.EmpAddress1 = (reader.IsDBNull(((int)EmployerColumn.EmpAddress1 - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpAddress1 - 1)];
					c.EmpAddress2 = (reader.IsDBNull(((int)EmployerColumn.EmpAddress2 - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpAddress2 - 1)];
					c.EmpTown = (reader.IsDBNull(((int)EmployerColumn.EmpTown - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpTown - 1)];
					c.EmpPostCode = (reader.IsDBNull(((int)EmployerColumn.EmpPostCode - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpPostCode - 1)];
					c.EmpLat = (reader.IsDBNull(((int)EmployerColumn.EmpLat - 1)))?null:(System.Double?)reader[((int)EmployerColumn.EmpLat - 1)];
					c.EmpLng = (reader.IsDBNull(((int)EmployerColumn.EmpLng - 1)))?null:(System.Double?)reader[((int)EmployerColumn.EmpLng - 1)];
					c.EmpCountry = (reader.IsDBNull(((int)EmployerColumn.EmpCountry - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.EmpCountry - 1)];
					c.EmpTelephone = (reader.IsDBNull(((int)EmployerColumn.EmpTelephone - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpTelephone - 1)];
					c.EmpFax = (reader.IsDBNull(((int)EmployerColumn.EmpFax - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpFax - 1)];
					c.EmpEmail = (reader.IsDBNull(((int)EmployerColumn.EmpEmail - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpEmail - 1)];
					c.EmpWebsite = (reader.IsDBNull(((int)EmployerColumn.EmpWebsite - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpWebsite - 1)];
					c.EmpDetails = (reader.IsDBNull(((int)EmployerColumn.EmpDetails - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpDetails - 1)];
					c.EmpSiteId = (reader.IsDBNull(((int)EmployerColumn.EmpSiteId - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.EmpSiteId - 1)];
					c.CreatedBy = (System.Int32)reader[((int)EmployerColumn.CreatedBy - 1)];
					c.CreatedDate = (System.DateTime)reader[((int)EmployerColumn.CreatedDate - 1)];
					c.ChangedBy = (reader.IsDBNull(((int)EmployerColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.ChangedBy - 1)];
					c.ChangedDate = (reader.IsDBNull(((int)EmployerColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)EmployerColumn.ChangedDate - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Employer"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Employer"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Employer entity)
		{
			if (!reader.Read()) return;
			
			entity.EmpNo = (System.Int32)reader[((int)EmployerColumn.EmpNo - 1)];
			entity.OriginalEmpNo = (System.Int32)reader["EmpNo"];
			entity.EmpName = (System.String)reader[((int)EmployerColumn.EmpName - 1)];
			entity.EmpAddress1 = (reader.IsDBNull(((int)EmployerColumn.EmpAddress1 - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpAddress1 - 1)];
			entity.EmpAddress2 = (reader.IsDBNull(((int)EmployerColumn.EmpAddress2 - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpAddress2 - 1)];
			entity.EmpTown = (reader.IsDBNull(((int)EmployerColumn.EmpTown - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpTown - 1)];
			entity.EmpPostCode = (reader.IsDBNull(((int)EmployerColumn.EmpPostCode - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpPostCode - 1)];
			entity.EmpLat = (reader.IsDBNull(((int)EmployerColumn.EmpLat - 1)))?null:(System.Double?)reader[((int)EmployerColumn.EmpLat - 1)];
			entity.EmpLng = (reader.IsDBNull(((int)EmployerColumn.EmpLng - 1)))?null:(System.Double?)reader[((int)EmployerColumn.EmpLng - 1)];
			entity.EmpCountry = (reader.IsDBNull(((int)EmployerColumn.EmpCountry - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.EmpCountry - 1)];
			entity.EmpTelephone = (reader.IsDBNull(((int)EmployerColumn.EmpTelephone - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpTelephone - 1)];
			entity.EmpFax = (reader.IsDBNull(((int)EmployerColumn.EmpFax - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpFax - 1)];
			entity.EmpEmail = (reader.IsDBNull(((int)EmployerColumn.EmpEmail - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpEmail - 1)];
			entity.EmpWebsite = (reader.IsDBNull(((int)EmployerColumn.EmpWebsite - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpWebsite - 1)];
			entity.EmpDetails = (reader.IsDBNull(((int)EmployerColumn.EmpDetails - 1)))?null:(System.String)reader[((int)EmployerColumn.EmpDetails - 1)];
			entity.EmpSiteId = (reader.IsDBNull(((int)EmployerColumn.EmpSiteId - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.EmpSiteId - 1)];
			entity.CreatedBy = (System.Int32)reader[((int)EmployerColumn.CreatedBy - 1)];
			entity.CreatedDate = (System.DateTime)reader[((int)EmployerColumn.CreatedDate - 1)];
			entity.ChangedBy = (reader.IsDBNull(((int)EmployerColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)EmployerColumn.ChangedBy - 1)];
			entity.ChangedDate = (reader.IsDBNull(((int)EmployerColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)EmployerColumn.ChangedDate - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Employer"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Employer"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Employer entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.EmpNo = (System.Int32)dataRow["EmpNo"];
			entity.OriginalEmpNo = (System.Int32)dataRow["EmpNo"];
			entity.EmpName = (System.String)dataRow["EmpName"];
			entity.EmpAddress1 = Convert.IsDBNull(dataRow["EmpAddress1"]) ? null : (System.String)dataRow["EmpAddress1"];
			entity.EmpAddress2 = Convert.IsDBNull(dataRow["EmpAddress2"]) ? null : (System.String)dataRow["EmpAddress2"];
			entity.EmpTown = Convert.IsDBNull(dataRow["EmpTown"]) ? null : (System.String)dataRow["EmpTown"];
			entity.EmpPostCode = Convert.IsDBNull(dataRow["EmpPostCode"]) ? null : (System.String)dataRow["EmpPostCode"];
			entity.EmpLat = Convert.IsDBNull(dataRow["EmpLat"]) ? null : (System.Double?)dataRow["EmpLat"];
			entity.EmpLng = Convert.IsDBNull(dataRow["EmpLng"]) ? null : (System.Double?)dataRow["EmpLng"];
			entity.EmpCountry = Convert.IsDBNull(dataRow["EmpCountry"]) ? null : (System.Int32?)dataRow["EmpCountry"];
			entity.EmpTelephone = Convert.IsDBNull(dataRow["EmpTelephone"]) ? null : (System.String)dataRow["EmpTelephone"];
			entity.EmpFax = Convert.IsDBNull(dataRow["EmpFax"]) ? null : (System.String)dataRow["EmpFax"];
			entity.EmpEmail = Convert.IsDBNull(dataRow["EmpEmail"]) ? null : (System.String)dataRow["EmpEmail"];
			entity.EmpWebsite = Convert.IsDBNull(dataRow["EmpWebsite"]) ? null : (System.String)dataRow["EmpWebsite"];
			entity.EmpDetails = Convert.IsDBNull(dataRow["EmpDetails"]) ? null : (System.String)dataRow["EmpDetails"];
			entity.EmpSiteId = Convert.IsDBNull(dataRow["EmpSiteID"]) ? null : (System.Int32?)dataRow["EmpSiteID"];
			entity.CreatedBy = (System.Int32)dataRow["CreatedBy"];
			entity.CreatedDate = (System.DateTime)dataRow["CreatedDate"];
			entity.ChangedBy = Convert.IsDBNull(dataRow["ChangedBy"]) ? null : (System.Int32?)dataRow["ChangedBy"];
			entity.ChangedDate = Convert.IsDBNull(dataRow["ChangedDate"]) ? null : (System.DateTime?)dataRow["ChangedDate"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Employer"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Employer Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Employer entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			// Deep load child collections  - Call GetByEmpNo methods when available
			
			#region JobCollection
			//Relationship Type One : Many
			if (CanDeepLoad(entity, "List<Job>|JobCollection", deepLoadType, innerList)) 
			{
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCollection' loaded. key " + entity.EntityTrackingKey);
				#endif 

				entity.JobCollection = DataRepository.JobProvider.GetByEmpNo(transactionManager, entity.EmpNo);

				if (deep && entity.JobCollection.Count > 0)
				{
					deepHandles.Add("JobCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<Job>) DataRepository.JobProvider.DeepLoad,
						new object[] { transactionManager, entity.JobCollection, deep, deepLoadType, childTypes, innerList }
					));
				}
			}		
			#endregion 
			
			
			#region UserIdUserCollection_From_TbxEmpUser
			// RelationshipType.ManyToMany
			if (CanDeepLoad(entity, "List<User>|UserIdUserCollection_From_TbxEmpUser", deepLoadType, innerList))
			{
				entity.UserIdUserCollection_From_TbxEmpUser = DataRepository.UserProvider.GetByEmpNoFromTbxEmpUser(transactionManager, entity.EmpNo);			 
		
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'UserIdUserCollection_From_TbxEmpUser' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.UserIdUserCollection_From_TbxEmpUser != null)
				{
					deepHandles.Add("UserIdUserCollection_From_TbxEmpUser",
						new KeyValuePair<Delegate, object>((DeepLoadHandle< User >) DataRepository.UserProvider.DeepLoad,
						new object[] { transactionManager, entity.UserIdUserCollection_From_TbxEmpUser, deep, deepLoadType, childTypes, innerList }
					));
				}
			}
			#endregion
			
			
			
			#region TbxEmpUserCollection
			//Relationship Type One : Many
			if (CanDeepLoad(entity, "List<TbxEmpUser>|TbxEmpUserCollection", deepLoadType, innerList)) 
			{
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'TbxEmpUserCollection' loaded. key " + entity.EntityTrackingKey);
				#endif 

				entity.TbxEmpUserCollection = DataRepository.TbxEmpUserProvider.GetByEmpNo(transactionManager, entity.EmpNo);

				if (deep && entity.TbxEmpUserCollection.Count > 0)
				{
					deepHandles.Add("TbxEmpUserCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<TbxEmpUser>) DataRepository.TbxEmpUserProvider.DeepLoad,
						new object[] { transactionManager, entity.TbxEmpUserCollection, deep, deepLoadType, childTypes, innerList }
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
		/// Deep Save the entire object graph of the JobSite.Entities.Employer object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Employer instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Employer Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Employer entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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

			#region UserIdUserCollection_From_TbxEmpUser>
			if (CanDeepSave(entity.UserIdUserCollection_From_TbxEmpUser, "List<User>|UserIdUserCollection_From_TbxEmpUser", deepSaveType, innerList))
			{
				if (entity.UserIdUserCollection_From_TbxEmpUser.Count > 0 || entity.UserIdUserCollection_From_TbxEmpUser.DeletedItems.Count > 0)
				{
					DataRepository.UserProvider.Save(transactionManager, entity.UserIdUserCollection_From_TbxEmpUser); 
					deepHandles.Add("UserIdUserCollection_From_TbxEmpUser",
						new KeyValuePair<Delegate, object>((DeepSaveHandle<User>) DataRepository.UserProvider.DeepSave,
						new object[] { transactionManager, entity.UserIdUserCollection_From_TbxEmpUser, deepSaveType, childTypes, innerList }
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
						if(child.EmpNoSource != null)
						{
							child.EmpNo = child.EmpNoSource.EmpNo;
						}
						else
						{
							child.EmpNo = entity.EmpNo;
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
				
	
			#region List<TbxEmpUser>
				if (CanDeepSave(entity.TbxEmpUserCollection, "List<TbxEmpUser>|TbxEmpUserCollection", deepSaveType, innerList)) 
				{	
					// update each child parent id with the real parent id (mostly used on insert)
					foreach(TbxEmpUser child in entity.TbxEmpUserCollection)
					{
						if(child.EmpNoSource != null)
						{
								child.EmpNo = child.EmpNoSource.EmpNo;
						}

						if(child.UserIdSource != null)
						{
								child.UserId = child.UserIdSource.UserId;
						}

					}

					if (entity.TbxEmpUserCollection.Count > 0 || entity.TbxEmpUserCollection.DeletedItems.Count > 0)
					{
						//DataRepository.TbxEmpUserProvider.Save(transactionManager, entity.TbxEmpUserCollection);
						
						deepHandles.Add("TbxEmpUserCollection",
						new KeyValuePair<Delegate, object>((DeepSaveHandle< TbxEmpUser >) DataRepository.TbxEmpUserProvider.DeepSave,
							new object[] { transactionManager, entity.TbxEmpUserCollection, deepSaveType, childTypes, innerList }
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
	
	#region EmployerChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Employer</c>
	///</summary>
	public enum EmployerChildEntityTypes
	{

		///<summary>
		/// Collection of <c>Employer</c> as OneToMany for JobCollection
		///</summary>
		[ChildEntityType(typeof(TList<Job>))]
		JobCollection,

		///<summary>
		/// Collection of <c>Employer</c> as ManyToMany for UserCollection_From_TbxEmpUser
		///</summary>
		[ChildEntityType(typeof(TList<User>))]
		UserIdUserCollection_From_TbxEmpUser,

		///<summary>
		/// Collection of <c>Employer</c> as OneToMany for TbxEmpUserCollection
		///</summary>
		[ChildEntityType(typeof(TList<TbxEmpUser>))]
		TbxEmpUserCollection,
	}
	
	#endregion EmployerChildEntityTypes
	
	#region EmployerFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EmployerColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Employer"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class EmployerFilterBuilder : SqlFilterBuilder<EmployerColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the EmployerFilterBuilder class.
		/// </summary>
		public EmployerFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the EmployerFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public EmployerFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the EmployerFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public EmployerFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion EmployerFilterBuilder
	
	#region EmployerParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EmployerColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Employer"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class EmployerParameterBuilder : ParameterizedSqlFilterBuilder<EmployerColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the EmployerParameterBuilder class.
		/// </summary>
		public EmployerParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the EmployerParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public EmployerParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the EmployerParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public EmployerParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion EmployerParameterBuilder
	
	#region EmployerSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EmployerColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Employer"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class EmployerSortBuilder : SqlSortBuilder<EmployerColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the EmployerSqlSortBuilder class.
		/// </summary>
		public EmployerSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion EmployerSortBuilder
	
} // end namespace
