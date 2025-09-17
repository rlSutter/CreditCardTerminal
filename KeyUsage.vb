Imports System.Data.SqlClient

Public Class KeyUsage

    Dim keyId As Int32
    Public Property debug As Boolean

    ' Database declarations
    Dim ConnS As String
    Dim con As SqlConnection
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader
    Dim SqlS As String
    Dim returnv As Integer
    Dim errmsg As String


    Private Sub KeyUsage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub SetData(keyId)

        ' Get connection string
        Try
            ConnS = System.Configuration.ConfigurationManager.ConnectionStrings("hcidb").ConnectionString
        Catch ex As Exception
        End Try
        If ConnS = "" Then ConnS = "server=HCIDBSQL\HCIDB;uid=sa;pwd=k3v5c2!k3v5c2;database=reports;Min Pool Size=3;Max Pool Size=3"

        ' Open key list
        SqlS = "SELECT [ACCESS], CREATED_BY, MACHINE, ACTION FROM reports.[dbo].[KEY_USAGE] WHERE [KEY_ID]=" & keyId.ToString & " ORDER BY [ACCESS] DESC"
        Dim connection As New SqlConnection(ConnS)
        Dim dataadapter As New SqlDataAdapter(SqlS, connection)
        Dim ds As New DataSet()
        connection.Open()
        dataadapter.Fill(ds, "KEY_USAGE")
        connection.Close()
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "KEY_USAGE"

    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub
End Class