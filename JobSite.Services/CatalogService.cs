
#region Using Directives
using System;
using System.ComponentModel;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Security;
using System.Data;

using JobSite.Entities;
using JobSite.Entities.Validation;
//using Entities = JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;


using Microsoft.Practices.EnterpriseLibrary.Logging;

#endregion 

namespace JobSite.Services
{		
	/// <summary>
	/// An component type implementation of the 'tblCatalog' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class CatalogService : JobSite.Services.CatalogServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the CatalogService class.
		/// </summary>
		public CatalogService() : base()
		{
		}
		#endregion Constructors

        #region Add Catalog
        /// <summary>
        /// Add catalog item to database table
        /// </summary>
        /// <param name="entity">Catalog Entity Input</param>
        /// <returns>True or False Success</returns>
        public bool AddCatalog(Catalog entity)
        {
            #region Security and validation check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("AddCatalog");

            if (!entity.IsValid)
                throw new EntityNotValidException(entity, "AddCatalog", entity.Error);
            #endregion Security and validation check

            #region Initialisation
            bool result = false;
            bool isBorrowedTransaction = false;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider;
            #endregion Initialisation

            try
            {
                isBorrowedTransaction = ConnectionScope.Current.HasTransaction;
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                result = dataProvider.CatalogProvider.AddCatalog(transactionManager, entity);

                if (!isBorrowedTransaction && transactionManager != null && transactionManager.IsOpen)
                    transactionManager.Commit();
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

            return result;
        }

        /// <summary>
        /// Add catalog list to database table
        /// </summary>
        /// <param name="entityCollection">Catalog Entity Array Input</param>
        /// <returns>True or False Success</returns>
        public TList<Catalog> AddCatalog(TList<Catalog> entityCollection)
        {
            #region Security and validation check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("Insert");

            if (!entityCollection.IsValid)
            {
                throw new EntityNotValidException(entityCollection, "Insert", DomainUtil.GetErrorsFromList<Catalog>(entityCollection));
            }
            #endregion Security and validation check

            #region Initialisation
            bool isBorrowedTransaction = false;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                isBorrowedTransaction = ConnectionScope.Current.HasTransaction;
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                dataProvider.CatalogProvider.AddCatalog(transactionManager, entityCollection);

                if (!isBorrowedTransaction && transactionManager != null && transactionManager.IsOpen)
                    transactionManager.Commit();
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

            return entityCollection;
        }

        #endregion Add Catalog


		
	}//End Class

} // end namespace
