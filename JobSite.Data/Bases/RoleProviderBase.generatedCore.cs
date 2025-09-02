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
	/// This class is the base class for any <see cref="RoleProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class RoleProviderBaseCore : EntityProviderBase<JobSite.Entities.Role, JobSite.Entities.RoleKey>
	{		
		#region Get from Many To Many Relationship Functions
		#region GetByUserIdFromTbxUserRole
		
		/// <summary>
		///		Gets tblRole objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="_userId"></param>
		/// <returns>Returns a typed collection of Role objects.</returns>
		public TList<Role> GetByUserIdFromTbxUserRole(System.Int32 _userId)
		{
			int count = -1;
			return GetByUserIdFromTbxUserRole(null,_userId, 0, int.MaxValue, out count);
			
		}
		
		/// <summary>
		///		Gets JobSite.Entities.Role objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of Role objects.</returns>
		public TList<Role> GetByUserIdFromTbxUserRole(System.Int32 _userId, int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdFromTbxUserRole(null, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets Role objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblRole objects.</returns>
		public TList<Role> GetByUserIdFromTbxUserRole(TransactionManager transactionManager, System.Int32 _userId)
		{
			int count = -1;
			return GetByUserIdFromTbxUserRole(transactionManager, _userId, 0, int.MaxValue, out count);
		}
		
		
		/// <summary>
		///		Gets Role objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblRole objects.</returns>
		public TList<Role> GetByUserIdFromTbxUserRole(TransactionManager transactionManager, System.Int32 _userId,int start, int pageLength)
		{
			int count = -1;
			return GetByUserIdFromTbxUserRole(transactionManager, _userId, start, pageLength, out count);
		}
		
		/// <summary>
		///		Gets Role objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="_userId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of tblRole objects.</returns>
		public TList<Role> GetByUserIdFromTbxUserRole(System.Int32 _userId,int start, int pageLength, out int count)
		{
			
			return GetByUserIdFromTbxUserRole(null, _userId, start, pageLength, out count);
		}


		/// <summary>
		///		Gets tblRole objects from the datasource by UserID in the
		///		tbxUserRole table. Table tblRole is related to table tblUser
		///		through the (M:N) relationship defined in the tbxUserRole table.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <param name="_userId"></param>
		/// <remarks></remarks>
		/// <returns>Returns a TList of Role objects.</returns>
		public abstract TList<Role> GetByUserIdFromTbxUserRole(TransactionManager transactionManager,System.Int32 _userId, int start, int pageLength, out int count);
		
		#endregion GetByUserIdFromTbxUserRole
		
		#endregion	
		
		#region Delete Methods

		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to delete.</param>
		/// <returns>Returns true if operation suceeded.</returns>
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.RoleKey key)
		{
			return Delete(transactionManager, key.RoleId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_roleId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _roleId)
		{
			return Delete(null, _roleId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _roleId);		
		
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
		public override JobSite.Entities.Role Get(TransactionManager transactionManager, JobSite.Entities.RoleKey key, int start, int pageLength)
		{
			return GetByRoleId(transactionManager, key.RoleId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblUserType index.
		/// </summary>
		/// <param name="_roleId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public JobSite.Entities.Role GetByRoleId(System.Int32 _roleId)
		{
			int count = -1;
			return GetByRoleId(null,_roleId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUserType index.
		/// </summary>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public JobSite.Entities.Role GetByRoleId(System.Int32 _roleId, int start, int pageLength)
		{
			int count = -1;
			return GetByRoleId(null, _roleId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUserType index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public JobSite.Entities.Role GetByRoleId(TransactionManager transactionManager, System.Int32 _roleId)
		{
			int count = -1;
			return GetByRoleId(transactionManager, _roleId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUserType index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public JobSite.Entities.Role GetByRoleId(TransactionManager transactionManager, System.Int32 _roleId, int start, int pageLength)
		{
			int count = -1;
			return GetByRoleId(transactionManager, _roleId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUserType index.
		/// </summary>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public JobSite.Entities.Role GetByRoleId(System.Int32 _roleId, int start, int pageLength, out int count)
		{
			return GetByRoleId(null, _roleId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblUserType index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_roleId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Role"/> class.</returns>
		public abstract JobSite.Entities.Role GetByRoleId(TransactionManager transactionManager, System.Int32 _roleId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Role&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Role&gt;"/></returns>
		public static TList<Role> Fill(IDataReader reader, TList<Role> rows, int start, int pageLength)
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
				
				JobSite.Entities.Role c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Role")
					.Append("|").Append((System.Int32)reader[((int)RoleColumn.RoleId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Role>(
					key.ToString(), // EntityTrackingKey
					"Role",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Role();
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
					c.RoleId = (System.Int32)reader[((int)RoleColumn.RoleId - 1)];
					c.RoleName = (System.String)reader[((int)RoleColumn.RoleName - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Role"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Role"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Role entity)
		{
			if (!reader.Read()) return;
			
			entity.RoleId = (System.Int32)reader[((int)RoleColumn.RoleId - 1)];
			entity.RoleName = (System.String)reader[((int)RoleColumn.RoleName - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Role"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Role"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Role entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.RoleId = (System.Int32)dataRow["RoleID"];
			entity.RoleName = (System.String)dataRow["RoleName"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Role"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Role Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Role entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			// Deep load child collections  - Call GetByRoleId methods when available
			
			#region UserIdUserCollection_From_TbxUserRole
			// RelationshipType.ManyToMany
			if (CanDeepLoad(entity, "List<User>|UserIdUserCollection_From_TbxUserRole", deepLoadType, innerList))
			{
				entity.UserIdUserCollection_From_TbxUserRole = DataRepository.UserProvider.GetByRoleIdFromTbxUserRole(transactionManager, entity.RoleId);			 
		
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'UserIdUserCollection_From_TbxUserRole' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.UserIdUserCollection_From_TbxUserRole != null)
				{
					deepHandles.Add("UserIdUserCollection_From_TbxUserRole",
						new KeyValuePair<Delegate, object>((DeepLoadHandle< User >) DataRepository.UserProvider.DeepLoad,
						new object[] { transactionManager, entity.UserIdUserCollection_From_TbxUserRole, deep, deepLoadType, childTypes, innerList }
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

				entity.TbxUserRoleCollection = DataRepository.TbxUserRoleProvider.GetByRoleId(transactionManager, entity.RoleId);

				if (deep && entity.TbxUserRoleCollection.Count > 0)
				{
					deepHandles.Add("TbxUserRoleCollection",
						new KeyValuePair<Delegate, object>((DeepLoadHandle<TbxUserRole>) DataRepository.TbxUserRoleProvider.DeepLoad,
						new object[] { transactionManager, entity.TbxUserRoleCollection, deep, deepLoadType, childTypes, innerList }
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
		/// Deep Save the entire object graph of the JobSite.Entities.Role object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Role instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Role Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Role entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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

			#region UserIdUserCollection_From_TbxUserRole>
			if (CanDeepSave(entity.UserIdUserCollection_From_TbxUserRole, "List<User>|UserIdUserCollection_From_TbxUserRole", deepSaveType, innerList))
			{
				if (entity.UserIdUserCollection_From_TbxUserRole.Count > 0 || entity.UserIdUserCollection_From_TbxUserRole.DeletedItems.Count > 0)
				{
					DataRepository.UserProvider.Save(transactionManager, entity.UserIdUserCollection_From_TbxUserRole); 
					deepHandles.Add("UserIdUserCollection_From_TbxUserRole",
						new KeyValuePair<Delegate, object>((DeepSaveHandle<User>) DataRepository.UserProvider.DeepSave,
						new object[] { transactionManager, entity.UserIdUserCollection_From_TbxUserRole, deepSaveType, childTypes, innerList }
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
						if(child.RoleIdSource != null)
						{
								child.RoleId = child.RoleIdSource.RoleId;
						}

						if(child.UserIdSource != null)
						{
								child.UserId = child.UserIdSource.UserId;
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
	
	#region RoleChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Role</c>
	///</summary>
	public enum RoleChildEntityTypes
	{

		///<summary>
		/// Collection of <c>Role</c> as ManyToMany for UserCollection_From_TbxUserRole
		///</summary>
		[ChildEntityType(typeof(TList<User>))]
		UserIdUserCollection_From_TbxUserRole,

		///<summary>
		/// Collection of <c>Role</c> as OneToMany for TbxUserRoleCollection
		///</summary>
		[ChildEntityType(typeof(TList<TbxUserRole>))]
		TbxUserRoleCollection,
	}
	
	#endregion RoleChildEntityTypes
	
	#region RoleFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;RoleColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Role"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class RoleFilterBuilder : SqlFilterBuilder<RoleColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the RoleFilterBuilder class.
		/// </summary>
		public RoleFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the RoleFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public RoleFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the RoleFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public RoleFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion RoleFilterBuilder
	
	#region RoleParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;RoleColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Role"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class RoleParameterBuilder : ParameterizedSqlFilterBuilder<RoleColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the RoleParameterBuilder class.
		/// </summary>
		public RoleParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the RoleParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public RoleParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the RoleParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public RoleParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion RoleParameterBuilder
	
	#region RoleSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;RoleColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Role"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class RoleSortBuilder : SqlSortBuilder<RoleColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the RoleSqlSortBuilder class.
		/// </summary>
		public RoleSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion RoleSortBuilder
	
} // end namespace
