
#region Using directives

using System;
using System.Collections;
using System.Collections.Specialized;


using System.Web.Configuration;
using System.Data;
using System.Data.Common;
using System.Configuration.Provider;

using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

using JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;

#endregion

namespace JobSite.Data.SqlClient
{
	/// <summary>
	/// This class is the Sql implementation of the NetTiersProvider.
	/// </summary>
	public sealed class SqlNetTiersProvider : JobSite.Data.Bases.NetTiersProvider
	{
		private static object syncRoot = new Object();
		private string _applicationName;
        private string _connectionString;
        private bool _useStoredProcedure;
        string _providerInvariantName;
		
		/// <summary>
		/// Initializes a new instance of the <see cref="SqlNetTiersProvider"/> class.
		///</summary>
		public SqlNetTiersProvider()
		{	
		}		
		
		/// <summary>
        /// Initializes the provider.
        /// </summary>
        /// <param name="name">The friendly name of the provider.</param>
        /// <param name="config">A collection of the name/value pairs representing the provider-specific attributes specified in the configuration for this provider.</param>
        /// <exception cref="T:System.ArgumentNullException">The name of the provider is null.</exception>
        /// <exception cref="T:System.InvalidOperationException">An attempt is made to call <see cref="M:System.Configuration.Provider.ProviderBase.Initialize(System.String,System.Collections.Specialized.NameValueCollection)"></see> on a provider after the provider has already been initialized.</exception>
        /// <exception cref="T:System.ArgumentException">The name of the provider has a length of zero.</exception>
		public override void Initialize(string name, NameValueCollection config)
        {
            // Verify that config isn't null
            if (config == null)
            {
                throw new ArgumentNullException("config");
            }

            // Assign the provider a default name if it doesn't have one
            if (String.IsNullOrEmpty(name))
            {
                name = "SqlNetTiersProvider";
            }

            // Add a default "description" attribute to config if the
            // attribute doesn't exist or is empty
            if (string.IsNullOrEmpty(config["description"]))
            {
                config.Remove("description");
                config.Add("description", "NetTiers Sql provider");
            }

            // Call the base class's Initialize method
            base.Initialize(name, config);

            // Initialize _applicationName
            _applicationName = config["applicationName"];

            if (string.IsNullOrEmpty(_applicationName))
            {
                _applicationName = "/";
            }
            config.Remove("applicationName");


            #region "Initialize UseStoredProcedure"
            string storedProcedure  = config["useStoredProcedure"];
           	if (string.IsNullOrEmpty(storedProcedure))
            {
                throw new ProviderException("Empty or missing useStoredProcedure");
            }
            this._useStoredProcedure = Convert.ToBoolean(config["useStoredProcedure"]);
            config.Remove("useStoredProcedure");
            #endregion

			#region ConnectionString

			// Initialize _connectionString
			_connectionString = config["connectionString"];
			config.Remove("connectionString");

			string connect = config["connectionStringName"];
			config.Remove("connectionStringName");

			if ( String.IsNullOrEmpty(_connectionString) )
			{
				if ( String.IsNullOrEmpty(connect) )
				{
					throw new ProviderException("Empty or missing connectionStringName");
				}

				if ( DataRepository.ConnectionStrings[connect] == null )
				{
					throw new ProviderException("Missing connection string");
				}

				_connectionString = DataRepository.ConnectionStrings[connect].ConnectionString;
			}

            if ( String.IsNullOrEmpty(_connectionString) )
            {
                throw new ProviderException("Empty connection string");
			}

			#endregion
            
             #region "_providerInvariantName"

            // initialize _providerInvariantName
            this._providerInvariantName = config["providerInvariantName"];

            if (String.IsNullOrEmpty(_providerInvariantName))
            {
                throw new ProviderException("Empty or missing providerInvariantName");
            }
            config.Remove("providerInvariantName");

            #endregion

        }
		
		/// <summary>
		/// Creates a new <c cref="TransactionManager"/> instance from the current datasource.
		/// </summary>
		/// <returns></returns>
		public override TransactionManager CreateTransaction()
		{
			return new TransactionManager(this._connectionString);
		}
		
		/// <summary>
		/// Gets a value indicating whether to use stored procedure or not.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this repository use stored procedures; otherwise, <c>false</c>.
		/// </value>
		public bool UseStoredProcedure
		{
			get {return this._useStoredProcedure;}
			set {this._useStoredProcedure = value;}
		}
		
		 /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>The connection string.</value>
		public string ConnectionString
		{
			get {return this._connectionString;}
			set {this._connectionString = value;}
		}
		
