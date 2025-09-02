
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
	/// An component type implementation of the 'tblUser' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class UserService : JobSite.Services.UserServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the UserService class.
		/// </summary>
		public UserService() : base()
		{
		}
		#endregion Constructors

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="lastIPAddress"></param>
        public void UpdateLastLogin(int userId, string lastIPAddress)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("UpdateLastLogin");
            #endregion Security check

            #region Initialisation            
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                dataProvider.UserProvider.UpdateLastLogin(transactionManager, userId, lastIPAddress);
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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public User GetByUserEmail(string userEmail)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("GetByUserEmail");
            #endregion Security check

            #region Initialisation
            User usr = null;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                usr = dataProvider.UserProvider.GetUserByEmail(transactionManager, userEmail);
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
            return usr;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userGUID"></param>
        /// <returns></returns>
        public User GetByUserGUID(Guid userGUID)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("GetByUserGUID");
            #endregion Security check

            #region Initialisation
            User usr = null;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                usr = dataProvider.UserProvider.GetUserByGUID(transactionManager, userGUID);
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
            return usr;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="userPassword"></param>
        public void ChangePasswordByUserId(int userID, string userPassword)
        {
            ChangePassword(userID, Guid.Empty, string.Empty, userPassword);            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userGUID"></param>
        /// <param name="userPassword"></param>
        public void ChangePasswordByUserGUID(Guid userGUID, string userPassword)
        {
            ChangePassword(0, userGUID, string.Empty, userPassword);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="userPassword"></param>
        public void ChangePasswordByEmail(string userEmail, string userPassword)
        {
            ChangePassword(0, Guid.Empty,userEmail, userPassword);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="userGUID"></param>
        /// <param name="userEmail"></param>
        /// <param name="userPassword"></param>
        private void ChangePassword(int userID, Guid userGUID, string userEmail, string userPassword)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("ChangePassword");
            #endregion Security check

            #region Initialisation
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                dataProvider.UserProvider.UpdatePassword(transactionManager, userID, userGUID, userEmail, userPassword);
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
        }
		
	}//End Class

} // end namespace
