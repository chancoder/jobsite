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
    /// A designer class for a strongly typed repeater <c>EmployerRepeater</c>
    /// </summary>
	public class EmployerRepeaterDesigner : System.Web.UI.Design.ControlDesigner
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:EmployerRepeaterDesigner"/> class.
        /// </summary>
		public EmployerRepeaterDesigner()
		{
		}

        /// <summary>
        /// Initializes the control designer and loads the specified component.
        /// </summary>
        /// <param name="component">The control being designed.</param>
		public override void Initialize(IComponent component)
		{
			if (!(component is EmployerRepeater))
			{ 
				throw new ArgumentException("Component is not a EmployerRepeater."); 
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
			EmployerRepeater z = (EmployerRepeater)Component;
			z.DataBind();

			return base.GetDesignTimeHtml();

			//return z.RenderAtDesignTime();

			//	ControlCollection c = z.Controls;
			//Totem z = (Totem) Component;
			//Totem z = (Totem) Component;
			//return ("<div style='border: 1px gray dotted; background-color: lightgray'><b>TagStat :</b> zae |  qsdds</div>");

		}
	}

    /// <summary>
    /// A strongly typed repeater control for the <c cref="EmployerRepeater"></c> Type.
    /// </summary>
	[Designer(typeof(EmployerRepeaterDesigner))]
	[ParseChildren(true)]
	[ToolboxData("<{0}:EmployerRepeater runat=\"server\"></{0}:EmployerRepeater>")]
	public class EmployerRepeater : CompositeDataBoundControl, System.Web.UI.INamingContainer
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:EmployerRepeater"/> class.
        /// </summary>
		public EmployerRepeater()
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
		[TemplateContainer(typeof(EmployerItem))]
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
		[TemplateContainer(typeof(EmployerItem))]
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
        [TemplateContainer(typeof(EmployerItem))]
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
		[TemplateContainer(typeof(EmployerItem))]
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
		[TemplateContainer(typeof(EmployerItem))]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public ITemplate FooterTemplate
		{
			get { return m_footerTemplate; }
			set { m_footerTemplate = value; }
		}

//      /// <summary>
//      /// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
//      /// </summary>
//		protected override void CreateChildControls()
//      {
//         if (ChildControlsCreated)
//         {
//            return;
//         }

//         Controls.Clear();

//         //Instantiate the Header template (if exists)
//         if (m_headerTemplate != null)
//         {
//            Control headerItem = new Control();
//            m_headerTemplate.InstantiateIn(headerItem);
//            Controls.Add(headerItem);
//         }

//         //Instantiate the Footer template (if exists)
//         if (m_footerTemplate != null)
//         {
//            Control footerItem = new Control();
//            m_footerTemplate.InstantiateIn(footerItem);
//            Controls.Add(footerItem);
//         }
//
//         ChildControlsCreated = true;
//      }
	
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
						JobSite.Entities.Employer entity = o as JobSite.Entities.Employer;
						EmployerItem container = new EmployerItem(entity);
	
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
	public class EmployerItem : System.Web.UI.Control, System.Web.UI.INamingContainer
	{
		private JobSite.Entities.Employer _entity;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:EmployerItem"/> class.
        /// </summary>
		public EmployerItem()
			: base()
		{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:EmployerItem"/> class.
        /// </summary>
		public EmployerItem(JobSite.Entities.Employer entity)
			: base()
		{
			_entity = entity;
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
        /// Gets the EmpName
        /// </summary>
        /// <value>The EmpName.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpName
		{
			get { return _entity.EmpName; }
		}
        /// <summary>
        /// Gets the EmpAddress1
        /// </summary>
        /// <value>The EmpAddress1.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpAddress1
		{
			get { return _entity.EmpAddress1; }
		}
        /// <summary>
        /// Gets the EmpAddress2
        /// </summary>
        /// <value>The EmpAddress2.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpAddress2
		{
			get { return _entity.EmpAddress2; }
		}
        /// <summary>
        /// Gets the EmpTown
        /// </summary>
        /// <value>The EmpTown.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpTown
		{
			get { return _entity.EmpTown; }
		}
        /// <summary>
        /// Gets the EmpPostCode
        /// </summary>
        /// <value>The EmpPostCode.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpPostCode
		{
			get { return _entity.EmpPostCode; }
		}
        /// <summary>
        /// Gets the EmpLat
        /// </summary>
        /// <value>The EmpLat.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? EmpLat
		{
			get { return _entity.EmpLat; }
		}
        /// <summary>
        /// Gets the EmpLng
        /// </summary>
        /// <value>The EmpLng.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? EmpLng
		{
			get { return _entity.EmpLng; }
		}
        /// <summary>
        /// Gets the EmpCountry
        /// </summary>
        /// <value>The EmpCountry.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? EmpCountry
		{
			get { return _entity.EmpCountry; }
		}
        /// <summary>
        /// Gets the EmpTelephone
        /// </summary>
        /// <value>The EmpTelephone.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpTelephone
		{
			get { return _entity.EmpTelephone; }
		}
        /// <summary>
        /// Gets the EmpFax
        /// </summary>
        /// <value>The EmpFax.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpFax
		{
			get { return _entity.EmpFax; }
		}
        /// <summary>
        /// Gets the EmpEmail
        /// </summary>
        /// <value>The EmpEmail.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpEmail
		{
			get { return _entity.EmpEmail; }
		}
        /// <summary>
        /// Gets the EmpWebsite
        /// </summary>
        /// <value>The EmpWebsite.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpWebsite
		{
			get { return _entity.EmpWebsite; }
		}
        /// <summary>
        /// Gets the EmpDetails
        /// </summary>
        /// <value>The EmpDetails.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String EmpDetails
		{
			get { return _entity.EmpDetails; }
		}
        /// <summary>
        /// Gets the EmpSiteId
        /// </summary>
        /// <value>The EmpSiteId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? EmpSiteId
		{
			get { return _entity.EmpSiteId; }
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
        /// Gets a <see cref="T:JobSite.Entities.Employer"></see> object
        /// </summary>
        /// <value></value>
        [System.ComponentModel.Bindable(true)]
        public JobSite.Entities.Employer Entity
        {
            get { return _entity; }
        }
	}
}
