using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Text;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using DTG.Spreadsheet;
using Bytescout.Document;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using JobSite.Entities;

public partial class Controls_Jobs_ImportDocument : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            lblError.Text = "";
    }
    protected void btnPreview_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            if (IsExcelFile())
                DoPreviewExcelFile();
            else if (IsWordFile())
                DoWordImport();
            else if (IsPdfFile())
                DoPdfImport();
        }
        else
            lblError.Text = "Please select Microsoft Excel, Words or Pdf document types only.";        
    }

    protected void btnProcess_Click(object sender, EventArgs e)
    {
        DoExcelImport();
        Response.Redirect("/Recruiter/");
    }

    private bool IsExcelFile()
    {
        if (fuImportingFile.HasFile)
        {
            if (string.Compare(Path.GetExtension(fuImportingFile.FileName), ".xls",true) == 0 ||
                string.Compare(Path.GetExtension(fuImportingFile.FileName), ".xlsx", true) == 0)
                return true;
        }
        return false;
    }

    private bool IsWordFile()
    {
        if (fuImportingFile.HasFile)
        {
            if (string.Compare(Path.GetExtension(fuImportingFile.FileName), ".doc", true) == 0 ||
                string.Compare(Path.GetExtension(fuImportingFile.FileName), ".docx", true) == 0)
                return true;
        }
        return false;
    }

    private bool IsPdfFile()
    {
        if (fuImportingFile.HasFile)
        {
            if (string.Compare(Path.GetExtension(fuImportingFile.FileName), ".pdf", true) == 0)
                return true;
        }
        return false;
    }

    private void DoPreviewExcelFile()
    {
        ExcelWorkbook workbook = null;

        if (string.Compare(Path.GetExtension(fuImportingFile.FileName), ".xls", true) == 0)
            workbook = ExcelWorkbook.ReadXLS(fuImportingFile.FileContent);
        else if (string.Compare(Path.GetExtension(fuImportingFile.FileName), ".xlsx", true) == 0)
            workbook = ExcelWorkbook.ReadXLSX(fuImportingFile.FileContent);

        gvExcelSheet.DataSource = workbook.WriteToDataSet();
        gvExcelSheet.DataBind();
        pnlGrid.Visible = gvExcelSheet.Rows.Count > 0;
        btnProcess.Visible = gvExcelSheet.Rows.Count > 0;
    }

    private void DoExcelImport()
    {
        JobSite.Services.JobService jbService = new JobSite.Services.JobService();
        JobSite.Services.JobCategoryService jbCatService = new JobSite.Services.JobCategoryService();
        TList<JobSite.Entities.JobCategory> CategoryList = jbCatService.GetAll();
        JobSite.Entities.JobCategory jobCat = null;

        int employerNo = 0;
        if (Request.IsAuthenticated)
        {
            JobSite.Services.TbxEmpUserService empUserService = new JobSite.Services.TbxEmpUserService();
            TList<JobSite.Entities.TbxEmpUser> list = empUserService.GetByUserId(JobSite.Services.Membership.GetUserId());
            if (list != null)
            {
                if (list.Count == 1)
                    employerNo = list[0].EmpNo;
            }
        }
        if (employerNo <= 0)
            return;

        DropDownList ddl = null;
        int colEmpName = 0, colTitle = 1, colDetail = 4, colSummary = 2, colTown = 5, colPostcode = 6, colSalary = -1, colJobCategory = 3, colStart = 7, colClose = 8, colExpiry = -1;
        //for (int i = 0; i < gvExcelSheet.HeaderRow.Cells.Count; i++)
        //{
        //    ddl = (DropDownList)gvExcelSheet.HeaderRow.FindControl(string.Format("ddlCells-{0}", i));
        //    if (ddl.SelectedIndex > 0)
        //    {
        //        switch (ddl.SelectedValue)
        //        {
        //            case "JobEmpName":
        //                colEmpName = i;
        //                break;
        //            case "JobTitle":
        //                colTitle = i;
        //                break;
        //            case "JobSummary":
        //                colSummary = i;
        //                break;
        //            case "JobCategory":
        //                colJobCategory = i;
        //                break;
        //            case "JobDetails":
        //                colDetail = i;
        //                break;
        //            case "JobTown":
        //                colTown = i;
        //                break;
        //            case "JobPostCode":
        //                colPostcode = i;
        //                break;
        //            case "JobSalary":
        //                colSalary = i;
        //                break;
        //            case "JobStartDate":
        //                colStart = i;
        //                break;
        //            case "JobCloseDate":
        //                colClose = i;
        //                break;
        //            case "JobExpiryDate":
        //                colExpiry = i;
        //                break;
        //            default:
        //                break;
        //        }
        //    }
        //}

        foreach (GridViewRow gr in gvExcelSheet.Rows)
        {            
            
            JobSite.Entities.Job jb = new JobSite.Entities.Job();
            
            jb.EmpNo = employerNo;
            jb.JobStatus = 1;
            
            jb.JobEmpName = gr.Cells[colEmpName].Text;
            jb.JobTitle = gr.Cells[colTitle].Text;
            jb.JobDetails = gr.Cells[colDetail].Text;
            if (colSummary > -1 && !string.IsNullOrEmpty(gr.Cells[colSummary].Text))
            {
                if (gr.Cells[colSummary].Text.Length > 200)
                    jb.JobSummary = gr.Cells[colSummary].Text.Substring(0,199);
                else
                    jb.JobSummary = gr.Cells[colSummary].Text;
            }
            //else
            //    jb.JobSummary = GetSummary(gr.Cells[colSummary].Text);
            jb.JobTown = gr.Cells[colTown].Text;
            jb.JobPostCode = gr.Cells[colPostcode].Text;
            if (colSalary > -1 && !string.IsNullOrEmpty(gr.Cells[colSalary].Text))              
                jb.JobSalary = gr.Cells[colSalary].Text;
            if (colJobCategory > -1 && !string.IsNullOrEmpty(gr.Cells[colJobCategory].Text))
            {
                jobCat = CategoryList.Find(JobSite.Entities.JobCategoryColumn.JobCategoryName, gr.Cells[colJobCategory].Text, true);
                if (jobCat != null)
                    jb.JobCategory = jobCat.JobCategoryId;
            }
            //if (colStart > -1 && !string.IsNullOrEmpty(gr.Cells[colStart].Text))
            //    jb.JobStartDate = JobSite.Web.Utility.ToDateTime(gr.Cells[colStart].Text);
            //else
                jb.JobStartDate = DateTime.Now;
            //if (colClose > -1 && !string.IsNullOrEmpty(gr.Cells[colClose].Text))
            //    jb.JobCloseDate = JobSite.Web.Utility.ToDateTime(gr.Cells[colClose].Text);
            //else
                jb.JobCloseDate = DateTime.Now.AddDays(60);

            //if (colExpiry > -1 && !string.IsNullOrEmpty(gr.Cells[colExpiry].Text))
            //    jb.JobExpiryDate = JobSite.Web.Utility.ToDateTime(gr.Cells[colExpiry].Text);
            //else
                jb.JobExpiryDate = DateTime.Now.AddDays(60);

            jb.JobSiteId = JobSite.Web.Utility.SiteID;
            jb.CreatedBy = JobSite.Services.Membership.GetUserId();
            jb.CreatedDate = DateTime.Now;
            jbService.Insert(jb);
            
        }
    }

    private void DoWordImport()
    {
        string jobTitle = string.Empty;
        StringBuilder jobDetails = new StringBuilder();

        Document doc = new Document();
        doc.Open(fuImportingFile.FileContent);

        if (doc.ParagraphCount == 1)
        {
            if (doc.GetParagraph(0).Text.Length > 100)
                jobTitle = doc.GetParagraph(0).Text.Substring(0,100);
            else
                jobTitle = doc.GetParagraph(0).Text;
            jobDetails.Append(doc.GetParagraph(0).Text);
        }
        else if (doc.ParagraphCount == 2)
        {
            if (doc.GetParagraph(0).Text.Length > 100)
                jobTitle = doc.GetParagraph(0).Text.Substring(0, 100);
            else
                jobTitle = doc.GetParagraph(0).Text;
            jobDetails.Append(doc.GetParagraph(0).Text);
            jobDetails.Append(doc.GetParagraph(1).Text);
        }
        else if (doc.ParagraphCount > 2)
        {
            if (doc.GetParagraph(0).Text.Length > 100)
                jobTitle = doc.GetParagraph(0).Text.Substring(0, 100);
            else
                jobTitle = doc.GetParagraph(0).Text;
            for (int i = 0; i < doc.ParagraphCount; i++)
            {
                jobDetails.Append(doc.GetParagraph(i).Text);
            }            
        }

        AddJob1.SetupJob(jobTitle, jobDetails.ToString());
        AddJob1.Visible = true;
    }

    private void DoPdfImport()
    {
        string jobTitle = string.Empty;
        StringBuilder jobDetails = new StringBuilder();

        PdfReader pagereader = new PdfReader(fuImportingFile.FileBytes);
        string strText = string.Empty;

        for (int page = 1; page <= pagereader.NumberOfPages; page++)
        {
            ITextExtractionStrategy its = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();
            PdfReader reader = new PdfReader(fuImportingFile.FileContent);
            String s = PdfTextExtractor.GetTextFromPage(reader, page, its);
            s = s.Replace("\n", "<br />");
            s = s.Replace("\r", "");
            s = s.Replace("\t", "&nbsp;&nbsp;&nbsp;&nbsp;");
            s = s.Replace("?", "&bull;");
            
            s = Encoding.UTF8.GetString(ASCIIEncoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(s)));            
            jobDetails.Append(s);
            reader.Close();
        }

        if (jobDetails.Length > 100)
            jobTitle = jobDetails.ToString().Substring(0, 100);
        else
            jobTitle = jobDetails.ToString();
        jobTitle = jobTitle.Replace("<br />", "");        
        jobTitle = jobTitle.Replace("&nbsp;", "");
            
        AddJob1.SetupJob(jobTitle, jobDetails.ToString());
        AddJob1.Visible = true;
    }

    protected void gvExcelSheet_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            DropDownList ddl = null;

            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                ddl = new DropDownList();
                ddl.ID = string.Format("ddlCells-{0}", i);
                ddl.Items.Add(new ListItem("<Ignore column>", "<ignore>"));
                ddl.Items.Add(new ListItem("Employer Name", "JobEmpName"));
                ddl.Items.Add(new ListItem("Job Title", "JobTitle"));
                ddl.Items.Add(new ListItem("Summary", "JobSummary"));
                ddl.Items.Add(new ListItem("Category", "JobCategory"));
                ddl.Items.Add(new ListItem("Details", "JobDetails"));                
                ddl.Items.Add(new ListItem("Town", "JobTown"));
                ddl.Items.Add(new ListItem("Postcode", "JobPostCode"));
                ddl.Items.Add(new ListItem("Salary", "JobSalary"));
                ddl.Items.Add(new ListItem("Start Date", "JobStartDate"));
                ddl.Items.Add(new ListItem("Close Date", "JobCloseDate"));
                ddl.Items.Add(new ListItem("Job Expiry Date", "JobExpiryDate"));
                e.Row.Cells[i].Controls.Add(ddl);
            }
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text.Length > 255)
                    e.Row.Cells[i].Text = e.Row.Cells[i].Text.Substring(0, 255);
            }
        }
    }
}