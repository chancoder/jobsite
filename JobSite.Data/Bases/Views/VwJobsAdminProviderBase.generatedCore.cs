#region Using directives

using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="VwJobsAdminProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract class VwJobsAdminProviderBaseCore : EntityViewProviderBase<VwJobsAdmin>
	{
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions
		
		/*
		///<summary>
		/// Fill an VList&lt;VwJobsAdmin&gt; From a DataSet
		///</summary>
		/// <param name="dataSet">the DataSet</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList&lt;VwJobsAdmin&gt;"/></returns>
		protected static VList&lt;VwJobsAdmin&gt; Fill(DataSet dataSet, VList<VwJobsAdmin> rows, int start, int pagelen)
		{
			if (dataSet.Tables.Count == 1)
			{
				return Fill(dataSet.Tables[0], rows, start, pagelen);
			}
			else
			{
				return new VList<VwJobsAdmin>();
			}	
		}
		
		
		///<summary>
		/// Fill an VList&lt;VwJobsAdmin&gt; From a DataTable
		///</summary>
		/// <param name="dataTable">the DataTable that hold the data.</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList<VwJobsAdmin>"/></returns>
		protected static VList&lt;VwJobsAdmin&gt; Fill(DataTable dataTable, VList<VwJobsAdmin> rows, int start, int pagelen)
		{
			int recordnum = 0;
			
			System.Collections.IEnumerator dataRows =  dataTable.Rows.GetEnumerator();
			
			while (dataRows.MoveNext() && (pagelen != 0))
			{
				if(recordnum >= start)
				{
					DataRow row = (DataRow)dataRows.Current;
				
					VwJobsAdmin c = new VwJobsAdmin();
					c.JobNo = (Convert.IsDBNull(row["JobNo"]))?(int)0:(System.Int32)row["JobNo"];
					c.EmpNo = (Convert.IsDBNull(row["EmpNo"]))?(int)0:(System.Int32)row["EmpNo"];
					c.JobEmpName = (Convert.IsDBNull(row["JobEmpName"]))?string.Empty:(System.String)row["JobEmpName"];
					c.JobTown = (Convert.IsDBNull(row["JobTown"]))?string.Empty:(System.String)row["JobTown"];
					c.JobPostCode = (Convert.IsDBNull(row["JobPostCode"]))?string.Empty:(System.String)row["JobPostCode"];
					c.JobCountry = (Convert.IsDBNull(row["JobCountry"]))?(int)0:(System.Int32?)row["JobCountry"];
					c.JobLat = (Convert.IsDBNull(row["JobLat"]))?0.0f:(System.Double?)row["JobLat"];
					c.JobLng = (Convert.IsDBNull(row["JobLng"]))?0.0f:(System.Double?)row["JobLng"];
					c.JobRef = (Convert.IsDBNull(row["JobRef"]))?string.Empty:(System.String)row["JobRef"];
					c.JobTitle = (Convert.IsDBNull(row["JobTitle"]))?string.Empty:(System.String)row["JobTitle"];
					c.JobSummary = (Convert.IsDBNull(row["JobSummary"]))?string.Empty:(System.String)row["JobSummary"];
					c.JobDetails = (Convert.IsDBNull(row["JobDetails"]))?string.Empty:(System.String)row["JobDetails"];
					c.JobStartDate = (Convert.IsDBNull(row["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)row["JobStartDate"];
					c.JobCloseDate = (Convert.IsDBNull(row["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)row["JobCloseDate"];
					c.JobExpiryDate = (Convert.IsDBNull(row["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)row["JobExpiryDate"];
					c.JobSalary = (Convert.IsDBNull(row["JobSalary"]))?string.Empty:(System.String)row["JobSalary"];
					c.JobRank = (Convert.IsDBNull(row["JobRank"]))?(int)0:(System.Int32?)row["JobRank"];
					c.JobSiteId = (Convert.IsDBNull(row["JobSiteID"]))?(int)0:(System.Int32?)row["JobSiteID"];
					c.CreatedBy = (Convert.IsDBNull(row["CreatedBy"]))?(int)0:(System.Int32)row["CreatedBy"];
					c.CreatedDate = (Convert.IsDBNull(row["CreatedDate"]))?DateTime.MinValue:(System.DateTime)row["CreatedDate"];
					c.ChangedBy = (Convert.IsDBNull(row["ChangedBy"]))?(int)0:(System.Int32?)row["ChangedBy"];
					c.ChangedDate = (Convert.IsDBNull(row["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)row["ChangedDate"];
					c.JobCategoryId = (Convert.IsDBNull(row["JobCategoryID"]))?(int)0:(System.Int32?)row["JobCategoryID"];
					c.JobCategory = (Convert.IsDBNull(row["JobCategory"]))?string.Empty:(System.String)row["JobCategory"];
					c.JobCategoryAlt = (Convert.IsDBNull(row["JobCategoryAlt"]))?string.Empty:(System.String)row["JobCategoryAlt"];
					c.JobInResult = (Convert.IsDBNull(row["JobInResult"]))?(int)0:(System.Int32?)row["JobInResult"];
					c.JobView = (Convert.IsDBNull(row["JobView"]))?(int)0:(System.Int32?)row["JobView"];
					c.JobStatus = (Convert.IsDBNull(row["JobStatus"]))?string.Empty:(System.String)row["JobStatus"];
					c.AcceptChanges();
					rows.Add(c);
					pagelen -= 1;
				}
				recordnum += 1;
			}
			return rows;
		}
		*/	
						
		///<summary>
		/// Fill an <see cref="VList&lt;VwJobsAdmin&gt;"/> From a DataReader.
		///</summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pageLength">number of row.</param>
		///<returns>a <see cref="VList&lt;VwJobsAdmin&gt;"/></returns>
		protected VList<VwJobsAdmin> Fill(IDataReader reader, VList<VwJobsAdmin> rows, int start, int pageLength)
		{
			int recordnum = 0;
			while (reader.Read() && (pageLength != 0))
			{
				if(recordnum >= start)
				{
					VwJobsAdmin entity = null;
					if (DataRepository.Provider.UseEntityFactory)
					{
						entity = EntityManager.CreateViewEntity<VwJobsAdmin>("VwJobsAdmin",  DataRepository.Provider.EntityCreationalFactoryType); 
					}
					else
					{
						entity = new VwJobsAdmin();
					}
					
					entity.SuppressEntityEvents = true;

					entity.JobNo = (System.Int32)reader[((int)VwJobsAdminColumn.JobNo)];
					//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
					entity.EmpNo = (System.Int32)reader[((int)VwJobsAdminColumn.EmpNo)];
					//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
					entity.JobEmpName = (reader.IsDBNull(((int)VwJobsAdminColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobEmpName)];
					//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
					entity.JobTown = (reader.IsDBNull(((int)VwJobsAdminColumn.JobTown)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobTown)];
					//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
					entity.JobPostCode = (reader.IsDBNull(((int)VwJobsAdminColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobPostCode)];
					//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
					entity.JobCountry = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobCountry)];
					//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
					entity.JobLat = (reader.IsDBNull(((int)VwJobsAdminColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsAdminColumn.JobLat)];
					//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
					entity.JobLng = (reader.IsDBNull(((int)VwJobsAdminColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsAdminColumn.JobLng)];
					//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
					entity.JobRef = (reader.IsDBNull(((int)VwJobsAdminColumn.JobRef)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobRef)];
					//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
					entity.JobTitle = (System.String)reader[((int)VwJobsAdminColumn.JobTitle)];
					//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
					entity.JobSummary = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobSummary)];
					//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
					entity.JobDetails = (reader.IsDBNull(((int)VwJobsAdminColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobDetails)];
					//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
					entity.JobStartDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobStartDate)];
					//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
					entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobCloseDate)];
					//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
					entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobExpiryDate)];
					//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
					entity.JobSalary = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobSalary)];
					//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
					entity.JobRank = (reader.IsDBNull(((int)VwJobsAdminColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobRank)];
					//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
					entity.JobSiteId = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobSiteId)];
					//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
					entity.CreatedBy = (System.Int32)reader[((int)VwJobsAdminColumn.CreatedBy)];
					//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
					entity.CreatedDate = (System.DateTime)reader[((int)VwJobsAdminColumn.CreatedDate)];
					//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
					entity.ChangedBy = (reader.IsDBNull(((int)VwJobsAdminColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.ChangedBy)];
					//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
					entity.ChangedDate = (reader.IsDBNull(((int)VwJobsAdminColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.ChangedDate)];
					//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
					entity.JobCategoryId = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategoryId)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobCategoryId)];
					//entity.JobCategoryId = (Convert.IsDBNull(reader["JobCategoryID"]))?(int)0:(System.Int32?)reader["JobCategoryID"];
					entity.JobCategory = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobCategory)];
					//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
					entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobCategoryAlt)];
					//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
					entity.JobInResult = (reader.IsDBNull(((int)VwJobsAdminColumn.JobInResult)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobInResult)];
					//entity.JobInResult = (Convert.IsDBNull(reader["JobInResult"]))?(int)0:(System.Int32?)reader["JobInResult"];
					entity.JobView = (reader.IsDBNull(((int)VwJobsAdminColumn.JobView)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobView)];
					//entity.JobView = (Convert.IsDBNull(reader["JobView"]))?(int)0:(System.Int32?)reader["JobView"];
					entity.JobStatus = (System.String)reader[((int)VwJobsAdminColumn.JobStatus)];
					//entity.JobStatus = (Convert.IsDBNull(reader["JobStatus"]))?string.Empty:(System.String)reader["JobStatus"];
					entity.AcceptChanges();
					entity.SuppressEntityEvents = false;
					
					rows.Add(entity);
					pageLength -= 1;
				}
				recordnum += 1;
			}
			return rows;
		}
		
		
		/// <summary>
		/// Refreshes the <see cref="VwJobsAdmin"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsAdmin"/> object to refresh.</param>
		protected void RefreshEntity(IDataReader reader, VwJobsAdmin entity)
		{
			reader.Read();
			entity.JobNo = (System.Int32)reader[((int)VwJobsAdminColumn.JobNo)];
			//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
			entity.EmpNo = (System.Int32)reader[((int)VwJobsAdminColumn.EmpNo)];
			//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
			entity.JobEmpName = (reader.IsDBNull(((int)VwJobsAdminColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobEmpName)];
			//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
			entity.JobTown = (reader.IsDBNull(((int)VwJobsAdminColumn.JobTown)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobTown)];
			//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
			entity.JobPostCode = (reader.IsDBNull(((int)VwJobsAdminColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobPostCode)];
			//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
			entity.JobCountry = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobCountry)];
			//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
			entity.JobLat = (reader.IsDBNull(((int)VwJobsAdminColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsAdminColumn.JobLat)];
			//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
			entity.JobLng = (reader.IsDBNull(((int)VwJobsAdminColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsAdminColumn.JobLng)];
			//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
			entity.JobRef = (reader.IsDBNull(((int)VwJobsAdminColumn.JobRef)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobRef)];
			//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
			entity.JobTitle = (System.String)reader[((int)VwJobsAdminColumn.JobTitle)];
			//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
			entity.JobSummary = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobSummary)];
			//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
			entity.JobDetails = (reader.IsDBNull(((int)VwJobsAdminColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobDetails)];
			//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
			entity.JobStartDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobStartDate)];
			//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
			entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobCloseDate)];
			//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
			entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsAdminColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.JobExpiryDate)];
			//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
			entity.JobSalary = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobSalary)];
			//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
			entity.JobRank = (reader.IsDBNull(((int)VwJobsAdminColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobRank)];
			//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
			entity.JobSiteId = (reader.IsDBNull(((int)VwJobsAdminColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobSiteId)];
			//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
			entity.CreatedBy = (System.Int32)reader[((int)VwJobsAdminColumn.CreatedBy)];
			//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
			entity.CreatedDate = (System.DateTime)reader[((int)VwJobsAdminColumn.CreatedDate)];
			//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
			entity.ChangedBy = (reader.IsDBNull(((int)VwJobsAdminColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.ChangedBy)];
			//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
			entity.ChangedDate = (reader.IsDBNull(((int)VwJobsAdminColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwJobsAdminColumn.ChangedDate)];
			//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
			entity.JobCategoryId = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategoryId)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobCategoryId)];
			//entity.JobCategoryId = (Convert.IsDBNull(reader["JobCategoryID"]))?(int)0:(System.Int32?)reader["JobCategoryID"];
			entity.JobCategory = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobCategory)];
			//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
			entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsAdminColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsAdminColumn.JobCategoryAlt)];
			//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
			entity.JobInResult = (reader.IsDBNull(((int)VwJobsAdminColumn.JobInResult)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobInResult)];
			//entity.JobInResult = (Convert.IsDBNull(reader["JobInResult"]))?(int)0:(System.Int32?)reader["JobInResult"];
			entity.JobView = (reader.IsDBNull(((int)VwJobsAdminColumn.JobView)))?null:(System.Int32?)reader[((int)VwJobsAdminColumn.JobView)];
			//entity.JobView = (Convert.IsDBNull(reader["JobView"]))?(int)0:(System.Int32?)reader["JobView"];
			entity.JobStatus = (System.String)reader[((int)VwJobsAdminColumn.JobStatus)];
			//entity.JobStatus = (Convert.IsDBNull(reader["JobStatus"]))?string.Empty:(System.String)reader["JobStatus"];
			reader.Close();
	
			entity.AcceptChanges();
		}
		
		/*
		/// <summary>
		/// Refreshes the <see cref="VwJobsAdmin"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsAdmin"/> object.</param>
		protected static void RefreshEntity(DataSet dataSet, VwJobsAdmin entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.JobNo = (Convert.IsDBNull(dataRow["JobNo"]))?(int)0:(System.Int32)dataRow["JobNo"];
			entity.EmpNo = (Convert.IsDBNull(dataRow["EmpNo"]))?(int)0:(System.Int32)dataRow["EmpNo"];
			entity.JobEmpName = (Convert.IsDBNull(dataRow["JobEmpName"]))?string.Empty:(System.String)dataRow["JobEmpName"];
			entity.JobTown = (Convert.IsDBNull(dataRow["JobTown"]))?string.Empty:(System.String)dataRow["JobTown"];
			entity.JobPostCode = (Convert.IsDBNull(dataRow["JobPostCode"]))?string.Empty:(System.String)dataRow["JobPostCode"];
			entity.JobCountry = (Convert.IsDBNull(dataRow["JobCountry"]))?(int)0:(System.Int32?)dataRow["JobCountry"];
			entity.JobLat = (Convert.IsDBNull(dataRow["JobLat"]))?0.0f:(System.Double?)dataRow["JobLat"];
			entity.JobLng = (Convert.IsDBNull(dataRow["JobLng"]))?0.0f:(System.Double?)dataRow["JobLng"];
			entity.JobRef = (Convert.IsDBNull(dataRow["JobRef"]))?string.Empty:(System.String)dataRow["JobRef"];
			entity.JobTitle = (Convert.IsDBNull(dataRow["JobTitle"]))?string.Empty:(System.String)dataRow["JobTitle"];
			entity.JobSummary = (Convert.IsDBNull(dataRow["JobSummary"]))?string.Empty:(System.String)dataRow["JobSummary"];
			entity.JobDetails = (Convert.IsDBNull(dataRow["JobDetails"]))?string.Empty:(System.String)dataRow["JobDetails"];
			entity.JobStartDate = (Convert.IsDBNull(dataRow["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)dataRow["JobStartDate"];
			entity.JobCloseDate = (Convert.IsDBNull(dataRow["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)dataRow["JobCloseDate"];
			entity.JobExpiryDate = (Convert.IsDBNull(dataRow["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)dataRow["JobExpiryDate"];
			entity.JobSalary = (Convert.IsDBNull(dataRow["JobSalary"]))?string.Empty:(System.String)dataRow["JobSalary"];
			entity.JobRank = (Convert.IsDBNull(dataRow["JobRank"]))?(int)0:(System.Int32?)dataRow["JobRank"];
			entity.JobSiteId = (Convert.IsDBNull(dataRow["JobSiteID"]))?(int)0:(System.Int32?)dataRow["JobSiteID"];
			entity.CreatedBy = (Convert.IsDBNull(dataRow["CreatedBy"]))?(int)0:(System.Int32)dataRow["CreatedBy"];
			entity.CreatedDate = (Convert.IsDBNull(dataRow["CreatedDate"]))?DateTime.MinValue:(System.DateTime)dataRow["CreatedDate"];
			entity.ChangedBy = (Convert.IsDBNull(dataRow["ChangedBy"]))?(int)0:(System.Int32?)dataRow["ChangedBy"];
			entity.ChangedDate = (Convert.IsDBNull(dataRow["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)dataRow["ChangedDate"];
			entity.JobCategoryId = (Convert.IsDBNull(dataRow["JobCategoryID"]))?(int)0:(System.Int32?)dataRow["JobCategoryID"];
			entity.JobCategory = (Convert.IsDBNull(dataRow["JobCategory"]))?string.Empty:(System.String)dataRow["JobCategory"];
			entity.JobCategoryAlt = (Convert.IsDBNull(dataRow["JobCategoryAlt"]))?string.Empty:(System.String)dataRow["JobCategoryAlt"];
			entity.JobInResult = (Convert.IsDBNull(dataRow["JobInResult"]))?(int)0:(System.Int32?)dataRow["JobInResult"];
			entity.JobView = (Convert.IsDBNull(dataRow["JobView"]))?(int)0:(System.Int32?)dataRow["JobView"];
			entity.JobStatus = (Convert.IsDBNull(dataRow["JobStatus"]))?string.Empty:(System.String)dataRow["JobStatus"];
			entity.AcceptChanges();
		}
		*/
			
		#endregion Helper Functions
	}//end class

	#region VwJobsAdminFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminFilterBuilder : SqlFilterBuilder<VwJobsAdminColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilterBuilder class.
		/// </summary>
		public VwJobsAdminFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsAdminFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsAdminFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsAdminFilterBuilder

	#region VwJobsAdminParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminParameterBuilder : ParameterizedSqlFilterBuilder<VwJobsAdminColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminParameterBuilder class.
		/// </summary>
		public VwJobsAdminParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsAdminParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsAdminParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsAdminParameterBuilder
	
	#region VwJobsAdminSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class VwJobsAdminSortBuilder : SqlSortBuilder<VwJobsAdminColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminSqlSortBuilder class.
		/// </summary>
		public VwJobsAdminSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion VwJobsAdminSortBuilder

} // end namespace
