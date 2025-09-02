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
	/// This class is the base class for any <see cref="TbxUserRoleProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class TbxUserRoleProviderBase : TbxUserRoleProviderBaseCore
	{    
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="_userID"></param>
        /// <param name="_userGUID"></param>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        public abstract string[] GetRolesByUser(TransactionManager mgr, int _userID, Guid _userGUID, string _userEmail);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mgr"></param>
        /// <param name="_userID"></param>
        /// <param name="_roleName"></param>
        /// <returns></returns>
        public abstract bool AddRolesToUser(TransactionManager mgr, int _userID, string _roleName);
	} // end class
} // end namespace
