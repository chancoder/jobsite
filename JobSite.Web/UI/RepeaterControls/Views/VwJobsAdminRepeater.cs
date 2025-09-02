using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.ComponentModel;
using System.Web.UI.Design.WebControls;
using System.Web.UI.Design;
using System.Web.UI.WebControls;

namespace JobSite.Web.UI
{
    /// <summary>
    /// A designer class for a strongly typed repeater <c>VwJobsAdminRepeater</c>
    /// </summary>
	public class VwJobsAdminRepeaterDesigner : System.Web.UI.Design.ControlDesigner
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:VwJobsAdminRepeaterDesigner"/> class.
        /// </summary>
		public VwJobsAdminRepeaterDesigner()
		{
		}

        /// <summary>
        /// Initializes the control designer and loads the specified component.
        /// </summary>
        /// <param name="component">The control being designed.</param>
		public override void Initialize(IComponent component)
		{
			if (!(component is VwJobsAdminRepeater))
			{ 
				throw new ArgumentException("Component is not a VwJobsAdminRepeater."); 
			} 
			base.Initialize(component); 
			base.SetViewFlags(ViewFlags.TemplateEditing, true); 
		}


		/// <summary>
		/// Generate HTML for the designer
		/// </summary>
		/// <returns>a string of design time HTML</returns>
		public override string GetDesignTimeHtml()
		{

			// Get the instance this designer applies to
			//
			VwJobsAdminRepeater z = (VwJobsAdminRepeater)Component;
			z.DataBind();

			return base.GetDesignTimeHtml();
		}
	}

    /// <summary>
    /// A strongly typed repeater control for the <c cref="VwJobsAdminRepeater"></c> Type.
    /// </summary>
	[Designer(typeof(VwJobsAdminRepeaterDesigner))]
	[ParseChildren(true)]
	[ToolboxData("<{0}:VwJobsAdminRepeater runat=\"server\"></{0}:VwJobsAdminRepeater>")]
	public class VwJobsAdminRepeater : CompositeDataBoundControl, System.Web.UI.INamingContainer
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:VwJobsAdminRepeater"/> class.
        /// </summary>
		public VwJobsAdminRepeater()
		{
		}

		/// <summary>
        /// Gets a <see cref="T:System.Web.UI.ControlCollection"></see> object that represents the child controls for a specified server control in the UI hierarchy.
        /// </summary>
        /// <value></value>
        /// <returns>The collection of child controls for the specified server control.</returns>
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		private ITemplate m_headerTemplate;
		/// <summary>
        /// Gets or sets the header template.
        /// </summary>
        /// <value>The header template.</value>
		[Browsable(false)]
		[TemplateContainer(typeof(VwJobsAdminItem))]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public ITemplate HeaderTemplate
		{
			get { return m_headerTemplate; }
			set { m_headerTemplate = value; }
		}

		private ITemplate m_itemTemplate;
		/// <summary>
        /// Gets or sets the item template.
        /// </summary>
        /// <value>The item template.</value>
		[Browsable(false)]
		[TemplateContainer(typeof(VwJobsAdminItem))]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public ITemplate ItemTemplate
		{
			get { return m_itemTemplate; }
			set { m_itemTemplate = value; }
		}

		private ITemplate m_seperatorTemplate;
		/// <summary>
        /// Gets or sets the Seperator Template
        /// </summary>
        [Browsable(false)]
        [TemplateContainer(typeof(VwJobsAdminItem))]
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)]
        public ITemplate SeperatorTemplate
        {
            get { return m_seperatorTemplate; }
            set { m_seperatorTemplate = value; }
        }

		private ITemplate m_altenateItemTemplate;
        /// <summary>
        /// Gets or sets the alternating item template.
        /// </summary>
        /// <value>The alternating item template.</value>
		[Browsable(false)]
		[TemplateContainer(typeof(VwJobsAdminItem))]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public ITemplate AlternatingItemTemplate
		{
			get { return m_altenateItemTemplate; }
			set { m_altenateItemTemplate = value; }
		}

		private ITemplate m_footerTemplate;
        /// <summary>
        /// Gets or sets the footer template.
        /// </summary>
        /// <value>The footer template.</value>
		[Browsable(false)]
		[TemplateContainer(typeof(VwJobsAdminItem))]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public ITemplate FooterTemplate
		{
			get { return m_footerTemplate; }
			set { m_footerTemplate = value; }
		}
		
		
		/// <summary>
        /// Overridden and Empty so that span tags are not written
        /// </summary>
        /// <param name="writer"></param>
        public override void RenderBeginTag(HtmlTextWriter writer)
        {
            
        }

        /// <summary>
        /// Overridden and Empty so that span tags are not written
        /// </summary>
        /// <param name="writer"></param>
        public override void RenderEndTag(HtmlTextWriter writer)
        {
                
        }		

