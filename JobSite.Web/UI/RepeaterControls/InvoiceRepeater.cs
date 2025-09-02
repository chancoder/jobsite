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
    /// A designer class for a strongly typed repeater <c>InvoiceRepeater</c>
    /// </summary>
	public class InvoiceRepeaterDesigner : System.Web.UI.Design.ControlDesigner
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:InvoiceRepeaterDesigner"/> class.
        /// </summary>
		public InvoiceRepeaterDesigner()
		{
		}

        /// <summary>
        /// Initializes the control designer and loads the specified component.
        /// </summary>
        /// <param name="component">The control being designed.</param>
		public override void Initialize(IComponent component)
		{
			if (!(component is InvoiceRepeater))
			{ 
				throw new ArgumentException("Component is not a InvoiceRepeater."); 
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
			InvoiceRepeater z = (InvoiceRepeater)Component;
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
    /// A strongly typed repeater control for the <c cref="InvoiceRepeater"></c> Type.
    /// </summary>
	[Designer(typeof(InvoiceRepeaterDesigner))]
	[ParseChildren(true)]
	[ToolboxData("<{0}:InvoiceRepeater runat=\"server\"></{0}:InvoiceRepeater>")]
	public class InvoiceRepeater : CompositeDataBoundControl, System.Web.UI.INamingContainer
	{
	    /// <summary>
        /// Initializes a new instance of the <see cref="T:InvoiceRepeater"/> class.
        /// </summary>
		public InvoiceRepeater()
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
		[TemplateContainer(typeof(InvoiceItem))]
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
		[TemplateContainer(typeof(InvoiceItem))]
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
        [TemplateContainer(typeof(InvoiceItem))]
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
		[TemplateContainer(typeof(InvoiceItem))]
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
		[TemplateContainer(typeof(InvoiceItem))]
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
						JobSite.Entities.Invoice entity = o as JobSite.Entities.Invoice;
						InvoiceItem container = new InvoiceItem(entity);
	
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
	public class InvoiceItem : System.Web.UI.Control, System.Web.UI.INamingContainer
	{
		private JobSite.Entities.Invoice _entity;

        /// <summary>
        /// Initializes a new instance of the <see cref="T:InvoiceItem"/> class.
        /// </summary>
		public InvoiceItem()
			: base()
		{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:InvoiceItem"/> class.
        /// </summary>
		public InvoiceItem(JobSite.Entities.Invoice entity)
			: base()
		{
			_entity = entity;
		}
		
        /// <summary>
        /// Gets the InvoiceId
        /// </summary>
        /// <value>The InvoiceId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 InvoiceId
		{
			get { return _entity.InvoiceId; }
		}
        /// <summary>
        /// Gets the InvType
        /// </summary>
        /// <value>The InvType.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 InvType
		{
			get { return _entity.InvType; }
		}
        /// <summary>
        /// Gets the InvDate
        /// </summary>
        /// <value>The InvDate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.DateTime InvDate
		{
			get { return _entity.InvDate; }
		}
        /// <summary>
        /// Gets the InvEmpNo
        /// </summary>
        /// <value>The InvEmpNo.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32? InvEmpNo
		{
			get { return _entity.InvEmpNo; }
		}
        /// <summary>
        /// Gets the InvStatus
        /// </summary>
        /// <value>The InvStatus.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Int32 InvStatus
		{
			get { return _entity.InvStatus; }
		}
        /// <summary>
        /// Gets the InvTotal
        /// </summary>
        /// <value>The InvTotal.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? InvTotal
		{
			get { return _entity.InvTotal; }
		}
        /// <summary>
        /// Gets the InvCurrency
        /// </summary>
        /// <value>The InvCurrency.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String InvCurrency
		{
			get { return _entity.InvCurrency; }
		}
        /// <summary>
        /// Gets the InvMerchantTxId
        /// </summary>
        /// <value>The InvMerchantTxId.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String InvMerchantTxId
		{
			get { return _entity.InvMerchantTxId; }
		}
        /// <summary>
        /// Gets the InvMerchantTxStatus
        /// </summary>
        /// <value>The InvMerchantTxStatus.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String InvMerchantTxStatus
		{
			get { return _entity.InvMerchantTxStatus; }
		}
        /// <summary>
        /// Gets the InvMerchantStatus
        /// </summary>
        /// <value>The InvMerchantStatus.</value>
		[System.ComponentModel.Bindable(true)]
		public System.String InvMerchantStatus
		{
			get { return _entity.InvMerchantStatus; }
		}
        /// <summary>
        /// Gets the InvMerchantGross
        /// </summary>
        /// <value>The InvMerchantGross.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? InvMerchantGross
		{
			get { return _entity.InvMerchantGross; }
		}
        /// <summary>
        /// Gets the InvMerchantFee
        /// </summary>
        /// <value>The InvMerchantFee.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? InvMerchantFee
		{
			get { return _entity.InvMerchantFee; }
		}
        /// <summary>
        /// Gets the InvMerchantExchangeRate
        /// </summary>
        /// <value>The InvMerchantExchangeRate.</value>
		[System.ComponentModel.Bindable(true)]
		public System.Double? InvMerchantExchangeRate
		{
			get { return _entity.InvMerchantExchangeRate; }
		}

        /// <summary>
        /// Gets a <see cref="T:JobSite.Entities.Invoice"></see> object
        /// </summary>
        /// <value></value>
        [System.ComponentModel.Bindable(true)]
        public JobSite.Entities.Invoice Entity
        {
            get { return _entity; }
        }
	}
}
