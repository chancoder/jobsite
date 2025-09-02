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
	/// This class is the base class for any <see cref="UserProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class UserProviderBase : UserProviderBaseCore
	{
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        public abstract User GetUserByEmail(TransactionManager mgr, string _userEmail);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="_userGUID"></param>
        /// <returns></returns>
        public abstract User GetUserByGUID(TransactionManager mgr, Guid _userGUID);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userID"></param>
        /// <param name="_lastIPAddress"></param>
        /// <returns></returns>
        public abstract bool UpdateLastLogin(TransactionManager transactionManager, int _userID, string _lastIPAddress);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userID"></param>
        /// <param name="_userGUID"></param>
        /// <param name="_userEmail"></param>
        /// <param name="_password"></param>
        /// <returns></returns>
        public abstract bool UpdatePassword(TransactionManager transactionManager, int _userID, Guid _userGUID, string _userEmail, string _password);
	} // end class
} // end namespace
