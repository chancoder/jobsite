#region Using directives

using System;
using System.Data;
using System.Collections;
using System.Diagnostics;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.ComponentModel;

using JobSite.Entities;
using JobSite.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System.Data.Common;
using JobSite.Data.Bases;

#endregion

namespace JobSite.Data.SqlClient
{
	///<summary>
	/// This class is the SqlClient Data Access Logic Component implementation for the <see cref="Job"/> entity.
	///</summary>
	[DataObject]
	[CLSCompliant(true)]
	public partial class SqlJobProvider: SqlJobProviderBase
	{
		/// <summary>
		/// Creates a new <see cref="SqlJobProvider"/> instance.
		/// Uses connection string to connect to datasource.
		/// </summary>
		/// <param name="connectionString">The connection string to the database.</param>
		/// <param name="useStoredProcedure">A boolean value that indicates if we use the stored procedures or embedded queries.</param>
		/// <param name="providerInvariantName">Name of the invariant provider use by the DbProviderFactory.</param>
		public SqlJobProvider(string connectionString, bool useStoredProcedure, string providerInvariantName): base(connectionString, useStoredProcedure, providerInvariantName){}

        /// <summary>
        /// Gets a page of rows from the DataSource.
        /// </summary>
        /// <param name="start">Row number at which to start reading.</param>
        /// <param name="pageLength">Number of rows to return.</param>
        /// <param name="count">Number of rows in the DataSource.</param>
        /// <param name="keywords">Specifies the keywords on job searching.</param>
        /// <param name="siteID"></param>
        /// <param name="orderBy">Specifies the sort criteria for the rows in the DataSource (Name ASC; BirthDay DESC, Name ASC);</param>
        /// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
        /// <remarks></remarks>
        /// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
        public override TList<Job> SearchJobsPaged(TransactionManager transactionManager, string keywords, int siteID, string orderBy, int start, int pageLength, out int count)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo.SearchJobsPaged", UseStoredProcedure);


            if (commandWrapper.CommandType == CommandType.Text
                && commandWrapper.CommandText != null)
            {
                commandWrapper.CommandText = commandWrapper.CommandText.Replace(SqlUtil.PAGE_INDEX, string.Concat(SqlUtil.PAGE_INDEX, Guid.NewGuid().ToString("N").Substring(0, 8)));
            }

            database.AddInParameter(commandWrapper, "@Keywords", DbType.String, keywords);
            database.AddInParameter(commandWrapper, "@SiteID", DbType.Int32, siteID);
            database.AddInParameter(commandWrapper, "@OrderBy", DbType.String, orderBy);
            database.AddInParameter(commandWrapper, "@PageIndex", DbType.Int32, start);
            database.AddInParameter(commandWrapper, "@PageSize", DbType.Int32, pageLength);

