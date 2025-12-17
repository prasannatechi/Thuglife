Imports System.Data
Imports System.Data.OleDb
Imports System.Data.OleDb.OleDbConnection
Imports System.IO
Imports System.Threading
Imports System.Runtime.InteropServices


Module Common_Call
    Public cmd As New OleDbCommand
    Public con As New OleDbConnection
    Public str As String
    Public dr As OleDbDataReader
    Public da As New OleDbDataAdapter
    Public ds As New DataSet
    Public dt As New DataTable
    Public connectionString As String = "Provider=SQLNCLI11;Data Source=THUGLIFE-PC;Integrated Security=SSPI;Initial Catalog=ThugLife"
    Public sel, m_code, cat, l_code As String

    Public dread As OleDbDataReader

    Public th, pi As Integer

    Public user As String
    Public no, paymentno As Double

    'Sub EnterKey(ByVal e As System.Windows.Forms.KeyEventArgs)
    '    If e.KeyCode = Keys.Enter Then
    '        e.SuppressKeyPress = True
    '        ProcessTabKey(True)
    '    End If

    'End Sub

    Sub con_db()
        'con.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\gvp\GVP\Nataraj_Silks\Database\Pioneer.mdb"
        'con.Open()
        con.ConnectionString = "Provider=SQLNCLI11;Data Source=THUGLIFE-PC;Integrated Security=SSPI;Initial Catalog=ThugLife"
        con.Open()
    End Sub

    Sub discon_db()
        con.Close()
    End Sub
    Public Function autono(ByVal no As String, ByVal tbl As String) As Double
        'Dim no As Integer
        Try

            con_db()
            str = ""
            str = "select " & no & " from " & tbl & " order by " & no & " desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                paymentno = Val(no) + 1
            Else
                paymentno = 1
            End If
            discon_db()
            Return paymentno
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Function
    Sub onlynumericdot(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsNumber(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(".") Or e.KeyChar = CChar(ChrW(Keys.Space)) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub
    Sub onlynumeric(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsNumber(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Sub Mobile_number_Format(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsNumber(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Or e.KeyChar = CChar("+") Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Sub Phone_number_Format(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsNumber(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Or e.KeyChar = CChar("-") Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Sub Email_Format(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsLetterOrDigit(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Or e.KeyChar = CChar("_") Or e.KeyChar = CChar(".") Or e.KeyChar = CChar("@") Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub
    Sub AllCharacters(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        e.Handled = False
    End Sub
    Sub NoCharacters(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        e.Handled = True
    End Sub
    Sub onlyAlphabetics(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsLetter(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Sub OnlyAlphanumeric(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsLetterOrDigit(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(ChrW(Keys.Space)) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Sub onlyDecimalNumber(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsNumber(e.KeyChar) = False Then
            If e.KeyChar = CChar(ChrW(Keys.Back)) Or e.KeyChar = CChar(".") Or e.KeyChar = CChar(ChrW(Keys.Space)) Then
                e.Handled = False
            Else
                e.Handled = True
            End If
        End If
    End Sub

    Public Function toMoney(ByVal srcCurr As String) As String
        toMoney = Format(IIf(Trim(srcCurr) = "", 0, CSng(srcCurr)), "#,##0.00")
    End Function

    Public Function toNumber(ByVal srcCurrency As String, Optional ByRef RetZeroIfNegative As Boolean = False) As Double
        Dim retValue As Double
        If srcCurrency = "" Then
            toNumber = 0
        Else
            If InStr(1, srcCurrency, ",") > 0 Then
                retValue = Val(Replace(srcCurrency, ",", "", , , CompareMethod.Text))
            Else
                retValue = Val(srcCurrency)
            End If
            If RetZeroIfNegative = True Then
                If retValue < 1 Then retValue = 0
            End If
            toNumber = retValue
            retValue = 0
        End If
    End Function

    Public Sub ClearTextBox(ByVal root As Control)
        For Each ctrl As Control In root.Controls
            ClearTextBox(ctrl)
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Text = String.Empty
            End If
        Next ctrl
    End Sub

    Public Sub ClearcbxBox(ByVal root As Control)
        For Each ctrl As Control In root.Controls
            ClearcbxBox(ctrl)
            If TypeOf ctrl Is ComboBox Then
                CType(ctrl, ComboBox).Text = "---Select---"
            End If
        Next ctrl
    End Sub

    Public FORM_NAME_DISPLAY As New Form

    Public form_come As New Form

    Public username As String
    Public password As String
    Public com_code As String
    Public com_name As String
    Public depart As String
    Public com_pic As New PictureBox
    Public pic_byte() As Byte
    Public byt() As Byte

    Public department_Code As String

    Public access_rights As String = "Granted"
    Public access_deny As String = "Deny"
    Public auth As String

    Public ccode_master As String
    Public cname_master As String
    Public dpcode_master As String
    Public dpname_master As String
    Public dscode_master As String
    Public dsname_master As String


    Public buttonstatus As Integer
    Public recordcount As Integer
    Public ITEM_DS As New DataSet
    Public ITEM_Da As New OleDbDataAdapter
    Public salesenqiry_DS As New DataSet
    Public Salesenqiry_Da As New OleDbDataAdapter
    Public salesinvoice_DS As New DataSet
    Public Salesinvoice_Da As New OleDbDataAdapter
    Public EnquirytoSupplier_DS As New DataSet
    Public EnquirytoSupplier_Da As New OleDbDataAdapter
    Public salesorder_DS As New DataSet
    Public salesorder_Da As New OleDbDataAdapter
    Public purchaseorder_DS As New DataSet
    Public purchaseorder_DA As New OleDbDataAdapter
    Public Material_DS As New DataSet
    Public Material_DA As New OleDbDataAdapter
    Public DeliveryNote_DS As New DataSet
    Public DeliveryNote_Da As New OleDbDataAdapter
    Public PurchaseQuotation_DS As New DataSet
    Public PurchaseQuotation_Da As New OleDbDataAdapter
    Public country_DS As New DataSet
    Public country_Da As New OleDbDataAdapter
    Public State_Ds As New DataSet
    Public State_Da As New OleDbDataAdapter
    Public City_Ds As New DataSet
    Public City_Da As New OleDbDataAdapter
    Public Carrier_Ds As New DataSet
    Public Carrier_Da As New OleDbDataAdapter
    Public Currency_Ds As New DataSet
    Public Currency_Da As New OleDbDataAdapter
    Public Payment_Ds As New DataSet
    Public Payment_Da As New OleDbDataAdapter
    Public CustomerType_Ds As New DataSet
    Public CustomerType_Da As New OleDbDataAdapter
    Public unit_Ds As New DataSet
    Public unit_Da As New OleDbDataAdapter

    Public ds1 As New DataSet
    Public da1 As New OleDbDataAdapter
    Public ds2 As New DataSet
    Public da2 As New OleDbDataAdapter
    Public ds3 As New DataSet
    Public da3 As New OleDbDataAdapter
    Public ds4 As New DataSet
    Public da4 As New OleDbDataAdapter
    Public ds5 As New DataSet
    Public da5 As New OleDbDataAdapter
    Public comborretrive As Integer
    Public MaximumNumberGenerate As Integer
    Public maximumnumbergenn As String
    '    '----------Data Retrieval Field
    Public field1 As String
    Public field2 As String
    Public field3 As String
    Public field4 As String
    Public field5 As String
    Public field6 As String
    Public field7 As String
    Public field8 As String
    Public field9 As String
    Public field10 As String
    Public field11 As String
    Public field12 As String
    Public field13 As String
    Public field14 As String
    Public field15 As String
    Public field16 As String
    Public field17 As String
    Public field18 As String
    Public field19 As String
    Public field20 As String
    Public field21 As String
    Public field22 As String
    Public field23 As String
    Public field24 As String
    Public field25 As Integer
    Public field26 As Integer
    Public pictureimage As Image
    Public cancelstatus As Boolean
    Public approvestatus As Boolean
    Public connect1 As String
    Dim t As DataTable
    Dim rc As Integer
    Dim r As DataRow
    Public quotype As Integer
    Public itemcost As Integer
    Public updatestatus As Integer

    'Variable module declaration


    'Public con As New SqlConnection
    Public userlogin As String
    Public user_compcode As String
    Public user_compname As String
    Public user_dept As String
    Public ccode As String
    Public bname As String
    Public icode As String
    Public iname As String
    Public iuom As String
    Public pref As String
    Public pno As Integer
    Public MM As Integer = 0
    Public ijk As Integer = 0
    Public sqlDT As New DataTable
    Public CnString As String

    Public icode_val As String
    Public iname_val As String
    Public make_val As String
    Public uom_val As String
    Public qty_val As Integer

    Public cccode As String
    Public ccname As String

    Public vvcode As String
    Public vvname As String


    Public voumain As String
    Public voumainname As String
    Public vousub As String
    Public vousubname As String
    Public voucredit As Double
    Public voudebit As Double

    Public click_status As Integer
    Public maincode As String
    Public mainname As String

    Public subcode As String
    Public subname As String

    Public led_maincode As String
    Public led_mainname As String
    Public led_subcode As String
    Public led_subname As String

    Public costcentrecode As String
    Public costcentredesc As String

    Public rptvouref As String

    ' REPORT
    Public EnquiryPrefix As String
    Public EnquirySufix As Long
    Public rcount As String
    Public enqsuppprefix As String
    Public enqsuppsufix As Integer

    Public vendor_code As String
    Public ven_name As String

    Public customer_code As String
    Public customer_name As String

    '<System.Diagnostics.DebuggerStepThrough()> _
    '   ' <System.Runtime.CompilerServices.Extension()> _
    Public Function DataTable(ByVal sender As BindingSource) As DataTable
        Return DirectCast(sender.DataSource, DataTable)
    End Function

    Sub userlogin_status(ByVal str As String)
        'conn()
        'cmd = New SqlCommand(str, con)
        'dr = cmd.executereader()

        'While dr.read()
        '    approvestatus = dr("user_status")
        'End While
    End Sub

    Public Function ExecuteSQLQuery(ByVal SQLQuery As String) As DataTable
        CnString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\ThugLife.mdb"
        '        
        Try
            Dim sqlCon As New OleDbConnection(CnString)
            Dim sqlDA As New OleDbDataAdapter(SQLQuery, con)
            Dim sqlCB As New OleDbCommandBuilder(sqlDA)
            sqlDT.Reset() ' refresh 
            sqlDA.Fill(sqlDT)
        Catch ex As Exception
            'MsgBox("Error: " & ex.ToString)
            ' If Err.Number = 5 Then
            ' MsgBox("Invalid Database, Configure TCP/IP", MsgBoxStyle.Exclamation, "Sales and Inventory")
            ' Else
            MsgBox("Error : " & ex.Message)
            ' End If
            'MsgBox("Error No. " & Err.Number & " Invalid database or no database found !! Adjust settings first", MsgBoxStyle.Critical, "Sales And Inventory")
            'MsgBox(SQLQuery)
        End Try
        Return sqlDT
    End Function
    Dim xsize As Integer
    'load data in the listview
    Public Sub FillListView(ByVal sqlData As DataTable, ByVal lvList As ListView, ByVal imageID As Integer)
        Dim i As Integer
        Dim j As Integer
        'lvList.Refresh()
        lvList.Clear()
        For i = 0 To sqlData.Columns.Count - 1
            lvList.Columns.Add(sqlData.Columns(i).ColumnName)
        Next i

        For i = 0 To sqlData.Rows.Count - 1
            lvList.Items.Add(sqlData.Rows(i).Item(0), imageID)
            For j = 1 To sqlData.Columns.Count - 1
                If Not IsDBNull(sqlData.Rows(i).Item(j)) Then
                    lvList.Items(i).SubItems.Add(sqlData.Rows(i).Item(j))
                Else
                    lvList.Items(i).SubItems.Add("")
                End If
            Next j
        Next i

        For i = 0 To sqlData.Columns.Count - 1
            xsize = lvList.Width / sqlData.Columns.Count - 8
            'MsgBox(xsize)
            'If xsize > 1440 Then
            lvList.Columns(i).Width = xsize
            'Else
            '   lvList.Columns(i).Width = 2000
            'End If
            'lvList.Columns(i).AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize)
        Next i
    End Sub

    'sales Enquiry
    Sub salesEnquirygridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        Salesenqiry_Da = New OleDbDataAdapter(selqry, con)
        salesenqiry_DS.Clear()
        ds1.Clear()
        ds2.Clear()
        ds3.Clear()
        ds4.Clear()
        ds5.Clear()
        Salesenqiry_Da.Fill(salesenqiry_DS)
        grid_view.DataSource = Nothing
        grid_view.DataSource = salesenqiry_DS.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub

    'Sales Quotation
    Public Function ReturnDataset(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        da1 = New OleDbDataAdapter(sqlquery, con)
        ds1.Clear()
        'ds.Clear()
        da1.Fill(ds1)
        Return ds1.Tables(0)

    End Function
    'Materialreceipt
    'Sales Quotation
    Public Function Material_ReturnDataset(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        Material_DA = New OleDbDataAdapter(sqlquery, con)
        Material_DS.Clear()
        'ds.Clear()
        Material_DA.Fill(Material_DS)
        Return Material_DS.Tables(0)

    End Function

    'Sales Quotation
    Public Function ReturnDataset_SalesOrder(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        salesorder_Da = New OleDbDataAdapter(sqlquery, con)
        salesorder_DS.Clear()
        'ds.Clear()
        salesorder_Da.Fill(salesorder_DS)
        Return salesorder_DS.Tables(0)

    End Function


    Public Function delivery_ReturnDataset(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        da1 = New OleDbDataAdapter(sqlquery, con)
        ds1.Clear()
        'ds.Clear()
        da1.Fill(ds1)
        Return ds1.Tables(0)

    End Function
    'Delivery Note
    Public Function deliverynote_ReturnDataset(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        DeliveryNote_Da = New OleDbDataAdapter(sqlquery, con)
        DeliveryNote_DS.Clear()
        'ds.Clear()
        DeliveryNote_Da.Fill(DeliveryNote_DS)
        Return DeliveryNote_DS.Tables(0)


    End Function
    'Sales Invoice
    Public Function salesinvoice_ReturnDataset(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        Salesinvoice_Da = New OleDbDataAdapter(sqlquery, con)
        salesinvoice_DS.Clear()
        Salesinvoice_Da.Fill(salesinvoice_DS)
        Return salesinvoice_DS.Tables(0)
    End Function
    Sub RetiveSales(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("sales_date")
                field2 = dr("Quotation_prefix")
                field3 = dr("Quotation_sufix")
                field4 = dr("SO_Prefix")
                field5 = dr("SO_Sufix")
                field6 = dr("SO_Description")
                field7 = dr("customer_codenum")
                'field8 = dr("customer_codeName")
                field9 = dr("Quotation_Number")
                field10 = dr("Pay_Terms")
                field11 = dr("Currency")
                field12 = dr("Validity")
                field13 = dr("Remaks")
                field14 = dr("SO_NETVALUE")
                field15 = dr("SO_Discount")
                field16 = dr("SO_Total")
                quotype = Convert.ToInt32(dr("Sales_Status"))
                field17 = Convert.ToInt32(dr("Sales_Approved_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If

        End While
    End Sub

    Sub Vendor_PurchaseOrder(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Purchase_Date")
                field2 = dr("Enq_Prefix")
                field3 = dr("Enq_suffix")
                field4 = dr("Purchase_Prefix")
                field5 = dr("Purchase_suffix")
                field6 = dr("purchase_Desc")
                field7 = dr("purchase_Vendor_code")
                'field8 = dr("customer_codeName")
                field9 = dr("Purchase_Vendor_qty")
                field26 = dr("purchase_validity")
                field11 = dr("Delivery_location")
                field12 = dr("Delivery_Date")
                field13 = dr("Net_Value")
                field14 = dr("Dis_Value")
                field15 = dr("Total_Value")
                field16 = Convert.ToInt32(dr("Purchase_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If

        End While
    End Sub

    Sub Vendor_MaterialReceipt(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Mrn_Date")
                field2 = dr("Purchase_Prefix")
                field3 = dr("Purchase_suffix")
                field4 = dr("Mrn_Prefix")
                field5 = dr("Mrn_suffix")
                field6 = dr("Mrn_desc")
                field7 = dr("vendor_code_num")
                field26 = dr("Mrn_Validity")
                field11 = dr("Mrn_Remarks")
                field13 = dr("Net_Value")
                field14 = dr("Dis_Value")
                field15 = dr("Total_Value")
                field16 = Convert.ToInt32(dr("Mrn_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If

        End While
    End Sub

    Sub Vendor_InvoiceReceipt(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Inv_Date")
                field2 = dr("Mrn_Prefix")
                field3 = dr("Mrn_suffix")
                field4 = dr("INV_Prefix")
                field5 = dr("INV_suffix")
                field6 = dr("INV_desc")
                field7 = dr("vendor_code_num")
                field26 = dr("INV_Validity")
                field11 = dr("INV_Remarks")
                field13 = dr("Net_Value")
                field14 = dr("Dis_Value")
                field15 = dr("Total_Value")
                field16 = Convert.ToInt32(dr("INV_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If

        End While
    End Sub
    Sub Delivery_RetiveData(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""

            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("DO_Date")
                field2 = dr("SO_Prefix")
                field3 = dr("SO_Sufix")
                field4 = dr("DO_Description")
                field5 = dr("customer_code_num")
                field6 = dr("DO_PayTerms")
                'field8 = dr("customer_codeName")
                field7 = dr("DO_validaty")
                field8 = dr("DO_Currency")
                field9 = dr("DO_Remarks")
                field10 = dr("DO_NetValue")
                field11 = dr("DO_Discount")
                field12 = dr("DO_Total")
                cancelstatus = Convert.ToBoolean(dr("do_canstatus"))

            End If

        End While
    End Sub
    Sub SalesInvoice_RetiveData(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        While dr.Read()
            rcount = dr.GetValue(0)


            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Invoice_date")
                field2 = dr("SO_Prefix")
                field3 = dr("SO_Sufix")
                field4 = dr("SI_Description")
                field5 = dr("customer_codenum")
                field6 = dr("Pay_Terms")
                'field8 = dr("customer_codeName")
                field7 = dr("Due_Date")
                field8 = dr("Currency")
                field9 = dr("Remaks")
                field10 = dr("SI_NETVALUE")
                field11 = dr("SI_Discount")
                field12 = dr("SI_Total")
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))

            End If

        End While
    End Sub
    Sub insert_method(ByVal insqry As String)
        con_db()
        cmd = New OleDbCommand(insqry, con)
        cmd.ExecuteNonQuery()
        con.Close()
        'MsgBox("Values are Saved")
    End Sub
    Sub delete_method(ByVal delqry As String)
        con_db()
        cmd = New OleDbCommand(delqry, con)
        cmd.ExecuteNonQuery()
        con.Close()

    End Sub
    'Product Master
    Sub PRodcutgridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        da = New OleDbDataAdapter(selqry, con)
        ds.Clear()
        ds1.Clear()
        ds2.Clear()
        ds3.Clear()
        ds4.Clear()
        ds5.Clear()
        da.Fill(ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub update_method(ByVal updqry As String)
        con_db()
        cmd = New OleDbCommand(updqry, con)
        cmd.ExecuteNonQuery()
        con.Close()
        MsgBox("Values are Updated")
    End Sub
    Sub gridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        ITEM_Da = New OleDbDataAdapter(selqry, con)
        ITEM_DS.Clear()
        ITEM_Da.Fill(ITEM_DS)
        grid_view.DataSource = Nothing
        grid_view.DataSource = ITEM_DS.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub deliverygridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        da3 = New OleDbDataAdapter(selqry, con)
        ds3.Clear()
        da3.Fill(ds3)
        grid_view.DataSource = Nothing
        grid_view.DataSource = ds3.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub vendergridload_method(ByVal selqry As String, ByVal list_ventor As ListBox)
        con_db()
        da4 = New OleDbDataAdapter(selqry, con)
        ds4.Clear()
        da4.Fill(ds4)
        list_ventor.DataSource = Nothing
        list_ventor.DataSource = ds4.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub Enquirytosupplliergridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        purchaseorder_DA = New OleDbDataAdapter(selqry, con)
        purchaseorder_DS.Clear()
        purchaseorder_DA.Fill(purchaseorder_DS)
        grid_view.DataSource = Nothing
        grid_view.DataSource = purchaseorder_DS.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub priceQuotationgridload_method(ByVal selqry1 As String, ByVal grid_view2 As DataGridView)
        con_db()

        da2 = New OleDbDataAdapter(selqry1, con)
        ds1.Clear()
        ds2.Clear()
        da2.Fill(ds2)
        grid_view2.DataSource = Nothing
        grid_view2.DataSource = ds2.Tables(0).DefaultView
        selqry1 = ""
        con.Close()
    End Sub
    Sub Quotationgridload_method(ByVal selqry1 As String, ByVal grid_view1 As DataGridView)
        con_db()
        da1 = New OleDbDataAdapter(selqry1, con)
        ds2.Clear()
        ds2.Clear()
        da1.Fill(ds1)
        grid_view1.DataSource = Nothing
        grid_view1.DataSource = ds1.Tables(0).DefaultView
        selqry1 = ""
        con.Close()

    End Sub
    Sub gridedit(ByVal selqry As String, ByVal dgv_enquiry1 As DataGridView)
        con_db()
        da = New OleDbDataAdapter(selqry, con)
        da.Fill(ds)
        t = ds.Tables(0)
        dgv_enquiry1.DataSource = t
    End Sub

    Sub Recordcount_method(ByVal selqry As String)
        con_db()
        Dim rcount As Long
        rcount = 0
        cmd = New OleDbCommand(selqry, con)
        dr = cmd.ExecuteReader(CommandBehavior.Default)
        If dr.Read() Then
            rcount = dr.GetValue(0)
            recordcount = rcount
        Else
            rcount = 0
            recordcount = rcount
        End If

        con.Close()
    End Sub
    Public Function findmaximumcode(ByVal fieldname As String, ByVal tablename As String) As String
        Dim noofrec As String = ""
        'Dim countnumber As Integer
        Dim numbercount As String

        con_db()
        'str = ""
        'str = "select count(" & fieldname & ") from " & tablename & ""
        'cmd = New SqlCommand(str, cn)
        'noofrec = cmd.ExecuteScalar()
        If noofrec = "" Or noofrec = 0 Then
            findmaximumcode = "1"
        Else
            numbercount = "1"
            str = ""
            str = "select max(" & fieldname & ") from " & tablename & ""
            cmd = New OleDbCommand(str, con)
            findmaximumcode = cmd.ExecuteScalar()
            findmaximumcode = findmaximumcode + 1
            'maximumnumbergenn = format(mid(findmaxcode(), 3, 6) + 1, "ab0000")
        End If
        con.Close()
    End Function


    'Public Function GenerateNewCode(ByVal Query As String) As Integer
    '    Dim Connect As New ADODB.Connection
    '    Dim sn_itemrs As New ADODB.Recordset
    '    RSetRC(sn_itemrs)
    '    dbConnection(Connect, "DBERP", True)
    '    sn_itemrs.Open(Query, Connect, adOpenDynamic, adLockOptimistic)
    '    If IsNull(sn_itemrs.Fields(0)) Then
    '        GenerateNewCode = 1
    '    Else
    '        GenerateNewCode = Val(sn_itemrs.Fields(0)) + 1
    '    End If
    '    Connect.Close()
    'End Function

    'Public Function AutoGenerate(ByVal Query As String) As String
    '    conn()
    '    Dim Auto As New SqlDataReader
    '    Dim sn_itemrs As New ADODB.Recordse
    '    Dim ss As New Sql.
    '    RSetRC(Auto)

    '    Auto.Open(Query, connect, adOpenDynamic, adLockOptimistic)

    '    If Auto.RecordCount < 0 Then
    '        AutoGenerate = "00001"
    '    Else
    '        AutoGenerate = IIf(IsNull(Auto.Fields(0)), "00001", Format(Auto.Fields(0) + 1, "00000"))
    '    End If
    '    Auto.Close()
    '    Auto = Nothing
    '    con.Close()
    'End Function


    Sub CustomerRecored_Retrive(ByVal str As String)
        Dim rcount As Long
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        field15 = ""
        field16 = ""
        field17 = ""
        field18 = ""
        While dr.Read()
            rcount = dr.GetValue(0)

            If rcount = 0 Then
            Else
                field1 = dr("Customer_Code")
                field2 = dr("Customer_Name")
                field3 = dr("Customer_Address_1")
                field4 = dr("Customer_Address_2")
                field5 = dr("Customer_Address_3")
                field6 = dr("Tel_No")
                field7 = dr("Fax_No")
                field8 = dr("Contact_Person")
                field9 = dr("Email_Id")
                field10 = dr("Mobile")
                field11 = dr("Payment_Terms")
                field12 = dr("Currency")
                field13 = dr("License")
                field14 = dr("Bank_Details")
                field15 = dr("Authorized_Person")
                field16 = dr("Customer_Type")
                field17 = dr("Industry_Type")
                field18 = dr("Product_Type")
            End If

        End While
    End Sub

    Sub EnQuiryRecored_Retrive(ByVal str As String)
        Dim rcount As Long
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        field15 = ""
        field16 = ""
        field17 = ""
        field18 = ""
        While dr.Read()
            rcount = dr.GetValue(2)

            If rcount = 0 Then

            Else
                field1 = dr("Current_Dates")
                field2 = dr("Enq_Ref")
                field3 = dr("Enq_Ref_1")
                field4 = dr("Enquiry_Description")
                field5 = dr("Customer_Code")
                field6 = dr("Contact_Person")
                field7 = dr("Payment_Terms")
                field8 = dr("Currency")
                field9 = dr("Customer_Address_1")
                field10 = dr("Customer_Address_2")
                field11 = dr("Customer_Address_3")
                field12 = dr("Tel_No")
                field13 = dr("Fax_No")
                field14 = dr("Remarks")
            End If
        End While
    End Sub
    Sub ProductRecored_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field1 = dr("Product_Type")
            field2 = dr("product_source")
            field3 = dr("Source_Name")
            field4 = dr("Main_Category")
            field5 = dr("Sub_Category_1")
            field6 = dr("Sub_Category_2")
            field7 = dr("Sub_Category_3")
            field8 = dr("Product_Description")
            field9 = dr("Make")
            field10 = dr("UOM")
            field11 = dr("Item_code")
        End While
    End Sub


    Sub Prefix_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field1 = dr("Raibs_Prefix")
        End While
    End Sub

    Sub GET_Itemcode(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field1 = dr("item_code")
        End While
    End Sub

    Sub QuotionPrefix_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()

            field2 = ""
            field3 = ""
            field2 = dr("Quotation_Prefix")
            field3 = dr("Quotation_Sufix")
        End While
    End Sub

    Sub Stock_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        field1 = ""
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field1 = dr("Closing_Stock")
        End While
    End Sub
    Sub Quotation_customercode(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field11 = ""
            field12 = ""
            field1 = dr("customer_code")
            field11 = dr("payment_terms")
            field12 = dr("currency")
        End While
    End Sub

    Sub Quotation_Vendorcode(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = ""
            field1 = dr("enq_venter_code")
        End While
    End Sub

    Sub VendorRecored_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        field15 = ""
        field16 = ""
        field17 = ""
        field18 = ""
        While dr.Read()


            field1 = dr("Vendor_Code")
            field2 = dr("Vendor_Name")
            field3 = dr("Vendor_Address_1")
            field4 = dr("Vendor_Address_2")
            field5 = dr("Vendor_Address_3")
            field6 = dr("Tel_No")
            field7 = dr("Fax_No")
            field8 = dr("Contact_Person")
            field9 = dr("Email_Id")
            field10 = dr("Mobile_No")
            field11 = dr("Payment_Terms")
            field12 = dr("Currecy")
            field13 = dr("License")
            field14 = dr("Bank_Details")
            field15 = dr("Authorized_Person")
            field16 = dr("Customer_Type")
            field17 = dr("Industry_Type")
            field18 = dr("Product_Type")
        End While
    End Sub

    Sub Quotation_Retrive(ByVal str As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Quotation_Date")
                field2 = dr("Enquiry_Prefix")
                field3 = dr("Enquiry_Sufix")
                field4 = dr("Quotation_Desc")
                field5 = dr("Customer_code")
                field6 = dr("Customer_Name")
                field7 = dr("Contact_person")
                field8 = dr("Email_id")
                field9 = dr("Customer_Address_1")
                field10 = dr("CustomerAddress_2")
                field11 = dr("CustomerAddress_3")
                field12 = dr("Tell_no")
                field13 = dr("Fax_no")
                field14 = dr("Quotation_Prefix")
                field15 = dr("Quotation_Sufix")
                field16 = dr("Quotation_type")
                quotype = Convert.ToInt32(dr("Quotation_type"))
                field17 = dr("Qtn_No")
                field18 = dr("Payment_Terms")
                field19 = dr("Currency")
                field20 = dr("Validity")
                field21 = dr("Remarks")
                field22 = dr("Itmcost_type")
                itemcost = Convert.ToInt32(dr("Itmcost_type"))

            End If
        End While
    End Sub

    Sub DeliverySalesorder_Retrive(ByVal str As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("customer_codenum")
                field2 = dr("Validity")
                field3 = dr("so_netvalue")
                field4 = dr("so_discount")
                field5 = dr("so_total")
            End If

        End While
    End Sub
    Sub SalesInvoice_Retrive(ByVal str As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("customer_code_num")
                field2 = dr("do_validaty")
                field3 = dr("do_netvalue")
                field4 = dr("do_discount")
                field5 = dr("do_total")
            End If

        End While
    End Sub
    Sub PurchaseMaterial_Retrive(ByVal str As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Purchase_Date")
                field7 = dr("purchase_Vendor_code")
                field26 = dr("purchase_validity")
                field13 = dr("Net_Value")
                field14 = dr("Dis_Value")
                field15 = dr("Total_Value")
                field16 = Convert.ToInt32(dr("Purchase_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If
        End While
    End Sub
    Sub Data_Search(ByVal grd As DataGridView, ByVal tbl_name As String, ByVal txt As TextBox, ByVal field1 As String, ByVal field2 As String, ByVal field3 As String, ByVal field4 As String, ByVal field5 As String)
        ds.Clear()
        con_db()
        str = "select " & field1 & " as Name," & field2 & " as Address," & field3 & " as Mail," & field4 & " as Mobile from " & tbl_name & " where " & field5 & "='" & txt.Text & "'"
        da = New OleDbDataAdapter(str, con)
        da.Fill(ds)
        grd.DataSource = ds.Tables(0).DefaultView
        con.Close()
    End Sub

    Sub Dropdown_DataFill(ByVal ddlist As Object, ByVal query As String, ByVal fieldname As String, Optional ByVal AddName As String = "1", Optional ByVal DataBaseName As String = "raibs")
        Dim dr As OleDbDataReader
        con_db()
        cmd = New OleDbCommand(query, con)
        dr = cmd.ExecuteReader
        If AddName <> "1" Then
            ddlist.Items.Add(AddName)
        End If
        While dr.Read
            ddlist.Items.Add(IIf(IsDBNull(dr(fieldname)) = True, "", dr(fieldname)))
        End While
        dr.Close()
        con.Close()

    End Sub

    Public Function CodeName(ByVal TableName As String, ByVal CompareField As String, ByVal FindField As String, ByVal CompareWith As Object, ByVal Text As Boolean, ByVal DataBaseName As String)
        con_db()
        If Text = True Then
            str = "select " + Trim(FindField) + " from " + Trim(TableName) + "  where " + Trim(CompareField) + " = '" + Trim(CompareWith) + "'"
            cmd = New OleDbCommand(str, con)
            Return cmd.ExecuteScalar()
            con.Close()
        Else
            str = "select " + Trim(FindField) + " from " + Trim(TableName) + "  where " + Trim(CompareField) + " = " + Trim(CompareWith)
            cmd = New OleDbCommand(str, con)
            Return cmd.ExecuteScalar()
            con.Close()
        End If
    End Function

    Sub UPDate_RetiveData(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        updatestatus = 0
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            If rcount = "" Then

            Else
                updatestatus = 1
            End If
        End While
    End Sub

    Sub vendor_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = 0
            field1 = dr("vendor_code")
        End While
    End Sub
    Sub EnQuirytosupplierRecored_Retrive(ByVal str As String)
        Dim rcount As Long
        con_db()
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field25 = 0
        While dr.Read()
            rcount = dr.GetValue(2)
            If rcount = 0 Then
            Else
                field1 = dr("enq_date")
                field2 = dr("enq_desc")
                field3 = dr("enq_remarks")
                field4 = dr("enq_venter_code")
                field25 = dr("cancel_status")

            End If

        End While
    End Sub
    Sub gridload_methodpurchase(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        da5 = New OleDbDataAdapter(selqry, con)
        ds5.Clear()
        ds1.Clear()
        ds2.Clear()
        da5.Fill(ds5)
        grid_view.DataSource = Nothing
        grid_view.DataSource = ds5.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub quotgridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()

        da5 = New OleDbDataAdapter(selqry, con)
        ds5.Clear()
        ds1.Clear()
        ds2.Clear()
        da5.Fill(ds5)
        grid_view.DataSource = Nothing
        grid_view.DataSource = ds5.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub

    Sub pur_QuotationRetrive(ByVal SqlQuery As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            field14 = ""
            field15 = ""
            field16 = ""
            field17 = ""
            field18 = ""
            field19 = ""
            field20 = ""
            field21 = ""
            field22 = ""
            field23 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Pur_Quotation_Date")
                field2 = dr("Pur_Enq_Prefix")
                field3 = dr("pur_Enq_Suffix")
                field4 = dr("Pur_Quotation_Prefix")
                field5 = dr("pur_Quotation_suffix")
                field6 = dr("pur_Vendor_code")
                field7 = dr("Pur_Quotation_Remarks")
                field16 = Convert.ToInt32(dr("pur_Quotation_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
                approvestatus = Convert.ToBoolean(dr("Pur_Quotation_Approve"))
            End If

        End While
    End Sub


    Sub pur_Quotationgridload_method(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        PurchaseQuotation_Da = New OleDbDataAdapter(selqry, con)
        PurchaseQuotation_DS.Clear()
        PurchaseQuotation_Da.Fill(PurchaseQuotation_DS)
        grid_view.DataSource = Nothing
        grid_view.DataSource = PurchaseQuotation_DS.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub companyMaster_Retrive(ByVal selqry As String)
        Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(selqry, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = ""
            field2 = ""
            field3 = ""
            field4 = ""
            field5 = ""
            field6 = ""
            field7 = ""
            field8 = ""
            field9 = ""
            field10 = ""
            field11 = ""
            field12 = ""
            field13 = ""
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field1 = dr("Company_Code")
                field2 = dr("Company_Name")
                field3 = dr("Address")
                field4 = dr("City")
                field5 = dr("Country")
                field6 = dr("Phone")
                field7 = dr("Fax")
                field8 = dr("Email")
                field9 = dr("Website")
                field10 = dr("State")
                field11 = dr("PostalCode")

                'Using ms As New IO.MemoryStream(CType(dr("Logo"), Byte()))

                '    Dim img As Image = Image.FromStream(ms)
                '    pictureimage = img
                'End Using

                'pictureimage = Image.FromStream(dr("Logo"))

                'pictureimage = dr("Logo")
                'field13 = dr("CreateDate")

            End If
        End While
        dr.Close()
        con.Close()


    End Sub


    Sub gridload_Country(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        country_Da = New OleDbDataAdapter(selqry, con)
        country_DS.Clear()
        country_Da.Fill(country_DS)
        grid_view.DataSource = Nothing
        grid_view.DataSource = country_DS.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_State(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        State_Da = New OleDbDataAdapter(selqry, con)
        State_Ds.Clear()
        State_Da.Fill(State_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = State_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub

    Sub gridload_City(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        City_Da = New OleDbDataAdapter(selqry, con)
        City_Ds.Clear()
        City_Da.Fill(City_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = City_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_Carrier(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        Carrier_Da = New OleDbDataAdapter(selqry, con)
        Carrier_Ds.Clear()
        Carrier_Da.Fill(Carrier_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = Carrier_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_Currency(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        Currency_Da = New OleDbDataAdapter(selqry, con)
        Currency_Ds.Clear()
        Currency_Da.Fill(Currency_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = Currency_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_Payment(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        Payment_Da = New OleDbDataAdapter(selqry, con)
        Payment_Ds.Clear()
        Payment_Da.Fill(Payment_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = Payment_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_CustomerType(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        CustomerType_Da = New OleDbDataAdapter(selqry, con)
        CustomerType_Ds.Clear()
        CustomerType_Da.Fill(CustomerType_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = CustomerType_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub
    Sub gridload_Unit(ByVal selqry As String, ByVal grid_view As DataGridView)
        con_db()
        unit_Da = New OleDbDataAdapter(selqry, con)
        unit_Ds.Clear()
        unit_Da.Fill(unit_Ds)
        grid_view.DataSource = Nothing
        grid_view.DataSource = unit_Ds.Tables(0).DefaultView
        selqry = ""
        con.Close()
    End Sub

    Sub company_logoload(ByVal selqry As String)
        'Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(selqry, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            rcount = dr.GetValue(0)
            field1 = 0
            field2 = ""
            If rcount = "" Then
            Else
                field1 = dr("company_code")
                field2 = dr("Company_name")

                Using ms As New IO.MemoryStream(CType(dr("Logo"), Byte()))

                    Dim img As Image = Image.FromStream(ms)
                    pictureimage = img
                End Using

            End If
        End While
    End Sub

    '------------------------- INVENTORY 
    Sub NonbillableRecored_Retrive(ByVal str As String)
        con_db()
        cmd = New OleDbCommand(str, con)
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        dr = cmd.ExecuteReader()
        While dr.Read()
            field1 = dr("Nbdn_date")
            field2 = dr("nbdn_Supp_code")
            field3 = dr("nbdn_desc")
            field4 = dr("nbdn_remarks")
            approvestatus = Convert.ToBoolean(dr("Ndbn_Status"))
            cancelstatus = Convert.ToBoolean(dr("cancel_status"))
        End While
    End Sub


    Sub PickSlip_Retrive(ByVal SqlQuery As String)
        Dim rcount As String

        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        field1 = ""
        field2 = ""
        field3 = ""
        field4 = ""
        field5 = ""
        field6 = ""
        field7 = ""
        field8 = ""
        field9 = ""
        field10 = ""
        field11 = ""
        field12 = ""
        field13 = ""
        field14 = ""
        field15 = ""
        field16 = ""
        field17 = ""
        field18 = ""
        field19 = ""
        field20 = ""
        field21 = ""
        field22 = ""
        field23 = ""
        quotype = 0
        itemcost = 0
        While dr.Read()
            rcount = dr.GetValue(0)

            If rcount = "" Then

            Else
                field1 = dr("ps_Prefix")
                field2 = dr("ps_suffix")
                field3 = dr("ps_Date")
                field4 = dr("wo_date")
                field5 = dr("ps_Remarks")
                field16 = Convert.ToInt32(dr("Ps_Status"))
                cancelstatus = Convert.ToBoolean(dr("Cancel_Status"))
            End If

        End While
    End Sub

    'Login Page

    Sub LoginPage_CompanyCode(ByVal str As String)
        con_db()
        field25 = 0
        cmd = New OleDbCommand(str, con)
        dr = cmd.ExecuteReader()
        While dr.Read()
            field25 = dr("user_company_id")
        End While
    End Sub


    '--------------------------------ACCOUNTS FUNCTION

    Sub ACCOUNTPAYMENT_RetiveData(ByVal SqlQuery As String)
        'Dim rcount As String
        rcount = ""
        con_db()
        cmd = New OleDbCommand(SqlQuery, con)
        dr = cmd.ExecuteReader()
        field2 = ""
        field3 = ""
        field4 = ""
        While dr.Read()
            rcount = dr.GetValue(0)
            quotype = 0
            itemcost = 0
            If rcount = "" Then
            Else
                field2 = dr("pay_name")
                field3 = dr("pay_terms")
                field4 = dr("pay_remarks")
                approvestatus = Convert.ToBoolean(dr("pay_status"))
                cancelstatus = Convert.ToBoolean(dr("cancel_status"))
            End If

        End While
    End Sub


    Public Function ReturnDataTable(ByVal sqlquery As String) As System.Data.DataTable
        con_db()
        da1 = New OleDbDataAdapter(sqlquery, con)
        ds1.Clear()
        da1.Fill(ds1)
        dt = ds1.Tables(0)
        Return dt

    End Function

End Module