		/// <summary>
	    /// Gets or sets the invariant provider name listed in the DbProviderFactories machine.config section.
	    /// </summary>
	    /// <value>The name of the provider invariant.</value>
	    public string ProviderInvariantName
	    {
	        get { return this._providerInvariantName; }
	        set { this._providerInvariantName = value; }
	    }		
		
		///<summary>
		/// Indicates if the current <c cref="NetTiersProvider"/> implementation supports Transacton.
		///</summary>
		public override bool IsTransactionSupported
		{
			get
			{
				return true;
			}
		}

		
		#region "JobCategoryProvider"
			
		private SqlJobCategoryProvider innerSqlJobCategoryProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="JobCategory"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override JobCategoryProviderBase JobCategoryProvider
		{
			get
			{
				if (innerSqlJobCategoryProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlJobCategoryProvider == null)
						{
							this.innerSqlJobCategoryProvider = new SqlJobCategoryProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlJobCategoryProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlJobCategoryProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlJobCategoryProvider SqlJobCategoryProvider
		{
			get {return JobCategoryProvider as SqlJobCategoryProvider;}
		}
		
		#endregion
		
		
		#region "ApplicationProvider"
			
		private SqlApplicationProvider innerSqlApplicationProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Application"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override ApplicationProviderBase ApplicationProvider
		{
			get
			{
				if (innerSqlApplicationProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlApplicationProvider == null)
						{
							this.innerSqlApplicationProvider = new SqlApplicationProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlApplicationProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlApplicationProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlApplicationProvider SqlApplicationProvider
		{
			get {return ApplicationProvider as SqlApplicationProvider;}
		}
		
		#endregion
		
		
		#region "RoleProvider"
			
		private SqlRoleProvider innerSqlRoleProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Role"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override RoleProviderBase RoleProvider
		{
			get
			{
				if (innerSqlRoleProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlRoleProvider == null)
						{
							this.innerSqlRoleProvider = new SqlRoleProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlRoleProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlRoleProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlRoleProvider SqlRoleProvider
		{
			get {return RoleProvider as SqlRoleProvider;}
		}
		
		#endregion
		
		
		#region "ResourceProvider"
			
		private SqlResourceProvider innerSqlResourceProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Resource"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override ResourceProviderBase ResourceProvider
		{
			get
			{
				if (innerSqlResourceProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlResourceProvider == null)
						{
							this.innerSqlResourceProvider = new SqlResourceProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlResourceProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlResourceProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlResourceProvider SqlResourceProvider
		{
			get {return ResourceProvider as SqlResourceProvider;}
		}
		
		#endregion
		
		
		#region "EmployerProvider"
			
		private SqlEmployerProvider innerSqlEmployerProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Employer"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override EmployerProviderBase EmployerProvider
		{
			get
			{
				if (innerSqlEmployerProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlEmployerProvider == null)
						{
							this.innerSqlEmployerProvider = new SqlEmployerProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlEmployerProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlEmployerProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlEmployerProvider SqlEmployerProvider
		{
			get {return EmployerProvider as SqlEmployerProvider;}
		}
		
		#endregion
		
		
		#region "UserProvider"
			
		private SqlUserProvider innerSqlUserProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="User"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override UserProviderBase UserProvider
		{
			get
			{
				if (innerSqlUserProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlUserProvider == null)
						{
							this.innerSqlUserProvider = new SqlUserProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlUserProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlUserProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlUserProvider SqlUserProvider
		{
			get {return UserProvider as SqlUserProvider;}
		}
		
		#endregion
		
		
		#region "TbxInvoiceJobProvider"
			
		private SqlTbxInvoiceJobProvider innerSqlTbxInvoiceJobProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="TbxInvoiceJob"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override TbxInvoiceJobProviderBase TbxInvoiceJobProvider
		{
			get
			{
				if (innerSqlTbxInvoiceJobProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlTbxInvoiceJobProvider == null)
						{
							this.innerSqlTbxInvoiceJobProvider = new SqlTbxInvoiceJobProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlTbxInvoiceJobProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlTbxInvoiceJobProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlTbxInvoiceJobProvider SqlTbxInvoiceJobProvider
		{
			get {return TbxInvoiceJobProvider as SqlTbxInvoiceJobProvider;}
		}
		
		#endregion
		
		
		#region "JobStatusProvider"
			
		private SqlJobStatusProvider innerSqlJobStatusProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="JobStatus"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override JobStatusProviderBase JobStatusProvider
		{
			get
			{
				if (innerSqlJobStatusProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlJobStatusProvider == null)
						{
							this.innerSqlJobStatusProvider = new SqlJobStatusProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlJobStatusProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlJobStatusProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlJobStatusProvider SqlJobStatusProvider
		{
			get {return JobStatusProvider as SqlJobStatusProvider;}
		}
		
		#endregion
		
		
		#region "JobProvider"
			
		private SqlJobProvider innerSqlJobProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Job"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override JobProviderBase JobProvider
		{
			get
			{
				if (innerSqlJobProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlJobProvider == null)
						{
							this.innerSqlJobProvider = new SqlJobProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlJobProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlJobProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlJobProvider SqlJobProvider
		{
			get {return JobProvider as SqlJobProvider;}
		}
		
		#endregion
		
		
		#region "TbxEmpUserProvider"
			
		private SqlTbxEmpUserProvider innerSqlTbxEmpUserProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="TbxEmpUser"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override TbxEmpUserProviderBase TbxEmpUserProvider
		{
			get
			{
				if (innerSqlTbxEmpUserProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlTbxEmpUserProvider == null)
						{
							this.innerSqlTbxEmpUserProvider = new SqlTbxEmpUserProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlTbxEmpUserProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlTbxEmpUserProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlTbxEmpUserProvider SqlTbxEmpUserProvider
		{
			get {return TbxEmpUserProvider as SqlTbxEmpUserProvider;}
		}
		
		#endregion
		
		
		#region "PromotionProvider"
			
		private SqlPromotionProvider innerSqlPromotionProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Promotion"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override PromotionProviderBase PromotionProvider
		{
			get
			{
				if (innerSqlPromotionProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlPromotionProvider == null)
						{
							this.innerSqlPromotionProvider = new SqlPromotionProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlPromotionProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlPromotionProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlPromotionProvider SqlPromotionProvider
		{
			get {return PromotionProvider as SqlPromotionProvider;}
		}
		
		#endregion
		
		
		#region "JobStatsProvider"
			
		private SqlJobStatsProvider innerSqlJobStatsProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="JobStats"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override JobStatsProviderBase JobStatsProvider
		{
			get
			{
				if (innerSqlJobStatsProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlJobStatsProvider == null)
						{
							this.innerSqlJobStatsProvider = new SqlJobStatsProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlJobStatsProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlJobStatsProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlJobStatsProvider SqlJobStatsProvider
		{
			get {return JobStatsProvider as SqlJobStatsProvider;}
		}
		
		#endregion
		
		
		#region "CatalogProvider"
			
		private SqlCatalogProvider innerSqlCatalogProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Catalog"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override CatalogProviderBase CatalogProvider
		{
			get
			{
				if (innerSqlCatalogProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlCatalogProvider == null)
						{
							this.innerSqlCatalogProvider = new SqlCatalogProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlCatalogProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlCatalogProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlCatalogProvider SqlCatalogProvider
		{
			get {return CatalogProvider as SqlCatalogProvider;}
		}
		
		#endregion
		
		
		#region "ContinentProvider"
			
		private SqlContinentProvider innerSqlContinentProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Continent"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override ContinentProviderBase ContinentProvider
		{
			get
			{
				if (innerSqlContinentProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlContinentProvider == null)
						{
							this.innerSqlContinentProvider = new SqlContinentProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlContinentProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlContinentProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlContinentProvider SqlContinentProvider
		{
			get {return ContinentProvider as SqlContinentProvider;}
		}
		
		#endregion
		
		
		#region "CountryProvider"
			
		private SqlCountryProvider innerSqlCountryProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Country"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override CountryProviderBase CountryProvider
		{
			get
			{
				if (innerSqlCountryProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlCountryProvider == null)
						{
							this.innerSqlCountryProvider = new SqlCountryProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlCountryProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlCountryProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlCountryProvider SqlCountryProvider
		{
			get {return CountryProvider as SqlCountryProvider;}
		}
		
		#endregion
		
		
		#region "InvoiceProvider"
			
		private SqlInvoiceProvider innerSqlInvoiceProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="Invoice"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override InvoiceProviderBase InvoiceProvider
		{
			get
			{
				if (innerSqlInvoiceProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlInvoiceProvider == null)
						{
							this.innerSqlInvoiceProvider = new SqlInvoiceProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlInvoiceProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlInvoiceProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlInvoiceProvider SqlInvoiceProvider
		{
			get {return InvoiceProvider as SqlInvoiceProvider;}
		}
		
		#endregion
		
		
		#region "TbxUserRoleProvider"
			
		private SqlTbxUserRoleProvider innerSqlTbxUserRoleProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="TbxUserRole"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override TbxUserRoleProviderBase TbxUserRoleProvider
		{
			get
			{
				if (innerSqlTbxUserRoleProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlTbxUserRoleProvider == null)
						{
							this.innerSqlTbxUserRoleProvider = new SqlTbxUserRoleProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlTbxUserRoleProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlTbxUserRoleProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlTbxUserRoleProvider SqlTbxUserRoleProvider
		{
			get {return TbxUserRoleProvider as SqlTbxUserRoleProvider;}
		}
		
		#endregion
		
		
		
		#region "VwAdministratorsProvider"
		
		private SqlVwAdministratorsProvider innerSqlVwAdministratorsProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="VwAdministrators"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override VwAdministratorsProviderBase VwAdministratorsProvider
		{
			get
			{
				if (innerSqlVwAdministratorsProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlVwAdministratorsProvider == null)
						{
							this.innerSqlVwAdministratorsProvider = new SqlVwAdministratorsProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlVwAdministratorsProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlVwAdministratorsProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlVwAdministratorsProvider SqlVwAdministratorsProvider
		{
			get {return VwAdministratorsProvider as SqlVwAdministratorsProvider;}
		}
		
		#endregion
		
		
		#region "VwJobsAdminProvider"
		
		private SqlVwJobsAdminProvider innerSqlVwJobsAdminProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="VwJobsAdmin"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override VwJobsAdminProviderBase VwJobsAdminProvider
		{
			get
			{
				if (innerSqlVwJobsAdminProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlVwJobsAdminProvider == null)
						{
							this.innerSqlVwJobsAdminProvider = new SqlVwJobsAdminProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlVwJobsAdminProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlVwJobsAdminProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlVwJobsAdminProvider SqlVwJobsAdminProvider
		{
			get {return VwJobsAdminProvider as SqlVwJobsAdminProvider;}
		}
		
		#endregion
		
		
		#region "VwJobsLiveProvider"
		
		private SqlVwJobsLiveProvider innerSqlVwJobsLiveProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="VwJobsLive"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override VwJobsLiveProviderBase VwJobsLiveProvider
		{
			get
			{
				if (innerSqlVwJobsLiveProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlVwJobsLiveProvider == null)
						{
							this.innerSqlVwJobsLiveProvider = new SqlVwJobsLiveProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlVwJobsLiveProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlVwJobsLiveProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlVwJobsLiveProvider SqlVwJobsLiveProvider
		{
			get {return VwJobsLiveProvider as SqlVwJobsLiveProvider;}
		}
		
		#endregion
		
		
		#region "VwJobsToBeLiveProvider"
		
		private SqlVwJobsToBeLiveProvider innerSqlVwJobsToBeLiveProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="VwJobsToBeLive"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override VwJobsToBeLiveProviderBase VwJobsToBeLiveProvider
		{
			get
			{
				if (innerSqlVwJobsToBeLiveProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlVwJobsToBeLiveProvider == null)
						{
							this.innerSqlVwJobsToBeLiveProvider = new SqlVwJobsToBeLiveProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlVwJobsToBeLiveProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlVwJobsToBeLiveProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlVwJobsToBeLiveProvider SqlVwJobsToBeLiveProvider
		{
			get {return VwJobsToBeLiveProvider as SqlVwJobsToBeLiveProvider;}
		}
		
		#endregion
		
		
		#region "VwUserRolesProvider"
		
		private SqlVwUserRolesProvider innerSqlVwUserRolesProvider;

		///<summary>
		/// This class is the Data Access Logic Component for the <see cref="VwUserRoles"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		/// <value></value>
		public override VwUserRolesProviderBase VwUserRolesProvider
		{
			get
			{
				if (innerSqlVwUserRolesProvider == null) 
				{
					lock (syncRoot) 
					{
						if (innerSqlVwUserRolesProvider == null)
						{
							this.innerSqlVwUserRolesProvider = new SqlVwUserRolesProvider(_connectionString, _useStoredProcedure, _providerInvariantName);
						}
					}
				}
				return innerSqlVwUserRolesProvider;
			}
		}
		
		/// <summary>
		/// Gets the current <c cref="SqlVwUserRolesProvider"/>.
		/// </summary>
		/// <value></value>
		public SqlVwUserRolesProvider SqlVwUserRolesProvider
		{
			get {return VwUserRolesProvider as SqlVwUserRolesProvider;}
		}
		
		#endregion
		
		
		#region "General data access methods"

		#region "ExecuteNonQuery"
		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override int ExecuteNonQuery(string storedProcedureName, params object[] parameterValues)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteNonQuery(storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override int ExecuteNonQuery(TransactionManager transactionManager, string storedProcedureName, params object[] parameterValues)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteNonQuery(transactionManager.TransactionObject, storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="commandWrapper">The command wrapper.</param>
		public override void ExecuteNonQuery(DbCommand commandWrapper)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			database.ExecuteNonQuery(commandWrapper);	
			
		}

		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandWrapper">The command wrapper.</param>
		public override void ExecuteNonQuery(TransactionManager transactionManager, DbCommand commandWrapper)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			database.ExecuteNonQuery(commandWrapper, transactionManager.TransactionObject);	
		}


		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override int ExecuteNonQuery(CommandType commandType, string commandText)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteNonQuery(commandType, commandText);	
		}
		/// <summary>
		/// Executes the non query.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override int ExecuteNonQuery(TransactionManager transactionManager, CommandType commandType, string commandText)
		{
			Database database = transactionManager.Database;			
			return database.ExecuteNonQuery(transactionManager.TransactionObject , commandType, commandText);				
		}
		#endregion

		#region "ExecuteDataReader"
		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(string storedProcedureName, params object[] parameterValues)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteReader(storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(TransactionManager transactionManager, string storedProcedureName, params object[] parameterValues)
		{
			Database database = transactionManager.Database;
			return database.ExecuteReader(transactionManager.TransactionObject, storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(DbCommand commandWrapper)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteReader(commandWrapper);	
		}

		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(TransactionManager transactionManager, DbCommand commandWrapper)
		{
			Database database = transactionManager.Database;
			return database.ExecuteReader(commandWrapper, transactionManager.TransactionObject);	
		}


		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(CommandType commandType, string commandText)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteReader(commandType, commandText);	
		}
		/// <summary>
		/// Executes the reader.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override IDataReader ExecuteReader(TransactionManager transactionManager, CommandType commandType, string commandText)
		{
			Database database = transactionManager.Database;			
			return database.ExecuteReader(transactionManager.TransactionObject , commandType, commandText);				
		}
		#endregion

		#region "ExecuteDataSet"
		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(string storedProcedureName, params object[] parameterValues)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteDataSet(storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(TransactionManager transactionManager, string storedProcedureName, params object[] parameterValues)
		{
			Database database = transactionManager.Database;
			return database.ExecuteDataSet(transactionManager.TransactionObject, storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(DbCommand commandWrapper)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteDataSet(commandWrapper);	
		}

		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(TransactionManager transactionManager, DbCommand commandWrapper)
		{
			Database database = transactionManager.Database;
			return database.ExecuteDataSet(commandWrapper, transactionManager.TransactionObject);	
		}


		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(CommandType commandType, string commandText)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteDataSet(commandType, commandText);	
		}
		/// <summary>
		/// Executes the data set.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override DataSet ExecuteDataSet(TransactionManager transactionManager, CommandType commandType, string commandText)
		{
			Database database = transactionManager.Database;			
			return database.ExecuteDataSet(transactionManager.TransactionObject , commandType, commandText);				
		}
		#endregion

		#region "ExecuteScalar"
		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override object ExecuteScalar(string storedProcedureName, params object[] parameterValues)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteScalar(storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="storedProcedureName">Name of the stored procedure.</param>
		/// <param name="parameterValues">The parameter values.</param>
		/// <returns></returns>
		public override object ExecuteScalar(TransactionManager transactionManager, string storedProcedureName, params object[] parameterValues)
		{
			Database database = transactionManager.Database;
			return database.ExecuteScalar(transactionManager.TransactionObject, storedProcedureName, parameterValues);	
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override object ExecuteScalar(DbCommand commandWrapper)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);			
			return database.ExecuteScalar(commandWrapper);	
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandWrapper">The command wrapper.</param>
		/// <returns></returns>
		public override object ExecuteScalar(TransactionManager transactionManager, DbCommand commandWrapper)
		{
			Database database = transactionManager.Database;
			return database.ExecuteScalar(commandWrapper, transactionManager.TransactionObject);	
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override object ExecuteScalar(CommandType commandType, string commandText)
		{
			SqlDatabase database = new SqlDatabase(this._connectionString);
			return database.ExecuteScalar(commandType, commandText);	
		}
		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="transactionManager">The transaction manager.</param>
		/// <param name="commandType">Type of the command.</param>
		/// <param name="commandText">The command text.</param>
		/// <returns></returns>
		public override object ExecuteScalar(TransactionManager transactionManager, CommandType commandType, string commandText)
		{
			Database database = transactionManager.Database;			
			return database.ExecuteScalar(transactionManager.TransactionObject , commandType, commandText);				
		}
		#endregion

		#endregion


	}
}
