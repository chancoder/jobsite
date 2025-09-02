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
	/// This class is the base class for any <see cref="VwJobsLiveProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract class VwJobsLiveProviderBaseCore : EntityViewProviderBase<VwJobsLive>
	{
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions
		
		/*
		///<summary>
		/// Fill an VList&lt;VwJobsLive&gt; From a DataSet
		///</summary>
		/// <param name="dataSet">the DataSet</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList&lt;VwJobsLive&gt;"/></returns>
		protected static VList&lt;VwJobsLive&gt; Fill(DataSet dataSet, VList<VwJobsLive> rows, int start, int pagelen)
		{
			if (dataSet.Tables.Count == 1)
			{
				return Fill(dataSet.Tables[0], rows, start, pagelen);
			}
			else
			{
				return new VList<VwJobsLive>();
			}	
		}
		
		
		///<summary>
		/// Fill an VList&lt;VwJobsLive&gt; From a DataTable
		///</summary>
		/// <param name="dataTable">the DataTable that hold the data.</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList<VwJobsLive>"/></returns>
		protected static VList&lt;VwJobsLive&gt; Fill(DataTable dataTable, VList<VwJobsLive> rows, int start, int pagelen)
		{
			int recordnum = 0;
			
			System.Collections.IEnumerator dataRows =  dataTable.Rows.GetEnumerator();
			
			while (dataRows.MoveNext() && (pagelen != 0))
			{
				if(recordnum >= start)
				{
					DataRow row = (DataRow)dataRows.Current;
				
					VwJobsLive c = new VwJobsLive();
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
					c.JobCategory = (Convert.IsDBNull(row["JobCategory"]))?string.Empty:(System.String)row["JobCategory"];
					c.JobCategoryAlt = (Convert.IsDBNull(row["JobCategoryAlt"]))?string.Empty:(System.String)row["JobCategoryAlt"];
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
		/// Fill an <see cref="VList&lt;VwJobsLive&gt;"/> From a DataReader.
		///</summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pageLength">number of row.</param>
		///<returns>a <see cref="VList&lt;VwJobsLive&gt;"/></returns>
		protected VList<VwJobsLive> Fill(IDataReader reader, VList<VwJobsLive> rows, int start, int pageLength)
		{
			int recordnum = 0;
			while (reader.Read() && (pageLength != 0))
			{
				if(recordnum >= start)
				{
					VwJobsLive entity = null;
					if (DataRepository.Provider.UseEntityFactory)
					{
						entity = EntityManager.CreateViewEntity<VwJobsLive>("VwJobsLive",  DataRepository.Provider.EntityCreationalFactoryType); 
					}
					else
					{
						entity = new VwJobsLive();
					}
					
					entity.SuppressEntityEvents = true;

					entity.JobNo = (System.Int32)reader[((int)VwJobsLiveColumn.JobNo)];
					//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
					entity.EmpNo = (System.Int32)reader[((int)VwJobsLiveColumn.EmpNo)];
					//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
					entity.JobEmpName = (reader.IsDBNull(((int)VwJobsLiveColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobEmpName)];
					//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
					entity.JobTown = (reader.IsDBNull(((int)VwJobsLiveColumn.JobTown)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobTown)];
					//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
					entity.JobPostCode = (reader.IsDBNull(((int)VwJobsLiveColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobPostCode)];
					//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
					entity.JobCountry = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobCountry)];
					//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
					entity.JobLat = (reader.IsDBNull(((int)VwJobsLiveColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsLiveColumn.JobLat)];
					//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
					entity.JobLng = (reader.IsDBNull(((int)VwJobsLiveColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsLiveColumn.JobLng)];
					//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
					entity.JobRef = (reader.IsDBNull(((int)VwJobsLiveColumn.JobRef)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobRef)];
					//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
					entity.JobTitle = (System.String)reader[((int)VwJobsLiveColumn.JobTitle)];
					//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
					entity.JobSummary = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobSummary)];
					//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
					entity.JobDetails = (reader.IsDBNull(((int)VwJobsLiveColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobDetails)];
					//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
					entity.JobStartDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobStartDate)];
					//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
					entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobCloseDate)];
					//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
					entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobExpiryDate)];
					//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
					entity.JobSalary = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobSalary)];
					//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
					entity.JobRank = (reader.IsDBNull(((int)VwJobsLiveColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobRank)];
					//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
					entity.JobSiteId = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobSiteId)];
					//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
					entity.JobCategory = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobCategory)];
					//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
					entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobCategoryAlt)];
					//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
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
		/// Refreshes the <see cref="VwJobsLive"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsLive"/> object to refresh.</param>
		protected void RefreshEntity(IDataReader reader, VwJobsLive entity)
		{
			reader.Read();
			entity.JobNo = (System.Int32)reader[((int)VwJobsLiveColumn.JobNo)];
			//entity.JobNo = (Convert.IsDBNull(reader["JobNo"]))?(int)0:(System.Int32)reader["JobNo"];
			entity.EmpNo = (System.Int32)reader[((int)VwJobsLiveColumn.EmpNo)];
			//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
			entity.JobEmpName = (reader.IsDBNull(((int)VwJobsLiveColumn.JobEmpName)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobEmpName)];
			//entity.JobEmpName = (Convert.IsDBNull(reader["JobEmpName"]))?string.Empty:(System.String)reader["JobEmpName"];
			entity.JobTown = (reader.IsDBNull(((int)VwJobsLiveColumn.JobTown)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobTown)];
			//entity.JobTown = (Convert.IsDBNull(reader["JobTown"]))?string.Empty:(System.String)reader["JobTown"];
			entity.JobPostCode = (reader.IsDBNull(((int)VwJobsLiveColumn.JobPostCode)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobPostCode)];
			//entity.JobPostCode = (Convert.IsDBNull(reader["JobPostCode"]))?string.Empty:(System.String)reader["JobPostCode"];
			entity.JobCountry = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCountry)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobCountry)];
			//entity.JobCountry = (Convert.IsDBNull(reader["JobCountry"]))?(int)0:(System.Int32?)reader["JobCountry"];
			entity.JobLat = (reader.IsDBNull(((int)VwJobsLiveColumn.JobLat)))?null:(System.Double?)reader[((int)VwJobsLiveColumn.JobLat)];
			//entity.JobLat = (Convert.IsDBNull(reader["JobLat"]))?0.0f:(System.Double?)reader["JobLat"];
			entity.JobLng = (reader.IsDBNull(((int)VwJobsLiveColumn.JobLng)))?null:(System.Double?)reader[((int)VwJobsLiveColumn.JobLng)];
			//entity.JobLng = (Convert.IsDBNull(reader["JobLng"]))?0.0f:(System.Double?)reader["JobLng"];
			entity.JobRef = (reader.IsDBNull(((int)VwJobsLiveColumn.JobRef)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobRef)];
			//entity.JobRef = (Convert.IsDBNull(reader["JobRef"]))?string.Empty:(System.String)reader["JobRef"];
			entity.JobTitle = (System.String)reader[((int)VwJobsLiveColumn.JobTitle)];
			//entity.JobTitle = (Convert.IsDBNull(reader["JobTitle"]))?string.Empty:(System.String)reader["JobTitle"];
			entity.JobSummary = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSummary)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobSummary)];
			//entity.JobSummary = (Convert.IsDBNull(reader["JobSummary"]))?string.Empty:(System.String)reader["JobSummary"];
			entity.JobDetails = (reader.IsDBNull(((int)VwJobsLiveColumn.JobDetails)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobDetails)];
			//entity.JobDetails = (Convert.IsDBNull(reader["JobDetails"]))?string.Empty:(System.String)reader["JobDetails"];
			entity.JobStartDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobStartDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobStartDate)];
			//entity.JobStartDate = (Convert.IsDBNull(reader["JobStartDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobStartDate"];
			entity.JobCloseDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCloseDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobCloseDate)];
			//entity.JobCloseDate = (Convert.IsDBNull(reader["JobCloseDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobCloseDate"];
			entity.JobExpiryDate = (reader.IsDBNull(((int)VwJobsLiveColumn.JobExpiryDate)))?null:(System.DateTime?)reader[((int)VwJobsLiveColumn.JobExpiryDate)];
			//entity.JobExpiryDate = (Convert.IsDBNull(reader["JobExpiryDate"]))?DateTime.MinValue:(System.DateTime?)reader["JobExpiryDate"];
			entity.JobSalary = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSalary)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobSalary)];
			//entity.JobSalary = (Convert.IsDBNull(reader["JobSalary"]))?string.Empty:(System.String)reader["JobSalary"];
			entity.JobRank = (reader.IsDBNull(((int)VwJobsLiveColumn.JobRank)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobRank)];
			//entity.JobRank = (Convert.IsDBNull(reader["JobRank"]))?(int)0:(System.Int32?)reader["JobRank"];
			entity.JobSiteId = (reader.IsDBNull(((int)VwJobsLiveColumn.JobSiteId)))?null:(System.Int32?)reader[((int)VwJobsLiveColumn.JobSiteId)];
			//entity.JobSiteId = (Convert.IsDBNull(reader["JobSiteID"]))?(int)0:(System.Int32?)reader["JobSiteID"];
			entity.JobCategory = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCategory)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobCategory)];
			//entity.JobCategory = (Convert.IsDBNull(reader["JobCategory"]))?string.Empty:(System.String)reader["JobCategory"];
			entity.JobCategoryAlt = (reader.IsDBNull(((int)VwJobsLiveColumn.JobCategoryAlt)))?null:(System.String)reader[((int)VwJobsLiveColumn.JobCategoryAlt)];
			//entity.JobCategoryAlt = (Convert.IsDBNull(reader["JobCategoryAlt"]))?string.Empty:(System.String)reader["JobCategoryAlt"];
			reader.Close();
	
			entity.AcceptChanges();
		}
		
		/*
		/// <summary>
		/// Refreshes the <see cref="VwJobsLive"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="VwJobsLive"/> object.</param>
		protected static void RefreshEntity(DataSet dataSet, VwJobsLive entity)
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
			entity.JobCategory = (Convert.IsDBNull(dataRow["JobCategory"]))?string.Empty:(System.String)dataRow["JobCategory"];
			entity.JobCategoryAlt = (Convert.IsDBNull(dataRow["JobCategoryAlt"]))?string.Empty:(System.String)dataRow["JobCategoryAlt"];
			entity.AcceptChanges();
		}
		*/
			
		#endregion Helper Functions
	}//end class

	#region VwJobsLiveFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveFilterBuilder : SqlFilterBuilder<VwJobsLiveColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilterBuilder class.
		/// </summary>
		public VwJobsLiveFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsLiveFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsLiveFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsLiveFilterBuilder

	#region VwJobsLiveParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveParameterBuilder : ParameterizedSqlFilterBuilder<VwJobsLiveColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveParameterBuilder class.
		/// </summary>
		public VwJobsLiveParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsLiveParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsLiveParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsLiveParameterBuilder
	
	#region VwJobsLiveSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class VwJobsLiveSortBuilder : SqlSortBuilder<VwJobsLiveColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveSqlSortBuilder class.
		/// </summary>
		public VwJobsLiveSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion VwJobsLiveSortBuilder

} // end namespace
