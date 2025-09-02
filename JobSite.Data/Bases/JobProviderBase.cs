#region Using directives

using System;
using System.Data;
using System.Data.Common;
using System.Collections;
using System.Collections.Generic;

using System.Diagnostics;
using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="JobProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class JobProviderBase : JobProviderBaseCore
	{
        /// <summary>
        /// Gets a page of rows from the DataSource.
        /// </summary>
        /// <param name="mgr">A <see cref="TransactionManager"/> object.</param>
        /// <param name="whereClause">Specifies the condition for the rows returned by a query (Name='John Doe', Name='John Doe' AND Id='1', Name='John Doe' OR Id='1').</param>
        /// <param name="siteID"></param>
        /// <param name="orderBy">Specifies the sort criteria for the rows in the DataSource (Name ASC; BirthDay DESC, Name ASC).</param>
        /// <param name="start">Row number at which to start reading.</param>
        /// <param name="pageLength">Number of rows to return.</param>
        /// <param name="count">Number of rows in the DataSource.</param>
        /// <returns>Returns a TList of Entity objects.</returns>
        public abstract TList<JobSite.Entities.Job> SearchJobsPaged(TransactionManager mgr, String whereClause, int siteID, String orderBy, int start, int pageLength, out int count);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <param name="orderBy"></param>
        /// <param name="start"></param>
        /// <param name="pageLength"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public abstract TList<JobSite.Entities.Job> SearchCategoryJobsPaged(TransactionManager mgr, int jobCategory, int siteID, String orderBy, int start, int pageLength, out int count);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public abstract int GetJobCount(TransactionManager mgr, int jobCategory, int siteID);
	} // end class
} // end namespace
