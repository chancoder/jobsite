	

#region Using Directives
using System;
using System.ComponentModel;
using System.Collections;
using System.Xml.Serialization;
using System.Data;

using JobSite.Entities;
using JobSite.Entities.Validation;

using JobSite.Data;
using Microsoft.Practices.EnterpriseLibrary.Logging;
using JobSite.Data.Bases;

#endregion

namespace JobSite.Services
{		
	/// <summary>
	/// An component type implementation of the 'tblJob' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class JobService : JobSite.Services.JobServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the JobService class.
		/// </summary>
		public JobService() : base()
		{
		}
		#endregion Constructors

        /// <summary>
        /// Gets a page of entity rows with a <see cref="TList{Job}" /> from the DataSource with a where clause and order by clause.
        /// </summary>
        /// <param name="keywords">Specifies the keywords for Job Searching</param>
        ///<param name="siteID"></param>
        /// <param name="orderBy">Specifies the sort criteria for the rows in the DataSource (Name ASC; BirthDay DESC, Name ASC).</param>
        /// <param name="start">Row number at which to start reading.</param>
        /// <param name="pageLength">Number of rows to return.</param>
        /// <param name="totalCount">Out Parameter, Number of rows in the DataSource.</param>
        /// <remarks></remarks>
        /// <returns>Returns a typed collection of <c>Job</c> objects.</returns>
        public TList<Job> SearchJobsPaged(string keywords, int siteID, string orderBy, int start, int pageLength, out int totalCount)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("SearchJobsPaged");
            #endregion Security check

            #region Initialisation
            totalCount = -1;
            TList<Job> list = null;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                list = dataProvider.JobProvider.SearchJobsPaged(transactionManager, keywords, siteID, orderBy, start, pageLength, out totalCount);
            }
            catch (Exception exc)
            {
                #region Handle transaction rollback and exception
                if (transactionManager != null && transactionManager.IsOpen)
                    transactionManager.Rollback();

                //Handle exception based on policy
                if (DomainUtil.HandleException(exc, "ServiceLayerExceptionPolicy"))
                    throw;
                #endregion Handle transaction rollback and exception
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <param name="orderBy"></param>
        /// <param name="start"></param>
        /// <param name="pageLength"></param>
        /// <param name="totalCount"></param>
        /// <returns></returns>
        public TList<Job> SearchCategoryJobsPaged(int jobCategory, int siteID, string orderBy, int start, int pageLength, out int totalCount)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("SearchCategoryJobsPaged");
            #endregion Security check

            #region Initialisation
            totalCount = -1;
            TList<Job> list = null;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                list = dataProvider.JobProvider.SearchCategoryJobsPaged(transactionManager, jobCategory, siteID, orderBy, start, pageLength, out totalCount);
            }
            catch (Exception exc)
            {
                #region Handle transaction rollback and exception
                if (transactionManager != null && transactionManager.IsOpen)
                    transactionManager.Rollback();

                //Handle exception based on policy
                if (DomainUtil.HandleException(exc, "ServiceLayerExceptionPolicy"))
                    throw;
                #endregion Handle transaction rollback and exception
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jobCategory"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        public int GetJobCount(int jobCategory, int siteID)
        {            
            #region Initialisation
            int resultCount = 0;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                resultCount = dataProvider.JobProvider.GetJobCount(transactionManager, jobCategory, siteID);
            }
            catch (Exception exc)
            {
                #region Handle transaction rollback and exception
                if (transactionManager != null && transactionManager.IsOpen)
                    transactionManager.Rollback();

                //Handle exception based on policy
                if (DomainUtil.HandleException(exc, "ServiceLayerExceptionPolicy"))
                    throw;
                #endregion Handle transaction rollback and exception
            }
            return resultCount;
        }
		
	}//End Class

} // end namespace
