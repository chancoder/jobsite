<%@ WebHandler Language="VB" Class="PayPal_IPN" %>

Imports System
Imports System.Web
Imports System.Net
Imports System.IO
Imports System.Collections.Generic

Public Class PayPal_IPN : Implements IHttpHandler
    Protected ReadOnly Property PostURL() As String
        Get
            If System.Configuration.ConfigurationManager.AppSettings("PayPalTestMode") = "true" Then
                Return "https://www.sandbox.paypal.com/cgi-bin/webscr"
            Else
                Return "https://www.paypal.com/cgi-bin/webscr"
            End If
        End Get
    End Property

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="context"></param>
    ''' <remarks></remarks>
    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        context.Response.ContentType = "text/plain"
			
        Dim strFormValues As String = Encoding.ASCII.GetString(context.Request.BinaryRead(context.Request.ContentLength))
        Dim strNewValue As String
        Dim strResponse As HttpWebResponse
        Dim req As HttpWebRequest = CType(WebRequest.Create(PostURL), HttpWebRequest)

        req.Method = "POST"
        req.ContentType = "application/x-www-form-urlencoded"
        strNewValue = strFormValues + "&cmd=_notify-validate"
        req.ContentLength = strNewValue.Length

        Dim stOut As StreamWriter = New StreamWriter(req.GetRequestStream(), Encoding.ASCII)
        stOut.Write(strNewValue)
        stOut.Close()

        Try
            strResponse = CType(req.GetResponse(), HttpWebResponse)
        Catch ex As SystemException
            Exit Sub
        End Try

        Dim IPNResponseStream As Stream = strResponse.GetResponseStream
        Dim encode As Encoding = System.Text.Encoding.GetEncoding("utf-8")
        Dim readStream As New StreamReader(IPNResponseStream, encode)
        Dim read(256) As [Char]
        Dim count As Integer = readStream.Read(read, 0, 256)

        While count > 0
            Dim IPNResponse As New [String](read, 0, count)
            count = readStream.Read(read, 0, 256)

            If IPNResponse = "VERIFIED" Then
                Dim ret As Boolean = False

                Select Case context.Request.Form("txn_type")
                    Case Else
                        ret = ProcessPayment(context)
                End Select

                SendIPNEmail(strNewValue, True, ret)
            Else
                SendIPNEmail(strNewValue, False, False)
            End If
        End While

        readStream.Close()
        strResponse.Close()
    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

    Private Function ProcessPayment(ByVal context As HttpContext) As Boolean
        Dim ret As Boolean = False

        Dim paymentStatus As String = context.Request.Form("payment_status")

        Dim invService As New JobSite.Services.InvoiceService
        Dim inv As JobSite.Entities.Invoice = invService.GetByInvoiceId(JobSite.Web.Utility.ToInt32(context.Request.Form("txn_id")))
        If inv Is Nothing AndAlso (paymentStatus = "Refunded" OrElse paymentStatus = "Reversed" OrElse paymentStatus = "Canceled_Reversal") Then
            inv = invService.GetByInvoiceId(JobSite.Web.Utility.ToInt32(context.Request.Form("parent_txn_id")))
        End If

        Dim custom As String = context.Request.Form("custom")
        If Not String.IsNullOrEmpty(custom) AndAlso custom.StartsWith("TMP") Then
           
        ElseIf inv Is Nothing AndAlso Not String.IsNullOrEmpty(custom) Then
            inv = invService.GetByInvoiceId(JobSite.Web.Utility.ToInt32(custom))
        ElseIf inv Is Nothing Then
            Dim i As Integer = 1
            Dim jb As JobSite.Entities.Job
            Dim jbService As New JobSite.Services.JobService
            While Not String.IsNullOrEmpty(context.Request.Form("item_number_" & i))
                Dim jobNo As String = context.Request.Form("item_number_" & i)
                jb = jbService.GetByJobNo(jobNo)
                jb.JobStatus = 4
                jbService.Update(jb)
                If (jb.JobCategory.HasValue) Then
                    If Not HttpContext.Current Is Nothing AndAlso Not HttpContext.Current.Cache Is Nothing Then
                        HttpContext.Current.Cache.Remove(String.Format("JobCategory-{0}-{1}", jb.JobCategory.Value, JobSite.Web.Utility.SiteID))
                    End If                    
                End If
                If inv Is Nothing AndAlso jb.EmpNo > 0 Then
                    inv = New JobSite.Entities.Invoice
                    inv.InvDate = Date.Today
                    inv.InvEmpNo = jb.EmpNo
                    inv.InvStatus = "M"
                    'inv.InvWho = context.Request.Form("first_name") & " " & context.Request.Form("last_name")
                    inv.InvCurrency = context.Request.Form("mc_currency")
                    inv.InvTotal = JobSite.Web.Utility.ToDouble(context.Request.Form("mc_gross"))
                    inv.InvMerchantTxId = context.Request.Form("txn_id")
                    invService.Insert(inv)
                End If
               
            End While
        End If

        If Not inv Is Nothing Then
            
            inv.InvMerchantTxId = context.Request.Form("txn_id")
            inv.InvMerchantTxStatus = context.Request.Form("payment_status")
            inv.InvMerchantGross = JobSite.Web.Utility.ToDouble(context.Request.Form("mc_gross"))
            inv.InvMerchantFee = JobSite.Web.Utility.ToDouble(context.Request.Form("mc_fee"))
            inv.InvMerchantExchangeRate = JobSite.Web.Utility.ToDouble(context.Request.Form("exchange_rate"))
            
            Select Case inv.InvMerchantTxStatus
                Case "Completed", "Canceled_Reversal"
                    inv.InvMerchantStatus = "P"
                Case "Denied", "Expired", "Failed", "Refunded", "Reversed", "Voided"
                    inv.InvMerchantStatus = "C"
                Case "In-Progress", "Pending", "Processed"
                    inv.InvMerchantStatus = "I"
            End Select

            invService.Update(inv)
            
            ret = True
        End If

        Return ret
    End Function

    ''' <summary>
    ''' Sends an email containing all the IPN data
    ''' </summary>
    ''' <param name="ipnData"></param>
    ''' <history>
    ''' [IM] 16/11/2007 Created
    ''' </history>
    Protected Sub SendIPNEmail(ByVal ipnData As String, ByVal valid As Boolean, ByVal updated As Boolean)
        Dim email As New System.Net.Mail.MailMessage("support@getmmjob.com", "account@getmmjob.com")

        If Not valid Then
            email.Subject = "PayPal IPN data **INVALID**"
        ElseIf Not updated Then
            email.Subject = "PayPal IPN data **FAILED UPD**"
        Else
            email.Subject = "PayPal IPN data"
        End If

        email.Body = ipnData
        Dim client As New System.Net.Mail.SmtpClient '("mail.1and1.co.uk", 25)        
        client.Send(email)
    End Sub
    
    'Old Codes
    'Private Function ProcessPayment(ByVal context As HttpContext) As Boolean
    '    Dim ret As Boolean = False

    '    Dim paymentStatus As String = Eteach.Data.DbUtil.ToStr(context.Request.Form("payment_status"))

    '    Dim inv As Eteach.Entity.PayAdmin.Invoice = Eteach.Workflow.PayAdmin.GetInvoice(Eteach.Entity.PayAdmin.Merchants.PayPal, Eteach.Data.DbUtil.ToStr(context.Request.Form("txn_id")))
    '    If inv Is Nothing AndAlso (paymentStatus = "Refunded" OrElse paymentStatus = "Reversed" OrElse paymentStatus = "Canceled_Reversal") Then
    '        inv = Eteach.Workflow.PayAdmin.GetInvoice(Eteach.Entity.PayAdmin.Merchants.PayPal, Eteach.Data.DbUtil.ToStr(context.Request.Form("parent_txn_id")))
    '    End If

    '    Dim custom As String = context.Request.Form("custom")
    '    If Not String.IsNullOrEmpty(custom) AndAlso custom.StartsWith("TMP") Then
    '        Dim tx As Eteach.Entity.PayAdmin.TempMerchantTx = Eteach.Workflow.PayAdmin.GetTempMerchantTx(Eteach.Data.DbUtil.ToInt32(custom.Substring(3)))
    '        If Not tx Is Nothing Then
    '            Dim merchantStatus As String = tx.MerchantStatus

    '            tx.Merchant = Eteach.Entity.PayAdmin.Merchants.PayPal
    '            tx.MerchantTxID = Eteach.Data.DbUtil.ToStr(context.Request.Form("txn_id"))
    '            tx.MerchantTxStatus = Eteach.Data.DbUtil.ToStr(context.Request.Form("payment_status"))
    '            tx.MerchantGross = Eteach.Data.DbUtil.ToDouble(context.Request.Form("mc_gross"))
    '            tx.MerchantFee = Eteach.Data.DbUtil.ToDouble(context.Request.Form("mc_fee"))
    '            'tx.MerchantExchangeRate = Eteach.Data.DbUtil.ToDouble(context.Request.Form("exchange_rate"))
    '            'tx.MerchantSettle = Eteach.Data.DbUtil.ToDouble(context.Request.Form("settle_amount"))
    '            'tx.MerchantCurrency = Eteach.Data.DbUtil.ToStr(context.Request.Form("settle_currency"))

    '            Select Case tx.MerchantTxStatus
    '                Case "Completed", "Canceled_Reversal"
    '                    tx.MerchantStatus = "P"
    '                Case "Denied", "Expired", "Failed", "Refunded", "Reversed", "Voided"
    '                    tx.MerchantStatus = "C"
    '                Case "In-Progress", "Pending", "Processed"
    '                    tx.MerchantStatus = "I"
    '            End Select

    '            Eteach.Workflow.PayAdmin.Update(tx)

    '            If tx.InvID > 0 AndAlso inv Is Nothing Then
    '                inv = Eteach.Workflow.PayAdmin.GetInvoice(tx.InvID)
    '            ElseIf tx.InvID = 0 AndAlso tx.MerchantStatus = "P" AndAlso Not merchantStatus = tx.MerchantStatus Then
    '                Dim allPaid As Boolean = True

    '                Dim tmpEmp As Eteach.Entity.Employer = Eteach.Workflow.Employer.GetTemporaryEmployer(tx.TempRecruiterID)

    '                Dim txList As List(Of Eteach.Entity.PayAdmin.TempMerchantTx) = Eteach.Workflow.PayAdmin.GetTempMerchantTxList(tx.TempRecruiterID)
    '                For Each t As Eteach.Entity.PayAdmin.TempMerchantTx In txList
    '                    If t.Merchant = 0 OrElse Not t.MerchantStatus = "P" Then
    '                        allPaid = False
    '                    End If
    '                Next

    '                If Not tmpEmp Is Nothing AndAlso txList.Count > 0 AndAlso allPaid Then
    '                    Eteach.Workflow.RecruiterManager.CreatePermanentRecruiterFromTemporaryRecruiter(tx.TempRecruiterID)
    '                    Eteach.Workflow.RecruiterManager.DeleteTemporaryRecruiter(tx.TempRecruiterID, False)
    '                End If

    '                'If inv Is Nothing Then
    '                '	tx = Eteach.Workflow.PayAdmin.GetTempMerchantTx(tx.ID)
    '                '	If Not tx Is Nothing AndAlso tx.InvID > 0 Then
    '                'inv = Eteach.Workflow.PayAdmin.GetInvoice(tx.InvID)
    '                'End If
    '                'End If
    '            End If

    '            ret = True
    '        End If
    '    ElseIf inv Is Nothing AndAlso Not String.IsNullOrEmpty(custom) Then
    '        inv = Eteach.Workflow.PayAdmin.GetInvoice(Eteach.Data.DbUtil.ToInt32(custom))
    '    ElseIf inv Is Nothing Then
    '        Dim i As Integer = 1
    '        While Not String.IsNullOrEmpty(context.Request.Form("item_number_" & i))
    '            Dim itmNo As String = context.Request.Form("item_number_" & i)

    '            Dim lic As Eteach.Entity.PayAdmin.License = Nothing
    '            If Not String.IsNullOrEmpty(itmNo) AndAlso itmNo.StartsWith("LIC") Then
    '                lic = Eteach.Workflow.PayAdmin.GetLicense(Eteach.Data.DbUtil.ToInt32(itmNo.Substring(3)))
    '            End If

    '            Dim itm As Eteach.Entity.PayAdmin.Item = Nothing
    '            If Not String.IsNullOrEmpty(itmNo) AndAlso itmNo.StartsWith("ITM") Then
    '                itm = Eteach.Workflow.PayAdmin.GetItem(Eteach.Data.DbUtil.ToInt32(itmNo.Substring(3)))
    '            End If

    '            Dim emp As Eteach.Entity.Employer = Nothing
    '            If Not lic Is Nothing Then
    '                emp = Eteach.Workflow.Employer.GetEmployer(lic.EmpNo)
    '            ElseIf Not itm Is Nothing Then
    '                emp = Eteach.Workflow.Employer.GetEmployer(itm.EmpNo)
    '            End If

    '            If inv Is Nothing AndAlso Not lic Is Nothing AndAlso lic.InvoiceID > 0 Then
    '                inv = Eteach.Workflow.PayAdmin.GetInvoice(lic.InvoiceID)
    '            ElseIf inv Is Nothing AndAlso Not itm Is Nothing AndAlso itm.InvoiceID > 0 Then
    '                inv = Eteach.Workflow.PayAdmin.GetInvoice(itm.InvoiceID)
    '            End If

    '            If inv Is Nothing AndAlso Not emp Is Nothing Then
    '                inv = New Eteach.Entity.PayAdmin.Invoice
    '                inv.InvoiceDate = Date.Today
    '                inv.EmpNo = emp.EmpNo
    '                inv.Status = "M"
    '                inv.Who = context.Request.Form("first_name") & " " & context.Request.Form("last_name")
    '                inv.Currency = context.Request.Form("mc_currency")
    '                inv.AccMgrID = emp.ManagerID
    '                inv.AccMgrSubcodeID = emp.ManagerSubcodeID
    '                inv.Total = Eteach.Data.DbUtil.ToDouble(context.Request.Form("mc_gross"))
    '                inv.ID = Eteach.Workflow.PayAdmin.Create(inv)
    '                Eteach.Workflow.PayAdmin.UpdateTotal(inv)

    '                inv.Merchant = Eteach.Entity.PayAdmin.Merchants.PayPal
    '                inv.MerchantTxID = Eteach.Data.DbUtil.ToStr(context.Request.Form("txn_id"))
    '                Eteach.Workflow.PayAdmin.UpdateMerchant(inv)
    '            End If

    '            If Not inv Is Nothing AndAlso Not lic Is Nothing Then
    '                lic.InvoiceID = inv.ID
    '                Eteach.Workflow.PayAdmin.Update(lic)
    '            ElseIf Not inv Is Nothing AndAlso Not itm Is Nothing Then
    '                itm.InvoiceID = inv.ID
    '                Eteach.Workflow.PayAdmin.Update(itm)
    '            End If
    '        End While
    '    End If

    '    If Not inv Is Nothing Then
    '        'update unconfirmed itms
    '        'Dim itms As List(Of Eteach.Entity.PayAdmin.Item) = Eteach.Workflow.PayAdmin.GetInvoiceItems(inv.ID)
    '        'For Each itm As Eteach.Entity.PayAdmin.Item In itms
    '        '	If Not itm.Confirmed AndAlso Eteach.Workflow.PayAdmin.GetProductType(itm.ProductID) = "PPJ" Then
    '        '		Dim vac As Eteach.Entity.Vacancy = Eteach.Workflow.Vacancy.GetVacancy(itm.RefID, True)
    '        '		If Not vac Is Nothing Then
    '        '			Eteach.Workflow.Vacancy.ConfirmTradeups(vac)
    '        '		End If
    '        '	ElseIf Not itm.Confirmed Then
    '        '		itm.Confirmed = True
    '        '		Eteach.Workflow.PayAdmin.Update(itm)
    '        '	End If
    '        'Next

    '        'update invoice
    '        Dim merchantStatus As String = inv.MerchantStatus

    '        inv.Merchant = Eteach.Entity.PayAdmin.Merchants.PayPal
    '        inv.MerchantTxID = Eteach.Data.DbUtil.ToStr(context.Request.Form("txn_id"))
    '        inv.MerchantTxStatus = Eteach.Data.DbUtil.ToStr(context.Request.Form("payment_status"))
    '        inv.MerchantGross = Eteach.Data.DbUtil.ToDouble(context.Request.Form("mc_gross"))
    '        inv.MerchantFee = Eteach.Data.DbUtil.ToDouble(context.Request.Form("mc_fee"))
    '        'inv.MerchantExchangeRate = Eteach.Data.DbUtil.ToDouble(context.Request.Form("exchange_rate"))
    '        'inv.MerchantSettle = Eteach.Data.DbUtil.ToDouble(context.Request.Form("settle_amount"))
    '        'inv.MerchantCurrency = Eteach.Data.DbUtil.ToStr(context.Request.Form("settle_currency"))

    '        Select Case inv.MerchantTxStatus
    '            Case "Completed", "Canceled_Reversal"
    '                inv.MerchantStatus = "P"
    '            Case "Denied", "Expired", "Failed", "Refunded", "Reversed", "Voided"
    '                inv.MerchantStatus = "C"
    '            Case "In-Progress", "Pending", "Processed"
    '                inv.MerchantStatus = "I"
    '        End Select

    '        Eteach.Workflow.PayAdmin.UpdateMerchant(inv)

    '        If inv.MerchantStatus = "P" AndAlso Not merchantStatus = inv.MerchantStatus Then
    '            Eteach.Workflow.PayAdmin.Send(inv)
    '        End If

    '        ret = True
    '    End If

    '    Return ret
    'End Function
    
End Class