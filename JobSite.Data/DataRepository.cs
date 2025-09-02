#region Using directives

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Configuration.Provider;
using System.Web.Configuration;
using System.Web;
using JobSite.Entities;
using JobSite.Data;
using JobSite.Data.Bases;

#endregion

namespace JobSite.Data
{
	/// <summary>
	/// This class represents the Data source repository and gives access to all the underlying providers.
	/// </summary>
	[CLSCompliant(true)]
	public sealed class DataRepository 
	{
		private static volatile NetTiersProvider _provider = null;
        private static volatile NetTiersProviderCollection _providers = null;
		private static volatile NetTiersServiceSection _section = null;
		private static volatile Configuration _config = null;
        
        private static object SyncRoot = new object();
				
		private DataRepository()
		{
		}
		
		#region Public LoadProvider
		/// <summary>
        /// Enables the DataRepository to programatically create and 
        /// pass in a <c>NetTiersProvider</c> during runtime.
        /// </summary>
        /// <param name="provider">An instatiated NetTiersProvider.</param>
        public static void LoadProvider(NetTiersProvider provider)
        {
			LoadProvider(provider, false);
        }
		
		/// <summary>
        /// Enables the DataRepository to programatically create and 
        /// pass in a <c>NetTiersProvider</c> during runtime.
        /// </summary>
        /// <param name="provider">An instatiated NetTiersProvider.</param>
        /// <param name="setAsDefault">ability to set any valid provider as the default provider for the DataRepository.</param>
		public static void LoadProvider(NetTiersProvider provider, bool setAsDefault)
        {
            if (provider == null)
                throw new ArgumentNullException("provider");

            if (_providers == null)
			{
				lock(SyncRoot)
				{
            		if (_providers == null)
						_providers = new NetTiersProviderCollection();
				}
			}
			
            if (_providers[provider.Name] == null)
            {
                lock (_providers.SyncRoot)
                {
                    _providers.Add(provider);
                }
            }

            if (_provider == null || setAsDefault)
            {
                lock (SyncRoot)
                {
                    if(_provider == null || setAsDefault)
                         _provider = provider;
                }
            }
        }
		#endregion 
		
		///<summary>
		/// Configuration based provider loading, will load the providers on first call.
		///</summary>
		private static void LoadProviders()
        {
            // Avoid claiming lock if providers are already loaded
            if (_provider == null)
            {
                lock (SyncRoot)
                {
                    // Do this again to make sure _provider is still null
                    if (_provider == null)
                    {
                        // Load registered providers and point _provider to the default provider
                        _providers = new NetTiersProviderCollection();

                        ProvidersHelper.InstantiateProviders(NetTiersSection.Providers, _providers, typeof(NetTiersProvider));
						_provider = _providers[NetTiersSection.DefaultProvider];

                        if (_provider == null)
                        {
                            throw new ProviderException("Unable to load default NetTiersProvider");
                        }
                    }
                }
            }
        }

		/// <summary>
        /// Gets the provider.
        /// </summary>
        /// <value>The provider.</value>
        public static NetTiersProvider Provider
        {
            get { LoadProviders(); return _provider; }
        }

		/// <summary>
        /// Gets the provider collection.
        /// </summary>
        /// <value>The providers.</value>
        public static NetTiersProviderCollection Providers
        {
            get { LoadProviders(); return _providers; }
        }
		
		/// <summary>
		/// Creates a new <c cref="TransactionManager"/> instance from the current datasource.
		/// </summary>
		/// <returns></returns>
		public TransactionManager CreateTransaction()
		{
			return _provider.CreateTransaction();
		}

		#region Configuration

		/// <summary>
		/// Gets a reference to the configured NetTiersServiceSection object.
		/// </summary>
		public static NetTiersServiceSection NetTiersSection
		{
			get
			{
				// Try to get a reference to the default <netTiersService> section
				_section = WebConfigurationManager.GetSection("netTiersService") as NetTiersServiceSection;

				if ( _section == null )
				{
					// otherwise look for section based on the assembly name
					_section = WebConfigurationManager.GetSection("JobSite.Data") as NetTiersServiceSection;
				}

				#region Design-Time Support

				if ( _section == null )
				{
					// lastly, try to find the specific NetTiersServiceSection for this assembly
					foreach ( ConfigurationSection temp in Configuration.Sections )
					{
						if ( temp is NetTiersServiceSection )
						{
							_section = temp as NetTiersServiceSection;
							break;
						}
					}
				}

				#endregion Design-Time Support
				
				if ( _section == null )
				{
					throw new ProviderException("Unable to load NetTiersServiceSection");
				}

				return _section;
			}
		}

