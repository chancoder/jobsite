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
	/// This class is the base class for any <see cref="UserProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class UserProviderBaseCore : EntityProviderBase<JobSite.Entities.User, JobSite.Entities.UserKey>
	{		
		#region Get from Many To Many Relationship Functions
		#region GetByEmpNoFromTbxEmpUser
		
		/// <summary>
		///		Gets tblUser objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="_empNo"></param>
		/// <returns>Returns a typed collection of User objects.</returns>
		public TList<User> GetByEmpNoFromTbxEmpUser(System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNoFromTbxEmpUser(null,_empNo, 0, int.MaxValue, out count);
			
		}
		
		/// <summary>
		///		Gets JobSite.Entities.User objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of User objects.</returns>
		public TList<User> GetByEmpNoFromTbxEmpUser(System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNoFromTbxEmpUser(null, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets User objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByEmpNoFromTbxEmpUser(TransactionManager transactionManager, System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNoFromTbxEmpUser(transactionManager, _empNo, 0, int.MaxValue, out count);
		}
		
		
		/// <summary>
		///		Gets User objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByEmpNoFromTbxEmpUser(TransactionManager transactionManager, System.Int32 _empNo,int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNoFromTbxEmpUser(transactionManager, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets User objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByEmpNoFromTbxEmpUser(System.Int32 _empNo,int start, int pageLength, out int count)
		{
			
			return GetByEmpNoFromTbxEmpUser(null, _empNo, start, pageLength, out count);
		}


		/// <summary>
		///		Gets tblUser objects from the datasource by EmpNo in the
		///		tbxEmpUser table. Table tblUser is related to table tblEmployer
		///		through the (M:N) relationship defined in the tbxEmpUser table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of User objects.</returns>
		public abstract TList<User> GetByEmpNoFromTbxEmpUser(TransactionManager transactionManager,System.Int32 _empNo, int start, int pageLength, out int count);
		
		#endregion GetByEmpNoFromTbxEmpUser
		
		#region GetByRoleIdFromTbxUserRole
		
		/// <summary>
		///		Gets tblUser objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="_roleId"></param>
		/// <returns>Returns a typed collection of User objects.</returns>
		public TList<User> GetByRoleIdFromTbxUserRole(System.Int32 _roleId)
		{
			int count = -1;
			return GetByRoleIdFromTbxUserRole(null,_roleId, 0, int.MaxValue, out count);
			
		}
		
		/// <summary>
		///		Gets JobSite.Entities.User objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_roleId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of User objects.</returns>
		public TList<User> GetByRoleIdFromTbxUserRole(System.Int32 _roleId, int start, int pageLength)
		{
			int count = -1;
			return GetByRoleIdFromTbxUserRole(null, _roleId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets User objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByRoleIdFromTbxUserRole(TransactionManager transactionManager, System.Int32 _roleId)
		{
			int count = -1;
			return GetByRoleIdFromTbxUserRole(transactionManager, _roleId, 0, int.MaxValue, out count);
		}
		
		
		/// <summary>
		///		Gets User objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByRoleIdFromTbxUserRole(TransactionManager transactionManager, System.Int32 _roleId,int start, int pageLength)
		{
			int count = -1;
			return GetByRoleIdFromTbxUserRole(transactionManager, _roleId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets User objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblUser objects.</returns>
		public TList<User> GetByRoleIdFromTbxUserRole(System.Int32 _roleId,int start, int pageLength, out int count)
		{
			
			return GetByRoleIdFromTbxUserRole(null, _roleId, start, pageLength, out count);
		}


		/// <summary>
		///		Gets tblUser objects from the datasource by RoleID in the
		///		tbxUserRole table. Table tblUser is related to table tblRole
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <param name="_roleId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of User objects.</returns>
		public abstract TList<User> GetByRoleIdFromTbxUserRole(TransactionManager transactionManager,System.Int32 _roleId, int start, int pageLength, out int count);
		
		#endregion GetByRoleIdFromTbxUserRole
		
		#endregion	
		
		#region Delete Methods

		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to delete.</param>
		/// <returns>Returns true if operation suceeded.</returns>
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.UserKey key)
		{
			return Delete(transactionManager, key.UserId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_userId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _userId)
		{
			return Delete(null, _userId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _userId);		
		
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
		public override JobSite.Entities.User Get(TransactionManager transactionManager, JobSite.Entities.UserKey key, int start, int pageLength)
		{
			return GetByUserId(transactionManager, key.UserId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public JobSite.Entities.User GetByUserId(System.Int32 _userId)
		{
			int count = -1;
			return GetByUserId(null,_userId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public JobSite.Entities.User GetByUserId(System.Int32 _userId, int start, int pageLength)
		{
			int count = -1;
			return GetByUserId(null, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public JobSite.Entities.User GetByUserId(TransactionManager transactionManager, System.Int32 _userId)
		{
			int count = -1;
			return GetByUserId(transactionManager, _userId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public JobSite.Entities.User GetByUserId(TransactionManager transactionManager, System.Int32 _userId, int start, int pageLength)
		{
			int count = -1;
			return GetByUserId(transactionManager, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUser index.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public JobSite.Entities.User GetByUserId(System.Int32 _userId, int start, int pageLength, out int count)
		{
			return GetByUserId(null, _userId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUser index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.User"/> class.</returns>
		public abstract JobSite.Entities.User GetByUserId(TransactionManager transactionManager, System.Int32 _userId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;User&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;User&gt;"/></returns>
		public static TList<User> Fill(IDataReader reader, TList<User> rows, int start, int pageLength)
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
				
				JobSite.Entities.User c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("User")
					.Append("|").Append((System.Int32)reader[((int)UserColumn.UserId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<User>(
					key.ToString(), // EntityTrackingKey
					"User",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.User();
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
					c.UserId = (System.Int32)reader[((int)UserColumn.UserId - 1)];
					c.UserGuid = (reader.IsDBNull(((int)UserColumn.UserGuid - 1)))?null:(System.Guid?)reader[((int)UserColumn.UserGuid - 1)];
					c.UserEmail = (System.String)reader[((int)UserColumn.UserEmail - 1)];
					c.UserPassword = (reader.IsDBNull(((int)UserColumn.UserPassword - 1)))?null:(System.String)reader[((int)UserColumn.UserPassword - 1)];
					c.Title = (reader.IsDBNull(((int)UserColumn.Title - 1)))?null:(System.String)reader[((int)UserColumn.Title - 1)];
					c.FirstName = (reader.IsDBNull(((int)UserColumn.FirstName - 1)))?null:(System.String)reader[((int)UserColumn.FirstName - 1)];
					c.LastName = (reader.IsDBNull(((int)UserColumn.LastName - 1)))?null:(System.String)reader[((int)UserColumn.LastName - 1)];
					c.MobileNo = (reader.IsDBNull(((int)UserColumn.MobileNo - 1)))?null:(System.String)reader[((int)UserColumn.MobileNo - 1)];
					c.TelephoneNo = (reader.IsDBNull(((int)UserColumn.TelephoneNo - 1)))?null:(System.String)reader[((int)UserColumn.TelephoneNo - 1)];
					c.AlternateEmail = (reader.IsDBNull(((int)UserColumn.AlternateEmail - 1)))?null:(System.String)reader[((int)UserColumn.AlternateEmail - 1)];
					c.Country = (reader.IsDBNull(((int)UserColumn.Country - 1)))?null:(System.Int32?)reader[((int)UserColumn.Country - 1)];
					c.LastLogin = (reader.IsDBNull(((int)UserColumn.LastLogin - 1)))?null:(System.DateTime?)reader[((int)UserColumn.LastLogin - 1)];
					c.LastIpAddress = (reader.IsDBNull(((int)UserColumn.LastIpAddress - 1)))?null:(System.String)reader[((int)UserColumn.LastIpAddress - 1)];
					c.CreatedBy = (System.Int32)reader[((int)UserColumn.CreatedBy - 1)];
					c.CreatedDate = (System.DateTime)reader[((int)UserColumn.CreatedDate - 1)];
					c.ChangedBy = (reader.IsDBNull(((int)UserColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)UserColumn.ChangedBy - 1)];
					c.ChangedDate = (reader.IsDBNull(((int)UserColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)UserColumn.ChangedDate - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.User"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.User"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.User entity)
		{
			if (!reader.Read()) return;
			
			entity.UserId = (System.Int32)reader[((int)UserColumn.UserId - 1)];
			entity.UserGuid = (reader.IsDBNull(((int)UserColumn.UserGuid - 1)))?null:(System.Guid?)reader[((int)UserColumn.UserGuid - 1)];
			entity.UserEmail = (System.String)reader[((int)UserColumn.UserEmail - 1)];
			entity.UserPassword = (reader.IsDBNull(((int)UserColumn.UserPassword - 1)))?null:(System.String)reader[((int)UserColumn.UserPassword - 1)];
			entity.Title = (reader.IsDBNull(((int)UserColumn.Title - 1)))?null:(System.String)reader[((int)UserColumn.Title - 1)];
			entity.FirstName = (reader.IsDBNull(((int)UserColumn.FirstName - 1)))?null:(System.String)reader[((int)UserColumn.FirstName - 1)];
			entity.LastName = (reader.IsDBNull(((int)UserColumn.LastName - 1)))?null:(System.String)reader[((int)UserColumn.LastName - 1)];
			entity.MobileNo = (reader.IsDBNull(((int)UserColumn.MobileNo - 1)))?null:(System.String)reader[((int)UserColumn.MobileNo - 1)];
			entity.TelephoneNo = (reader.IsDBNull(((int)UserColumn.TelephoneNo - 1)))?null:(System.String)reader[((int)UserColumn.TelephoneNo - 1)];
			entity.AlternateEmail = (reader.IsDBNull(((int)UserColumn.AlternateEmail - 1)))?null:(System.String)reader[((int)UserColumn.AlternateEmail - 1)];
			entity.Country = (reader.IsDBNull(((int)UserColumn.Country - 1)))?null:(System.Int32?)reader[((int)UserColumn.Country - 1)];
			entity.LastLogin = (reader.IsDBNull(((int)UserColumn.LastLogin - 1)))?null:(System.DateTime?)reader[((int)UserColumn.LastLogin - 1)];
			entity.LastIpAddress = (reader.IsDBNull(((int)UserColumn.LastIpAddress - 1)))?null:(System.String)reader[((int)UserColumn.LastIpAddress - 1)];
			entity.CreatedBy = (System.Int32)reader[((int)UserColumn.CreatedBy - 1)];
			entity.CreatedDate = (System.DateTime)reader[((int)UserColumn.CreatedDate - 1)];
			entity.ChangedBy = (reader.IsDBNull(((int)UserColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)UserColumn.ChangedBy - 1)];
			entity.ChangedDate = (reader.IsDBNull(((int)UserColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)UserColumn.ChangedDate - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.User"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.User"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.User entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.UserId = (System.Int32)dataRow["UserID"];
			entity.UserGuid = Convert.IsDBNull(dataRow["UserGUID"]) ? null : (System.Guid?)dataRow["UserGUID"];
			entity.UserEmail = (System.String)dataRow["UserEmail"];
			entity.UserPassword = Convert.IsDBNull(dataRow["UserPassword"]) ? null : (System.String)dataRow["UserPassword"];
			entity.Title = Convert.IsDBNull(dataRow["Title"]) ? null : (System.String)dataRow["Title"];
			entity.FirstName = Convert.IsDBNull(dataRow["FirstName"]) ? null : (System.String)dataRow["FirstName"];
			entity.LastName = Convert.IsDBNull(dataRow["LastName"]) ? null : (System.String)dataRow["LastName"];
			entity.MobileNo = Convert.IsDBNull(dataRow["MobileNo"]) ? null : (System.String)dataRow["MobileNo"];
			entity.TelephoneNo = Convert.IsDBNull(dataRow["TelephoneNo"]) ? null : (System.String)dataRow["TelephoneNo"];
			entity.AlternateEmail = Convert.IsDBNull(dataRow["AlternateEmail"]) ? null : (System.String)dataRow["AlternateEmail"];
			entity.Country = Convert.IsDBNull(dataRow["Country"]) ? null : (System.Int32?)dataRow["Country"];
			entity.LastLogin = Convert.IsDBNull(dataRow["LastLogin"]) ? null : (System.DateTime?)dataRow["LastLogin"];
			entity.LastIpAddress = Convert.IsDBNull(dataRow["LastIPAddress"]) ? null : (System.String)dataRow["LastIPAddress"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.User"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.User Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.User entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			// Deep load child collections  - Call GetByUserId methods when available
			
			#region EmpNoEmployerCollection_From_TbxEmpUser
			// RelationshipType.ManyToMany
			if (CanDeepLoad(entity, "List<Employer>|EmpNoEmployerCollection_From_TbxEmpUser", deepLoadType, innerList))
			{
				entity.EmpNoEmployerCollection_From_TbxEmpUser = DataRepository.EmployerProvider.GetByUserIdFromTbxEmpUser(transactionManager, entity.UserId);			 
		
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'EmpNoEmployerCollection_From_TbxEmpUser' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.EmpNoEmployerCollection_From_TbxEmpUser != null)
				{
					deepHandles.Add("EmpNoEmployerCollection_From_TbxEmpUser",
						new KeyValuePair<Delegate, object>((DeepLoadHandle< Employer >) DataRepository.EmployerProvider.DeepLoad,
						new object[] { transactionManager, entity.EmpNoEmployerCollection_From_TbxEmpUser, deep, deepLoadType, childTypes, innerList }
					));
				}
			}
			#endregion
			
			
			
			#region TbxUserRoleCollection
			//Relationship Type One : Many
			if (CanDeepLoad(entity, "List<TbxUserRole>|TbxUserRoleCollection", deepLoadType, innerList)) 
			{
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'TbxUserRoleCollection' loaded. key " + entity.EntityTrackingKey);
				#endif 

				entity.TbxUserRoleCollection = DataRepository.TbxUserRoleProvider.GetByUserId(transactionManager, entity.UserId);

				if (deep && entity.TbxUserRoleCollection.Count > 0)
				{
					deepHandles.Add("TbxUserRoleCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<TbxUserRole>) DataRepository.TbxUserRoleProvider.DeepLoad,
						new object[] { transactionManager, entity.TbxUserRoleCollection, deep, deepLoadType, childTypes, innerList }
					));
				}
			}		
			#endregion 
			
			
			#region RoleIdRoleCollection_From_TbxUserRole
			// RelationshipType.ManyToMany
			if (CanDeepLoad(entity, "List<Role>|RoleIdRoleCollection_From_TbxUserRole", deepLoadType, innerList))
			{
				entity.RoleIdRoleCollection_From_TbxUserRole = DataRepository.RoleProvider.GetByUserIdFromTbxUserRole(transactionManager, entity.UserId);			 
		
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'RoleIdRoleCollection_From_TbxUserRole' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.RoleIdRoleCollection_From_TbxUserRole != null)
				{
					deepHandles.Add("RoleIdRoleCollection_From_TbxUserRole",
						new KeyValuePair<Delegate, object>((DeepLoadHandle< Role >) DataRepository.RoleProvider.DeepLoad,
						new object[] { transactionManager, entity.RoleIdRoleCollection_From_TbxUserRole, deep, deepLoadType, childTypes, innerList }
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

				entity.TbxEmpUserCollection = DataRepository.TbxEmpUserProvider.GetByUserId(transactionManager, entity.UserId);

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
		/// Deep Save the entire object graph of the JobSite.Entities.User object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.User instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.User Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.User entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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

			#region EmpNoEmployerCollection_From_TbxEmpUser>
			if (CanDeepSave(entity.EmpNoEmployerCollection_From_TbxEmpUser, "List<Employer>|EmpNoEmployerCollection_From_TbxEmpUser", deepSaveType, innerList))
			{
				if (entity.EmpNoEmployerCollection_From_TbxEmpUser.Count > 0 || entity.EmpNoEmployerCollection_From_TbxEmpUser.DeletedItems.Count > 0)
				{
					DataRepository.EmployerProvider.Save(transactionManager, entity.EmpNoEmployerCollection_From_TbxEmpUser); 
					deepHandles.Add("EmpNoEmployerCollection_From_TbxEmpUser",
						new KeyValuePair<Delegate, object>((DeepSaveHandle<Employer>) DataRepository.EmployerProvider.DeepSave,
						new object[] { transactionManager, entity.EmpNoEmployerCollection_From_TbxEmpUser, deepSaveType, childTypes, innerList }
					));
				}
			}
			#endregion 

			#region RoleIdRoleCollection_From_TbxUserRole>
			if (CanDeepSave(entity.RoleIdRoleCollection_From_TbxUserRole, "List<Role>|RoleIdRoleCollection_From_TbxUserRole", deepSaveType, innerList))
			{
				if (entity.RoleIdRoleCollection_From_TbxUserRole.Count > 0 || entity.RoleIdRoleCollection_From_TbxUserRole.DeletedItems.Count > 0)
				{
					DataRepository.RoleProvider.Save(transactionManager, entity.RoleIdRoleCollection_From_TbxUserRole); 
					deepHandles.Add("RoleIdRoleCollection_From_TbxUserRole",
						new KeyValuePair<Delegate, object>((DeepSaveHandle<Role>) DataRepository.RoleProvider.DeepSave,
						new object[] { transactionManager, entity.RoleIdRoleCollection_From_TbxUserRole, deepSaveType, childTypes, innerList }
					));
				}
			}
			#endregion 
	
			#region List<TbxUserRole>
				if (CanDeepSave(entity.TbxUserRoleCollection, "List<TbxUserRole>|TbxUserRoleCollection", deepSaveType, innerList)) 
				{	
					// update each child parent id with the real parent id (mostly used on insert)
					foreach(TbxUserRole child in entity.TbxUserRoleCollection)
					{
						if(child.UserIdSource != null)
						{
								child.UserId = child.UserIdSource.UserId;
						}

						if(child.RoleIdSource != null)
						{
								child.RoleId = child.RoleIdSource.RoleId;
						}

					}

					if (entity.TbxUserRoleCollection.Count > 0 || entity.TbxUserRoleCollection.DeletedItems.Count > 0)
					{
						//DataRepository.TbxUserRoleProvider.Save(transactionManager, entity.TbxUserRoleCollection);
						
						deepHandles.Add("TbxUserRoleCollection",
						new KeyValuePair<Delegate, object>((DeepSaveHandle< TbxUserRole >) DataRepository.TbxUserRoleProvider.DeepSave,
							new object[] { transactionManager, entity.TbxUserRoleCollection, deepSaveType, childTypes, innerList }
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
						if(child.UserIdSource != null)
						{
								child.UserId = child.UserIdSource.UserId;
						}

						if(child.EmpNoSource != null)
						{
								child.EmpNo = child.EmpNoSource.EmpNo;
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
	
	#region UserChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.User</c>
	///</summary>
	public enum UserChildEntityTypes
	{

		///<summary>
		/// Collection of <c>User</c> as ManyToMany for EmployerCollection_From_TbxEmpUser
		///</summary>
		[ChildEntityType(typeof(TList<Employer>))]
		EmpNoEmployerCollection_From_TbxEmpUser,

		///<summary>
		/// Collection of <c>User</c> as OneToMany for TbxUserRoleCollection
		///</summary>
		[ChildEntityType(typeof(TList<TbxUserRole>))]
		TbxUserRoleCollection,

		///<summary>
		/// Collection of <c>User</c> as ManyToMany for RoleCollection_From_TbxUserRole
		///</summary>
		[ChildEntityType(typeof(TList<Role>))]
		RoleIdRoleCollection_From_TbxUserRole,

		///<summary>
		/// Collection of <c>User</c> as OneToMany for TbxEmpUserCollection
		///</summary>
		[ChildEntityType(typeof(TList<TbxEmpUser>))]
		TbxEmpUserCollection,
	}
	
	#endregion UserChildEntityTypes
	
	#region UserFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;UserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="User"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class UserFilterBuilder : SqlFilterBuilder<UserColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the UserFilterBuilder class.
		/// </summary>
		public UserFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the UserFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public UserFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the UserFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public UserFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion UserFilterBuilder
	
	#region UserParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;UserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="User"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class UserParameterBuilder : ParameterizedSqlFilterBuilder<UserColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the UserParameterBuilder class.
		/// </summary>
		public UserParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the UserParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public UserParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the UserParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public UserParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion UserParameterBuilder
	
	#region UserSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;UserColumn&gt;"/> class
	/// that is used exclusively with a <see cref="User"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class UserSortBuilder : SqlSortBuilder<UserColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the UserSqlSortBuilder class.
		/// </summary>
		public UserSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion UserSortBuilder
	
} // end namespace
