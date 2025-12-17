Imports System.Data
Imports System.Data.OleDb

Public Class Home

    Dim st As String
    Dim cmd As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet

    Private Sub Home_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Try
        '    DataGridView1.Visible = True
        '    Timer1.Start()
        '    con_db()
        '    st = ""
        '    st = "select Barcode,Brand_Name as Brand,Product_Name as Product,Size,Quantity from Stock_Master_Table where Quantity<=5"
        '    da = New OleDbDataAdapter(st, con)
        '    ds.Clear()
        '    da.Fill(ds)
        '    DataGridView1.DataSource = ds.Tables(0).DefaultView
        '    discon_db()
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'ToolStripStatusLabel1.Text = Date.Now
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If MessageBox.Show("Do you want to Close this Logout? Press 'Yes' to Logout or 'No' to continue.", "Closing...", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Me.Hide()
            '            Login_Page.Show()
        End If
    End Sub

    Private Sub ExitApplicationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitApplicationToolStripMenuItem.Click
        If MessageBox.Show("Do you want to Exit Application? Click 'Yes' to Exit or 'No' to continue.", "Closing...", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub Categorymenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Categorymenu.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim sih As New Product_Master
        sih.StartPosition = FormStartPosition.CenterScreen
        sih.MdiParent = Me
        sih.Show()
    End Sub

    Private Sub Home_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        RepaintForm(Me)
    End Sub
    Private Sub RateMasterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RateMasterToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim rmt As New Rate_Master()
        rmt.StartPosition = FormStartPosition.CenterScreen
        rmt.MdiParent = Me
        rmt.Show()
    End Sub

    Private Sub StockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim smt As New Stock_Master()
        smt.StartPosition = FormStartPosition.CenterScreen
        smt.MdiParent = Me
        smt.Show()
    End Sub

    Private Sub CustomerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim cmt As New Customer_Master()
        cmt.StartPosition = FormStartPosition.CenterScreen
        cmt.MdiParent = Me
        cmt.Show()
    End Sub

    Private Sub VendorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VendorToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim vmt As New Vendor_Master()
        vmt.StartPosition = FormStartPosition.CenterScreen
        vmt.MdiParent = Me
        vmt.Show()
    End Sub

    Private Sub CustomerlistToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerlistToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim inv As New Invoice()
        inv.StartPosition = FormStartPosition.CenterScreen
        inv.MdiParent = Me
        inv.Show()
    End Sub

    Private Sub BillToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim bil As New Bill()
        bil.StartPosition = FormStartPosition.CenterScreen
        bil.MdiParent = Me
        bil.Show()
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim srt As New Sales_Return()
        srt.StartPosition = FormStartPosition.CenterScreen
        srt.MdiParent = Me
        srt.Show()
    End Sub

    Private Sub DailyReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DailyReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim sar As New Sales_Rep()
        sar.StartPosition = FormStartPosition.CenterScreen
        sar.MdiParent = Me
        sar.Show()
    End Sub

    Private Sub StockToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockToolStripMenuItem2.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim vrt As New Vendor_Report_Form()
        vrt.StartPosition = FormStartPosition.CenterScreen
        vrt.MdiParent = Me
        vrt.Show()
    End Sub

    Private Sub CustomerReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim cst As New CustomerReport_Form()
        cst.StartPosition = FormStartPosition.CenterScreen
        cst.MdiParent = Me
        cst.Show()
    End Sub

    Private Sub InvoiceReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvoiceReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim inv As New Purchase_Report_Form()
        inv.StartPosition = FormStartPosition.CenterScreen
        inv.MdiParent = Me
        inv.Show()
    End Sub

    Private Sub StockReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim stk As New Stock_Report_Form()
        stk.StartPosition = FormStartPosition.CenterScreen
        stk.MdiParent = Me
        stk.Show()
    End Sub

    Private Sub ProductReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim pdt As New Product_Report_Form()
        pdt.StartPosition = FormStartPosition.CenterScreen
        pdt.MdiParent = Me
        pdt.Show()
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim prt As New Purchase_Return()
        prt.StartPosition = FormStartPosition.CenterScreen
        prt.MdiParent = Me
        prt.Show()
    End Sub

    Private Sub SalesReturnReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReturnReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim srp As New Sales_Return_Report_Form
        srp.StartPosition = FormStartPosition.CenterScreen
        srp.MdiParent = Me
        srp.Show()
    End Sub

    Private Sub PurchaseReturnReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseReturnReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim prp As New Purchase_Return_Report_Form
        prp.StartPosition = FormStartPosition.CenterScreen
        prp.MdiParent = Me
        prp.Show()
    End Sub

    Private Sub BillReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillReportToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim brp As New Copy_Bill
        brp.StartPosition = FormStartPosition.CenterScreen
        brp.MdiParent = Me
        brp.Show()
    End Sub

    Private Sub SalesReportWithStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReportWithStockToolStripMenuItem.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim brp As New Sales_Report_list
        brp.StartPosition = FormStartPosition.CenterScreen
        brp.MdiParent = Me
        brp.Show()

    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        Label1.Visible = False
        DataGridView1.Visible = False
        Dim brp As New Sales_Report_Particulars

        brp.StartPosition = FormStartPosition.CenterScreen
        brp.MdiParent = Me
        brp.Show()

    End Sub

    Private Sub PasswordManagerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordManagerToolStripMenuItem.Click
        password_Manager.Show()
    End Sub
End Class