            IDataReader reader = null;
            //Create Collection
            TList<Job> rows = new TList<Job>();

            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "SearchJobsPaged", rows));

                if (transactionManager != null)
                {
                    reader = Utility.ExecuteReader(transactionManager, commandWrapper);
                }
                else
                {
                    reader = Utility.ExecuteReader(database, commandWrapper);
                }

                SearchJobFill(reader, rows, 0, int.MaxValue);
                count = rows.Count;

                if (reader.NextResult())
                {
                    if (reader.Read())
                    {
                        count = reader.GetInt32(0);
                    }
                }

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "SearchJobsPaged", rows));

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                commandWrapper = null;
            }

            return rows;
        }        

        /// <summary>
        /// Gets a page of rows from the DataSource.
        /// </summary>
        /// <param name="start">Row number at which to start reading.</param>
        /// <param name="pageLength">Number of rows to return.</param>
        /// <param name="count">Number of rows in the DataSource.</param>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <param name="orderBy">Specifies the sort criteria for the rows in the DataSource (Name ASC; BirthDay DESC, Name ASC);</param>
        /// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
        /// <remarks></remarks>
        /// <returns>Returns a typed collection of JobSite.Entities.Job objects.</returns>
        public override TList<Job> SearchCategoryJobsPaged(TransactionManager transactionManager, int jobCategory, int siteID, string orderBy, int start, int pageLength, out int count)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo.SearchCategoryJobsPaged", UseStoredProcedure);


            if (commandWrapper.CommandType == CommandType.Text
                && commandWrapper.CommandText != null)
            {
                commandWrapper.CommandText = commandWrapper.CommandText.Replace(SqlUtil.PAGE_INDEX, string.Concat(SqlUtil.PAGE_INDEX, Guid.NewGuid().ToString("N").Substring(0, 8)));
            }

            database.AddInParameter(commandWrapper, "@JobCategory", DbType.Int32, jobCategory);
            database.AddInParameter(commandWrapper, "@SiteID", DbType.Int32, siteID);
            database.AddInParameter(commandWrapper, "@OrderBy", DbType.String, orderBy);
            database.AddInParameter(commandWrapper, "@PageIndex", DbType.Int32, start);
            database.AddInParameter(commandWrapper, "@PageSize", DbType.Int32, pageLength);

            IDataReader reader = null;
            //Create Collection
            TList<Job> rows = new TList<Job>();

            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "SearchCategoryJobsPaged", rows));

                if (transactionManager != null)
                {
                    reader = Utility.ExecuteReader(transactionManager, commandWrapper);
                }
                else
                {
                    reader = Utility.ExecuteReader(database, commandWrapper);
                }

                SearchJobFill(reader, rows, 0, int.MaxValue);
                count = rows.Count;

                if (reader.NextResult())
                {
                    if (reader.Read())
                    {
                        count = reader.GetInt32(0);
                    }
                }

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "SearchCategoryJobsPaged", rows));

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                commandWrapper = null;
            }

            return rows;
        }

        /// <summary>
        /// Fill a TList&lt;Job&gt; From a DataReader.
        /// </summary>
        /// <param name="reader">Datareader</param>
        /// <param name="rows">The collection to fill</param>
        /// <param name="start">Row number at which to start reading, the first row is 0.</param>
        /// <param name="pageLength">number of rows.</param>
        /// <returns>a <see cref="TList&lt;Job&gt;"/></returns>
        public static TList<Job> SearchJobFill(IDataReader reader, TList<Job> rows, int start, int pageLength)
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
                    c.JobEmpName = (reader.IsDBNull(((int)JobColumn.JobEmpName - 1))) ? null : (System.String)reader[((int)JobColumn.JobEmpName - 1)];
                    c.JobTown = (reader.IsDBNull(((int)JobColumn.JobTown - 1))) ? null : (System.String)reader[((int)JobColumn.JobTown - 1)];
                    c.JobPostCode = (reader.IsDBNull(((int)JobColumn.JobPostCode - 1))) ? null : (System.String)reader[((int)JobColumn.JobPostCode - 1)];
                    c.JobCountry = (reader.IsDBNull(((int)JobColumn.JobCountry - 1))) ? null : (System.Int32?)reader[((int)JobColumn.JobCountry - 1)];
                    //c.JobLat = (reader.IsDBNull(((int)JobColumn.JobLat - 1))) ? null : (System.Double?)reader[((int)JobColumn.JobLat - 1)];
                    //c.JobLng = (reader.IsDBNull(((int)JobColumn.JobLng - 1))) ? null : (System.Double?)reader[((int)JobColumn.JobLng - 1)];
                    c.JobRef = (reader.IsDBNull(((int)JobColumn.JobRef - 3))) ? null : (System.String)reader[((int)JobColumn.JobRef - 3)];
                    c.JobTitle = (System.String)reader[((int)JobColumn.JobTitle - 3)];
                    c.JobSummary = (reader.IsDBNull(((int)JobColumn.JobSummary - 3))) ? null : (System.String)reader[((int)JobColumn.JobSummary - 3)];
                    c.JobDetails = (reader.IsDBNull(((int)JobColumn.JobDetails - 3))) ? null : (System.String)reader[((int)JobColumn.JobDetails - 3)];
                    c.JobStartDate = (reader.IsDBNull(((int)JobColumn.JobStartDate - 3))) ? null : (System.DateTime?)reader[((int)JobColumn.JobStartDate - 3)];
                    c.JobCloseDate = (reader.IsDBNull(((int)JobColumn.JobCloseDate - 3))) ? null : (System.DateTime?)reader[((int)JobColumn.JobCloseDate - 3)];
                    c.JobExpiryDate = (reader.IsDBNull(((int)JobColumn.JobExpiryDate - 3))) ? null : (System.DateTime?)reader[((int)JobColumn.JobExpiryDate - 3)];
                    c.JobSalary = (reader.IsDBNull(((int)JobColumn.JobSalary - 3))) ? null : (System.String)reader[((int)JobColumn.JobSalary - 3)];
                    //c.JobStatus = (System.Int32)reader[((int)JobColumn.JobStatus - 3)];
                    c.JobRank = (reader.IsDBNull(((int)JobColumn.JobRank - 4))) ? null : (System.Int32?)reader[((int)JobColumn.JobRank - 4)];
                    c.JobCategory = (reader.IsDBNull(((int)JobColumn.JobCategory - 4))) ? null : (System.Int32?)reader[((int)JobColumn.JobCategory - 4)];
                    c.JobCategoryDesc = (reader.IsDBNull(((int)JobColumn.JobCategory - 3))) ? string.Empty : (System.String)reader[((int)JobColumn.JobCategory - 3)];
                    c.JobCategoryAltDesc = (reader.IsDBNull(((int)JobColumn.JobCategory - 2))) ? string.Empty : (System.String)reader[((int)JobColumn.JobCategory - 2)];
                    c.JobSiteId = (reader.IsDBNull(((int)JobColumn.JobSiteId - 2))) ? null : (System.Int32?)reader[((int)JobColumn.JobSiteId - 2)];
                    //c.CreatedBy = (System.Int32)reader[((int)JobColumn.CreatedBy - 3)];
                    //c.CreatedDate = (System.DateTime)reader[((int)JobColumn.CreatedDate - 3)];
                    //c.ChangedBy = (reader.IsDBNull(((int)JobColumn.ChangedBy - 3))) ? null : (System.Int32?)reader[((int)JobColumn.ChangedBy - 3)];
                    //c.ChangedDate = (reader.IsDBNull(((int)JobColumn.ChangedDate - 3))) ? null : (System.DateTime?)reader[((int)JobColumn.ChangedDate - 3)];
                    c.EntityTrackingKey = key;
                    c.AcceptChanges();
                    c.SuppressEntityEvents = false;
                }
                rows.Add(c);
            }
            return rows;
        }               

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tranManager"></param>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public override int GetJobCount(TransactionManager tranManager, int jobCategory, int siteID)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo.GetJobCountByCategory", UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@JobCategory", DbType.Int32, jobCategory);
            database.AddInParameter(commandWrapper, "@SiteID", DbType.Int32, siteID);            

            object results = null;
            
            if (tranManager != null)
            {
                results = Utility.ExecuteScalar(tranManager, commandWrapper);
            }
            else
            {
                results = Utility.ExecuteScalar(database, commandWrapper);
            }
                        
            if (results == null)
                return 0;
            else
                return Convert.ToInt32(results);
        }
	}
}