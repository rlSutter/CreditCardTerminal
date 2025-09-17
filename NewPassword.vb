Imports System.Net
Imports System.Configuration
Imports System.IO
Imports System.Web
Imports System.Xml
Imports System.Data.SqlClient
Public Class NewPassword

    Public Property debug As Boolean
    Public Property key_id As Int32

    ' Database declarations
    Dim ConnS As String
    Dim con As SqlConnection
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader
    Dim SqlS As String
    Dim returnv As Integer
    Dim errmsg As String

    ' Logging
    Dim fs As FileStream
    Dim logfile As String
    Dim UserName As String = Environment.UserName.ToUpper
    Dim MachineName As String = Environment.MachineName.ToUpper

    Private Sub NewPassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' GET DATABASE CONFIGURATON
        Try
            ConnS = System.Configuration.ConfigurationManager.ConnectionStrings("hcidb").ConnectionString
        Catch ex As Exception
        End Try
        If ConnS = "" Then ConnS = "server=HCIDBSQL\HCIDB;uid=sa;pwd=k3v5c2!k3v5c2;database=reports;Min Pool Size=3;Max Pool Size=3"

        ' OPEN LOG
        logfile = "C:\Logs\CCT.log"
        If File.Exists(logfile) Then
            fs = New FileStream(logfile, FileMode.Create, FileAccess.Write, FileShare.Write)
        Else
            fs = New FileStream(logfile, FileMode.CreateNew, FileAccess.Write, FileShare.Write)
        End If

        'MsgBox(Str(key_id))
    End Sub


    Private Sub btn_Cancel_Click(sender As Object, e As EventArgs) Handles btn_Cancel.Click
        Me.Close()
    End Sub

    Private Sub NewPassword_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        ' CLOSE LOG
        Try
            fs.Flush()
            fs.Close()
            fs.Dispose()
            fs = Nothing
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btn_Save_Click(sender As Object, e As EventArgs) Handles btn_Save.Click

        Dim p_inkey, p_inpassword, p_reinpassword, p_oldpassword, results As String
        Dim iresults As Integer

        ' Get form values
        p_inpassword = Password.Text
        p_reinpassword = RePassword.Text

        ' Validate fields
        If Not ValidatePassword(p_inpassword) Then
            MsgBox("Password not sufficiently complex - please change")
            Return
        End If

        If p_inpassword <> p_reinpassword Then
            MsgBox("Passwords do not match - please change")
            Return
        End If

        ' Get key for specified id
        iresults = EncryptionHandlers.EncryptionHandlers.GetKeyRecord(key_id, p_inkey, p_oldpassword, debug, ConnS)
        If iresults = 0 Then
            If debug Then Log_Message("The key was not found")
            MsgBox("The key was not found")
            Return
        End If

        ' Save record
        System.Windows.Forms.Cursor.Current = Cursors.WaitCursor
        results = EncryptionHandlers.EncryptionHandlers.UpdateKeyRecord(key_id, p_inkey, p_inpassword, debug, ConnS)
        Log_Message("UpdateKeyRecord results for " & key_id.ToString & ": " & results)
        If key_id = 0 Then
            If debug Then Log_Message("Problem with saving key")
            MsgBox("Problem with saving key - try again")
            Return
        End If

        ' Log action
        Open_DB()
        SqlS = "INSERT INTO reports.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
               "VALUES (" & Str(key_id) & ",GETDATE(),'" & UserName & "','" & MachineName & "','Password updated')"
        If debug Then Log_Message("LOG KEY_USAGE: " & SqlS)
        Try
            cmd.CommandText = SqlS
            returnv = cmd.ExecuteNonQuery()
            If returnv = 0 Then
                errmsg = "Problem with storing key usage"
                Log_Message(errmsg)
            End If
        Catch ex As Exception
            errmsg = "Problem with storing key usage: " & ex.Message
            Log_Message(errmsg)
        End Try
        Close_DB()
        System.Windows.Forms.Cursor.Current = Cursors.Default

        ' Close form and refresh parent
        Me.Close()
    End Sub

    ' ============================================
    ' VALIDATE PASSWORD
    Function ValidatePassword(ByVal pwd As String,
        Optional ByVal minLength As Integer = 8,
        Optional ByVal numUpper As Integer = 2,
        Optional ByVal numLower As Integer = 2,
        Optional ByVal numNumbers As Integer = 2,
        Optional ByVal numSpecial As Integer = 2) As Boolean

        ' Replace [A-Z] with \p{Lu}, to allow for Unicode uppercase letters.
        Dim upper As New System.Text.RegularExpressions.Regex("[A-Z]")
        Dim lower As New System.Text.RegularExpressions.Regex("[a-z]")
        Dim number As New System.Text.RegularExpressions.Regex("[0-9]")
        ' Special is "none of the above".
        Dim special As New System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]")

        ' Check the length.
        If Len(pwd) < minLength Then Return False
        ' Check for minimum number of occurrences.
        If upper.Matches(pwd).Count < numUpper Then Return False
        If lower.Matches(pwd).Count < numLower Then Return False
        If number.Matches(pwd).Count < numNumbers Then Return False
        If special.Matches(pwd).Count < numSpecial Then Return False

        ' Passed all checks.
        Return True
    End Function

    ' ============================================
    ' LOGGING FUNCTIONS
    Sub Log_Message(ByVal Msg As String)
        writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        writeoutputfs(fs, Msg)
        writeoutputfs(fs, "")
    End Sub

    Public Sub writeoutputfs(ByVal fs As FileStream, ByVal instring As String)
        ' This function writes a line to a previously opened filestream, and then flushes it
        ' promptly.  This assists in debugging services
        fs.Write(StringToBytes(instring), 0, Len(instring))
        fs.Write(StringToBytes(vbCrLf), 0, 2)
        fs.Flush()
    End Sub

    Public Function StringToBytes(ByVal str As String) As Byte()
        ' Convert a random string to a byte array
        ' e.g. "abcdefg" to {a,b,c,d,e,f,g}
        Dim s As Char()
        s = str.ToCharArray
        Dim b(s.Length - 1) As Byte
        Dim i As Integer
        For i = 0 To s.Length - 1
            b(i) = Convert.ToByte(s(i))
        Next
        Return b
    End Function

    ' ============================================
    ' DATABASE FUNCTIONS
    Public Function OpenDBConnection(ByVal ConnS As String, ByRef con As SqlConnection, ByRef cmd As SqlCommand) As String
        ' Function to open a database connection with extreme error-handling
        ' Returns an error message if unable to open the connection
        Dim SqlS As String
        SqlS = ""
        OpenDBConnection = ""

        Try
            con = New SqlConnection(ConnS)
            con.Open()
            If Not con Is Nothing Then
                Try
                    cmd = New SqlCommand(SqlS, con)
                    cmd.CommandTimeout = 300
                Catch ex2 As Exception
                    OpenDBConnection = "Error opening the command string: " & ex2.ToString
                End Try
            End If
        Catch ex As Exception
            If con.State <> Data.ConnectionState.Closed Then con.Dispose()
            ConnS = ConnS & ";Pooling=false"
            Try
                con = New SqlConnection(ConnS)
                con.Open()
                If Not con Is Nothing Then
                    Try
                        cmd = New SqlCommand(SqlS, con)
                        cmd.CommandTimeout = 300
                    Catch ex2 As Exception
                        OpenDBConnection = "Error opening the command string: " & ex2.ToString
                    End Try
                End If
            Catch ex2 As Exception
                OpenDBConnection = "Unable to open database connection for connection string: " & ConnS & vbCrLf & "Windows error: " & vbCrLf & ex2.ToString & vbCrLf
            End Try
        End Try

    End Function

    Sub Open_DB()
        ' ==========================
        ' OPEN DATABASE
        errmsg = OpenDBConnection(ConnS, con, cmd)
        If errmsg <> "" Then
            MsgBox(errmsg)
            Exit Sub
        End If
    End Sub

    Sub Close_DB()
        ' ==========================
        ' CLOSE DATABASE
        Try
            dr = Nothing
            con.Dispose()
            con = Nothing
            cmd.Dispose()
            cmd = Nothing
        Catch ex As Exception
        End Try
    End Sub


End Class