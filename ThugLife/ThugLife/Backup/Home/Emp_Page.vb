Public Class Emp_Page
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
               Dim sih As New Product_Master
        sih.StartPosition = FormStartPosition.CenterScreen
        sih.Show()
    End Sub
    Private Sub RateMasterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim rmt As New Rate_Master()
        rmt.StartPosition = FormStartPosition.CenterScreen
        rmt.Show()
    End Sub

    Private Sub StockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockToolStripMenuItem.Click
        Dim smt As New Stock_Master()
        smt.StartPosition = FormStartPosition.CenterScreen
        smt.Show()
    End Sub

    Private Sub CustomerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerToolStripMenuItem.Click
        Dim cmt As New Customer_Master()
        cmt.StartPosition = FormStartPosition.CenterScreen
        cmt.Show()
    End Sub

    Private Sub VendorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VendorToolStripMenuItem.Click
        Dim vmt As New Vendor_Master()
        vmt.StartPosition = FormStartPosition.CenterScreen
        vmt.Show()
    End Sub

    Private Sub CustomerlistToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerlistToolStripMenuItem.Click
        Dim inv As New Invoice()
        inv.StartPosition = FormStartPosition.CenterScreen
        inv.Show()
    End Sub

    Private Sub BillToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillToolStripMenuItem.Click
        Dim bil As New Bill()
        bil.StartPosition = FormStartPosition.CenterScreen
        bil.Show()
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Dim srt As New Sales_Return()
        srt.StartPosition = FormStartPosition.CenterScreen
        srt.Show()
    End Sub

    Private Sub DailyReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DailyReportToolStripMenuItem.Click
        Dim sar As New Sales_Rep()
        sar.StartPosition = FormStartPosition.CenterScreen
        sar.Show()
    End Sub

    Private Sub StockToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockToolStripMenuItem2.Click
        Dim vrt As New Vendor_Report_Form()
        vrt.StartPosition = FormStartPosition.CenterScreen
        vrt.Show()
    End Sub

    Private Sub CustomerReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerReportToolStripMenuItem.Click
        Dim cst As New CustomerReport_Form()
        cst.StartPosition = FormStartPosition.CenterScreen
        cst.Show()
    End Sub

    Private Sub InvoiceReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvoiceReportToolStripMenuItem.Click
        Dim inv As New Purchase_Report_Form()
        inv.StartPosition = FormStartPosition.CenterScreen
        inv.Show()
    End Sub

    Private Sub StockReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockReportToolStripMenuItem.Click
        Dim stk As New Stock_Report_Form()
        stk.StartPosition = FormStartPosition.CenterScreen
        stk.Show()
    End Sub

    Private Sub ProductReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductReportToolStripMenuItem.Click
        Dim pdt As New Product_Report_Form()
        pdt.StartPosition = FormStartPosition.CenterScreen
        pdt.Show()
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        Dim prt As New Purchase_Return()
        prt.StartPosition = FormStartPosition.CenterScreen
        prt.Show()
    End Sub

    Private Sub SalesReturnReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReturnReportToolStripMenuItem.Click
        Dim srp As New Sales_Return_Report_Form
        srp.StartPosition = FormStartPosition.CenterScreen
        srp.Show()
    End Sub

    Private Sub PurchaseReturnReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseReturnReportToolStripMenuItem.Click
        Dim prp As New Purchase_Return_Report_Form
        prp.StartPosition = FormStartPosition.CenterScreen
        prp.Show()
    End Sub

    Private Sub BillReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillReportToolStripMenuItem.Click
        Dim brp As New Copy_Bill
        brp.StartPosition = FormStartPosition.CenterScreen
        brp.Show()
    End Sub

    Private Sub SalesReportWithStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesReportWithStockToolStripMenuItem.Click
        Dim brp As New Sales_Report_list
        brp.StartPosition = FormStartPosition.CenterScreen
        brp.Show()

    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        Dim brp As New Sales_Report_Particulars

        brp.StartPosition = FormStartPosition.CenterScreen
        brp.Show()

    End Sub

    Private Sub PasswordManagerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        password_Manager.Show()
    End Sub


End Class