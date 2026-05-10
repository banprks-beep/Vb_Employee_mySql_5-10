Imports System.Data.SqlClient
Imports System.Xml
Imports MySql.Data.MySqlClient
Imports Mysqlx.Crud
Public Class Form1
    Dim sqlConn As New MySqlConnection
    Dim sqlcmd As New MySqlCommand
    Dim sqlrd As MySqlDataReader
    Dim sqlquery As String
    Dim sqlDt As New DataTable
    Dim DTA As New MySqlDataAdapter
    Dim server As String = ""
    Dim username As String = "root"
    Dim password As String = ""
    Dim database As String = "MyFirstApiDb"
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CmboxGender.Items.Add("Male")
        CmboxGender.Items.Add("Female")
    End Sub

    Private Sub updateTable()
        sqlConn.ConnectionString = "server=" & server & ";" & "user id=" & username & ";" _
                                    & "password=" & password & ";" & "database=" & database
        sqlConn.Open()
        sqlquery = "SELECT * FROM employee"
        sqlcmd = New MySqlCommand(sqlquery, sqlConn)
        sqlrd = sqlcmd.ExecuteReader
        sqlDt.Load(sqlrd)
        sqlrd.Close()
        sqlConn.Close()
        dgvEmployee.DataSource = sqlDt
    End Sub
    Private Sub Btnopen_Click(sender As Object, e As EventArgs) Handles Btnopen.Click
        sqlDt.Clear()
        Try
            updateTable()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        sqlDt.Clear()
        Dim ConnectionString = "server=" & server & ";" & "user id=" & username & ";" _
                                   & "password=" & password & ";" & "database=" & database
        Try
            Using sqlConn As New MySqlConnection(ConnectionString)
                sqlConn.Open()
                sqlquery = "Insert into employee (ID,Firstname,Surname,Address,PostCode,Gender,DOB,Email,Mobile) values(@ID,@Firstname,@Surname,@Address,@PostCode,@Gender,@DOB,@Email,@Mobile)"
                Using sqlcmd As New MySqlCommand(sqlquery, sqlConn)
                    sqlcmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtId.Text))
                    sqlcmd.Parameters.AddWithValue("@Firstname", txtFirstname.Text)
                    sqlcmd.Parameters.AddWithValue("@Surname", txtsurname.Text)
                    sqlcmd.Parameters.AddWithValue("@Address", txtAddress.Text)
                    sqlcmd.Parameters.AddWithValue("@PostCode", txtPostcode.Text)
                    sqlcmd.Parameters.AddWithValue("@Gender", CmboxGender.SelectedItem.ToString())
                    sqlcmd.Parameters.AddWithValue("@DOB", TxtDOB.Text)
                    sqlcmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                    sqlcmd.Parameters.AddWithValue("@Mobile", txtMobile.Text)
                    sqlcmd.ExecuteNonQuery()
                End Using
            End Using
            updateTable()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        sqlDt.Clear()
        Dim ConnectionString = "server=" & server & ";" & "user id=" & username & ";" _
                                   & "password=" & password & ";" & "database=" & database
        Try
            Using sqlConn As New MySqlConnection(ConnectionString)
                sqlConn.Open()
                sqlquery = "Update employee set Firstname=@Firstname,Surname=@Surname,Address=@Address,PostCode=@PostCode,Gender=@Gender,DOB=@DOB,Email=@Email,Mobile=@Mobile where ID=@ID"
                Using sqlcmd As New MySqlCommand(sqlquery, sqlConn)
                    sqlcmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtId.Text))
                    sqlcmd.Parameters.AddWithValue("@Firstname", txtFirstname.Text)
                    sqlcmd.Parameters.AddWithValue("@Surname", txtsurname.Text)
                    sqlcmd.Parameters.AddWithValue("@Address", txtAddress.Text)
                    sqlcmd.Parameters.AddWithValue("@PostCode", txtPostcode.Text)
                    sqlcmd.Parameters.AddWithValue("@Gender", CmboxGender.SelectedItem.ToString())
                    sqlcmd.Parameters.AddWithValue("@DOB", TxtDOB.Text)
                    sqlcmd.Parameters.AddWithValue("@Email", txtEmail.Text)
                    sqlcmd.Parameters.AddWithValue("@Mobile", txtMobile.Text)
                    sqlcmd.ExecuteNonQuery()
                End Using
            End Using
            updateTable()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub dgvEmployee_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployee.CellClick
        Try
            txtId.Text = dgvEmployee.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtFirstname.Text = dgvEmployee.Rows(e.RowIndex).Cells(1).Value.ToString()
            txtsurname.Text = dgvEmployee.Rows(e.RowIndex).Cells(2).Value.ToString()
            txtAddress.Text = dgvEmployee.Rows(e.RowIndex).Cells(3).Value.ToString()
            txtPostcode.Text = dgvEmployee.Rows(e.RowIndex).Cells(4).Value.ToString()
            CmboxGender.SelectedItem = dgvEmployee.Rows(e.RowIndex).Cells(5).Value.ToString()
            TxtDOB.Text = dgvEmployee.Rows(e.RowIndex).Cells(6).Value.ToString()
            txtEmail.Text = dgvEmployee.Rows(e.RowIndex).Cells(7).Value.ToString()
            txtMobile.Text = dgvEmployee.Rows(e.RowIndex).Cells(8).Value.ToString()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Dim txt, cmb As Control
        Try
            For Each txt In Me.Controls
                If TypeOf txt Is TextBox Then
                    txt.Text = String.Empty
                End If
            Next
            For Each cmb In Me.Controls
                If TypeOf cmb Is ComboBox Then
                    cmb.Text = String.Empty
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub txtSearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSearch.KeyPress
        Try
            If e.KeyChar = Convert.ToChar(13) Then
                Dim dv As DataView
                dv = sqlDt.DefaultView
                dv.RowFilter = String.Format("Firstname LIKE '%{0}%' OR Surname LIKE '%{0}%'", txtSearch.Text)
                dgvEmployee.DataSource = dv
            End If

            'sqlDt.Clear()
            'Dim ConnectionString = "server=" & server & ";" & "user id=" & username & ";" _
            '                   & "password=" & password & ";" & "database=" & database
            'Using sqlConn As New MySqlConnection(ConnectionString)
            '    sqlConn.Open()
            '    sqlquery = "SELECT * FROM employee WHERE Firstname LIKE @search OR Surname LIKE @search"
            '    Using sqlcmd As New MySqlCommand(sqlquery, sqlConn)
            '        sqlcmd.Parameters.AddWithValue("@search", "%" & txtSearch.Text & "%")
            '        Using sqlrd As MySqlDataReader = sqlcmd.ExecuteReader()
            '            sqlDt.Load(sqlrd)
            '            dgvEmployee.DataSource = sqlDt
            '        End Using
            '    End Using
            'End Using


        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        sqlDt.Clear()
        Dim ConnectionString = "server=" & server & ";" & "user id=" & username & ";" _
                                   & "password=" & password & ";" & "database=" & database
        Try
            Using sqlConn As New MySqlConnection(ConnectionString)
                sqlConn.Open()
                sqlquery = "Delete from employee where ID=@id"
                Using sqlcmd As New MySqlCommand(sqlquery, sqlConn)
                    sqlcmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtId.Text))
                    sqlcmd.ExecuteNonQuery()
                End Using
            End Using
            updateTable()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
