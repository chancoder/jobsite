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
	/// This class is the base class for any <see cref="JobProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class JobProviderBaseCore : EntityProviderBase<JobSite.Entities.Job, JobSite.Entities.JobKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.JobKey key)
		{
			return Delete(transactionManager, key.JobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _jobNo)
		{
			return Delete(null, _jobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _jobNo);		
		
		#endregion Delete Methods
		
		#region Get By Foreign Key Functions
	
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		FK_tblJob_tblJobCategory Description: 
		/// </summary>
		/// <param name="_jobCategory"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobCategory(System.Int32? _jobCategory)
		{
			int count = -1;
			return GetByJobCategory(_jobCategory, 0,int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		FK_tblJob_tblJobCategory Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategory"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		/// <remarks></remarks>
		public TList<Job> GetByJobCategory(TransactionManager transactionManager, System.Int32? _jobCategory)
		{
			int count = -1;
			return GetByJobCategory(transactionManager, _jobCategory, 0, int.MaxValue, out count);
		}
		
			/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		FK_tblJob_tblJobCategory Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategory"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobCategory(TransactionManager transactionManager, System.Int32? _jobCategory, int start, int pageLength)
		{
			int count = -1;
			return GetByJobCategory(transactionManager, _jobCategory, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		fkTblJobTblJobCategory Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_jobCategory"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobCategory(System.Int32? _jobCategory, int start, int pageLength)
		{
			int count =  -1;
			return GetByJobCategory(null, _jobCategory, start, pageLength,out count);	
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		fkTblJobTblJobCategory Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_jobCategory"></param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobCategory(System.Int32? _jobCategory, int start, int pageLength,out int count)
		{
			return GetByJobCategory(null, _jobCategory, start, pageLength, out count);	
		}
						
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobCategory key.
		///		FK_tblJob_tblJobCategory Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobCategory"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public abstract TList<Job> GetByJobCategory(TransactionManager transactionManager, System.Int32? _jobCategory, int start, int pageLength, out int count);
		
	
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		FK_tblJob_tblJobStatus Description: 
		/// </summary>
		/// <param name="_jobStatus"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobStatus(System.Int32 _jobStatus)
		{
			int count = -1;
			return GetByJobStatus(_jobStatus, 0,int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		FK_tblJob_tblJobStatus Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatus"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		/// <remarks></remarks>
		public TList<Job> GetByJobStatus(TransactionManager transactionManager, System.Int32 _jobStatus)
		{
			int count = -1;
			return GetByJobStatus(transactionManager, _jobStatus, 0, int.MaxValue, out count);
		}
		
			/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		FK_tblJob_tblJobStatus Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatus"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobStatus(TransactionManager transactionManager, System.Int32 _jobStatus, int start, int pageLength)
		{
			int count = -1;
			return GetByJobStatus(transactionManager, _jobStatus, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		fkTblJobTblJobStatus Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_jobStatus"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobStatus(System.Int32 _jobStatus, int start, int pageLength)
		{
			int count =  -1;
			return GetByJobStatus(null, _jobStatus, start, pageLength,out count);	
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		fkTblJobTblJobStatus Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_jobStatus"></param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByJobStatus(System.Int32 _jobStatus, int start, int pageLength,out int count)
		{
			return GetByJobStatus(null, _jobStatus, start, pageLength, out count);	
		}
						
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblJobStatus key.
		///		FK_tblJob_tblJobStatus Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobStatus"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public abstract TList<Job> GetByJobStatus(TransactionManager transactionManager, System.Int32 _jobStatus, int start, int pageLength, out int count);
		
	
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		FK_tblJob_tblEmployer Description: 
		/// </summary>
		/// <param name="_empNo"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByEmpNo(System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(_empNo, 0,int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		FK_tblJob_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		/// <remarks></remarks>
		public TList<Job> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, 0, int.MaxValue, out count);
		}
		
			/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		FK_tblJob_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		///  <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength)
		{
			int count = -1;
			return GetByEmpNo(transactionManager, _empNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		fkTblJobTblEmployer Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_empNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByEmpNo(System.Int32 _empNo, int start, int pageLength)
		{
			int count =  -1;
			return GetByEmpNo(null, _empNo, start, pageLength,out count);	
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		fkTblJobTblEmployer Description: 
		/// </summary>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="_empNo"></param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public TList<Job> GetByEmpNo(System.Int32 _empNo, int start, int pageLength,out int count)
		{
			return GetByEmpNo(null, _empNo, start, pageLength, out count);	
		}
						
		/// <summary>
		/// 	Gets rows from the datasource based on the FK_tblJob_tblEmployer key.
		///		FK_tblJob_tblEmployer Description: 
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_empNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
		public abstract TList<Job> GetByEmpNo(TransactionManager transactionManager, System.Int32 _empNo, int start, int pageLength, out int count);
		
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
		public override JobSite.Entities.Job Get(TransactionManager transactionManager, JobSite.Entities.JobKey key, int start, int pageLength)
		{
			return GetByJobNo(transactionManager, key.JobNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_Job index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public JobSite.Entities.Job GetByJobNo(System.Int32 _jobNo)
		{
			int count = -1;
			return GetByJobNo(null,_jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Job index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public JobSite.Entities.Job GetByJobNo(System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByJobNo(null, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Job index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public JobSite.Entities.Job GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo)
		{
			int count = -1;
			return GetByJobNo(transactionManager, _jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Job index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public JobSite.Entities.Job GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByJobNo(transactionManager, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Job index.
		/// </summary>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public JobSite.Entities.Job GetByJobNo(System.Int32 _jobNo, int start, int pageLength, out int count)
		{
			return GetByJobNo(null, _jobNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_Job index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Job"/> class.</returns>
		public abstract JobSite.Entities.Job GetByJobNo(TransactionManager transactionManager, System.Int32 _jobNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Job&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Job&gt;"/></returns>
		public static TList<Job> Fill(IDataReader reader, TList<Job> rows, int start, int pageLength)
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
				
				JobSite.Entities.Job c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Job")
					.Append("|").Append((System.Int32)reader[((int)JobColumn.JobNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Job>(
					key.ToString(), // EntityTrackingKey
					"Job",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Job();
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
					c.JobNo = (System.Int32)reader[((int)JobColumn.JobNo - 1)];
					c.EmpNo = (System.Int32)reader[((int)JobColumn.EmpNo - 1)];
					c.JobEmpName = (reader.IsDBNull(((int)JobColumn.JobEmpName - 1)))?null:(System.String)reader[((int)JobColumn.JobEmpName - 1)];
					c.JobTown = (reader.IsDBNull(((int)JobColumn.JobTown - 1)))?null:(System.String)reader[((int)JobColumn.JobTown - 1)];
					c.JobPostCode = (reader.IsDBNull(((int)JobColumn.JobPostCode - 1)))?null:(System.String)reader[((int)JobColumn.JobPostCode - 1)];
					c.JobCountry = (reader.IsDBNull(((int)JobColumn.JobCountry - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobCountry - 1)];
					c.JobLat = (reader.IsDBNull(((int)JobColumn.JobLat - 1)))?null:(System.Double?)reader[((int)JobColumn.JobLat - 1)];
					c.JobLng = (reader.IsDBNull(((int)JobColumn.JobLng - 1)))?null:(System.Double?)reader[((int)JobColumn.JobLng - 1)];
					c.JobRef = (reader.IsDBNull(((int)JobColumn.JobRef - 1)))?null:(System.String)reader[((int)JobColumn.JobRef - 1)];
					c.JobTitle = (System.String)reader[((int)JobColumn.JobTitle - 1)];
					c.JobSummary = (reader.IsDBNull(((int)JobColumn.JobSummary - 1)))?null:(System.String)reader[((int)JobColumn.JobSummary - 1)];
					c.JobDetails = (reader.IsDBNull(((int)JobColumn.JobDetails - 1)))?null:(System.String)reader[((int)JobColumn.JobDetails - 1)];
					c.JobStartDate = (reader.IsDBNull(((int)JobColumn.JobStartDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobStartDate - 1)];
					c.JobCloseDate = (reader.IsDBNull(((int)JobColumn.JobCloseDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobCloseDate - 1)];
					c.JobExpiryDate = (reader.IsDBNull(((int)JobColumn.JobExpiryDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobExpiryDate - 1)];
					c.JobSalary = (reader.IsDBNull(((int)JobColumn.JobSalary - 1)))?null:(System.String)reader[((int)JobColumn.JobSalary - 1)];
					c.JobStatus = (System.Int32)reader[((int)JobColumn.JobStatus - 1)];
					c.JobRank = (reader.IsDBNull(((int)JobColumn.JobRank - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobRank - 1)];
					c.JobCategory = (reader.IsDBNull(((int)JobColumn.JobCategory - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobCategory - 1)];
					c.JobSiteId = (reader.IsDBNull(((int)JobColumn.JobSiteId - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobSiteId - 1)];
					c.CreatedBy = (System.Int32)reader[((int)JobColumn.CreatedBy - 1)];
					c.CreatedDate = (System.DateTime)reader[((int)JobColumn.CreatedDate - 1)];
					c.ChangedBy = (reader.IsDBNull(((int)JobColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)JobColumn.ChangedBy - 1)];
					c.ChangedDate = (reader.IsDBNull(((int)JobColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.ChangedDate - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Job"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Job"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Job entity)
		{
			if (!reader.Read()) return;
			
			entity.JobNo = (System.Int32)reader[((int)JobColumn.JobNo - 1)];
			entity.EmpNo = (System.Int32)reader[((int)JobColumn.EmpNo - 1)];
			entity.JobEmpName = (reader.IsDBNull(((int)JobColumn.JobEmpName - 1)))?null:(System.String)reader[((int)JobColumn.JobEmpName - 1)];
			entity.JobTown = (reader.IsDBNull(((int)JobColumn.JobTown - 1)))?null:(System.String)reader[((int)JobColumn.JobTown - 1)];
			entity.JobPostCode = (reader.IsDBNull(((int)JobColumn.JobPostCode - 1)))?null:(System.String)reader[((int)JobColumn.JobPostCode - 1)];
			entity.JobCountry = (reader.IsDBNull(((int)JobColumn.JobCountry - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobCountry - 1)];
			entity.JobLat = (reader.IsDBNull(((int)JobColumn.JobLat - 1)))?null:(System.Double?)reader[((int)JobColumn.JobLat - 1)];
			entity.JobLng = (reader.IsDBNull(((int)JobColumn.JobLng - 1)))?null:(System.Double?)reader[((int)JobColumn.JobLng - 1)];
			entity.JobRef = (reader.IsDBNull(((int)JobColumn.JobRef - 1)))?null:(System.String)reader[((int)JobColumn.JobRef - 1)];
			entity.JobTitle = (System.String)reader[((int)JobColumn.JobTitle - 1)];
			entity.JobSummary = (reader.IsDBNull(((int)JobColumn.JobSummary - 1)))?null:(System.String)reader[((int)JobColumn.JobSummary - 1)];
			entity.JobDetails = (reader.IsDBNull(((int)JobColumn.JobDetails - 1)))?null:(System.String)reader[((int)JobColumn.JobDetails - 1)];
			entity.JobStartDate = (reader.IsDBNull(((int)JobColumn.JobStartDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobStartDate - 1)];
			entity.JobCloseDate = (reader.IsDBNull(((int)JobColumn.JobCloseDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobCloseDate - 1)];
			entity.JobExpiryDate = (reader.IsDBNull(((int)JobColumn.JobExpiryDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.JobExpiryDate - 1)];
			entity.JobSalary = (reader.IsDBNull(((int)JobColumn.JobSalary - 1)))?null:(System.String)reader[((int)JobColumn.JobSalary - 1)];
			entity.JobStatus = (System.Int32)reader[((int)JobColumn.JobStatus - 1)];
			entity.JobRank = (reader.IsDBNull(((int)JobColumn.JobRank - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobRank - 1)];
			entity.JobCategory = (reader.IsDBNull(((int)JobColumn.JobCategory - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobCategory - 1)];
			entity.JobSiteId = (reader.IsDBNull(((int)JobColumn.JobSiteId - 1)))?null:(System.Int32?)reader[((int)JobColumn.JobSiteId - 1)];
			entity.CreatedBy = (System.Int32)reader[((int)JobColumn.CreatedBy - 1)];
			entity.CreatedDate = (System.DateTime)reader[((int)JobColumn.CreatedDate - 1)];
			entity.ChangedBy = (reader.IsDBNull(((int)JobColumn.ChangedBy - 1)))?null:(System.Int32?)reader[((int)JobColumn.ChangedBy - 1)];
			entity.ChangedDate = (reader.IsDBNull(((int)JobColumn.ChangedDate - 1)))?null:(System.DateTime?)reader[((int)JobColumn.ChangedDate - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Job"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Job"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Job entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.JobNo = (System.Int32)dataRow["JobNo"];
			entity.EmpNo = (System.Int32)dataRow["EmpNo"];
			entity.JobEmpName = Convert.IsDBNull(dataRow["JobEmpName"]) ? null : (System.String)dataRow["JobEmpName"];
			entity.JobTown = Convert.IsDBNull(dataRow["JobTown"]) ? null : (System.String)dataRow["JobTown"];
			entity.JobPostCode = Convert.IsDBNull(dataRow["JobPostCode"]) ? null : (System.String)dataRow["JobPostCode"];
			entity.JobCountry = Convert.IsDBNull(dataRow["JobCountry"]) ? null : (System.Int32?)dataRow["JobCountry"];
			entity.JobLat = Convert.IsDBNull(dataRow["JobLat"]) ? null : (System.Double?)dataRow["JobLat"];
			entity.JobLng = Convert.IsDBNull(dataRow["JobLng"]) ? null : (System.Double?)dataRow["JobLng"];
			entity.JobRef = Convert.IsDBNull(dataRow["JobRef"]) ? null : (System.String)dataRow["JobRef"];
			entity.JobTitle = (System.String)dataRow["JobTitle"];
			entity.JobSummary = Convert.IsDBNull(dataRow["JobSummary"]) ? null : (System.String)dataRow["JobSummary"];
			entity.JobDetails = Convert.IsDBNull(dataRow["JobDetails"]) ? null : (System.String)dataRow["JobDetails"];
			entity.JobStartDate = Convert.IsDBNull(dataRow["JobStartDate"]) ? null : (System.DateTime?)dataRow["JobStartDate"];
			entity.JobCloseDate = Convert.IsDBNull(dataRow["JobCloseDate"]) ? null : (System.DateTime?)dataRow["JobCloseDate"];
			entity.JobExpiryDate = Convert.IsDBNull(dataRow["JobExpiryDate"]) ? null : (System.DateTime?)dataRow["JobExpiryDate"];
			entity.JobSalary = Convert.IsDBNull(dataRow["JobSalary"]) ? null : (System.String)dataRow["JobSalary"];
			entity.JobStatus = (System.Int32)dataRow["JobStatus"];
			entity.JobRank = Convert.IsDBNull(dataRow["JobRank"]) ? null : (System.Int32?)dataRow["JobRank"];
			entity.JobCategory = Convert.IsDBNull(dataRow["JobCategory"]) ? null : (System.Int32?)dataRow["JobCategory"];
			entity.JobSiteId = Convert.IsDBNull(dataRow["JobSiteID"]) ? null : (System.Int32?)dataRow["JobSiteID"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Job"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Job Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Job entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;

			#region JobCategorySource	
			if (CanDeepLoad(entity, "JobCategory|JobCategorySource", deepLoadType, innerList) 
				&& entity.JobCategorySource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = (entity.JobCategory ?? (int)0);
				JobCategory tmpEntity = EntityManager.LocateEntity<JobCategory>(EntityLocator.ConstructKeyFromPkItems(typeof(JobCategory), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.JobCategorySource = tmpEntity;
				else
					entity.JobCategorySource = DataRepository.JobCategoryProvider.GetByJobCategoryId(transactionManager, (entity.JobCategory ?? (int)0));		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobCategorySource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.JobCategorySource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.JobCategoryProvider.DeepLoad(transactionManager, entity.JobCategorySource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion JobCategorySource

			#region JobStatusSource	
			if (CanDeepLoad(entity, "JobStatus|JobStatusSource", deepLoadType, innerList) 
				&& entity.JobStatusSource == null)
			{
				object[] pkItems = new object[1];
				pkItems[0] = entity.JobStatus;
				JobStatus tmpEntity = EntityManager.LocateEntity<JobStatus>(EntityLocator.ConstructKeyFromPkItems(typeof(JobStatus), pkItems), DataRepository.Provider.EnableEntityTracking);
				if (tmpEntity != null)
					entity.JobStatusSource = tmpEntity;
				else
					entity.JobStatusSource = DataRepository.JobStatusProvider.GetByJobStatusId(transactionManager, entity.JobStatus);		
				
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobStatusSource' loaded. key " + entity.EntityTrackingKey);
				#endif 
				
				if (deep && entity.JobStatusSource != null)
				{
					innerList.SkipChildren = true;
					DataRepository.JobStatusProvider.DeepLoad(transactionManager, entity.JobStatusSource, deep, deepLoadType, childTypes, innerList);
					innerList.SkipChildren = false;
				}
					
			}
			#endregion JobStatusSource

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
			// Deep load child collections  - Call GetByJobNo methods when available
			
			#region JobStats
			// RelationshipType.OneToOne
			if (CanDeepLoad(entity, "JobStats|JobStats", deepLoadType, innerList))
			{
				entity.JobStats = DataRepository.JobStatsProvider.GetByJobNo(transactionManager, entity.JobNo);
				#if NETTIERS_DEBUG
				System.Diagnostics.Debug.WriteLine("- property 'JobStats' loaded. key " + entity.EntityTrackingKey);
				#endif 

				if (deep && entity.JobStats != null)
				{
					deepHandles.Add("JobStats",
						new KeyValuePair<Delegate, object>((DeepLoadSingleHandle< JobStats >) DataRepository.JobStatsProvider.DeepLoad,
						new object[] { transactionManager, entity.JobStats, deep, deepLoadType, childTypes, innerList }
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
		/// Deep Save the entire object graph of the JobSite.Entities.Job object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Job instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Job Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Job entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			
			#region JobCategorySource
			if (CanDeepSave(entity, "JobCategory|JobCategorySource", deepSaveType, innerList) 
				&& entity.JobCategorySource != null)
			{
				DataRepository.JobCategoryProvider.Save(transactionManager, entity.JobCategorySource);
				entity.JobCategory = entity.JobCategorySource.JobCategoryId;
			}
			#endregion 
			
			#region JobStatusSource
			if (CanDeepSave(entity, "JobStatus|JobStatusSource", deepSaveType, innerList) 
				&& entity.JobStatusSource != null)
			{
				DataRepository.JobStatusProvider.Save(transactionManager, entity.JobStatusSource);
				entity.JobStatus = entity.JobStatusSource.JobStatusId;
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

			#region JobStats
			if (CanDeepSave(entity.JobStats, "JobStats|JobStats", deepSaveType, innerList))
			{

				if (entity.JobStats != null)
				{
					// update each child parent id with the real parent id (mostly used on insert)

					entity.JobStats.JobNo = entity.JobNo;
					//DataRepository.JobStatsProvider.Save(transactionManager, entity.JobStats);
					deepHandles.Add("JobStats",
						new KeyValuePair<Delegate, object>((DeepSaveSingleHandle< JobStats >) DataRepository.JobStatsProvider.DeepSave,
						new object[] { transactionManager, entity.JobStats, deepSaveType, childTypes, innerList }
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
	
	#region JobChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Job</c>
	///</summary>
	public enum JobChildEntityTypes
	{
		
		///<summary>
		/// Composite Property for <c>JobCategory</c> at JobCategorySource
		///</summary>
		[ChildEntityType(typeof(JobCategory))]
		JobCategory,
			
		///<summary>
		/// Composite Property for <c>JobStatus</c> at JobStatusSource
		///</summary>
		[ChildEntityType(typeof(JobStatus))]
		JobStatus,
			
		///<summary>
		/// Composite Property for <c>Employer</c> at EmpNoSource
		///</summary>
		[ChildEntityType(typeof(Employer))]
		Employer,
			///<summary>
		/// Entity <c>JobStats</c> as OneToOne for JobStats
		///</summary>
		[ChildEntityType(typeof(JobStats))]
		JobStats,
	}
	
	#endregion JobChildEntityTypes
	
	#region JobFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;JobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobFilterBuilder : SqlFilterBuilder<JobColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobFilterBuilder class.
		/// </summary>
		public JobFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobFilterBuilder
	
	#region JobParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;JobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobParameterBuilder : ParameterizedSqlFilterBuilder<JobColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobParameterBuilder class.
		/// </summary>
		public JobParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobParameterBuilder
	
	#region JobSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;JobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class JobSortBuilder : SqlSortBuilder<JobColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobSqlSortBuilder class.
		/// </summary>
		public JobSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion JobSortBuilder
	
} // end namespace
