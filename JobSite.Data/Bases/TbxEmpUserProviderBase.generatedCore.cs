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
	/// This class is the base class for any <see cref="TbxEmpUserProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class TbxEmpUserProviderBaseCore : EntityProviderBase<JobSite.Entities.TbxEmpUser, JobSite.Entities.TbxEmpUserKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.TbxEmpUserKey key)
		{
			return Delete(transactionManager, key.UserId, key.EmpNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_userId">. Primary Key.</param>
		/// <param name="_empNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _userId, System.Int32 _empNo)
		{
			return Delete(null, _userId, _empNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId">. Primary Key.</param>
		/// <param name="_empNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _userId, System.Int32 _empNo);		
		
		#endregion Delete Methods
		
		#region Get By Foreign Key Functions
	
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		FK_tbxEmpUser_tblUser Description: 
		/// </summary>
		/// <param name="_userId"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByUserId(System.Int32 _userId)
		{
			int count = -1;
			return GetByUserId(_userId, 0,int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		FK_tbxEmpUser_tblUser Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		/// <remarks></remarks>
		public TList<TbxEmpUser> GetByUserId(TransactionManager transactionManager, System.Int32 _userId)
		{
			int count = -1;
			return GetByUserId(transactionManager, _userId, 0, int.MaxValue, out count);
		}
		
			/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		FK_tbxEmpUser_tblUser Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByUserId(TransactionManager transactionManager, System.Int32 _userId, int start, int pageLength)
		{
			int count = -1;
			return GetByUserId(transactionManager, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		fkTbxEmpUserTblUser Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByUserId(System.Int32 _userId, int start, int pageLength)
		{
			int count =  -1;
			return GetByUserId(null, _userId, start, pageLength,out count);	
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		fkTbxEmpUserTblUser Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_userId"></param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByUserId(System.Int32 _userId, int start, int pageLength,out int count)
		{
			return GetByUserId(null, _userId, start, pageLength, out count);	
		}
						
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblUser key.
		///		FK_tbxEmpUser_tblUser Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public abstract TList<TbxEmpUser> GetByUserId(TransactionManager transactionManager, System.Int32 _userId, int start, int pageLength, out int count);
		
	
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		FK_tbxEmpUser_tblEmployer Description: 
		/// </summary>
		/// <param name="_empNo"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByEmpNo(System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(_empNo, 0,int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		FK_tbxEmpUser_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		/// <remarks></remarks>
		public TList<TbxEmpUser> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, 0, int.MaxValue, out count);
		}
		
			/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		FK_tbxEmpUser_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		fkTbxEmpUserTblEmployer Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByEmpNo(System.Int32 _empNo, int start, int pageLength)
		{
			int count =  -1;
			return GetByEmpNo(null, _empNo, start, pageLength,out count);	
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		fkTbxEmpUserTblEmployer Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_empNo"></param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public TList<TbxEmpUser> GetByEmpNo(System.Int32 _empNo, int start, int pageLength,out int count)
		{
			return GetByEmpNo(null, _empNo, start, pageLength, out count);	
		}
						
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tbxEmpUser_tblEmployer key.
		///		FK_tbxEmpUser_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns a typed collection of JobSite.Entities.TbxEmpUser objects.</returns>
		public abstract TList<TbxEmpUser> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength, out int count);
		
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
		public override JobSite.Entities.TbxEmpUser Get(TransactionManager transactionManager, JobSite.Entities.TbxEmpUserKey key, int start, int pageLength)
		{
			return GetByUserIdEmpNo(transactionManager, key.UserId, key.EmpNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tbxEmpUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(System.Int32 _userId, System.Int32 _empNo)
		{
			int count = -1;
			return GetByUserIdEmpNo(null,_userId, _empNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxEmpUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(System.Int32 _userId, System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdEmpNo(null, _userId, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxEmpUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(TransactionManager transactionManager, System.Int32 _userId, System.Int32 _empNo)
		{
			int count = -1;
			return GetByUserIdEmpNo(transactionManager, _userId, _empNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxEmpUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(TransactionManager transactionManager, System.Int32 _userId, System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdEmpNo(transactionManager, _userId, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxEmpUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(System.Int32 _userId, System.Int32 _empNo, int start, int pageLength, out int count)
		{
			return GetByUserIdEmpNo(null, _userId, _empNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxEmpUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxEmpUser"/> class.</returns>
		public abstract JobSite.Entities.TbxEmpUser GetByUserIdEmpNo(TransactionManager transactionManager, System.Int32 _userId, System.Int32 _empNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;TbxEmpUser&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;TbxEmpUser&gt;"/></returns>
		public static TList<TbxEmpUser> Fill(IDataReader reader, TList<TbxEmpUser> rows, int start, int pageLength)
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
				
				JobSite.Entities.TbxEmpUser c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("TbxEmpUser")
					.Append("|").Append((System.Int32)reader[((int)TbxEmpUserColumn.UserId - 1)])
					.Append("|").Append((System.Int32)reader[((int)TbxEmpUserColumn.EmpNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<TbxEmpUser>(
					key.ToString(), // EntityTrackingKey
					"TbxEmpUser",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.TbxEmpUser();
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
					c.UserId = (System.Int32)reader[((int)TbxEmpUserColumn.UserId - 1)];
					c.OriginalUserId = c.UserId;
					c.EmpNo = (System.Int32)reader[((int)TbxEmpUserColumn.EmpNo - 1)];
					c.OriginalEmpNo = c.EmpNo;
					c.CreatedBy = (System.Int32)reader[((int)TbxEmpUserColumn.CreatedBy - 1)];
					c.CreatedDate = (System.DateTime)reader[((int)TbxEmpUserColumn.CreatedDate - 1)];
					c.ChangedBy = (reader.IsDBNull(((int)TbxEmpUserColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)TbxEmpUserColumn.ChangedBy - 1)];
					c.ChangedDate = (reader.IsDBNull(((int)TbxEmpUserColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)TbxEmpUserColumn.ChangedDate - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.TbxEmpUser"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.TbxEmpUser"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.TbxEmpUser entity)
		{
			if (!reader.Read()) return;
			
			entity.UserId = (System.Int32)reader[((int)TbxEmpUserColumn.UserId - 1)];
			entity.OriginalUserId = (System.Int32)reader["UserID"];
			entity.EmpNo = (System.Int32)reader[((int)TbxEmpUserColumn.EmpNo - 1)];
			entity.OriginalEmpNo = (System.Int32)reader["EmpNo"];
			entity.CreatedBy = (System.Int32)reader[((int)TbxEmpUserColumn.CreatedBy - 1)];
			entity.CreatedDate = (System.DateTime)reader[((int)TbxEmpUserColumn.CreatedDate - 1)];
			entity.ChangedBy = (reader.IsDBNull(((int)TbxEmpUserColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)TbxEmpUserColumn.ChangedBy - 1)];
			entity.ChangedDate = (reader.IsDBNull(((int)TbxEmpUserColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)TbxEmpUserColumn.ChangedDate - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.TbxEmpUser"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.TbxEmpUser"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.TbxEmpUser entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.UserId = (System.Int32)dataRow["UserID"];
			entity.OriginalUserId = (System.Int32)dataRow["UserID"];
			entity.EmpNo = (System.Int32)dataRow["EmpNo"];
			entity.OriginalEmpNo = (System.Int32)dataRow["EmpNo"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.TbxEmpUser"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.TbxEmpUser Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.TbxEmpUser entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;

			#region UserIdSource	
			if (CanDeepLoad(entity, "User|UserIdSource", deepLoadType, innerList) 
				&& entity.UserIdSource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = entity.UserId;
				User tmpEntity = EntityManager.LocateEntity<User>(EntityLocator.ConstructKeyFromPkItems(typeof(User), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.UserIdSource = tmpEntity;
				else
					entity.UserIdSource = DataRepository.UserProvider.GetByUserId(transactionManager, entity.UserId);		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'UserIdSource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.UserIdSource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.UserProvider.DeepLoad(transactionManager, entity.UserIdSource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion UserIdSource

			#region EmpNoSource	
			if (CanDeepLoad(entity, "Employer|EmpNoSource", deepLoadType, innerList) 
				&& entity.EmpNoSource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = entity.EmpNo;
				Employer tmpEntity = EntityManager.LocateEntity<Employer>(EntityLocator.ConstructKeyFromPkItems(typeof(Employer), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.EmpNoSource = tmpEntity;
				else
					entity.EmpNoSource = DataRepository.EmployerProvider.GetByEmpNo(transactionManager, entity.EmpNo);		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'EmpNoSource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.EmpNoSource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.EmployerProvider.DeepLoad(transactionManager, entity.EmpNoSource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion EmpNoSource
			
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
		/// Deep Save the entire object graph of the JobSite.Entities.TbxEmpUser object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.TbxEmpUser instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.TbxEmpUser Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.TbxEmpUser entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			
			#region UserIdSource
			if (CanDeepSave(entity, "User|UserIdSource", deepSaveType, innerList) 
				&& entity.UserIdSource != null)
			{
				DataRepository.UserProvider.Save(transactionManager, entity.UserIdSource);
				entity.UserId = entity.UserIdSource.UserId;
			}
			#endregion 
			
			#region EmpNoSource
			if (CanDeepSave(entity, "Employer|EmpNoSource", deepSaveType, innerList) 
				&& entity.EmpNoSource != null)
			{
				DataRepository.EmployerProvider.Save(transactionManager, entity.EmpNoSource);
				entity.EmpNo = entity.EmpNoSource.EmpNo;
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
	
	#region TbxEmpUserChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.TbxEmpUser</c>
	///</summary>
	public enum TbxEmpUserChildEntityTypes
	{
		
		///<summary>
		/// Composite Property for <c>User</c> at UserIdSource
		///</summary>
		[ChildEntityType(typeof(User))]
		User,
			
		///<summary>
		/// Composite Property for <c>Employer</c> at EmpNoSource
		///</summary>
		[ChildEntityType(typeof(Employer))]
		Employer,
		}
	
	#endregion TbxEmpUserChildEntityTypes
	
	#region TbxEmpUserFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;TbxEmpUserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserFilterBuilder : SqlFilterBuilder<TbxEmpUserColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilterBuilder class.
		/// </summary>
		public TbxEmpUserFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxEmpUserFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxEmpUserFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxEmpUserFilterBuilder
	
	#region TbxEmpUserParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;TbxEmpUserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserParameterBuilder : ParameterizedSqlFilterBuilder<TbxEmpUserColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserParameterBuilder class.
		/// </summary>
		public TbxEmpUserParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxEmpUserParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxEmpUserParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxEmpUserParameterBuilder
	
	#region TbxEmpUserSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;TbxEmpUserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class TbxEmpUserSortBuilder : SqlSortBuilder<TbxEmpUserColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserSqlSortBuilder class.
		/// </summary>
		public TbxEmpUserSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion TbxEmpUserSortBuilder
	
} // end namespace
