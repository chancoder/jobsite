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
	/// This class is the base class for any <see cref="VwAdministratorsProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract class VwAdministratorsProviderBaseCore : EntityViewProviderBase<VwAdministrators>
	{
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions
		
		/*
		///<summary>
		/// Fill an VList&lt;VwAdministrators&gt; From a DataSet
		///</summary>
		/// <param name="dataSet">the DataSet</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList&lt;VwAdministrators&gt;"/></returns>
		protected static VList&lt;VwAdministrators&gt; Fill(DataSet dataSet, VList<VwAdministrators> rows, int start, int pagelen)
		{
			if (dataSet.Tables.Count == 1)
			{
				return Fill(dataSet.Tables[0], rows, start, pagelen);
			}
			else
			{
				return new VList<VwAdministrators>();
			}	
		}
		
		
		///<summary>
		/// Fill an VList&lt;VwAdministrators&gt; From a DataTable
		///</summary>
		/// <param name="dataTable">the DataTable that hold the data.</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pagelen">number of row.</param>
		///<returns><see chref="VList<VwAdministrators>"/></returns>
		protected static VList&lt;VwAdministrators&gt; Fill(DataTable dataTable, VList<VwAdministrators> rows, int start, int pagelen)
		{
			int recordnum = 0;
			
			System.Collections.IEnumerator dataRows =  dataTable.Rows.GetEnumerator();
			
			while (dataRows.MoveNext() && (pagelen != 0))
			{
				if(recordnum >= start)
				{
					DataRow row = (DataRow)dataRows.Current;
				
					VwAdministrators c = new VwAdministrators();
					c.EmpNo = (Convert.IsDBNull(row["EmpNo"]))?(int)0:(System.Int32)row["EmpNo"];
					c.EmpName = (Convert.IsDBNull(row["EmpName"]))?string.Empty:(System.String)row["EmpName"];
					c.EmpSiteId = (Convert.IsDBNull(row["EmpSiteID"]))?(int)0:(System.Int32?)row["EmpSiteID"];
					c.UserId = (Convert.IsDBNull(row["UserID"]))?(int)0:(System.Int32)row["UserID"];
					c.UserGuid = (Convert.IsDBNull(row["UserGUID"]))?Guid.Empty:(System.Guid?)row["UserGUID"];
					c.UserEmail = (Convert.IsDBNull(row["UserEmail"]))?string.Empty:(System.String)row["UserEmail"];
					c.UserPassword = (Convert.IsDBNull(row["UserPassword"]))?string.Empty:(System.String)row["UserPassword"];
					c.Title = (Convert.IsDBNull(row["Title"]))?string.Empty:(System.String)row["Title"];
					c.FirstName = (Convert.IsDBNull(row["FirstName"]))?string.Empty:(System.String)row["FirstName"];
					c.LastName = (Convert.IsDBNull(row["LastName"]))?string.Empty:(System.String)row["LastName"];
					c.MobileNo = (Convert.IsDBNull(row["MobileNo"]))?string.Empty:(System.String)row["MobileNo"];
					c.TelephoneNo = (Convert.IsDBNull(row["TelephoneNo"]))?string.Empty:(System.String)row["TelephoneNo"];
					c.AlternateEmail = (Convert.IsDBNull(row["AlternateEmail"]))?string.Empty:(System.String)row["AlternateEmail"];
					c.Country = (Convert.IsDBNull(row["Country"]))?(int)0:(System.Int32?)row["Country"];
					c.LastLogin = (Convert.IsDBNull(row["LastLogin"]))?DateTime.MinValue:(System.DateTime?)row["LastLogin"];
					c.LastIpAddress = (Convert.IsDBNull(row["LastIPAddress"]))?string.Empty:(System.String)row["LastIPAddress"];
					c.CreatedBy = (Convert.IsDBNull(row["CreatedBy"]))?(int)0:(System.Int32)row["CreatedBy"];
					c.CreatedDate = (Convert.IsDBNull(row["CreatedDate"]))?DateTime.MinValue:(System.DateTime)row["CreatedDate"];
					c.ChangedBy = (Convert.IsDBNull(row["ChangedBy"]))?(int)0:(System.Int32?)row["ChangedBy"];
					c.ChangedDate = (Convert.IsDBNull(row["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)row["ChangedDate"];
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
		/// Fill an <see cref="VList&lt;VwAdministrators&gt;"/> From a DataReader.
		///</summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Start row</param>
		/// <param name="pageLength">number of row.</param>
		///<returns>a <see cref="VList&lt;VwAdministrators&gt;"/></returns>
		protected VList<VwAdministrators> Fill(IDataReader reader, VList<VwAdministrators> rows, int start, int pageLength)
		{
			int recordnum = 0;
			while (reader.Read() && (pageLength != 0))
			{
				if(recordnum >= start)
				{
					VwAdministrators entity = null;
					if (DataRepository.Provider.UseEntityFactory)
					{
						entity = EntityManager.CreateViewEntity<VwAdministrators>("VwAdministrators",  DataRepository.Provider.EntityCreationalFactoryType); 
					}
					else
					{
						entity = new VwAdministrators();
					}
					
					entity.SuppressEntityEvents = true;

					entity.EmpNo = (System.Int32)reader[((int)VwAdministratorsColumn.EmpNo)];
					//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
					entity.EmpName = (System.String)reader[((int)VwAdministratorsColumn.EmpName)];
					//entity.EmpName = (Convert.IsDBNull(reader["EmpName"]))?string.Empty:(System.String)reader["EmpName"];
					entity.EmpSiteId = (reader.IsDBNull(((int)VwAdministratorsColumn.EmpSiteId)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.EmpSiteId)];
					//entity.EmpSiteId = (Convert.IsDBNull(reader["EmpSiteID"]))?(int)0:(System.Int32?)reader["EmpSiteID"];
					entity.UserId = (System.Int32)reader[((int)VwAdministratorsColumn.UserId)];
					//entity.UserId = (Convert.IsDBNull(reader["UserID"]))?(int)0:(System.Int32)reader["UserID"];
					entity.UserGuid = (reader.IsDBNull(((int)VwAdministratorsColumn.UserGuid)))?null:(System.Guid?)reader[((int)VwAdministratorsColumn.UserGuid)];
					//entity.UserGuid = (Convert.IsDBNull(reader["UserGUID"]))?Guid.Empty:(System.Guid?)reader["UserGUID"];
					entity.UserEmail = (System.String)reader[((int)VwAdministratorsColumn.UserEmail)];
					//entity.UserEmail = (Convert.IsDBNull(reader["UserEmail"]))?string.Empty:(System.String)reader["UserEmail"];
					entity.UserPassword = (reader.IsDBNull(((int)VwAdministratorsColumn.UserPassword)))?null:(System.String)reader[((int)VwAdministratorsColumn.UserPassword)];
					//entity.UserPassword = (Convert.IsDBNull(reader["UserPassword"]))?string.Empty:(System.String)reader["UserPassword"];
					entity.Title = (reader.IsDBNull(((int)VwAdministratorsColumn.Title)))?null:(System.String)reader[((int)VwAdministratorsColumn.Title)];
					//entity.Title = (Convert.IsDBNull(reader["Title"]))?string.Empty:(System.String)reader["Title"];
					entity.FirstName = (reader.IsDBNull(((int)VwAdministratorsColumn.FirstName)))?null:(System.String)reader[((int)VwAdministratorsColumn.FirstName)];
					//entity.FirstName = (Convert.IsDBNull(reader["FirstName"]))?string.Empty:(System.String)reader["FirstName"];
					entity.LastName = (reader.IsDBNull(((int)VwAdministratorsColumn.LastName)))?null:(System.String)reader[((int)VwAdministratorsColumn.LastName)];
					//entity.LastName = (Convert.IsDBNull(reader["LastName"]))?string.Empty:(System.String)reader["LastName"];
					entity.MobileNo = (reader.IsDBNull(((int)VwAdministratorsColumn.MobileNo)))?null:(System.String)reader[((int)VwAdministratorsColumn.MobileNo)];
					//entity.MobileNo = (Convert.IsDBNull(reader["MobileNo"]))?string.Empty:(System.String)reader["MobileNo"];
					entity.TelephoneNo = (reader.IsDBNull(((int)VwAdministratorsColumn.TelephoneNo)))?null:(System.String)reader[((int)VwAdministratorsColumn.TelephoneNo)];
					//entity.TelephoneNo = (Convert.IsDBNull(reader["TelephoneNo"]))?string.Empty:(System.String)reader["TelephoneNo"];
					entity.AlternateEmail = (reader.IsDBNull(((int)VwAdministratorsColumn.AlternateEmail)))?null:(System.String)reader[((int)VwAdministratorsColumn.AlternateEmail)];
					//entity.AlternateEmail = (Convert.IsDBNull(reader["AlternateEmail"]))?string.Empty:(System.String)reader["AlternateEmail"];
					entity.Country = (reader.IsDBNull(((int)VwAdministratorsColumn.Country)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.Country)];
					//entity.Country = (Convert.IsDBNull(reader["Country"]))?(int)0:(System.Int32?)reader["Country"];
					entity.LastLogin = (reader.IsDBNull(((int)VwAdministratorsColumn.LastLogin)))?null:(System.DateTime?)reader[((int)VwAdministratorsColumn.LastLogin)];
					//entity.LastLogin = (Convert.IsDBNull(reader["LastLogin"]))?DateTime.MinValue:(System.DateTime?)reader["LastLogin"];
					entity.LastIpAddress = (reader.IsDBNull(((int)VwAdministratorsColumn.LastIpAddress)))?null:(System.String)reader[((int)VwAdministratorsColumn.LastIpAddress)];
					//entity.LastIpAddress = (Convert.IsDBNull(reader["LastIPAddress"]))?string.Empty:(System.String)reader["LastIPAddress"];
					entity.CreatedBy = (System.Int32)reader[((int)VwAdministratorsColumn.CreatedBy)];
					//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
					entity.CreatedDate = (System.DateTime)reader[((int)VwAdministratorsColumn.CreatedDate)];
					//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
					entity.ChangedBy = (reader.IsDBNull(((int)VwAdministratorsColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.ChangedBy)];
					//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
					entity.ChangedDate = (reader.IsDBNull(((int)VwAdministratorsColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwAdministratorsColumn.ChangedDate)];
					//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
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
		/// Refreshes the <see cref="VwAdministrators"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="VwAdministrators"/> object to refresh.</param>
		protected void RefreshEntity(IDataReader reader, VwAdministrators entity)
		{
			reader.Read();
			entity.EmpNo = (System.Int32)reader[((int)VwAdministratorsColumn.EmpNo)];
			//entity.EmpNo = (Convert.IsDBNull(reader["EmpNo"]))?(int)0:(System.Int32)reader["EmpNo"];
			entity.EmpName = (System.String)reader[((int)VwAdministratorsColumn.EmpName)];
			//entity.EmpName = (Convert.IsDBNull(reader["EmpName"]))?string.Empty:(System.String)reader["EmpName"];
			entity.EmpSiteId = (reader.IsDBNull(((int)VwAdministratorsColumn.EmpSiteId)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.EmpSiteId)];
			//entity.EmpSiteId = (Convert.IsDBNull(reader["EmpSiteID"]))?(int)0:(System.Int32?)reader["EmpSiteID"];
			entity.UserId = (System.Int32)reader[((int)VwAdministratorsColumn.UserId)];
			//entity.UserId = (Convert.IsDBNull(reader["UserID"]))?(int)0:(System.Int32)reader["UserID"];
			entity.UserGuid = (reader.IsDBNull(((int)VwAdministratorsColumn.UserGuid)))?null:(System.Guid?)reader[((int)VwAdministratorsColumn.UserGuid)];
			//entity.UserGuid = (Convert.IsDBNull(reader["UserGUID"]))?Guid.Empty:(System.Guid?)reader["UserGUID"];
			entity.UserEmail = (System.String)reader[((int)VwAdministratorsColumn.UserEmail)];
			//entity.UserEmail = (Convert.IsDBNull(reader["UserEmail"]))?string.Empty:(System.String)reader["UserEmail"];
			entity.UserPassword = (reader.IsDBNull(((int)VwAdministratorsColumn.UserPassword)))?null:(System.String)reader[((int)VwAdministratorsColumn.UserPassword)];
			//entity.UserPassword = (Convert.IsDBNull(reader["UserPassword"]))?string.Empty:(System.String)reader["UserPassword"];
			entity.Title = (reader.IsDBNull(((int)VwAdministratorsColumn.Title)))?null:(System.String)reader[((int)VwAdministratorsColumn.Title)];
			//entity.Title = (Convert.IsDBNull(reader["Title"]))?string.Empty:(System.String)reader["Title"];
			entity.FirstName = (reader.IsDBNull(((int)VwAdministratorsColumn.FirstName)))?null:(System.String)reader[((int)VwAdministratorsColumn.FirstName)];
			//entity.FirstName = (Convert.IsDBNull(reader["FirstName"]))?string.Empty:(System.String)reader["FirstName"];
			entity.LastName = (reader.IsDBNull(((int)VwAdministratorsColumn.LastName)))?null:(System.String)reader[((int)VwAdministratorsColumn.LastName)];
			//entity.LastName = (Convert.IsDBNull(reader["LastName"]))?string.Empty:(System.String)reader["LastName"];
			entity.MobileNo = (reader.IsDBNull(((int)VwAdministratorsColumn.MobileNo)))?null:(System.String)reader[((int)VwAdministratorsColumn.MobileNo)];
			//entity.MobileNo = (Convert.IsDBNull(reader["MobileNo"]))?string.Empty:(System.String)reader["MobileNo"];
			entity.TelephoneNo = (reader.IsDBNull(((int)VwAdministratorsColumn.TelephoneNo)))?null:(System.String)reader[((int)VwAdministratorsColumn.TelephoneNo)];
			//entity.TelephoneNo = (Convert.IsDBNull(reader["TelephoneNo"]))?string.Empty:(System.String)reader["TelephoneNo"];
			entity.AlternateEmail = (reader.IsDBNull(((int)VwAdministratorsColumn.AlternateEmail)))?null:(System.String)reader[((int)VwAdministratorsColumn.AlternateEmail)];
			//entity.AlternateEmail = (Convert.IsDBNull(reader["AlternateEmail"]))?string.Empty:(System.String)reader["AlternateEmail"];
			entity.Country = (reader.IsDBNull(((int)VwAdministratorsColumn.Country)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.Country)];
			//entity.Country = (Convert.IsDBNull(reader["Country"]))?(int)0:(System.Int32?)reader["Country"];
			entity.LastLogin = (reader.IsDBNull(((int)VwAdministratorsColumn.LastLogin)))?null:(System.DateTime?)reader[((int)VwAdministratorsColumn.LastLogin)];
			//entity.LastLogin = (Convert.IsDBNull(reader["LastLogin"]))?DateTime.MinValue:(System.DateTime?)reader["LastLogin"];
			entity.LastIpAddress = (reader.IsDBNull(((int)VwAdministratorsColumn.LastIpAddress)))?null:(System.String)reader[((int)VwAdministratorsColumn.LastIpAddress)];
			//entity.LastIpAddress = (Convert.IsDBNull(reader["LastIPAddress"]))?string.Empty:(System.String)reader["LastIPAddress"];
			entity.CreatedBy = (System.Int32)reader[((int)VwAdministratorsColumn.CreatedBy)];
			//entity.CreatedBy = (Convert.IsDBNull(reader["CreatedBy"]))?(int)0:(System.Int32)reader["CreatedBy"];
			entity.CreatedDate = (System.DateTime)reader[((int)VwAdministratorsColumn.CreatedDate)];
			//entity.CreatedDate = (Convert.IsDBNull(reader["CreatedDate"]))?DateTime.MinValue:(System.DateTime)reader["CreatedDate"];
			entity.ChangedBy = (reader.IsDBNull(((int)VwAdministratorsColumn.ChangedBy)))?null:(System.Int32?)reader[((int)VwAdministratorsColumn.ChangedBy)];
			//entity.ChangedBy = (Convert.IsDBNull(reader["ChangedBy"]))?(int)0:(System.Int32?)reader["ChangedBy"];
			entity.ChangedDate = (reader.IsDBNull(((int)VwAdministratorsColumn.ChangedDate)))?null:(System.DateTime?)reader[((int)VwAdministratorsColumn.ChangedDate)];
			//entity.ChangedDate = (Convert.IsDBNull(reader["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)reader["ChangedDate"];
			reader.Close();
	
			entity.AcceptChanges();
		}
		
		/*
		/// <summary>
		/// Refreshes the <see cref="VwAdministrators"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="VwAdministrators"/> object.</param>
		protected static void RefreshEntity(DataSet dataSet, VwAdministrators entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.EmpNo = (Convert.IsDBNull(dataRow["EmpNo"]))?(int)0:(System.Int32)dataRow["EmpNo"];
			entity.EmpName = (Convert.IsDBNull(dataRow["EmpName"]))?string.Empty:(System.String)dataRow["EmpName"];
			entity.EmpSiteId = (Convert.IsDBNull(dataRow["EmpSiteID"]))?(int)0:(System.Int32?)dataRow["EmpSiteID"];
			entity.UserId = (Convert.IsDBNull(dataRow["UserID"]))?(int)0:(System.Int32)dataRow["UserID"];
			entity.UserGuid = (Convert.IsDBNull(dataRow["UserGUID"]))?Guid.Empty:(System.Guid?)dataRow["UserGUID"];
			entity.UserEmail = (Convert.IsDBNull(dataRow["UserEmail"]))?string.Empty:(System.String)dataRow["UserEmail"];
			entity.UserPassword = (Convert.IsDBNull(dataRow["UserPassword"]))?string.Empty:(System.String)dataRow["UserPassword"];
			entity.Title = (Convert.IsDBNull(dataRow["Title"]))?string.Empty:(System.String)dataRow["Title"];
			entity.FirstName = (Convert.IsDBNull(dataRow["FirstName"]))?string.Empty:(System.String)dataRow["FirstName"];
			entity.LastName = (Convert.IsDBNull(dataRow["LastName"]))?string.Empty:(System.String)dataRow["LastName"];
			entity.MobileNo = (Convert.IsDBNull(dataRow["MobileNo"]))?string.Empty:(System.String)dataRow["MobileNo"];
			entity.TelephoneNo = (Convert.IsDBNull(dataRow["TelephoneNo"]))?string.Empty:(System.String)dataRow["TelephoneNo"];
			entity.AlternateEmail = (Convert.IsDBNull(dataRow["AlternateEmail"]))?string.Empty:(System.String)dataRow["AlternateEmail"];
			entity.Country = (Convert.IsDBNull(dataRow["Country"]))?(int)0:(System.Int32?)dataRow["Country"];
			entity.LastLogin = (Convert.IsDBNull(dataRow["LastLogin"]))?DateTime.MinValue:(System.DateTime?)dataRow["LastLogin"];
			entity.LastIpAddress = (Convert.IsDBNull(dataRow["LastIPAddress"]))?string.Empty:(System.String)dataRow["LastIPAddress"];
			entity.CreatedBy = (Convert.IsDBNull(dataRow["CreatedBy"]))?(int)0:(System.Int32)dataRow["CreatedBy"];
			entity.CreatedDate = (Convert.IsDBNull(dataRow["CreatedDate"]))?DateTime.MinValue:(System.DateTime)dataRow["CreatedDate"];
			entity.ChangedBy = (Convert.IsDBNull(dataRow["ChangedBy"]))?(int)0:(System.Int32?)dataRow["ChangedBy"];
			entity.ChangedDate = (Convert.IsDBNull(dataRow["ChangedDate"]))?DateTime.MinValue:(System.DateTime?)dataRow["ChangedDate"];
			entity.AcceptChanges();
		}
		*/
			
		#endregion Helper Functions
	}//end class

	#region VwAdministratorsFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsFilterBuilder : SqlFilterBuilder<VwAdministratorsColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilterBuilder class.
		/// </summary>
		public VwAdministratorsFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwAdministratorsFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwAdministratorsFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwAdministratorsFilterBuilder

	#region VwAdministratorsParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsParameterBuilder : ParameterizedSqlFilterBuilder<VwAdministratorsColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsParameterBuilder class.
		/// </summary>
		public VwAdministratorsParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwAdministratorsParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwAdministratorsParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwAdministratorsParameterBuilder
	
	#region VwAdministratorsSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class VwAdministratorsSortBuilder : SqlSortBuilder<VwAdministratorsColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsSqlSortBuilder class.
		/// </summary>
		public VwAdministratorsSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion VwAdministratorsSortBuilder

} // end namespace
