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
    /// A designer class for a strongly typed repeater <c>VwAdministratorsRepeater</c>
    /// </summary>
	public class VwAdministratorsRepeaterDesigner : System.Web.UI.Design.ControlDesigner
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:VwAdministratorsRepeaterDesigner"/> class.
        /// </summary>
		public VwAdministratorsRepeaterDesigner()
		{
		}

        /// <summary>
        /// Initializes the control designer and loads the specified component.
        /// </summary>
        /// <param name="component">The control being designed.</param>
		public override void Initialize(IComponent component)
		{
			if (!(component is VwAdministratorsRepeater))
			{ 
				throw new ArgumentException("Component is not a VwAdministratorsRepeater."); 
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
			VwAdministratorsRepeater z = (VwAdministratorsRepeater)Component;
			z.DataBind();

			return base.GetDesignTimeHtml();
		}
	}

    /// <summary>
    /// A strongly typed repeater control for the <c cref="VwAdministratorsRepeater"></c> Type.
    /// </summary>
	[Designer(typeof(VwAdministratorsRepeaterDesigner))]
	[ParseChildren(true)]
	[ToolboxData("<{0}:VwAdministratorsRepeater runat=\"server\"></{0}:VwAdministratorsRepeater>")]
	public class VwAdministratorsRepeater : CompositeDataBoundControl, System.Web.UI.INamingContainer
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:VwAdministratorsRepeater"/> class.
        /// </summary>
		public VwAdministratorsRepeater()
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
		[TemplateContainer(typeof(VwAdministratorsItem))]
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
		[TemplateContainer(typeof(VwAdministratorsItem))]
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
        [TemplateContainer(typeof(VwAdministratorsItem))]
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
		[TemplateContainer(typeof(VwAdministratorsItem))]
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
		[TemplateContainer(typeof(VwAdministratorsItem))]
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
						JobSite.Entities.VwAdministrators entity = o as JobSite.Entities.VwAdministrators;
						VwAdministratorsItem container = new VwAdministratorsItem(entity);
	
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
	public class VwAdministratorsItem : System.Web.UI.Control, System.Web.UI.INamingContainer
	{
		private JobSite.Entities.VwAdministrators _entity;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:VwAdministratorsItem"/> class.
        /// </summary>
		public VwAdministratorsItem()
			: base()
		{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:VwAdministratorsItem"/> class.
        /// </summary>
		public VwAdministratorsItem(JobSite.Entities.VwAdministrators entity)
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
        /// Gets the EmpSiteId
        /// </summary>
        /// <value>The EmpSiteId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? EmpSiteId
		{
			get { return _entity.EmpSiteId; }
		}
        /// <summary>
        /// Gets the UserId
        /// </summary>
        /// <value>The UserId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 UserId
		{
			get { return _entity.UserId; }
		}
        /// <summary>
        /// Gets the UserGuid
        /// </summary>
        /// <value>The UserGuid.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Guid? UserGuid
		{
			get { return _entity.UserGuid; }
		}
        /// <summary>
        /// Gets the UserEmail
        /// </summary>
        /// <value>The UserEmail.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String UserEmail
		{
			get { return _entity.UserEmail; }
		}
        /// <summary>
        /// Gets the UserPassword
        /// </summary>
        /// <value>The UserPassword.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String UserPassword
		{
			get { return _entity.UserPassword; }
		}
        /// <summary>
        /// Gets the Title
        /// </summary>
        /// <value>The Title.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String Title
		{
			get { return _entity.Title; }
		}
        /// <summary>
        /// Gets the FirstName
        /// </summary>
        /// <value>The FirstName.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String FirstName
		{
			get { return _entity.FirstName; }
		}
        /// <summary>
        /// Gets the LastName
        /// </summary>
        /// <value>The LastName.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String LastName
		{
			get { return _entity.LastName; }
		}
        /// <summary>
        /// Gets the MobileNo
        /// </summary>
        /// <value>The MobileNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String MobileNo
		{
			get { return _entity.MobileNo; }
		}
        /// <summary>
        /// Gets the TelephoneNo
        /// </summary>
        /// <value>The TelephoneNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String TelephoneNo
		{
			get { return _entity.TelephoneNo; }
		}
        /// <summary>
        /// Gets the AlternateEmail
        /// </summary>
        /// <value>The AlternateEmail.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String AlternateEmail
		{
			get { return _entity.AlternateEmail; }
		}
        /// <summary>
        /// Gets the Country
        /// </summary>
        /// <value>The Country.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? Country
		{
			get { return _entity.Country; }
		}
        /// <summary>
        /// Gets the LastLogin
        /// </summary>
        /// <value>The LastLogin.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime? LastLogin
		{
			get { return _entity.LastLogin; }
		}
        /// <summary>
        /// Gets the LastIpAddress
        /// </summary>
        /// <value>The LastIpAddress.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String LastIpAddress
		{
			get { return _entity.LastIpAddress; }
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

	}
}