		#region Design-Time Support

		/// <summary>
		/// Gets a reference to the application configuration object.
		/// </summary>
		public static Configuration Configuration
		{
			get
			{
				if ( _config == null )
				{
					// load specific config file
					if ( HttpContext.Current != null )
					{
						_config = WebConfigurationManager.OpenWebConfiguration("~");
					}
					else
					{
						String configFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile.Replace(".config", "").Replace(".temp", "");

						// check for design mode
						if ( configFile.ToLower().Contains("devenv.exe") )
						{
							_config = GetDesignTimeConfig();
						}
						else
						{
							_config = ConfigurationManager.OpenExeConfiguration(configFile);
						}
					}
				}

				return _config;
			}
		}

		private static Configuration GetDesignTimeConfig()
		{
			ExeConfigurationFileMap configMap = null;
			Configuration config = null;
			String path = null;

			// Get an instance of the currently running Visual Studio IDE.
			EnvDTE80.DTE2 dte = (EnvDTE80.DTE2) System.Runtime.InteropServices.Marshal.GetActiveObject("VisualStudio.DTE.9.0");
			
			if ( dte != null )
			{
				dte.SuppressUI = true;

				EnvDTE.ProjectItem item = dte.Solution.FindProjectItem("web.config");
				if ( item != null )
				{
					if (!item.ContainingProject.FullName.ToLower().StartsWith("http:"))
               {
                  System.IO.FileInfo info = new System.IO.FileInfo(item.ContainingProject.FullName);
                  path = String.Format("{0}\\{1}", info.Directory.FullName, item.Name);
                  configMap = new ExeConfigurationFileMap();
                  configMap.ExeConfigFilename = path;
               }
               else
               {
                  configMap = new ExeConfigurationFileMap();
                  configMap.ExeConfigFilename = item.get_FileNames(0);
               }}

				/*
				Array projects = (Array) dte2.ActiveSolutionProjects;
				EnvDTE.Project project = (EnvDTE.Project) projects.GetValue(0);
				System.IO.FileInfo info;

				foreach ( EnvDTE.ProjectItem item in project.ProjectItems )
				{
					if ( String.Compare(item.Name, "web.config", true) == 0 )
					{
						info = new System.IO.FileInfo(project.FullName);
						path = String.Format("{0}\\{1}", info.Directory.FullName, item.Name);
						configMap = new ExeConfigurationFileMap();
						configMap.ExeConfigFilename = path;
						break;
					}
				}
				*/
			}

			config = ConfigurationManager.OpenMappedExeConfiguration(configMap, ConfigurationUserLevel.None);
			return config;
		}

		#endregion Design-Time Support

		#endregion Configuration

		#region Connections

		/// <summary>
		/// Gets a reference to the ConnectionStringSettings collection.
		/// </summary>
		public static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				// use default ConnectionStrings if _section has already been discovered
				if ( _config == null && _section != null )
				{
					return WebConfigurationManager.ConnectionStrings;
				}
				
