	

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
	/// An component type implementation of the 'tbxUserRole' table.
	/// </summary>
	/// <remarks>
	/// All custom implementations should be done here.
	/// </remarks>
	[CLSCompliant(true)]
	public partial class TbxUserRoleService : JobSite.Services.TbxUserRoleServiceBase
	{
		#region Constructors
		/// <summary>
		/// Initializes a new instance of the TbxUserRoleService class.t
		/// </summary>
		public TbxUserRoleService() : base()
		{
		}
		#endregion Constructors

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userID"></param>
        /// <returns></returns>
        public string[] GetRolesByUser(int _userID)
        {
            return GetRolesByUser(_userID, Guid.Empty, string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userGUID"></param>
        /// <returns></returns>
        public string[] GetRolesByUser(Guid _userGUID)
        {
            return GetRolesByUser(0, _userGUID, string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        public string[] GetRolesByUser(string _userEmail)
        {
            return GetRolesByUser(0, Guid.Empty, _userEmail);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userID"></param>
        /// <param name="_userGUID"></param>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        private string[] GetRolesByUser(int _userID, Guid _userGUID, string _userEmail)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("GetRolesByUser");
            #endregion Security check

            #region Initialisation
            string[] list = null;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                list = dataProvider.TbxUserRoleProvider.GetRolesByUser(transactionManager, _userID, _userGUID, _userEmail);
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
        /// <param name="_userID"></param>
        /// <param name="roles"></param>
        public void AddRolesToUser(int _userID, string[] roles)
        {
            foreach (string str in roles)
            {
                if (!string.IsNullOrEmpty(str))
                {
                    AddRolesToUser(_userID, str);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userID"></param>
        /// <param name="_roleName"></param>
        /// <returns></returns>
        public bool AddRolesToUser(int _userID, string _roleName)
        {
            #region Security check
            // throws security exception if not authorized
            SecurityContext.IsAuthorized("AddRolesToUser");
            #endregion Security check

            #region Initialisation
            bool result = false;
            TransactionManager transactionManager = null;
            NetTiersProvider dataProvider = null;
            #endregion Initialisation

            try
            {
                transactionManager = ConnectionScope.ValidateOrCreateTransaction(false);
                dataProvider = ConnectionScope.Current.DataProvider;

                result = dataProvider.TbxUserRoleProvider.AddRolesToUser(transactionManager, _userID, _roleName);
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
		
	}//End Class

} // end namespace
