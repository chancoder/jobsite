
#region Using directives

using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Configuration.Provider;

using JobSite.Entities;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// The base class to implements to create a .NetTiers provider.
	///</summary>
	public abstract class NetTiersProvider : NetTiersProviderBase
	{
		
		///<summary>
		/// Current JobCategoryProviderBase instance.
		///</summary>
		public virtual JobCategoryProviderBase JobCategoryProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current ApplicationProviderBase instance.
		///</summary>
		public virtual ApplicationProviderBase ApplicationProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current RoleProviderBase instance.
		///</summary>
		public virtual RoleProviderBase RoleProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current ResourceProviderBase instance.
		///</summary>
		public virtual ResourceProviderBase ResourceProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current EmployerProviderBase instance.
		///</summary>
		public virtual EmployerProviderBase EmployerProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current UserProviderBase instance.
		///</summary>
		public virtual UserProviderBase UserProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current TbxInvoiceJobProviderBase instance.
		///</summary>
		public virtual TbxInvoiceJobProviderBase TbxInvoiceJobProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current JobStatusProviderBase instance.
		///</summary>
		public virtual JobStatusProviderBase JobStatusProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current JobProviderBase instance.
		///</summary>
		public virtual JobProviderBase JobProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current TbxEmpUserProviderBase instance.
		///</summary>
		public virtual TbxEmpUserProviderBase TbxEmpUserProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current PromotionProviderBase instance.
		///</summary>
		public virtual PromotionProviderBase PromotionProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current JobStatsProviderBase instance.
		///</summary>
		public virtual JobStatsProviderBase JobStatsProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current CatalogProviderBase instance.
		///</summary>
		public virtual CatalogProviderBase CatalogProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current ContinentProviderBase instance.
		///</summary>
		public virtual ContinentProviderBase ContinentProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current CountryProviderBase instance.
		///</summary>
		public virtual CountryProviderBase CountryProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current InvoiceProviderBase instance.
		///</summary>
		public virtual InvoiceProviderBase InvoiceProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current TbxUserRoleProviderBase instance.
		///</summary>
		public virtual TbxUserRoleProviderBase TbxUserRoleProvider{get {throw new NotImplementedException();}}
		
		
		///<summary>
		/// Current VwAdministratorsProviderBase instance.
		///</summary>
		public virtual VwAdministratorsProviderBase VwAdministratorsProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current VwJobsAdminProviderBase instance.
		///</summary>
		public virtual VwJobsAdminProviderBase VwJobsAdminProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current VwJobsLiveProviderBase instance.
		///</summary>
		public virtual VwJobsLiveProviderBase VwJobsLiveProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current VwJobsToBeLiveProviderBase instance.
		///</summary>
		public virtual VwJobsToBeLiveProviderBase VwJobsToBeLiveProvider{get {throw new NotImplementedException();}}
		
		///<summary>
		/// Current VwUserRolesProviderBase instance.
		///</summary>
		public virtual VwUserRolesProviderBase VwUserRolesProvider{get {throw new NotImplementedException();}}
		
	}
}