				return Configuration.ConnectionStrings.ConnectionStrings;
			}
		}

		// dictionary of connection providers
		private static Dictionary<String, ConnectionProvider> _connections;

		/// <summary>
		/// Gets the dictionary of connection providers.
		/// </summary>
		public static Dictionary<String, ConnectionProvider> Connections
		{
			get
			{
				if ( _connections == null )
				{
					lock (SyncRoot)
                	{
						if (_connections == null)
						{
							_connections = new Dictionary<String, ConnectionProvider>();
		
							// add a connection provider for each configured connection string
							foreach ( ConnectionStringSettings conn in ConnectionStrings )
							{
								_connections.Add(conn.Name, new ConnectionProvider(conn.Name, conn.ConnectionString));
							}
						}
					}
				}

				return _connections;
			}
		}

		/// <summary>
		/// Adds the specified connection string to the map of connection strings.
		/// </summary>
		/// <param name="connectionStringName">The connection string name.</param>
		/// <param name="connectionString">The provider specific connection information.</param>
		public static void AddConnection(String connectionStringName, String connectionString)
		{
			lock (SyncRoot)
            {
				Connections.Remove(connectionStringName);
				ConnectionProvider connection = new ConnectionProvider(connectionStringName, connectionString);
				Connections.Add(connectionStringName, connection);
			}
		}

		/// <summary>
		/// Provides ability to switch connection string at runtime.
		/// </summary>
		public sealed class ConnectionProvider
		{
			private NetTiersProvider _provider;
			private NetTiersProviderCollection _providers;
			private String _connectionStringName;
			private String _connectionString;


			/// <summary>
			/// Initializes a new instance of the ConnectionProvider class.
			/// </summary>
			/// <param name="connectionStringName">The connection string name.</param>
			/// <param name="connectionString">The provider specific connection information.</param>
			public ConnectionProvider(String connectionStringName, String connectionString)
			{
				_connectionString = connectionString;
				_connectionStringName = connectionStringName;
			}

			/// <summary>
			/// Gets the provider.
			/// </summary>
			public NetTiersProvider Provider
			{
				get { LoadProviders(); return _provider; }
			}

			/// <summary>
			/// Gets the provider collection.
			/// </summary>
			public NetTiersProviderCollection Providers
			{
				get { LoadProviders(); return _providers; }
			}

			/// <summary>
			/// Instantiates the configured providers based on the supplied connection string.
			/// </summary>
			private void LoadProviders()
			{
				DataRepository.LoadProviders();

				// Avoid claiming lock if providers are already loaded
				if ( _providers == null )
				{
					lock ( SyncRoot )
					{
						// Do this again to make sure _provider is still null
						if ( _providers == null )
						{
							// apply connection information to each provider
							for ( int i = 0; i < NetTiersSection.Providers.Count; i++ )
							{
								NetTiersSection.Providers[i].Parameters["connectionStringName"] = _connectionStringName;
								// remove previous connection string, if any
								NetTiersSection.Providers[i].Parameters.Remove("connectionString");

								if ( !String.IsNullOrEmpty(_connectionString) )
								{
									NetTiersSection.Providers[i].Parameters["connectionString"] = _connectionString;
								}
							}

							// Load registered providers and point _provider to the default provider
							_providers = new NetTiersProviderCollection();

							ProvidersHelper.InstantiateProviders(NetTiersSection.Providers, _providers, typeof(NetTiersProvider));
							_provider = _providers[NetTiersSection.DefaultProvider];
						}
					}
				}
			}
		}

		#endregion Connections

		#region Static properties
		
		#region JobCategoryProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="JobCategory"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static JobCategoryProviderBase JobCategoryProvider
		{
			get 
			{
				LoadProviders();
				return _provider.JobCategoryProvider;
			}
		}
		
		#endregion
		
		#region ApplicationProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Application"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static ApplicationProviderBase ApplicationProvider
		{
			get 
			{
				LoadProviders();
				return _provider.ApplicationProvider;
			}
		}
		
		#endregion
		
		#region RoleProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Role"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static RoleProviderBase RoleProvider
		{
			get 
			{
				LoadProviders();
				return _provider.RoleProvider;
			}
		}
		
		#endregion
		
		#region ResourceProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Resource"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static ResourceProviderBase ResourceProvider
		{
			get 
			{
				LoadProviders();
				return _provider.ResourceProvider;
			}
		}
		
		#endregion
		
		#region EmployerProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Employer"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static EmployerProviderBase EmployerProvider
		{
			get 
			{
				LoadProviders();
				return _provider.EmployerProvider;
			}
		}
		
		#endregion
		
		#region UserProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="User"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static UserProviderBase UserProvider
		{
			get 
			{
				LoadProviders();
				return _provider.UserProvider;
			}
		}
		
		#endregion
		
		#region TbxInvoiceJobProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="TbxInvoiceJob"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static TbxInvoiceJobProviderBase TbxInvoiceJobProvider
		{
			get 
			{
				LoadProviders();
				return _provider.TbxInvoiceJobProvider;
			}
		}
		
		#endregion
		
		#region JobStatusProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="JobStatus"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static JobStatusProviderBase JobStatusProvider
		{
			get 
			{
				LoadProviders();
				return _provider.JobStatusProvider;
			}
		}
		
		#endregion
		
		#region JobProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Job"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static JobProviderBase JobProvider
		{
			get 
			{
				LoadProviders();
				return _provider.JobProvider;
			}
		}
		
		#endregion
		
		#region TbxEmpUserProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="TbxEmpUser"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static TbxEmpUserProviderBase TbxEmpUserProvider
		{
			get 
			{
				LoadProviders();
				return _provider.TbxEmpUserProvider;
			}
		}
		
		#endregion
		
		#region PromotionProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Promotion"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static PromotionProviderBase PromotionProvider
		{
			get 
			{
				LoadProviders();
				return _provider.PromotionProvider;
			}
		}
		
		#endregion
		
		#region JobStatsProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="JobStats"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static JobStatsProviderBase JobStatsProvider
		{
			get 
			{
				LoadProviders();
				return _provider.JobStatsProvider;
			}
		}
		
		#endregion
		
		#region CatalogProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Catalog"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static CatalogProviderBase CatalogProvider
		{
			get 
			{
				LoadProviders();
				return _provider.CatalogProvider;
			}
		}
		
		#endregion
		
		#region ContinentProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Continent"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static ContinentProviderBase ContinentProvider
		{
			get 
			{
				LoadProviders();
				return _provider.ContinentProvider;
			}
		}
		
		#endregion
		
		#region CountryProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Country"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static CountryProviderBase CountryProvider
		{
			get 
			{
				LoadProviders();
				return _provider.CountryProvider;
			}
		}
		
		#endregion
		
		#region InvoiceProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="Invoice"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static InvoiceProviderBase InvoiceProvider
		{
			get 
			{
				LoadProviders();
				return _provider.InvoiceProvider;
			}
		}
		
		#endregion
		
		#region TbxUserRoleProvider

		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="TbxUserRole"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static TbxUserRoleProviderBase TbxUserRoleProvider
		{
			get 
			{
				LoadProviders();
				return _provider.TbxUserRoleProvider;
			}
		}
		
		#endregion
		
		
		#region VwAdministratorsProvider
		
		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="VwAdministrators"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static VwAdministratorsProviderBase VwAdministratorsProvider
		{
			get 
			{
				LoadProviders();
				return _provider.VwAdministratorsProvider;
			}
		}
		
		#endregion
		
		#region VwJobsAdminProvider
		
		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="VwJobsAdmin"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static VwJobsAdminProviderBase VwJobsAdminProvider
		{
			get 
			{
				LoadProviders();
				return _provider.VwJobsAdminProvider;
			}
		}
		
		#endregion
		
		#region VwJobsLiveProvider
		
		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="VwJobsLive"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static VwJobsLiveProviderBase VwJobsLiveProvider
		{
			get 
			{
				LoadProviders();
				return _provider.VwJobsLiveProvider;
			}
		}
		
		#endregion
		
		#region VwJobsToBeLiveProvider
		
		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="VwJobsToBeLive"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static VwJobsToBeLiveProviderBase VwJobsToBeLiveProvider
		{
			get 
			{
				LoadProviders();
				return _provider.VwJobsToBeLiveProvider;
			}
		}
		
		#endregion
		
		#region VwUserRolesProvider
		
		///<summary>
		/// Gets the current instance of the Data Access Logic Component for the <see cref="VwUserRoles"/> business entity.
		/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
		///</summary>
		public static VwUserRolesProviderBase VwUserRolesProvider
		{
			get 
			{
				LoadProviders();
				return _provider.VwUserRolesProvider;
			}
		}
		
		#endregion
		
		#endregion
	}
	
	#region Query/Filters
		
	#region JobCategoryFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryFilters : JobCategoryFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilters class.
		/// </summary>
		public JobCategoryFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobCategoryFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobCategoryFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobCategoryFilters
	
	#region JobCategoryQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="JobCategoryParameterBuilder"/> class
	/// that is used exclusively with a <see cref="JobCategory"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobCategoryQuery : JobCategoryParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobCategoryQuery class.
		/// </summary>
		public JobCategoryQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobCategoryQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobCategoryQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobCategoryQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobCategoryQuery
		
	#region ApplicationFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Application"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ApplicationFilters : ApplicationFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ApplicationFilters class.
		/// </summary>
		public ApplicationFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the ApplicationFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ApplicationFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ApplicationFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ApplicationFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ApplicationFilters
	
	#region ApplicationQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ApplicationParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Application"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ApplicationQuery : ApplicationParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ApplicationQuery class.
		/// </summary>
		public ApplicationQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the ApplicationQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ApplicationQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ApplicationQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ApplicationQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ApplicationQuery
		
	#region RoleFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Role"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class RoleFilters : RoleFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the RoleFilters class.
		/// </summary>
		public RoleFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the RoleFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public RoleFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the RoleFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public RoleFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion RoleFilters
	
	#region RoleQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="RoleParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Role"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class RoleQuery : RoleParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the RoleQuery class.
		/// </summary>
		public RoleQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the RoleQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public RoleQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the RoleQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public RoleQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion RoleQuery
		
	#region ResourceFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceFilters : ResourceFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceFilters class.
		/// </summary>
		public ResourceFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the ResourceFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ResourceFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ResourceFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ResourceFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ResourceFilters
	
	#region ResourceQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ResourceParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Resource"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ResourceQuery : ResourceParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ResourceQuery class.
		/// </summary>
		public ResourceQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the ResourceQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ResourceQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ResourceQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ResourceQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ResourceQuery
		
	#region EmployerFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Employer"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class EmployerFilters : EmployerFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the EmployerFilters class.
		/// </summary>
		public EmployerFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the EmployerFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public EmployerFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the EmployerFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public EmployerFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion EmployerFilters
	
	#region EmployerQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="EmployerParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Employer"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class EmployerQuery : EmployerParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the EmployerQuery class.
		/// </summary>
		public EmployerQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the EmployerQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public EmployerQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the EmployerQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public EmployerQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion EmployerQuery
		
	#region UserFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="User"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class UserFilters : UserFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the UserFilters class.
		/// </summary>
		public UserFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the UserFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public UserFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the UserFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public UserFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion UserFilters
	
	#region UserQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="UserParameterBuilder"/> class
	/// that is used exclusively with a <see cref="User"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class UserQuery : UserParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the UserQuery class.
		/// </summary>
		public UserQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the UserQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public UserQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the UserQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public UserQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion UserQuery
		
	#region TbxInvoiceJobFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobFilters : TbxInvoiceJobFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilters class.
		/// </summary>
		public TbxInvoiceJobFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxInvoiceJobFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxInvoiceJobFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxInvoiceJobFilters
	
	#region TbxInvoiceJobQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="TbxInvoiceJobParameterBuilder"/> class
	/// that is used exclusively with a <see cref="TbxInvoiceJob"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxInvoiceJobQuery : TbxInvoiceJobParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobQuery class.
		/// </summary>
		public TbxInvoiceJobQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxInvoiceJobQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxInvoiceJobQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxInvoiceJobQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxInvoiceJobQuery
		
	#region JobStatusFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusFilters : JobStatusFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusFilters class.
		/// </summary>
		public JobStatusFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatusFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatusFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatusFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatusFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatusFilters
	
	#region JobStatusQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="JobStatusParameterBuilder"/> class
	/// that is used exclusively with a <see cref="JobStatus"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatusQuery : JobStatusParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatusQuery class.
		/// </summary>
		public JobStatusQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatusQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatusQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatusQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatusQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatusQuery
		
	#region JobFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobFilters : JobFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobFilters class.
		/// </summary>
		public JobFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobFilters
	
	#region JobQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="JobParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Job"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobQuery : JobParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobQuery class.
		/// </summary>
		public JobQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobQuery
		
	#region TbxEmpUserFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserFilters : TbxEmpUserFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilters class.
		/// </summary>
		public TbxEmpUserFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxEmpUserFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxEmpUserFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxEmpUserFilters
	
	#region TbxEmpUserQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="TbxEmpUserParameterBuilder"/> class
	/// that is used exclusively with a <see cref="TbxEmpUser"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxEmpUserQuery : TbxEmpUserParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserQuery class.
		/// </summary>
		public TbxEmpUserQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxEmpUserQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxEmpUserQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxEmpUserQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxEmpUserQuery
		
	#region PromotionFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Promotion"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class PromotionFilters : PromotionFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the PromotionFilters class.
		/// </summary>
		public PromotionFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the PromotionFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public PromotionFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the PromotionFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public PromotionFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion PromotionFilters
	
	#region PromotionQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="PromotionParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Promotion"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class PromotionQuery : PromotionParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the PromotionQuery class.
		/// </summary>
		public PromotionQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the PromotionQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public PromotionQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the PromotionQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public PromotionQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion PromotionQuery
		
	#region JobStatsFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsFilters : JobStatsFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsFilters class.
		/// </summary>
		public JobStatsFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatsFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatsFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatsFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatsFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatsFilters
	
	#region JobStatsQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="JobStatsParameterBuilder"/> class
	/// that is used exclusively with a <see cref="JobStats"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class JobStatsQuery : JobStatsParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the JobStatsQuery class.
		/// </summary>
		public JobStatsQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the JobStatsQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public JobStatsQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the JobStatsQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public JobStatsQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion JobStatsQuery
		
	#region CatalogFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogFilters : CatalogFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogFilters class.
		/// </summary>
		public CatalogFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the CatalogFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CatalogFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CatalogFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CatalogFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CatalogFilters
	
	#region CatalogQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="CatalogParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Catalog"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CatalogQuery : CatalogParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CatalogQuery class.
		/// </summary>
		public CatalogQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the CatalogQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CatalogQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CatalogQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CatalogQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CatalogQuery
		
	#region ContinentFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentFilters : ContinentFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentFilters class.
		/// </summary>
		public ContinentFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the ContinentFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ContinentFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ContinentFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ContinentFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ContinentFilters
	
	#region ContinentQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="ContinentParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Continent"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class ContinentQuery : ContinentParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the ContinentQuery class.
		/// </summary>
		public ContinentQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the ContinentQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public ContinentQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the ContinentQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public ContinentQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion ContinentQuery
		
	#region CountryFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Country"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CountryFilters : CountryFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CountryFilters class.
		/// </summary>
		public CountryFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the CountryFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CountryFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CountryFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CountryFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CountryFilters
	
	#region CountryQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="CountryParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Country"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class CountryQuery : CountryParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the CountryQuery class.
		/// </summary>
		public CountryQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the CountryQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public CountryQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the CountryQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public CountryQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion CountryQuery
		
	#region InvoiceFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="Invoice"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class InvoiceFilters : InvoiceFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the InvoiceFilters class.
		/// </summary>
		public InvoiceFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the InvoiceFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public InvoiceFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the InvoiceFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public InvoiceFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion InvoiceFilters
	
	#region InvoiceQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="InvoiceParameterBuilder"/> class
	/// that is used exclusively with a <see cref="Invoice"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class InvoiceQuery : InvoiceParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the InvoiceQuery class.
		/// </summary>
		public InvoiceQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the InvoiceQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public InvoiceQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the InvoiceQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public InvoiceQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion InvoiceQuery
		
	#region TbxUserRoleFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="TbxUserRole"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxUserRoleFilters : TbxUserRoleFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleFilters class.
		/// </summary>
		public TbxUserRoleFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxUserRoleFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxUserRoleFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxUserRoleFilters
	
	#region TbxUserRoleQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="TbxUserRoleParameterBuilder"/> class
	/// that is used exclusively with a <see cref="TbxUserRole"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class TbxUserRoleQuery : TbxUserRoleParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleQuery class.
		/// </summary>
		public TbxUserRoleQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public TbxUserRoleQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the TbxUserRoleQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public TbxUserRoleQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion TbxUserRoleQuery
		
	#region VwAdministratorsFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsFilters : VwAdministratorsFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilters class.
		/// </summary>
		public VwAdministratorsFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwAdministratorsFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwAdministratorsFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwAdministratorsFilters
	
	#region VwAdministratorsQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="VwAdministratorsParameterBuilder"/> class
	/// that is used exclusively with a <see cref="VwAdministrators"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwAdministratorsQuery : VwAdministratorsParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsQuery class.
		/// </summary>
		public VwAdministratorsQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwAdministratorsQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwAdministratorsQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwAdministratorsQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwAdministratorsQuery
		
	#region VwJobsAdminFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminFilters : VwJobsAdminFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilters class.
		/// </summary>
		public VwJobsAdminFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsAdminFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsAdminFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsAdminFilters
	
	#region VwJobsAdminQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="VwJobsAdminParameterBuilder"/> class
	/// that is used exclusively with a <see cref="VwJobsAdmin"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsAdminQuery : VwJobsAdminParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminQuery class.
		/// </summary>
		public VwJobsAdminQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsAdminQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsAdminQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsAdminQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsAdminQuery
		
	#region VwJobsLiveFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveFilters : VwJobsLiveFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilters class.
		/// </summary>
		public VwJobsLiveFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsLiveFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsLiveFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsLiveFilters
	
	#region VwJobsLiveQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="VwJobsLiveParameterBuilder"/> class
	/// that is used exclusively with a <see cref="VwJobsLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsLiveQuery : VwJobsLiveParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveQuery class.
		/// </summary>
		public VwJobsLiveQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsLiveQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsLiveQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsLiveQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsLiveQuery
		
	#region VwJobsToBeLiveFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveFilters : VwJobsToBeLiveFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilters class.
		/// </summary>
		public VwJobsToBeLiveFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsToBeLiveFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsToBeLiveFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsToBeLiveFilters
	
	#region VwJobsToBeLiveQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="VwJobsToBeLiveParameterBuilder"/> class
	/// that is used exclusively with a <see cref="VwJobsToBeLive"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwJobsToBeLiveQuery : VwJobsToBeLiveParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveQuery class.
		/// </summary>
		public VwJobsToBeLiveQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwJobsToBeLiveQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwJobsToBeLiveQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwJobsToBeLiveQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwJobsToBeLiveQuery
		
	#region VwUserRolesFilters
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="SqlFilterBuilder&lt;EntityColumn&gt;"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesFilters : VwUserRolesFilterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilters class.
		/// </summary>
		public VwUserRolesFilters() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwUserRolesFilters(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesFilters class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwUserRolesFilters(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwUserRolesFilters
	
	#region VwUserRolesQuery
	
	/// <summary>
	/// A strongly-typed instance of the <see cref="VwUserRolesParameterBuilder"/> class
	/// that is used exclusively with a <see cref="VwUserRoles"/> object.
	/// </summary>
	[CLSCompliant(true)]
	public class VwUserRolesQuery : VwUserRolesParameterBuilder
	{
		#region Constructors

		/// <summary>
		/// Initializes a new instance of the VwUserRolesQuery class.
		/// </summary>
		public VwUserRolesQuery() : base() { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		public VwUserRolesQuery(bool ignoreCase) : base(ignoreCase) { }

		/// <summary>
		/// Initializes a new instance of the VwUserRolesQuery class.
		/// </summary>
		/// <param name="ignoreCase">Specifies whether to create case-insensitive statements.</param>
		/// <param name="useAnd">Specifies whether to combine statements using AND or OR.</param>
		public VwUserRolesQuery(bool ignoreCase, bool useAnd) : base(ignoreCase, useAnd) { }

		#endregion Constructors
	}

	#endregion VwUserRolesQuery
	#endregion

	
}
