#region Using directives

using System;
using System.Data;
using System.Data.Common;
using System.Text;

using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

using System.Diagnostics;
using JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;
using System.ComponentModel;

#endregion

namespace JobSite.Data.SqlClient
{
	///<summary>
	/// This class is the SqlClient Data Access Logic Component implementation for the <see cref="TbxUserRole"/> entity.
	///</summary>
	[DataObject]
	[CLSCompliant(true)]
	public partial class SqlTbxUserRoleProvider: SqlTbxUserRoleProviderBase
	{
		/// <summary>
		/// Creates a new <see cref="SqlTbxUserRoleProvider"/> instance.
		/// Uses connection string to connect to datasource.
		/// </summary>
		/// <param name="connectionString">The connection string to the database.</param>
		/// <param name="useStoredProcedure">A boolean value that indicates if we use the stored procedures or embedded queries.</param>
		/// <param name="providerInvariantName">Name of the invariant provider use by the DbProviderFactory.</param>
		public SqlTbxUserRoleProvider(string connectionString, bool useStoredProcedure, string providerInvariantName): base(connectionString, useStoredProcedure, providerInvariantName){}

        //public TList<Role> GetRolesByUserId(TransactionManager transactionManager, System.Int32 _userId)
        //{
        //    SqlDatabase database = new SqlDatabase(this.ConnectionString);
        //    DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._SelectRolesByEmail_", this.UseStoredProcedure);

        //    database.AddInParameter(commandWrapper, "@UserId", DbType.Int32, _userId);            

        //    IDataReader reader = null;
        //    TList<Role> tmpList = new TList<Role>();
        //    try
        //    {
        //        //Provider Data Requesting Command Event
        //        OnDataRequesting(new CommandEventArgs(commandWrapper, "_SelectRolesByEmail_", tmpList));

        //        if (transactionManager != null)
        //        {
        //            reader = Utility.ExecuteReader(transactionManager, commandWrapper);
        //        }
        //        else
        //        {
        //            reader = Utility.ExecuteReader(database, commandWrapper);
        //        }

        //        //Create collection and fill
        //        while (reader.Read())
        //        {
        //            Role eachRole = new Role();
        //            eachRole.RoleId = reader.GetInt32(0);
        //            eachRole.RoleName = reader.GetString(1);
        //            tmpList.Add(eachRole);
        //        }

        //        //Provider Data Requested Command Event
        //        OnDataRequested(new CommandEventArgs(commandWrapper, "_SelectRolesByEmail_", tmpList));
        //    }
        //    finally
        //    {
        //        if (reader != null)
        //            reader.Close();

        //        commandWrapper = null;
        //    }

        //    if (tmpList.Count > 0)
        //    {
        //        return tmpList;
        //    }
        //    else if (tmpList.Count == 0)
        //    {
        //        return null;
        //    }
        //    else
        //    {
        //        throw new DataException("Cannot find the unique instance of the class.");
        //    }

        //    //return rows;
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userId"></param>
        /// <param name="_userGUID"></param>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        public override string[] GetRolesByUser(TransactionManager transactionManager, System.Int32 _userId, Guid _userGUID, string _userEmail)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._SelectRolesByUser_", this.UseStoredProcedure);

            if (_userId > 0)
                database.AddInParameter(commandWrapper, "@UserId", DbType.Int32, _userId);
            else
                database.AddInParameter(commandWrapper, "@UserId", DbType.Int32, null);

            if (_userGUID != Guid.Empty)
                database.AddInParameter(commandWrapper, "@UserGUID", DbType.Guid, _userGUID);
            else
                database.AddInParameter(commandWrapper, "@UserGUID", DbType.Guid, null);

            if (!string.IsNullOrEmpty(_userEmail))
                database.AddInParameter(commandWrapper, "@UserEmail", DbType.String, _userEmail);
            else
                database.AddInParameter(commandWrapper, "@UserEmail", DbType.String, null);

            IDataReader reader = null;
            List<string> tmpList = new List<string>();
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_SelectRolesByEmail_", tmpList));

                if (transactionManager != null)
                {
                    reader = Utility.ExecuteReader(transactionManager, commandWrapper);
                }
                else
                {
                    reader = Utility.ExecuteReader(database, commandWrapper);
                }

                //Create collection and fill
                while (reader.Read())
                {
                    tmpList.Add(reader.GetString(1));
                }

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_SelectRolesByEmail_", tmpList));
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                commandWrapper = null;
            }

            if (tmpList.Count > 0)
            {
                return tmpList.ToArray();
            }
            else if (tmpList.Count == 0)
            {
                return null;
            }
            else
            {
                throw new DataException("Cannot find the unique instance of the class.");
            }

            //return rows;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userId"></param>
        /// <param name="_roleName"></param>
        /// <returns></returns>
        public override bool AddRolesToUser(TransactionManager transactionManager, System.Int32 _userId, string _roleName)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._InsertRolesToUser_", this.UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@UserId", DbType.Int32, _userId);

            database.AddInParameter(commandWrapper, "@RoleName", DbType.String, _roleName);

            int results = 0;
            
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_InsertRolesToUser_"));

                if (transactionManager != null)
                {
                    results = Utility.ExecuteNonQuery(transactionManager, commandWrapper);
                }
                else
                {
                    results = Utility.ExecuteNonQuery(database, commandWrapper);
                }
                
                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_InsertRolesToUser_"));
            }
            finally
            {            
                commandWrapper = null;
            }
            
            return Convert.ToBoolean(results);            
        }
	}
}