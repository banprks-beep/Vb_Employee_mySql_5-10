<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtId = New TextBox()
        CmboxGender = New ComboBox()
        dgvEmployee = New DataGridView()
        Btnopen = New Button()
        btnReset = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnInsert = New Button()
        btnExit = New Button()
        Label2 = New Label()
        txtFirstname = New TextBox()
        Label3 = New Label()
        txtsurname = New TextBox()
        Label4 = New Label()
        txtAddress = New TextBox()
        Label5 = New Label()
        txtPostcode = New TextBox()
        Label6 = New Label()
        txtSearch = New TextBox()
        Label7 = New Label()
        TxtDOB = New TextBox()
        Label8 = New Label()
        txtEmail = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        txtMobile = New TextBox()
        CType(dgvEmployee, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11F)
        Label1.Location = New Point(6, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(47, 41)
        Label1.TabIndex = 0
        Label1.Text = "ID"
        ' 
        ' txtId
        ' 
        txtId.Font = New Font("Segoe UI", 11F)
        txtId.Location = New Point(149, 47)
        txtId.Name = "txtId"
        txtId.Size = New Size(259, 47)
        txtId.TabIndex = 1
        ' 
        ' CmboxGender
        ' 
        CmboxGender.FormattingEnabled = True
        CmboxGender.Location = New Point(149, 376)
        CmboxGender.Name = "CmboxGender"
        CmboxGender.Size = New Size(259, 40)
        CmboxGender.TabIndex = 6
        ' 
        ' dgvEmployee
        ' 
        dgvEmployee.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEmployee.ColumnHeadersVisible = False
        dgvEmployee.Location = New Point(424, 68)
        dgvEmployee.Name = "dgvEmployee"
        dgvEmployee.RowHeadersWidth = 82
        dgvEmployee.Size = New Size(929, 635)
        dgvEmployee.TabIndex = 17
        ' 
        ' Btnopen
        ' 
        Btnopen.BackColor = SystemColors.AppWorkspace
        Btnopen.Font = New Font("Segoe UI", 10.125F)
        Btnopen.Location = New Point(4, 605)
        Btnopen.Name = "Btnopen"
        Btnopen.Size = New Size(130, 50)
        Btnopen.TabIndex = 10
        Btnopen.Text = "Open"
        Btnopen.UseVisualStyleBackColor = False
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = SystemColors.AppWorkspace
        btnReset.Font = New Font("Segoe UI", 10.125F)
        btnReset.Location = New Point(4, 661)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(130, 50)
        btnReset.TabIndex = 13
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = SystemColors.AppWorkspace
        btnUpdate.Font = New Font("Segoe UI", 10.125F)
        btnUpdate.Location = New Point(276, 602)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(130, 50)
        btnUpdate.TabIndex = 12
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = SystemColors.AppWorkspace
        btnDelete.Font = New Font("Segoe UI", 10.125F)
        btnDelete.Location = New Point(137, 658)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(130, 50)
        btnDelete.TabIndex = 14
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnInsert
        ' 
        btnInsert.BackColor = SystemColors.AppWorkspace
        btnInsert.Font = New Font("Segoe UI", 10.125F)
        btnInsert.Location = New Point(140, 602)
        btnInsert.Name = "btnInsert"
        btnInsert.Size = New Size(130, 50)
        btnInsert.TabIndex = 11
        btnInsert.Text = "Insert"
        btnInsert.UseVisualStyleBackColor = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = SystemColors.AppWorkspace
        btnExit.Font = New Font("Segoe UI", 10.125F)
        btnExit.Location = New Point(272, 657)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(130, 50)
        btnExit.TabIndex = 15
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 11F)
        Label2.Location = New Point(6, 108)
        Label2.Name = "Label2"
        Label2.Size = New Size(147, 41)
        Label2.TabIndex = 0
        Label2.Text = "Firstname"
        ' 
        ' txtFirstname
        ' 
        txtFirstname.Font = New Font("Segoe UI", 11F)
        txtFirstname.Location = New Point(149, 105)
        txtFirstname.Name = "txtFirstname"
        txtFirstname.Size = New Size(259, 47)
        txtFirstname.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11F)
        Label3.Location = New Point(6, 170)
        Label3.Name = "Label3"
        Label3.Size = New Size(135, 41)
        Label3.TabIndex = 0
        Label3.Text = "Surname"
        ' 
        ' txtsurname
        ' 
        txtsurname.Font = New Font("Segoe UI", 11F)
        txtsurname.Location = New Point(149, 167)
        txtsurname.Name = "txtsurname"
        txtsurname.Size = New Size(259, 47)
        txtsurname.TabIndex = 3
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11F)
        Label4.Location = New Point(6, 247)
        Label4.Name = "Label4"
        Label4.Size = New Size(125, 41)
        Label4.TabIndex = 0
        Label4.Text = "Address"
        ' 
        ' txtAddress
        ' 
        txtAddress.Font = New Font("Segoe UI", 11F)
        txtAddress.Location = New Point(149, 227)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(259, 85)
        txtAddress.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11F)
        Label5.Location = New Point(6, 321)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 41)
        Label5.TabIndex = 0
        Label5.Text = "Post Code"
        ' 
        ' txtPostcode
        ' 
        txtPostcode.Font = New Font("Segoe UI", 11F)
        txtPostcode.Location = New Point(149, 318)
        txtPostcode.Name = "txtPostcode"
        txtPostcode.Size = New Size(259, 47)
        txtPostcode.TabIndex = 5
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 11F)
        Label6.Location = New Point(6, 376)
        Label6.Name = "Label6"
        Label6.Size = New Size(116, 41)
        Label6.TabIndex = 0
        Label6.Text = "Gender"
        ' 
        ' txtSearch
        ' 
        txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        txtSearch.Font = New Font("Segoe UI", 11F)
        txtSearch.Location = New Point(1121, 15)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(227, 47)
        txtSearch.TabIndex = 16
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 11F)
        Label7.Location = New Point(6, 432)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 41)
        Label7.TabIndex = 0
        Label7.Text = "DOB"
        ' 
        ' TxtDOB
        ' 
        TxtDOB.Font = New Font("Segoe UI", 11F)
        TxtDOB.Location = New Point(149, 429)
        TxtDOB.Name = "TxtDOB"
        TxtDOB.Size = New Size(259, 47)
        TxtDOB.TabIndex = 7
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 11F)
        Label8.Location = New Point(6, 494)
        Label8.Name = "Label8"
        Label8.Size = New Size(88, 41)
        Label8.TabIndex = 0
        Label8.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI", 11F)
        txtEmail.Location = New Point(149, 488)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(259, 47)
        txtEmail.TabIndex = 8
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 11F)
        Label9.Location = New Point(6, 7)
        Label9.Name = "Label9"
        Label9.Size = New Size(80, 41)
        Label9.TabIndex = 0
        Label9.Text = "Date"
        ' 
        ' Label10
        ' 
        Label10.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 11F)
        Label10.Location = New Point(445, 9)
        Label10.Name = "Label10"
        Label10.Size = New Size(506, 41)
        Label10.TabIndex = 0
        Label10.Text = "Employee Data Management System"
        ' 
        ' Label11
        ' 
        Label11.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 11F)
        Label11.Location = New Point(1000, 15)
        Label11.Name = "Label11"
        Label11.Size = New Size(106, 41)
        Label11.TabIndex = 0
        Label11.Text = "Search"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 11F)
        Label12.Location = New Point(4, 547)
        Label12.Name = "Label12"
        Label12.Size = New Size(111, 41)
        Label12.TabIndex = 0
        Label12.Text = "Mobile"
        ' 
        ' txtMobile
        ' 
        txtMobile.Font = New Font("Segoe UI", 11F)
        txtMobile.Location = New Point(147, 541)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(259, 47)
        txtMobile.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1360, 717)
        Controls.Add(btnExit)
        Controls.Add(btnInsert)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnReset)
        Controls.Add(Btnopen)
        Controls.Add(dgvEmployee)
        Controls.Add(CmboxGender)
        Controls.Add(txtMobile)
        Controls.Add(txtEmail)
        Controls.Add(Label12)
        Controls.Add(txtAddress)
        Controls.Add(Label8)
        Controls.Add(TxtDOB)
        Controls.Add(Label4)
        Controls.Add(Label7)
        Controls.Add(txtsurname)
        Controls.Add(txtSearch)
        Controls.Add(Label3)
        Controls.Add(Label6)
        Controls.Add(txtFirstname)
        Controls.Add(txtPostcode)
        Controls.Add(Label2)
        Controls.Add(Label5)
        Controls.Add(txtId)
        Controls.Add(Label10)
        Controls.Add(Label11)
        Controls.Add(Label9)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvEmployee, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents CmboxGender As ComboBox
    Friend WithEvents dgvEmployee As DataGridView
    Friend WithEvents Btnopen As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnInsert As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtFirstname As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtsurname As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPostcode As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtDOB As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtMobile As TextBox

End Class
