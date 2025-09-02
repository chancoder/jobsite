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
	/// This class is the base class for any <see cref="VwJobsToBeLiveProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract class VwJobsToBeLiveProviderBaseCore : EntityViewProviderBase<VwJobsToBeLive>
	{
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions
		
		/*
		///<summary>
		/// Fill an VList&lt;VwJobsToBeLive&gt; From a DataSet
		///</summary>
		/// <param name="dataSet">the DataSet</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList&lt;VwJobsToBeLive&gt;"/></returns>
		protected static VList&lt;VwJobsToBeLive&gt; Fill(DataSet dataSet, VList<VwJobsToBeLive> rows, int start, int pagelen)
		{
			if (dataSet.Tables.Count == 1)
			{
				return Fill(dataSet.Tables[0], rows, start, pagelen);
			}
			else
			{
				return new VList<VwJobsToBeLive>();
			}	
		}
		
		
		///<summary>
		/// Fill an VList&lt;VwJobsToBeLive&gt; From a DataTable
		///</summary>
		/// <param name="dataTable">the DataTable that hold the data.</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList<VwJobsToBeLive>"/></returns>
		protected static VList&lt;VwJobsToBeLive&gt; Fill(DataTable dataTable, VList<VwJobsToBeLive> rows, int start, int pagelen)
		{
			int recordnum = 0;
			
			System.Collections.IEnumerator dataRows =  dataTable.Rows.GetEnumerator();
			
			while (dataRows.MoveNext() && (pagelen != 0))
			{
				if(recordnum >= start)
				{
					DataRow row = (DataRow)dataRows.Current;
				
					VwJobsToBeLive c = new VwJobsToBeLive();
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
		/// Fill an <see cref="VList&lt;VwJobsToBeLive&gt;"/> From a DataReader.
		///</summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pageLength">number of row.</param>
		///<returns>a <see cref="VList&lt;VwJobsToBeLive&gt;"/></returns>
		protected VList<VwJobsToBeLive> Fill(IDataReader reader, VList<VwJobsToBeLive> rows, int start, int pageLength)
		{
			int recordnum = 0;
			while (reader.Read() && (pageLength != 0))
			{
				if(recordnum >= start)
				{
					VwJobsToBeLive entity = null;
					if (DataRepository.Provider.UseEntityFactory)
					{
						entity = EntityManager.CreateViewEntity<VwJobsToBeLive>("VwJobsToBeLive",  DataRepository.Provider.EntityCreationalFactoryType); 
					}
					else
					{
						entity = new VwJobsToBeLive();
					}
					
					entity.SuppressEntityEvents = true;

					entity.JobNo = (System.Int32)reader[((int)VwJobsToBeLiveColumn.JobNo)];
					//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
					entity.EmpNo = (System.Int32)reader[((int)VwJobsToBeLiveColumn.EmpNo)];
					//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
					entity.JobEmpName = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobEmpName)];
					//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
					entity.JobTown = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobTown)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobTown)];
					//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
					entity.JobPostCode = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobPostCode)];
					//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
					entity.JobCountry = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobCountry)];
					//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
					entity.JobLat = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsToBeLiveColumn.JobLat)];
					//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
					entity.JobLng = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsToBeLiveColumn.JobLng)];
					//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
					entity.JobRef = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobRef)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobRef)];
					//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
					entity.JobTitle = (System.String)reader[((int)VwJobsToBeLiveColumn.JobTitle)];
					//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
					entity.JobSummary = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobSummary)];
					//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
					entity.JobDetails = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobDetails)];
					//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
					entity.JobStartDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobStartDate)];
					//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
					entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobCloseDate)];
					//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
					entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobExpiryDate)];
					//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
					entity.JobSalary = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobSalary)];
					//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
					entity.JobRank = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobRank)];
					//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
					entity.JobSiteId = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobSiteId)];
					//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
					entity.CreatedBy = (System.Int32)reader[((int)VwJobsToBeLiveColumn.CreatedBy)];
					//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
					entity.CreatedDate = (System.DateTime)reader[((int)VwJobsToBeLiveColumn.CreatedDate)];
					//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
					entity.ChangedBy = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.ChangedBy)];
					//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
					entity.ChangedDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.ChangedDate)];
					//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
					entity.JobCategoryId = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategoryId)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobCategoryId)];
					//entity.JobCategoryId = (Convert.IsDBNull(reader["JobCategoryID"]))?(int)0:(System.Int32?)reader["JobCategoryID"];
					entity.JobCategory = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobCategory)];
					//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
					entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobCategoryAlt)];
					//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
					entity.JobStatus = (System.String)reader[((int)VwJobsToBeLiveColumn.JobStatus)];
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
		/// Refreshes the <see cref="VwJobsToBeLive"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsToBeLive"/> object to refresh.</param>
		protected void RefreshEntity(IDataReader reader, VwJobsToBeLive entity)
		{
			reader.Read();
			entity.JobNo = (System.Int32)reader[((int)VwJobsToBeLiveColumn.JobNo)];
			//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
			entity.EmpNo = (System.Int32)reader[((int)VwJobsToBeLiveColumn.EmpNo)];
			//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
			entity.JobEmpName = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobEmpName)];
			//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
			entity.JobTown = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobTown)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobTown)];
			//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
			entity.JobPostCode = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobPostCode)];
			//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
			entity.JobCountry = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobCountry)];
			//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
			entity.JobLat = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsToBeLiveColumn.JobLat)];
			//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
			entity.JobLng = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsToBeLiveColumn.JobLng)];
			//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
			entity.JobRef = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobRef)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobRef)];
			//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
			entity.JobTitle = (System.String)reader[((int)VwJobsToBeLiveColumn.JobTitle)];
			//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
			entity.JobSummary = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobSummary)];
			//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
			entity.JobDetails = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobDetails)];
			//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
			entity.JobStartDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobStartDate)];
			//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
			entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobCloseDate)];
			//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
			entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.JobExpiryDate)];
			//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
			entity.JobSalary = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobSalary)];
			//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
			entity.JobRank = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobRank)];
			//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
			entity.JobSiteId = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobSiteId)];
			//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
			entity.CreatedBy = (System.Int32)reader[((int)VwJobsToBeLiveColumn.CreatedBy)];
			//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
			entity.CreatedDate = (System.DateTime)reader[((int)VwJobsToBeLiveColumn.CreatedDate)];
			//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
			entity.ChangedBy = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.ChangedBy)];
			//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
			entity.ChangedDate = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwJobsToBeLiveColumn.ChangedDate)];
			//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
			entity.JobCategoryId = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategoryId)))?null:(System.Int32?)reader[((int)VwJobsToBeLiveColumn.JobCategoryId)];
			//entity.JobCategoryId = (Convert.IsDBNull(reader["JobCategoryID"]))?(int)0:(System.Int32?)reader["JobCategoryID"];
			entity.JobCategory = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobCategory)];
			//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
			entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsToBeLiveColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsToBeLiveColumn.JobCategoryAlt)];
			//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
			entity.JobStatus = (System.String)reader[((int)VwJobsToBeLiveColumn.JobStatus)];
			//entity.JobStatus = (Convert.IsDBNull(reader["JobStatus"]))?string.Empty:(System.String)reader["JobStatus"];
			reader.Close();
	
			entity.AcceptChanges();
		}
		
		/*
		/// <summary>
		/// Refreshes the <see cref="VwJobsToBeLive"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsToBeLive"/> object.</param>
		protected static void RefreshEntity(DataSet dataSet, VwJobsToBeLive entity)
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
			entity.JobStatus = (Convert.IsDBNull(dataRow["JobStatus"]))?string.Empty:(System.String)dataRow["JobStatus"];
			entity.AcceptChanges();
		}
		*/
			
		#endregion Helper Functions
	}//end class

	#region VwJobsToBeLiveFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveFilterBuilder : SqlFilterBuilder<VwJobsToBeLiveColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilterBuilder class.
		/// </summary>
		public VwJobsToBeLiveFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsToBeLiveFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsToBeLiveFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsToBeLiveFilterBuilder

	#region VwJobsToBeLiveParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveParameterBuilder : ParameterizedSqlFilterBuilder<VwJobsToBeLiveColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveParameterBuilder class.
		/// </summary>
		public VwJobsToBeLiveParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsToBeLiveParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsToBeLiveParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsToBeLiveParameterBuilder
	
	#region VwJobsToBeLiveSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class VwJobsToBeLiveSortBuilder : SqlSortBuilder<VwJobsToBeLiveColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveSqlSortBuilder class.
		/// </summary>
		public VwJobsToBeLiveSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion VwJobsToBeLiveSortBuilder

} // end namespace