//      /// <summary>
//      /// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
//      /// </summary>
//		protected override void CreateChildControls()
//		{
//			if (ChildControlsCreated)
//			{
//				return;
//			}
//			Controls.Clear();
//
//			if (m_headerTemplate != null)
//			{
//				Control headerItem = new Control();
//				m_headerTemplate.InstantiateIn(headerItem);
//				Controls.Add(headerItem);
//			}
//
//			
//			if (m_footerTemplate != null)
//			{
//				Control footerItem = new Control();
//				m_footerTemplate.InstantiateIn(footerItem);
//				Controls.Add(footerItem);
//			}
//			ChildControlsCreated = true;
//		}
		
		/// <summary>
      /// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
      /// </summary>
		protected override int CreateChildControls(System.Collections.IEnumerable dataSource, bool dataBinding)
      {
         int pos = 0;

         if (dataBinding)
         {
            //Instantiate the Header template (if exists)
            if (m_headerTemplate != null)
            {
                Control headerItem = new Control();
                m_headerTemplate.InstantiateIn(headerItem);
                Controls.Add(headerItem);
            }
			if (dataSource != null)
			{
				foreach (object o in dataSource)
				{
						JobSite.Entities.VwJobsAdmin entity = o as JobSite.Entities.VwJobsAdmin;
						VwJobsAdminItem container = new VwJobsAdminItem(entity);
	
						if (m_itemTemplate != null && (pos % 2) == 0)
						{
							m_itemTemplate.InstantiateIn(container);
							
							if (m_seperatorTemplate != null)
							{
								m_seperatorTemplate.InstantiateIn(container);
							}
						}
						else
						{
							if (m_altenateItemTemplate != null)
							{
								m_altenateItemTemplate.InstantiateIn(container);
								if (m_seperatorTemplate != null)
								{
									m_seperatorTemplate.InstantiateIn(container);
								}

							}
							else if (m_itemTemplate != null)
							{
								m_itemTemplate.InstantiateIn(container);
								if (m_seperatorTemplate != null)
								{
									m_seperatorTemplate.InstantiateIn(container);
								}

							}
							else
							{
								// no template !!!
							}
						}
						Controls.Add(container);
						
						container.DataBind();
						
						pos++;
				}
			}            
			//Instantiate the Footer template (if exists)
            if (m_footerTemplate != null)
            {
                Control footerItem = new Control();
                m_footerTemplate.InstantiateIn(footerItem);
                Controls.Add(footerItem);
            }				
		 }
			
			return pos;
		}
		
      /// <summary>
      /// Raises the <see cref="E:System.Web.UI.Control.PreRender"></see> event.
      /// </summary>
      /// <param name="e">An <see cref="T:System.EventArgs"></see> object that contains the event data.</param>
		protected override void OnPreRender(EventArgs e)
		{
			base.DataBind();
		}

		#region Design time
        /// <summary>
        /// Renders at design time.
        /// </summary>
        /// <returns>a  string of the Designed HTML</returns>
		internal string RenderAtDesignTime()
		{			
			return "Designer currently not implemented"; 
		}

		#endregion
	}

    /// <summary>
    /// A wrapper type for the entity
    /// </summary>
	[System.ComponentModel.ToolboxItem(false)]
	public class VwJobsAdminItem : System.Web.UI.Control, System.Web.UI.INamingContainer
	{
		private JobSite.Entities.VwJobsAdmin _entity;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:VwJobsAdminItem"/> class.
        /// </summary>
		public VwJobsAdminItem()
			: base()
		{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:VwJobsAdminItem"/> class.
        /// </summary>
		public VwJobsAdminItem(JobSite.Entities.VwJobsAdmin entity)
			: base()
		{
			_entity = entity;
		}
		
        /// <summary>
        /// Gets the JobNo
        /// </summary>
        /// <value>The JobNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 JobNo
		{
			get { return _entity.JobNo; }
		}
        /// <summary>
        /// Gets the EmpNo
        /// </summary>
        /// <value>The EmpNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 EmpNo
		{
			get { return _entity.EmpNo; }
		}
        /// <summary>
        /// Gets the JobEmpName
        /// </summary>
        /// <value>The JobEmpName.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobEmpName
		{
			get { return _entity.JobEmpName; }
		}
        /// <summary>
        /// Gets the JobTown
        /// </summary>
        /// <value>The JobTown.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobTown
		{
			get { return _entity.JobTown; }
		}
        /// <summary>
        /// Gets the JobPostCode
        /// </summary>
        /// <value>The JobPostCode.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobPostCode
		{
			get { return _entity.JobPostCode; }
		}
        /// <summary>
        /// Gets the JobCountry
        /// </summary>
        /// <value>The JobCountry.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobCountry
		{
			get { return _entity.JobCountry; }
		}
        /// <summary>
        /// Gets the JobLat
        /// </summary>
        /// <value>The JobLat.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? JobLat
		{
			get { return _entity.JobLat; }
		}
        /// <summary>
        /// Gets the JobLng
        /// </summary>
        /// <value>The JobLng.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? JobLng
		{
			get { return _entity.JobLng; }
		}
        /// <summary>
        /// Gets the JobRef
        /// </summary>
        /// <value>The JobRef.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobRef
		{
			get { return _entity.JobRef; }
		}
        /// <summary>
        /// Gets the JobTitle
        /// </summary>
        /// <value>The JobTitle.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobTitle
		{
			get { return _entity.JobTitle; }
		}
        /// <summary>
        /// Gets the JobSummary
        /// </summary>
        /// <value>The JobSummary.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobSummary
		{
			get { return _entity.JobSummary; }
		}
        /// <summary>
        /// Gets the JobDetails
        /// </summary>
        /// <value>The JobDetails.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobDetails
		{
			get { return _entity.JobDetails; }
		}
        /// <summary>
        /// Gets the JobStartDate
        /// </summary>
        /// <value>The JobStartDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime? JobStartDate
		{
			get { return _entity.JobStartDate; }
		}
        /// <summary>
        /// Gets the JobCloseDate
        /// </summary>
        /// <value>The JobCloseDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime? JobCloseDate
		{
			get { return _entity.JobCloseDate; }
		}
        /// <summary>
        /// Gets the JobExpiryDate
        /// </summary>
        /// <value>The JobExpiryDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime? JobExpiryDate
		{
			get { return _entity.JobExpiryDate; }
		}
        /// <summary>
        /// Gets the JobSalary
        /// </summary>
        /// <value>The JobSalary.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobSalary
		{
			get { return _entity.JobSalary; }
		}
        /// <summary>
        /// Gets the JobRank
        /// </summary>
        /// <value>The JobRank.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobRank
		{
			get { return _entity.JobRank; }
		}
        /// <summary>
        /// Gets the JobSiteId
        /// </summary>
        /// <value>The JobSiteId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobSiteId
		{
			get { return _entity.JobSiteId; }
		}
        /// <summary>
        /// Gets the CreatedBy
        /// </summary>
        /// <value>The CreatedBy.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 CreatedBy
		{
			get { return _entity.CreatedBy; }
		}
        /// <summary>
        /// Gets the CreatedDate
        /// </summary>
        /// <value>The CreatedDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime CreatedDate
		{
			get { return _entity.CreatedDate; }
		}
        /// <summary>
        /// Gets the ChangedBy
        /// </summary>
        /// <value>The ChangedBy.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? ChangedBy
		{
			get { return _entity.ChangedBy; }
		}
        /// <summary>
        /// Gets the ChangedDate
        /// </summary>
        /// <value>The ChangedDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime? ChangedDate
		{
			get { return _entity.ChangedDate; }
		}
        /// <summary>
        /// Gets the JobCategoryId
        /// </summary>
        /// <value>The JobCategoryId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobCategoryId
		{
			get { return _entity.JobCategoryId; }
		}
        /// <summary>
        /// Gets the JobCategory
        /// </summary>
        /// <value>The JobCategory.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobCategory
		{
			get { return _entity.JobCategory; }
		}
        /// <summary>
        /// Gets the JobCategoryAlt
        /// </summary>
        /// <value>The JobCategoryAlt.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobCategoryAlt
		{
			get { return _entity.JobCategoryAlt; }
		}
        /// <summary>
        /// Gets the JobInResult
        /// </summary>
        /// <value>The JobInResult.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobInResult
		{
			get { return _entity.JobInResult; }
		}
        /// <summary>
        /// Gets the JobView
        /// </summary>
        /// <value>The JobView.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? JobView
		{
			get { return _entity.JobView; }
		}
        /// <summary>
        /// Gets the JobStatus
        /// </summary>
        /// <value>The JobStatus.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String JobStatus
		{
			get { return _entity.JobStatus; }
		}

	}
}
