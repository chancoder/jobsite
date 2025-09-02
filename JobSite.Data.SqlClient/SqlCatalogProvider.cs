#region using directives

using System;
using System.Data;
using System.Data.Common;
using System.Text;

using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

using System.Collections;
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
	/// This class is the SqlClient Data Access Logic Component implementation for the <see cref="Catalog"/> entity.
	///</summary>
	[DataObject]
	[CLSCompliant(true)]
	public partial class SqlCatalogProvider: SqlCatalogProviderBase
	{
		/// <summary>
		/// Creates a new <see cref="SqlCatalogProvider"/> instance.
		/// Uses connection string to connect to datasource.
		/// </summary>
		/// <param name="connectionString">The connection string to the database.</param>
		/// <param name="useStoredProcedure">A boolean value that indicates if we use the stored procedures or embedded queries.</param>
		/// <param name="providerInvariantName">Name of the invariant provider use by the DbProviderFactory.</param>
		public SqlCatalogProvider(string connectionString, bool useStoredProcedure, string providerInvariantName): base(connectionString, useStoredProcedure, providerInvariantName){}        

        /// <summary>
        /// Add Catalog will creat new catalog entry if there is no word exist otherwise add to existing one
        /// </summary>
        /// <param name="transactionManager">transaction instance</param>
        /// <param name="entity">Catalog Entity input</param>
        /// <returns>True or False running the store procedure</returns>
        public override bool AddCatalog(TransactionManager transactionManager, JobSite.Entities.Catalog entity)
        {
            SqlDatabase database = new SqlDatabase(ConnectionString);
            DbCommand commandWrapper = StoredProcedureProvider.GetCommandWrapper(database, "dbo.AddCatalogItem", UseStoredProcedure);

            database.AddInParameter(commandWrapper, "@Keyword", DbType.String, entity.Keyword);
            database.AddInParameter(commandWrapper, "@JobNo", DbType.Int32, entity.JobNo);
            database.AddInParameter(commandWrapper, "@Rank", DbType.Int32, entity.Rank);

            int results = 0;

            //Provider Data Requesting Command Event
            OnDataRequesting(new CommandEventArgs(commandWrapper, "Insert", entity));

            if (transactionManager != null)
            {
                results = Utility.ExecuteNonQuery(transactionManager, commandWrapper);
            }
            else
            {
                results = Utility.ExecuteNonQuery(database, commandWrapper);
            }


            entity.OriginalKeyword = entity.Keyword;
            
            entity.AcceptChanges();

            //Provider Data Requested Command Event
            OnDataRequested(new CommandEventArgs(commandWrapper, "Insert", entity));

            return Convert.ToBoolean(results);
        }	
	}
}