#region Using directives

using System;
using System.Data;
using System.Data.Common;
using System.Collections;
using System.Collections.Generic;

using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="TbxInvoiceJobProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class TbxInvoiceJobProviderBaseCore : EntityProviderBase<JobSite.Entities.TbxInvoiceJob, JobSite.Entities.TbxInvoiceJobKey>
	{		
		#region Get from Many To Many Relationship Functions
		#endregion	
		
		#region Delete Methods

		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to delete.</param>
		/// <returns>Returns true if operation suceeded.</returns>
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.TbxInvoiceJobKey key)
		{
			return Delete(transactionManager, key.InvoiceId, key.JobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_invoiceId">. Primary Key.</param>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _invoiceId, System.Int32 _jobNo)
		{
			return Delete(null, _invoiceId, _jobNo);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId">. Primary Key.</param>
		/// <param name="_jobNo">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _invoiceId, System.Int32 _jobNo);		
		
		#endregion Delete Methods
		
		#region Get By Foreign Key Functions
		#endregion

		#region Get By Index Functions
		
		/// <summary>
		/// 	Gets a row from the DataSource based on its primary key.
		/// </summary>
		/// <param name="transactionManager">A <see cref="TransactionManager"/> object.</param>
		/// <param name="key">The unique identifier of the row to retrieve.</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <returns>Returns an instance of the Entity class.</returns>
		public override JobSite.Entities.TbxInvoiceJob Get(TransactionManager transactionManager, JobSite.Entities.TbxInvoiceJobKey key, int start, int pageLength)
		{
			return GetByInvoiceIdJobNo(transactionManager, key.InvoiceId, key.JobNo, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(System.Int32 _invoiceId, System.Int32 _jobNo)
		{
			int count = -1;
			return GetByInvoiceIdJobNo(null,_invoiceId, _jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(System.Int32 _invoiceId, System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByInvoiceIdJobNo(null, _invoiceId, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(TransactionManager transactionManager, System.Int32 _invoiceId, System.Int32 _jobNo)
		{
			int count = -1;
			return GetByInvoiceIdJobNo(transactionManager, _invoiceId, _jobNo, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(TransactionManager transactionManager, System.Int32 _invoiceId, System.Int32 _jobNo, int start, int pageLength)
		{
			int count = -1;
			return GetByInvoiceIdJobNo(transactionManager, _invoiceId, _jobNo, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(System.Int32 _invoiceId, System.Int32 _jobNo, int start, int pageLength, out int count)
		{
			return GetByInvoiceIdJobNo(null, _invoiceId, _jobNo, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tbxInvoiceJob index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <param name="_jobNo"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.TbxInvoiceJob"/> class.</returns>
		public abstract JobSite.Entities.TbxInvoiceJob GetByInvoiceIdJobNo(TransactionManager transactionManager, System.Int32 _invoiceId, System.Int32 _jobNo, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;TbxInvoiceJob&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;TbxInvoiceJob&gt;"/></returns>
		public static TList<TbxInvoiceJob> Fill(IDataReader reader, TList<TbxInvoiceJob> rows, int start, int pageLength)
		{
			NetTiersProvider currentProvider = DataRepository.Provider;
            bool useEntityFactory = currentProvider.UseEntityFactory;
            bool enableEntityTracking = currentProvider.EnableEntityTracking;
            LoadPolicy currentLoadPolicy = currentProvider.CurrentLoadPolicy;
			Type entityCreationFactoryType = currentProvider.EntityCreationalFactoryType;
			
			// advance to the starting row
			for (int i = 0; i < start; i++)
			{
				if (!reader.Read())
				return rows; // not enough rows, just return
			}
			for (int i = 0; i < pageLength; i++)
			{
				if (!reader.Read())
					break; // we are done
					
				string key = null;
				
				JobSite.Entities.TbxInvoiceJob c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("TbxInvoiceJob")
					.Append("|").Append((System.Int32)reader[((int)TbxInvoiceJobColumn.InvoiceId - 1)])
					.Append("|").Append((System.Int32)reader[((int)TbxInvoiceJobColumn.JobNo - 1)]).ToString();
					c = EntityManager.LocateOrCreate<TbxInvoiceJob>(
					key.ToString(), // EntityTrackingKey
					"TbxInvoiceJob",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.TbxInvoiceJob();
				}
				
				if (!enableEntityTracking ||
					c.EntityState == EntityState.Added ||
					(enableEntityTracking &&
					
						(
							(currentLoadPolicy == LoadPolicy.PreserveChanges && c.EntityState == EntityState.Unchanged) ||
							(currentLoadPolicy == LoadPolicy.DiscardChanges && c.EntityState != EntityState.Unchanged)
						)
					))
				{
					c.SuppressEntityEvents = true;
					c.InvoiceId = (System.Int32)reader[((int)TbxInvoiceJobColumn.InvoiceId - 1)];
					c.OriginalInvoiceId = c.InvoiceId;
					c.JobNo = (System.Int32)reader[((int)TbxInvoiceJobColumn.JobNo - 1)];
					c.OriginalJobNo = c.JobNo;
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.TbxInvoiceJob"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.TbxInvoiceJob"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.TbxInvoiceJob entity)
		{
			if (!reader.Read()) return;
			
			entity.InvoiceId = (System.Int32)reader[((int)TbxInvoiceJobColumn.InvoiceId - 1)];
			entity.OriginalInvoiceId = (System.Int32)reader["InvoiceID"];
			entity.JobNo = (System.Int32)reader[((int)TbxInvoiceJobColumn.JobNo - 1)];
			entity.OriginalJobNo = (System.Int32)reader["JobNo"];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.TbxInvoiceJob"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.TbxInvoiceJob"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.TbxInvoiceJob entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.InvoiceId = (System.Int32)dataRow["InvoiceID"];
			entity.OriginalInvoiceId = (System.Int32)dataRow["InvoiceID"];
			entity.JobNo = (System.Int32)dataRow["JobNo"];
			entity.OriginalJobNo = (System.Int32)dataRow["JobNo"];
			entity.AcceptChanges();
		}
		#endregion 
		
		#region DeepLoad Methods
		/// <summary>
		/// Deep Loads the <see cref="IEntity"/> object with criteria based of the child 
		/// property collections only N Levels Deep based on the <see cref="DeepLoadType"/>.
		/// </summary>
		/// <remarks>
		/// Use this method with caution as it is possible to DeepLoad with Recursion and traverse an entire object graph.
		/// </remarks>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="entity">The <see cref="JobSite.Entities.TbxInvoiceJob"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.TbxInvoiceJob Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.TbxInvoiceJob entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
		{
			if(entity == null)
				return;
			
			//used to hold DeepLoad method delegates and fire after all the local children have been loaded.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			
			//Fire all DeepLoad Items
			foreach(KeyValuePair<Delegate, object> pair in deepHandles.Values)
		    {
                pair.Key.DynamicInvoke((object[])pair.Value);
		    }
			deepHandles = null;
		}
		
		#endregion 
		
		#region DeepSave Methods

		/// <summary>
		/// Deep Save the entire object graph of the JobSite.Entities.TbxInvoiceJob object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.TbxInvoiceJob instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.TbxInvoiceJob Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.TbxInvoiceJob entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
		{	
			if (entity == null)
				return false;
							
			#region Composite Parent Properties
			//Save Source Composite Properties, however, don't call deep save on them.  
			//So they only get saved a single level deep.
			#endregion Composite Parent Properties

			// Save Root Entity through Provider
			if (!entity.IsDeleted)
				this.Save(transactionManager, entity);
			
			//used to hold DeepSave method delegates and fire after all the local children have been saved.
			Dictionary<string, KeyValuePair<Delegate, object>> deepHandles = new Dictionary<string, KeyValuePair<Delegate, object>>();
			//Fire all DeepSave Items
			foreach(KeyValuePair<Delegate, object> pair in deepHandles.Values)
		    {
                pair.Key.DynamicInvoke((object[])pair.Value);
		    }
			
			// Save Root Entity through Provider, if not already saved in delete mode
			if (entity.IsDeleted)
				this.Save(transactionManager, entity);
				

			deepHandles = null;
						
			return true;
		}
		#endregion
	} // end class
	
	#region TbxInvoiceJobChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.TbxInvoiceJob</c>
	///</summary>
	public enum TbxInvoiceJobChildEntityTypes
	{
	}
	
	#endregion TbxInvoiceJobChildEntityTypes
	
	#region TbxInvoiceJobFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;TbxInvoiceJobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobFilterBuilder : SqlFilterBuilder<TbxInvoiceJobColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilterBuilder class.
		/// </summary>
		public TbxInvoiceJobFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxInvoiceJobFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxInvoiceJobFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxInvoiceJobFilterBuilder
	
	#region TbxInvoiceJobParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;TbxInvoiceJobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobParameterBuilder : ParameterizedSqlFilterBuilder<TbxInvoiceJobColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobParameterBuilder class.
		/// </summary>
		public TbxInvoiceJobParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxInvoiceJobParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxInvoiceJobParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxInvoiceJobParameterBuilder
	
	#region TbxInvoiceJobSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;TbxInvoiceJobColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class TbxInvoiceJobSortBuilder : SqlSortBuilder<TbxInvoiceJobColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobSqlSortBuilder class.
		/// </summary>
		public TbxInvoiceJobSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion TbxInvoiceJobSortBuilder
	
} // end namespace
