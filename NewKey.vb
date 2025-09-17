Imports System.Net
Imports System.Configuration
Imports System.IO
Imports System.Web
Imports System.Xml
Imports System.Data.SqlClient

Public Class NewKey

    Public Property debug As Boolean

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

    Private Sub NewKey_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' GET DATABASE CONFIGURATON
        Try
            ConnS = System.Configuration.ConfigurationManager.ConnectionStrings("PaymentDB").ConnectionString
        Catch ex As Exception
        End Try
        If ConnS = "" Then ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;database=YOUR_DATABASE_NAME;Min Pool Size=3;Max Pool Size=3"

        ' OPEN LOG
        logfile = "C:\Logs\CCT.log"
        If File.Exists(logfile) Then
            fs = New FileStream(logfile, FileMode.Create, FileAccess.Write, FileShare.Write)
        Else
            fs = New FileStream(logfile, FileMode.CreateNew, FileAccess.Write, FileShare.Write)
        End If

        ' Get new key for display
        GetNewKey()

    End Sub

    Private Function GetNewKey()

        Dim post_url As String
        Dim post_values As New Dictionary(Of String, String)

        'Set cursor to Hourglass
        System.Windows.Forms.Cursor.Current = Cursors.WaitCursor

        ' Get URL
        Dim appSettings = System.Configuration.ConfigurationManager.AppSettings
        post_url = appSettings.Get("GenerateKey")
        If post_url = "" Then post_url = "http://your-encryption-server.local/EncryptionService/service.asmx/GenerateKey"

        ' Set parameters
        post_values.Add("keysize", 32)
        Dim post_string As String = ""
        For Each field As KeyValuePair(Of String, String) In post_values
            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
        Next
        post_string = Strings.Left(post_string, Len(post_string) - 1)

        ' Get new key from GenerateKey 
        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        Dim objRequest As HttpWebRequest = CType(WebRequest.Create(post_url), HttpWebRequest)
        objRequest.Method = "POST"
        objRequest.ContentLength = post_string.Length
        objRequest.ContentType = "application/x-www-form-urlencoded"

        ' post data is sent as a stream
        Dim myWriter As StreamWriter = Nothing
        myWriter = New StreamWriter(objRequest.GetRequestStream())
        myWriter.Write(post_string)
        myWriter.Close()

        ' returned values are returned as a stream, then read into a string
        Dim objResponse As HttpWebResponse = CType(objRequest.GetResponse(), HttpWebResponse)
        Dim responseStream As New StreamReader(objResponse.GetResponseStream())
        Dim post_response As String = responseStream.ReadToEnd()
        responseStream.Close()

        ' Get key out of response
        Dim doc As New XmlDocument
        doc.LoadXml(post_response)
        GetNewKey = doc.InnerText
        Key.Text = GetNewKey

        ' Set cursor to default
        System.Windows.Forms.Cursor.Current = Cursors.Default
    End Function

    Private Sub btn_Generate_Click(sender As Object, e As EventArgs) Handles btn_Generate.Click
        GetNewKey()
    End Sub

    Private Sub btn_Cancel_Click(sender As Object, e As EventArgs) Handles btn_Cancel.Click
        Me.Close()
    End Sub

    Private Sub NewKey_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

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

        Dim p_inkey, p_inpassword, p_reinpassword As String
        Dim p_id As Int32

        ' Get form values
        p_inkey = Key.Text
        p_inpassword = Password.Text
        p_reinpassword = RePassword.Text

        ' Validate fields
        If p_inkey.Length < 32 Then
            MsgBox("Key is not valid - please re-generate")
            Return
        End If

        If Not ValidatePassword(p_inpassword) Then
            MsgBox("Password not sufficiently complex - please change")
            Return
        End If

        If p_inpassword <> p_reinpassword Then
            If debug Then Log_Message("Passwords do not match")
            MsgBox("Passwords do not match - please change")
            Return
        End If

        ' Save record
        System.Windows.Forms.Cursor.Current = Cursors.WaitCursor
        p_id = Convert.ToInt32(EncryptionHandlers.EncryptionHandlers.SaveKeyRecord(p_inkey, p_inpassword, UserName, debug, ConnS))
        Log_Message("Key Id generated in NewKey: " & Str(p_id))
        If p_id = 0 Then
            If debug Then Log_Message("Problem with saving key")
            MsgBox("Problem with saving key - try again")
            Return
        End If

        ' Log action
        Open_DB()
        SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
               "VALUES (" & Str(p_id) & ",GETDATE(),'" & UserName & "','" & MachineName & "','Created')"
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
        KeyList.Init_Data()
        KeyList.Refresh()
        KeyList.Show()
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