#region Using directives

using System;
using System.Data;
using System.Data.Common;
using System.Collections;
using System.Collections.Generic;

using System.Diagnostics;
using JobSite.Entities;
using JobSite.Data;

#endregion

namespace JobSite.Data.Bases
{	
	///<summary>
	/// This class is the base class for any <see cref="CatalogProviderBase"/> implementation.
	/// It exposes CRUD methods as well as selecting on index, foreign keys and custom stored procedures.
	///</summary>
	public abstract partial class CatalogProviderBase : CatalogProviderBaseCore
	{
        /// <summary>
        /// Inserts a row into the DataSource.
        /// </summary>
        /// <param name="entity">The Entity object to insert.</param>
        /// <returns>Returns true if the operation is successful.</returns>
        public virtual bool AddCatalog(Catalog entity)
        {
            return Insert(null, entity);
        }

        /// <summary>
        /// Inserts a row into the DataSource.
        /// </summary>
        /// <param name="mgr">A <see cref="TransactionManager"/> object.</param>
        /// <param name="entity">The Entity object to insert.</param>
        /// <returns>Returns true if the operation is successful.</returns>
        public abstract bool AddCatalog(TransactionManager mgr, Catalog entity);

        /// <summary>
        /// Inserts rows into the DataSource.
        /// </summary>
        /// <param name="entities">TList of Entity objects to insert.</param>
        /// <returns>Returns the number of rows successfully inserted.</returns>
        public virtual int AddCatalog(TList<Catalog> entities)
        {
            return Insert(null, entities);
        }

        /// <summary>
        /// Inserts rows into the DataSource.
        /// </summary>
        /// <param name="mgr">A <see cref="TransactionManager"/> object.</param>
        /// <param name="entities">TList of Entity objects to insert.</param>
        /// <returns>Returns the number of rows successfully inserted.</returns>
        public virtual int AddCatalog(TransactionManager mgr, TList<Catalog> entities)
        {
            int count = 0;

            foreach (Catalog entity in entities)
            {
                if (entity.EntityState == EntityState.Added)
                {
                    if (AddCatalog(mgr, entity))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
	} // end class
} // end namespace
