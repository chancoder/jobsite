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
	/// This class is the SqlClient Data Access Logic Component implementation for the <see cref="User"/> entity.
	///</summary>
	[DataObject]
	[CLSCompliant(true)]
	public partial class SqlUserProvider: SqlUserProviderBase
	{
		/// <summary>
		/// Creates a new <see cref="SqlUserProvider"/> instance.
		/// Uses connection string to connect to datasource.
		/// </summary>
		/// <param name="connectionString">The connection string to the database.</param>
		/// <param name="useStoredProcedure">A boolean value that indicates if we use the stored procedures or embedded queries.</param>
		/// <param name="providerInvariantName">Name of the invariant provider use by the DbProviderFactory.</param>
		public SqlUserProvider(string connectionString, bool useStoredProcedure, string providerInvariantName): base(connectionString, useStoredProcedure, providerInvariantName){}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userEmail"></param>
        /// <returns></returns>
        public override User GetUserByEmail(TransactionManager transactionManager, string _userEmail)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._SelectUserByEmail_", this.UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@UserEmail", DbType.String, _userEmail);

            IDataReader reader = null;
            TList<User> tmpList = new TList<User>();
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_SelectUserByEmail_", tmpList));

                if (transactionManager != null)
                {
                    reader = Utility.ExecuteReader(transactionManager, commandWrapper);
                }
                else
                {
                    reader = Utility.ExecuteReader(database, commandWrapper);
                }

                //Create collection and fill
                Fill(reader, tmpList, 0, int.MaxValue);

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_SelectUserByEmail_", tmpList));
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                commandWrapper = null;
            }

            if (tmpList.Count > 0)
            {
                return tmpList[0];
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
        /// <param name="_userGUID"></param>
        /// <returns></returns>
        public override User GetUserByGUID(TransactionManager transactionManager, Guid _userGUID)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._SelectUserByGUID_", this.UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@UserGUID", DbType.Guid, _userGUID);

            IDataReader reader = null;
            TList<User> tmpList = new TList<User>();
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_SelectUserByGUID_", tmpList));

                if (transactionManager != null)
                {
                    reader = Utility.ExecuteReader(transactionManager, commandWrapper);
                }
                else
                {
                    reader = Utility.ExecuteReader(database, commandWrapper);
                }

                //Create collection and fill
                Fill(reader, tmpList, 0, int.MaxValue);

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_SelectUserByGUID_", tmpList));
            }
            finally
            {
                if (reader != null)
                    reader.Close();

                commandWrapper = null;
            }

            if (tmpList.Count > 0)
            {
                return tmpList[0];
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
        /// <param name="_userID"></param>
        /// <param name="_lastIPAddress"></param>
        /// <returns></returns>
        public override bool UpdateLastLogin(TransactionManager transactionManager, int _userID, string _lastIPAddress)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._UpdateUserLogin_", this.UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@UserID", DbType.Int32, _userID);
            if (string.IsNullOrEmpty(_lastIPAddress))
                database.AddInParameter(commandWrapper, "@LastIPAddress", DbType.String, null);
            else
                database.AddInParameter(commandWrapper, "@LastIPAddress", DbType.String, _lastIPAddress);
            
            int result = 0;
            TList<User> tmpList = new TList<User>();
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_UpdateUserLogin_", tmpList));


                if (transactionManager != null)
                {
                    result = Utility.ExecuteNonQuery(transactionManager, commandWrapper);
                }
                else
                {
                    result = Utility.ExecuteNonQuery(database, commandWrapper);
                }
                
                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_UpdateUserLogin_", tmpList));
            }
            finally
            {
                
                commandWrapper = null;
            }

            
            return Convert.ToBoolean(result);
        }        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionManager"></param>
        /// <param name="_userID"></param>
        /// <param name="_userGUID"></param>
        /// <param name="_userEmail"></param>
        /// <param name="_password"></param>
        /// <returns></returns>
        public override bool UpdatePassword(TransactionManager transactionManager, int _userID, Guid _userGUID, string _userEmail, string _password)
        {
            SqlDatabase database = new SqlDatabase(this.ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo._UpdateUserPassword_", this.UseStoredProcedure);

            if (_userID > 0)
                database.AddInParameter(commandWrapper, "@UserID", DbType.Int32, _userID);
            else
                database.AddInParameter(commandWrapper, "@UserID", DbType.Int32, null);
            if (_userGUID != Guid.Empty)
                database.AddInParameter(commandWrapper, "@UserGUID", DbType.Guid, _userGUID);
            else
                database.AddInParameter(commandWrapper, "@UserGUID", DbType.Guid, null);
            if (!string.IsNullOrEmpty(_userEmail))
                database.AddInParameter(commandWrapper, "@UserEmail", DbType.String, _userEmail);
            else
                database.AddInParameter(commandWrapper, "@UserEmail", DbType.String, null);

            database.AddInParameter(commandWrapper, "@UserPassword", DbType.String, _password);

            int result = 0;
            TList<User> tmpList = new TList<User>();
            try
            {
                //Provider Data Requesting Command Event
                OnDataRequesting(new CommandEventArgs(commandWrapper, "_UpdateUserPassword_", tmpList));


                if (transactionManager != null)
                {
                    result = Utility.ExecuteNonQuery(transactionManager, commandWrapper);
                }
                else
                {
                    result = Utility.ExecuteNonQuery(database, commandWrapper);
                }

                //Provider Data Requested Command Event
                OnDataRequested(new CommandEventArgs(commandWrapper, "_UpdateUserPassword_", tmpList));
            }
            finally
            {

                commandWrapper = null;
            }


            return Convert.ToBoolean(result);
        }
	}
}