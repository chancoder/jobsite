#region Using directives

using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="VwUserRolesProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract class VwUserRolesProviderBaseCore : EntityViewProviderBase<VwUserRoles>
	{
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions
		
		/*
		///<summary>
		/// Fill an VList&lt;VwUserRoles&gt; From a DataSet
		///</summary>
		/// <param name="dataSet">the DataSet</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList&lt;VwUserRoles&gt;"/></returns>
		protected static VList&lt;VwUserRoles&gt; Fill(DataSet dataSet, VList<VwUserRoles> rows, int start, int pagelen)
		{
			if (dataSet.Tables.Count == 1)
			{
				return Fill(dataSet.Tables[0], rows, start, pagelen);
			}
			else
			{
				return new VList<VwUserRoles>();
			}	
		}
		
		
		///<summary>
		/// Fill an VList&lt;VwUserRoles&gt; From a DataTable
		///</summary>
		/// <param name="dataTable">the DataTable that hold the data.</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList<VwUserRoles>"/></returns>
		protected static VList&lt;VwUserRoles&gt; Fill(DataTable dataTable, VList<VwUserRoles> rows, int start, int pagelen)
		{
			int recordnum = 0;
			
			System.Collections.IEnumerator dataRows =  dataTable.Rows.GetEnumerator();
			
			while (dataRows.MoveNext() && (pagelen != 0))
			{
				if(recordnum >= start)
				{
					DataRow row = (DataRow)dataRows.Current;
				
					VwUserRoles c = new VwUserRoles();
					c.UserId = (Convert.IsDBNull(row["UserID"]))?(int)0:(System.Int32)row["UserID"];
					c.UserGuid = (Convert.IsDBNull(row["UserGUID"]))?Guid.Empty:(System.Guid?)row["UserGUID"];
					c.RoleName = (Convert.IsDBNull(row["RoleName"]))?string.Empty:(System.String)row["RoleName"];
					c.UserEmail = (Convert.IsDBNull(row["UserEmail"]))?string.Empty:(System.String)row["UserEmail"];
					c.AcceptChanges();
					rows.Add(c);
					pagelen -= 1;
				}
				recordnum += 1;
			}
			return rows;
		}
		*/	
						
		///<summary>
		/// Fill an <see cref="VList&lt;VwUserRoles&gt;"/> From a DataReader.
		///</summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pageLength">number of row.</param>
		///<returns>a <see cref="VList&lt;VwUserRoles&gt;"/></returns>
		protected VList<VwUserRoles> Fill(IDataReader reader, VList<VwUserRoles> rows, int start, int pageLength)
		{
			int recordnum = 0;
			while (reader.Read() && (pageLength != 0))
			{
				if(recordnum >= start)
				{
					VwUserRoles entity = null;
					if (DataRepository.Provider.UseEntityFactory)
					{
						entity = EntityManager.CreateViewEntity<VwUserRoles>("VwUserRoles",  DataRepository.Provider.EntityCreationalFactoryType); 
					}
					else
					{
						entity = new VwUserRoles();
					}
					
					entity.SuppressEntityEvents = true;

					entity.UserId = (System.Int32)reader[((int)VwUserRolesColumn.UserId)];
					//entity.UserId = (Convert.IsDBNull(reader["UserID"]))?(int)0:(System.Int32)reader["UserID"];
					entity.UserGuid = (reader.IsDBNull(((int)VwUserRolesColumn.UserGuid)))?null:(System.Guid?)reader[((int)VwUserRolesColumn.UserGuid)];
					//entity.UserGuid = (Convert.IsDBNull(reader["UserGUID"]))?Guid.Empty:(System.Guid?)reader["UserGUID"];
					entity.RoleName = (System.String)reader[((int)VwUserRolesColumn.RoleName)];
					//entity.RoleName = (Convert.IsDBNull(reader["RoleName"]))?string.Empty:(System.String)reader["RoleName"];
					entity.UserEmail = (System.String)reader[((int)VwUserRolesColumn.UserEmail)];
					//entity.UserEmail = (Convert.IsDBNull(reader["UserEmail"]))?string.Empty:(System.String)reader["UserEmail"];
					entity.AcceptChanges();
					entity.SuppressEntityEvents = false;
					
					rows.Add(entity);
					pageLength -= 1;
				}
				recordnum += 1;
			}
			return rows;
		}
		
		
		/// <summary>
		/// Refreshes the <see cref="VwUserRoles"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="VwUserRoles"/> object to refresh.</param>
		protected void RefreshEntity(IDataReader reader, VwUserRoles entity)
		{
			reader.Read();
			entity.UserId = (System.Int32)reader[((int)VwUserRolesColumn.UserId)];
			//entity.UserId = (Convert.IsDBNull(reader["UserID"]))?(int)0:(System.Int32)reader["UserID"];
			entity.UserGuid = (reader.IsDBNull(((int)VwUserRolesColumn.UserGuid)))?null:(System.Guid?)reader[((int)VwUserRolesColumn.UserGuid)];
			//entity.UserGuid = (Convert.IsDBNull(reader["UserGUID"]))?Guid.Empty:(System.Guid?)reader["UserGUID"];
			entity.RoleName = (System.String)reader[((int)VwUserRolesColumn.RoleName)];
			//entity.RoleName = (Convert.IsDBNull(reader["RoleName"]))?string.Empty:(System.String)reader["RoleName"];
			entity.UserEmail = (System.String)reader[((int)VwUserRolesColumn.UserEmail)];
			//entity.UserEmail = (Convert.IsDBNull(reader["UserEmail"]))?string.Empty:(System.String)reader["UserEmail"];
			reader.Close();
	
			entity.AcceptChanges();
		}
		
		/*
		/// <summary>
		/// Refreshes the <see cref="VwUserRoles"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="VwUserRoles"/> object.</param>
		protected static void RefreshEntity(DataSet dataSet, VwUserRoles entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.UserId = (Convert.IsDBNull(dataRow["UserID"]))?(int)0:(System.Int32)dataRow["UserID"];
			entity.UserGuid = (Convert.IsDBNull(dataRow["UserGUID"]))?Guid.Empty:(System.Guid?)dataRow["UserGUID"];
			entity.RoleName = (Convert.IsDBNull(dataRow["RoleName"]))?string.Empty:(System.String)dataRow["RoleName"];
			entity.UserEmail = (Convert.IsDBNull(dataRow["UserEmail"]))?string.Empty:(System.String)dataRow["UserEmail"];
			entity.AcceptChanges();
		}
		*/
			
		#endregion Helper Functions
	}//end class

	#region VwUserRolesFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesFilterBuilder : SqlFilterBuilder<VwUserRolesColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilterBuilder class.
		/// </summary>
		public VwUserRolesFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwUserRolesFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwUserRolesFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwUserRolesFilterBuilder

	#region VwUserRolesParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesParameterBuilder : ParameterizedSqlFilterBuilder<VwUserRolesColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesParameterBuilder class.
		/// </summary>
		public VwUserRolesParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwUserRolesParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwUserRolesParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwUserRolesParameterBuilder
	
	#region VwUserRolesSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class VwUserRolesSortBuilder : SqlSortBuilder<VwUserRolesColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesSqlSortBuilder class.
		/// </summary>
		public VwUserRolesSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion VwUserRolesSortBuilder

} // end namespace
