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
	/// This class is the base class for any <see cref="InvoiceProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class InvoiceProviderBaseCore : EntityProviderBase<JobSite.Entities.Invoice, JobSite.Entities.InvoiceKey>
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
		public override bool Delete(TransactionManager transactionManager, JobSite.Entities.InvoiceKey key)
		{
			return Delete(transactionManager, key.InvoiceId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="_invoiceId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public bool Delete(System.Int32 _invoiceId)
		{
			return Delete(null, _invoiceId);
		}
		
		/// <summary>
		/// 	Deletes a row from the DataSource.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId">. Primary Key.</param>
		/// <remarks>Deletes based on primary key(s).</remarks>
		/// <returns>Returns true if operation suceeded.</returns>
		public abstract bool Delete(TransactionManager transactionManager, System.Int32 _invoiceId);		
		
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
		public override JobSite.Entities.Invoice Get(TransactionManager transactionManager, JobSite.Entities.InvoiceKey key, int start, int pageLength)
		{
			return GetByInvoiceId(transactionManager, key.InvoiceId, start, pageLength);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the primary key PK_tblInvoice index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public JobSite.Entities.Invoice GetByInvoiceId(System.Int32 _invoiceId)
		{
			int count = -1;
			return GetByInvoiceId(null,_invoiceId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblInvoice index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public JobSite.Entities.Invoice GetByInvoiceId(System.Int32 _invoiceId, int start, int pageLength)
		{
			int count = -1;
			return GetByInvoiceId(null, _invoiceId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblInvoice index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public JobSite.Entities.Invoice GetByInvoiceId(TransactionManager transactionManager, System.Int32 _invoiceId)
		{
			int count = -1;
			return GetByInvoiceId(transactionManager, _invoiceId, 0, int.MaxValue, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblInvoice index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public JobSite.Entities.Invoice GetByInvoiceId(TransactionManager transactionManager, System.Int32 _invoiceId, int start, int pageLength)
		{
			int count = -1;
			return GetByInvoiceId(transactionManager, _invoiceId, start, pageLength, out count);
		}
		
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblInvoice index.
		/// </summary>
		/// <param name="_invoiceId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">out parameter to get total records for query</param>
		/// <remarks></remarks>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public JobSite.Entities.Invoice GetByInvoiceId(System.Int32 _invoiceId, int start, int pageLength, out int count)
		{
			return GetByInvoiceId(null, _invoiceId, start, pageLength, out count);
		}
		
				
		/// <summary>
		/// 	Gets rows from the datasource based on the PK_tblInvoice index.
		/// </summary>
		/// <param name="transactionManager"><see cref="TransactionManager"/> object</param>
		/// <param name="_invoiceId"></param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">Number of rows to return.</param>
		/// <param name="count">The total number of records.</param>
		/// <returns>Returns an instance of the <see cref="JobSite.Entities.Invoice"/> class.</returns>
		public abstract JobSite.Entities.Invoice GetByInvoiceId(TransactionManager transactionManager, System.Int32 _invoiceId, int start, int pageLength, out int count);
						
		#endregion "Get By Index Functions"
	
		#region Custom Methods
		
		
		#endregion

		#region Helper Functions	
		
		/// <summary>
		/// Fill a TList&lt;Invoice&gt; From a DataReader.
		/// </summary>
		/// <param name="reader">Datareader</param>
		/// <param name="rows">The collection to fill</param>
		/// <param name="start">Row number at which to start reading, the first row is 0.</param>
		/// <param name="pageLength">number of rows.</param>
		/// <returns>a <see cref="TList&lt;Invoice&gt;"/></returns>
		public static TList<Invoice> Fill(IDataReader reader, TList<Invoice> rows, int start, int pageLength)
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
				
				JobSite.Entities.Invoice c = null;
				if (useEntityFactory)
				{
					key = new System.Text.StringBuilder("Invoice")
					.Append("|").Append((System.Int32)reader[((int)InvoiceColumn.InvoiceId - 1)]).ToString();
					c = EntityManager.LocateOrCreate<Invoice>(
					key.ToString(), // EntityTrackingKey
					"Invoice",  //Creational Type
					entityCreationFactoryType,  //Factory used to create entity
					enableEntityTracking); // Track this entity?
				}
				else
				{
					c = new JobSite.Entities.Invoice();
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
					c.InvoiceId = (System.Int32)reader[((int)InvoiceColumn.InvoiceId - 1)];
					c.InvType = (System.Int32)reader[((int)InvoiceColumn.InvType - 1)];
					c.InvDate = (System.DateTime)reader[((int)InvoiceColumn.InvDate - 1)];
					c.InvEmpNo = (reader.IsDBNull(((int)InvoiceColumn.InvEmpNo - 1)))?null:(System.Int32?)reader[((int)InvoiceColumn.InvEmpNo - 1)];
					c.InvStatus = (System.Int32)reader[((int)InvoiceColumn.InvStatus - 1)];
					c.InvTotal = (reader.IsDBNull(((int)InvoiceColumn.InvTotal - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvTotal - 1)];
					c.InvCurrency = (reader.IsDBNull(((int)InvoiceColumn.InvCurrency - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvCurrency - 1)];
					c.InvMerchantTxId = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantTxId - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantTxId - 1)];
					c.InvMerchantTxStatus = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantTxStatus - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantTxStatus - 1)];
					c.InvMerchantStatus = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantStatus - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantStatus - 1)];
					c.InvMerchantGross = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantGross - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantGross - 1)];
					c.InvMerchantFee = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantFee - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantFee - 1)];
					c.InvMerchantExchangeRate = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantExchangeRate - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantExchangeRate - 1)];
					c.EntityTrackingKey = key;
					c.AcceptChanges();
					c.SuppressEntityEvents = false;
				}
				rows.Add(c);
			}
		return rows;
		}		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Invoice"/> object from the <see cref="IDataReader"/>.
		/// </summary>
		/// <param name="reader">The <see cref="IDataReader"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Invoice"/> object to refresh.</param>
		public static void RefreshEntity(IDataReader reader, JobSite.Entities.Invoice entity)
		{
			if (!reader.Read()) return;
			
			entity.InvoiceId = (System.Int32)reader[((int)InvoiceColumn.InvoiceId - 1)];
			entity.InvType = (System.Int32)reader[((int)InvoiceColumn.InvType - 1)];
			entity.InvDate = (System.DateTime)reader[((int)InvoiceColumn.InvDate - 1)];
			entity.InvEmpNo = (reader.IsDBNull(((int)InvoiceColumn.InvEmpNo - 1)))?null:(System.Int32?)reader[((int)InvoiceColumn.InvEmpNo - 1)];
			entity.InvStatus = (System.Int32)reader[((int)InvoiceColumn.InvStatus - 1)];
			entity.InvTotal = (reader.IsDBNull(((int)InvoiceColumn.InvTotal - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvTotal - 1)];
			entity.InvCurrency = (reader.IsDBNull(((int)InvoiceColumn.InvCurrency - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvCurrency - 1)];
			entity.InvMerchantTxId = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantTxId - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantTxId - 1)];
			entity.InvMerchantTxStatus = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantTxStatus - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantTxStatus - 1)];
			entity.InvMerchantStatus = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantStatus - 1)))?null:(System.String)reader[((int)InvoiceColumn.InvMerchantStatus - 1)];
			entity.InvMerchantGross = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantGross - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantGross - 1)];
			entity.InvMerchantFee = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantFee - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantFee - 1)];
			entity.InvMerchantExchangeRate = (reader.IsDBNull(((int)InvoiceColumn.InvMerchantExchangeRate - 1)))?null:(System.Double?)reader[((int)InvoiceColumn.InvMerchantExchangeRate - 1)];
			entity.AcceptChanges();
		}
		
		/// <summary>
		/// Refreshes the <see cref="JobSite.Entities.Invoice"/> object from the <see cref="DataSet"/>.
		/// </summary>
		/// <param name="dataSet">The <see cref="DataSet"/> to read from.</param>
		/// <param name="entity">The <see cref="JobSite.Entities.Invoice"/> object.</param>
		public static void RefreshEntity(DataSet dataSet, JobSite.Entities.Invoice entity)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			
			entity.InvoiceId = (System.Int32)dataRow["InvoiceID"];
			entity.InvType = (System.Int32)dataRow["InvType"];
			entity.InvDate = (System.DateTime)dataRow["InvDate"];
			entity.InvEmpNo = Convert.IsDBNull(dataRow["InvEmpNo"]) ? null : (System.Int32?)dataRow["InvEmpNo"];
			entity.InvStatus = (System.Int32)dataRow["InvStatus"];
			entity.InvTotal = Convert.IsDBNull(dataRow["InvTotal"]) ? null : (System.Double?)dataRow["InvTotal"];
			entity.InvCurrency = Convert.IsDBNull(dataRow["InvCurrency"]) ? null : (System.String)dataRow["InvCurrency"];
			entity.InvMerchantTxId = Convert.IsDBNull(dataRow["InvMerchantTxID"]) ? null : (System.String)dataRow["InvMerchantTxID"];
			entity.InvMerchantTxStatus = Convert.IsDBNull(dataRow["InvMerchantTxStatus"]) ? null : (System.String)dataRow["InvMerchantTxStatus"];
			entity.InvMerchantStatus = Convert.IsDBNull(dataRow["InvMerchantStatus"]) ? null : (System.String)dataRow["InvMerchantStatus"];
			entity.InvMerchantGross = Convert.IsDBNull(dataRow["InvMerchantGross"]) ? null : (System.Double?)dataRow["InvMerchantGross"];
			entity.InvMerchantFee = Convert.IsDBNull(dataRow["InvMerchantFee"]) ? null : (System.Double?)dataRow["InvMerchantFee"];
			entity.InvMerchantExchangeRate = Convert.IsDBNull(dataRow["InvMerchantExchangeRate"]) ? null : (System.Double?)dataRow["InvMerchantExchangeRate"];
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
		/// <param name="entity">The <see cref="JobSite.Entities.Invoice"/> object to load.</param>
		/// <param name="deep">Boolean. A flag that indicates whether to recursively save all Property Collection that are descendants of this instance. If True, saves the complete object graph below this object. If False, saves this object only. </param>
		/// <param name="deepLoadType">DeepLoadType Enumeration to Include/Exclude object property collections from Load.</param>
		/// <param name="childTypes">JobSite.Entities.Invoice Property Collection Type Array To Include or Exclude from Load</param>
		/// <param name="innerList">A collection of child types for easy access.</param>
	    /// <exception cref="ArgumentNullException">entity or childTypes is null.</exception>
	    /// <exception cref="ArgumentException">deepLoadType has invalid value.</exception>
		public override void DeepLoad(TransactionManager transactionManager, JobSite.Entities.Invoice entity, bool deep, DeepLoadType deepLoadType, System.Type[] childTypes, DeepSession innerList)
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
		/// Deep Save the entire object graph of the JobSite.Entities.Invoice object with criteria based of the child 
		/// Type property array and DeepSaveType.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="entity">JobSite.Entities.Invoice instance</param>
		/// <param name="deepSaveType">DeepSaveType Enumeration to Include/Exclude object property collections from Save.</param>
		/// <param name="childTypes">JobSite.Entities.Invoice Property Collection Type Array To Include or Exclude from Save</param>
		/// <param name="innerList">A Hashtable of child types for easy access.</param>
		public override bool DeepSave(TransactionManager transactionManager, JobSite.Entities.Invoice entity, DeepSaveType deepSaveType, System.Type[] childTypes, DeepSession innerList)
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
	
	#region InvoiceChildEntityTypes
	
	///<summary>
	/// Enumeration used to expose the different child entity types 
	/// for child properties in <c>JobSite.Entities.Invoice</c>
	///</summary>
	public enum InvoiceChildEntityTypes
	{
	}
	
	#endregion InvoiceChildEntityTypes
	
	#region InvoiceFilterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;InvoiceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Invoice"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class InvoiceFilterBuilder : SqlFilterBuilder<InvoiceColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the InvoiceFilterBuilder class.
		/// </summary>
		public InvoiceFilterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the InvoiceFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public InvoiceFilterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the InvoiceFilterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public InvoiceFilterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion InvoiceFilterBuilder
	
	#region InvoiceParameterBuilder
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ParameterizedSqlFilterBuilder&lt;InvoiceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Invoice"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class InvoiceParameterBuilder : ParameterizedSqlFilterBuilder<InvoiceColumn>
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the InvoiceParameterBuilder class.
		/// </summary>
		public InvoiceParameterBuilder() : base() { }

		/// <summary>
		/// Initializes a new instance of the InvoiceParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public InvoiceParameterBuilder(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the InvoiceParameterBuilder class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public InvoiceParameterBuilder(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion InvoiceParameterBuilder
	
	#region InvoiceSortBuilder
    
    /// <summary>
    /// A strongly-typed instance of the <see cref="SqlSortBuilder&lt;InvoiceColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Invoice"/> object.
    /// </summary>
    [CLSCompliant(true)]
    public class InvoiceSortBuilder : SqlSortBuilder<InvoiceColumn>
    {
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the InvoiceSqlSortBuilder class.
		/// </summary>
		public InvoiceSortBuilder() : base() { }

		#endregion Constructors

    }    
    #endregion InvoiceSortBuilder
	
} // end namespace
