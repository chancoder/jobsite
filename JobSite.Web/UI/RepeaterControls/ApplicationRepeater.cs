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
    /// A designer class for a strongly typed repeater <c>ApplicationRepeater</c>
    /// </summary>
	public class ApplicationRepeaterDesigner : System.Web.UI.Design.ControlDesigner
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:ApplicationRepeaterDesigner"/> class.
        /// </summary>
		public ApplicationRepeaterDesigner()
		{
		}

        /// <summary>
        /// Initializes the control designer and loads the specified component.
        /// </summary>
        /// <param name="component">The control being designed.</param>
		public override void Initialize(IComponent component)
		{
			if (!(component is ApplicationRepeater))
			{ 
				throw new ArgumentException("Component is not a ApplicationRepeater."); 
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
			ApplicationRepeater z = (ApplicationRepeater)Component;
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
    /// A strongly typed repeater control for the <c cref="ApplicationRepeater"></c> Type.
    /// </summary>
	[Designer(typeof(ApplicationRepeaterDesigner))]
	[ParseChildren(true)]
	[ToolboxData("<{0}:ApplicationRepeater runat=\"server\"></{0}:ApplicationRepeater>")]
	public class ApplicationRepeater : CompositeDataBoundControl, System.Web.UI.INamingContainer
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:ApplicationRepeater"/> class.
        /// </summary>
		public ApplicationRepeater()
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
		[TemplateContainer(typeof(ApplicationItem))]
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
		[TemplateContainer(typeof(ApplicationItem))]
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
        [TemplateContainer(typeof(ApplicationItem))]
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
		[TemplateContainer(typeof(ApplicationItem))]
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
		[TemplateContainer(typeof(ApplicationItem))]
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
						JobSite.Entities.Application entity = o as JobSite.Entities.Application;
						ApplicationItem container = new ApplicationItem(entity);
	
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
	public class ApplicationItem : System.Web.UI.Control, System.Web.UI.INamingContainer
	{
		private JobSite.Entities.Application _entity;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:ApplicationItem"/> class.
        /// </summary>
		public ApplicationItem()
			: base()
		{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:ApplicationItem"/> class.
        /// </summary>
		public ApplicationItem(JobSite.Entities.Application entity)
			: base()
		{
			_entity = entity;
		}
		
        /// <summary>
        /// Gets the ApplicationId
        /// </summary>
        /// <value>The ApplicationId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 ApplicationId
		{
			get { return _entity.ApplicationId; }
		}
        /// <summary>
        /// Gets the ApplicationUserId
        /// </summary>
        /// <value>The ApplicationUserId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 ApplicationUserId
		{
			get { return _entity.ApplicationUserId; }
		}
        /// <summary>
        /// Gets the ApplicationEmpNo
        /// </summary>
        /// <value>The ApplicationEmpNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 ApplicationEmpNo
		{
			get { return _entity.ApplicationEmpNo; }
		}
        /// <summary>
        /// Gets the ApplicationJobNo
        /// </summary>
        /// <value>The ApplicationJobNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 ApplicationJobNo
		{
			get { return _entity.ApplicationJobNo; }
		}
        /// <summary>
        /// Gets the ApplicationDate
        /// </summary>
        /// <value>The ApplicationDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime ApplicationDate
		{
			get { return _entity.ApplicationDate; }
		}
        /// <summary>
        /// Gets the ApplicationStatus
        /// </summary>
        /// <value>The ApplicationStatus.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 ApplicationStatus
		{
			get { return _entity.ApplicationStatus; }
		}
        /// <summary>
        /// Gets the IsCompleted
        /// </summary>
        /// <value>The IsCompleted.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Boolean IsCompleted
		{
			get { return _entity.IsCompleted; }
		}
        /// <summary>
        /// Gets the ApplicatonType
        /// </summary>
        /// <value>The ApplicatonType.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? ApplicatonType
		{
			get { return _entity.ApplicatonType; }
		}

        /// <summary>
        /// Gets a <see cref="T:JobSite.Entities.Application"></see> object
        /// </summary>
        /// <value></value>
        [System.ComponentModel.Bindable(true)]
        public JobSite.Entities.Application Entity
        {
            get { return _entity; }
        }
	}
}
