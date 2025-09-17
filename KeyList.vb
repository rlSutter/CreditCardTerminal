Imports System.Data.SqlClient
Imports System.Windows.Forms
Imports System.IO
Imports System.Linq
Imports System.Web
Imports System.Xml
Imports System.Net

Public Class KeyList

    ' Database declarations
    Dim ConnS As String
    Dim con As SqlConnection
    Dim con2 As SqlConnection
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

    Public Property debug As Boolean
    Dim sdebug As String
    Public Property deskey As Byte()
    Public Property action As String

    ' Enumerate objct used for validation
    Enum enumObjectType
        StrType = 0
        IntType = 1
        DblType = 2
    End Enum

    ' AES dictionary
    Public Class Aes_keys
        Public key_id As Int32
        Public key As String
    End Class

    Public Sub KeyList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        debug = True

        If debug Then sdebug = "Y" Else sdebug = "N"

        ' Open Log
        logfile = "C:\Logs\CCT_key.log"
        If File.Exists(logfile) Then
            fs = New FileStream(logfile, FileMode.Create, FileAccess.Write, FileShare.Write)
        Else
            fs = New FileStream(logfile, FileMode.CreateNew, FileAccess.Write, FileShare.Write)
        End If
        If debug Then
            writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        End If

        ' Initialize grid
        Init_Data()
    End Sub

    ' ============================================
    ' INITIALIZE THE VIEW
    Public Sub Init_Data()
        ' Get connection string
        Try
            ConnS = System.Configuration.ConfigurationManager.ConnectionStrings("PaymentDB").ConnectionString
        Catch ex As Exception
        End Try
        If ConnS = "" Then ConnS = "server=YOUR_DATABASE_SERVER;Min Pool Size=3;Max Pool Size=3"

        ' Open key list
        SqlS = "SELECT MS_IDENT, CREATED, CREATED_BY, [CURRENT] FROM PaymentDB.dbo.KEY_LIST"
        con2 = New SqlConnection(ConnS)
        Dim dataadapter As New SqlDataAdapter(SqlS, con2)
        Dim ds As New DataSet()
        con2.Open()
        dataadapter.Fill(ds, "KEY_LIST")
        con2.Close()
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "KEY_LIST"

        ' Add update button
        Dim btn_update As New DataGridViewButtonColumn()
        DataGridView1.Columns.Add(btn_update)
        btn_update.HeaderText = ""
        btn_update.Text = "Update"
        btn_update.Name = "btn_update"
        btn_update.UseColumnTextForButtonValue = True

        ' Add activate button
        Dim btn_activate As New DataGridViewButtonColumn()
        DataGridView1.Columns.Add(btn_activate)
        btn_activate.HeaderText = ""
        btn_activate.Text = "Activate"
        btn_activate.Name = "btn_activate"
        btn_activate.UseColumnTextForButtonValue = True

        ' Add usage button
        Dim btn_usage As New DataGridViewButtonColumn()
        DataGridView1.Columns.Add(btn_usage)
        btn_usage.HeaderText = ""
        btn_usage.Text = "Usage"
        btn_usage.Name = "btn_usage"
        btn_usage.UseColumnTextForButtonValue = True
    End Sub

    ' ============================================
    ' HANDLE CLICKS ON KEY RECORDS
    Private Sub DataGridView1_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        ' Declarations
        Dim newkey, newkeyuserpwd, newkeypwd, temppwd As String
        Dim newkeyid As Int32
        Dim keyid As Integer
        Dim Results, TryCount As Integer
        newkeypwd = ""
        newkey = ""
        newkeyuserpwd = ""
        newkeyid = 0
        Results = 0
        temppwd = ""

        ' Get item clicked
        Dim key_type As System.Type = DataGridView1.Rows(e.RowIndex).Cells(0).Value.GetType()
        If IsNumeric(DataGridView1.Rows(e.RowIndex).Cells(0).Value) Then
            keyid = DataGridView1.Rows(e.RowIndex).Cells(0).Value
        End If

        ' -----
        ' Update key
        If e.ColumnIndex = 4 Then
            'MsgBox(("Update Row : " + e.RowIndex.ToString & "  Col : ") + e.ColumnIndex.ToString & ", Id: " & keyid.ToString)

            ' Bring up detail form and allow values to be edited
            Dim ed As New NewPassword
            ed.key_id = keyid
            ed.Msg.Text = "Updating password for key # " & keyid.ToString
            ed.debug = debug
            ed.Show()

        End If

        ' -----
        ' Activate key
        If e.ColumnIndex = 5 Then
            'MsgBox(("Activate Row : " + e.RowIndex.ToString & "  Col : ") + e.ColumnIndex.ToString & ", Id: " & keyid.ToString)
            newkeyid = keyid

            ' Retrieve selected key and password and store
            If newkeyid <> 0 Then
                Results = EncryptionHandlers.EncryptionHandlers.GetKeyRecord(newkeyid, newkey, newkeypwd, sdebug, ConnS)
                If debug Then Log_Message("Key Length Found: " & Str(Results))
            End If
            If Results = 0 Then
                If debug Then Log_Message("The key " & newkeyid.ToString & " was not found")
                MsgBox("The key " & newkeyid.ToString & " was not found")
                Return
            End If

            ' Ask user to enter password for selected key to validate
ReTry:
            SqlS = ""
            Dim a As New PwdBox
            a.ShowDialog("Password", "Enter password of key to activate", "", temppwd, False)
            If newkeypwd <> temppwd Then
                TryCount = TryCount + 1
                If TryCount < 3 Then
                    MsgBox("That was incorrect... please re-enter")
                    GoTo ReTry
                Else
                    MsgBox("Excessive number of passwords entered - quitting")
                    SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                           "VALUES (" & Str(newkeyid) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Abort Activation')"
                    Return
                End If
            Else
                SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                       "VALUES (" & Str(newkeyid) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Start Activation')"
            End If

            ' Log activation start
            If SqlS <> "" Then
                If debug Then Log_Message("LOG KEY_USAGE: " & SqlS)
                Try
                    Open_DB()
                    cmd.CommandText = SqlS
                    returnv = cmd.ExecuteNonQuery()
                    If returnv = 0 Then
                        errmsg = "Problem with storing key usage"
                        Log_Message(errmsg)
                    End If
                    Close_DB()
                Catch ex As Exception
                    errmsg = "Problem with storing key usage: " & ex.Message
                    Log_Message(errmsg)
                End Try
            End If

            ' Perform activation
            errmsg = ActivateKey(newkeyid, newkey, newkeypwd)
            If errmsg <> "" Then
                MsgBox(errmsg)
            Else
                Me.Close()
            End If

        End If

        ' -----
        ' Key Usage
        If e.ColumnIndex = 6 Then
            'MsgBox(("Usage Row : " + e.RowIndex.ToString & "  Col : ") + e.ColumnIndex.ToString & ", Id: " & keyid.ToString)

            ' Bring up a form with history records
            KeyUsage.SetData(keyid)
            KeyUsage.Show()
        End If

    End Sub

    ' ============================================
    ' ADD A NEW KEY 
    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click

        ' Add a new key - bring up a form with fields
        Dim nk As New NewKey
        nk.debug = debug
        nk.Show()

    End Sub

    ' ============================================
    ' EXIT THE FORM
    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub KeyList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        ' CLOSE DATABASE
        Close_DB()
        Try
            con2.Dispose()
            con2 = Nothing
        Catch ex As Exception
        End Try

        ' CLOSE LOG
        Try
            If debug Then
                writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
            End If
            fs.Flush()
            fs.Close()
            fs.Dispose()
            fs = Nothing
        Catch ex As Exception
        End Try
    End Sub

    ' ============================================
    ' ACTIVATE A KEY
    Private Function ActivateKey(ByVal newkeyid As Integer, ByVal newkey As String, ByVal newkeypwd As String) As String

        ' ==========================
        ' DECLARATIONS AND VALIDATIONS
        Dim errmsg As String
        Dim CHARGE_ID, ENC_CARD_NUM, ENC_CARD_CODE, ORDER_ID As String
        Dim AES_CARD_NUM, AES_CARD_CODE, CHARGE_KEY_ID, CARD_NUM, CARD_CODE As String
        Dim tempkeyid As Int32 = 0
        Dim tempkey As String = ""
        Dim tempkeypwd As String = ""
        Dim success As Boolean

        ' Database declarations
        Dim con2 As SqlConnection
        Dim cmd2 As SqlCommand
        Dim dr2 As SqlDataReader
        Dim con3 As SqlConnection
        Dim cmd3 As SqlCommand
        Dim SqlS As String
        Dim returnv As Integer = 0
        Dim results As String = ""

        ' Key list
        Dim key_list As New List(Of Aes_keys)()

        ' DES key
        If deskey.Length = 0 Then
            results = "Problem retrieving DES key"
            Log_Message(results)
            Return results
        End If
        Dim des As New cTripleDES(deskey)

        ' Validate new key
        If newkey = "" Or newkeyid = 0 Then
            results = "Problem retrieving new key " & newkeyid.ToString
            Log_Message(results)
            Return results
        End If

        ' Web services declarations
        Dim post_values As New Dictionary(Of String, String)
        Dim AESDecryption_service, AESEncryption_service As String
        Dim appSettings = System.Configuration.ConfigurationManager.AppSettings
        AESDecryption_service = appSettings.Get("AESDecryption")
        If AESDecryption_service = "" Then AESDecryption_service = "http://your-encryption-server.local/EncryptionService/service.asmx/AESDecryption"
        AESEncryption_service = appSettings.Get("AESEncryption")
        If AESEncryption_service = "" Then AESEncryption_service = "http://your-encryption-server.local/EncryptionService/service.asmx/AESEncryption"

        'Set cursor to Hourglass
        System.Windows.Forms.Cursor.Current = Cursors.WaitCursor
        If debug Then Log_Message(vbCrLf & "ACTIVATING KEY ID: " & newkeyid.ToString)
        'If debug Then Log_Message(vbCrLf & "ACTIVATING KEY ID: " & newkeyid.ToString & " - KEY: " & newkey & ", PASSWORD: " & newkeypwd & vbCrLf)

        ' ==========================
        ' OPEN DATABASE
        Open_DB()
        errmsg = OpenDBConnection(ConnS, con2, cmd2)
        errmsg = OpenDBConnection(ConnS, con3, cmd3)
        If errmsg <> "" Then
            Log_Message(errmsg)
            GoTo CloseOut
        End If
        'Application.DoEvents()

        ' ==========================
        ' Set the KEY_LIST.CURRENT value for the new key to "Y" and other keys to "N" to force ProcessCC to use the new key
        SqlS = "UPDATE PaymentDB.dbo.KEY_LIST SET [CURRENT]=(SELECT CASE WHEN [CURRENT]='Y' AND MS_IDENT<>" & newkeyid.ToString.Trim & " THEN 'N' ELSE (SELECT CASE WHEN MS_IDENT=" & newkeyid.ToString.Trim & " THEN 'Y' ELSE 'N' END) END)"
        If debug Then Log_Message("UPDATE KEY_LIST: " & SqlS)
        Try
            cmd.CommandText = SqlS
            returnv = cmd.ExecuteNonQuery()
            If returnv = 0 Then
                results = "Problem with updating key to activate"
                Log_Message(results)
                GoTo CloseOut
            End If
        Catch ex As Exception
            results = "Problem with updating key to activate: " & ex.Message
            Log_Message(results)
            GoTo CloseOut
        End Try

        ' ==========================
        ' GET CHARGE RECORDS TO UPDATE	
        ' Select all of the CCA_QUEUE records with encrypted credit card information not having this key
        SqlS = "SELECT Q.MS_IDENT, Q.ENC_CARD_NUM, Q.ENC_CARD_CODE, Q.AES_CARD_NUM, Q.AES_CARD_CODE, Q.KEY_ID, O.ROW_ID " &
        "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
        "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.X_INVOICE_NUM=CAST(Q.INV_NUM AS NUMERIC) " &
        "WHERE ISNUMERIC(Q.INV_NUM)=1 AND (Q.KEY_ID IS NULL OR Q.KEY_ID<>" & newkeyid.ToString().Trim() & ") AND (Q.ENC_CARD_NUM IS NOT NULL OR Q.AES_CARD_NUM IS NOT NULL)" &
        "UNION " &
        "SELECT Q.MS_IDENT, Q.ENC_CARD_NUM, Q.ENC_CARD_CODE, Q.AES_CARD_NUM, Q.AES_CARD_CODE, Q.KEY_ID, O.ROW_ID " &
        "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
        "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.ROW_ID=Q.JOB_ID " &
        "WHERE (Q.KEY_ID IS NULL OR Q.KEY_ID<>" & newkeyid.ToString().Trim() & ") AND (Q.ENC_CARD_NUM IS NOT NULL OR Q.AES_CARD_NUM IS NOT NULL)" &
        "UNION " &
        "SELECT Q.MS_IDENT, Q.ENC_CARD_NUM, Q.ENC_CARD_CODE, Q.AES_CARD_NUM, Q.AES_CARD_CODE, Q.KEY_ID, '' " &
        "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
        "WHERE ISNUMERIC(Q.INV_NUM)=0 AND (Q.KEY_ID IS NULL OR Q.KEY_ID<>" & newkeyid.ToString().Trim() & ") AND (Q.ENC_CARD_NUM IS NOT NULL OR Q.AES_CARD_NUM IS NOT NULL)"
        If debug Then Log_Message("QUERY CCA_QUEUE: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()

        ' Iterate through each record
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    success = False
                    CARD_NUM = ""
                    CARD_CODE = ""
                    tempkey = ""
                    tempkeyid = 0
                    CHARGE_KEY_ID = ""
                    ORDER_ID = ""

                    ' Retrieve charge record
                    CHARGE_ID = Trim(CheckDBNull(dr(0), enumObjectType.IntType)).ToString
                    ENC_CARD_NUM = Trim(CheckDBNull(dr(1), enumObjectType.StrType))
                    ENC_CARD_CODE = Trim(CheckDBNull(dr(2), enumObjectType.StrType))
                    AES_CARD_NUM = Trim(CheckDBNull(dr(3), enumObjectType.StrType))
                    AES_CARD_CODE = Trim(CheckDBNull(dr(4), enumObjectType.StrType))
                    CHARGE_KEY_ID = Trim(CheckDBNull(dr(5), enumObjectType.IntType)).ToString
                    ORDER_ID = Trim(CheckDBNull(dr(6), enumObjectType.StrType))
                    If debug Then Log_Message(vbCrLf & "ORDER_ID: " & ORDER_ID & " - CHARGE_ID: " & CHARGE_ID & ", ENC_CARD_NUM: " & ENC_CARD_NUM & ", AES_CARD_NUM: " & AES_CARD_NUM & ", CHARGE_KEY_ID: " & CHARGE_KEY_ID)
                    ProcOut.Text = "Processing order id  " & ORDER_ID & " - CHARGE_ID: " & CHARGE_ID
                    ProcOut.Refresh()

                    ' If DES encrypted, decrypt using des.Decrypt()
                    If AES_CARD_NUM = "" And ENC_CARD_NUM <> "" Then
                        CARD_NUM = des.Decrypt(ENC_CARD_NUM)
                    End If
                    If AES_CARD_CODE = "" And ENC_CARD_CODE <> "" Then
                        CARD_CODE = des.Decrypt(ENC_CARD_CODE)
                    End If

                    ' If AES encrypted, see if we've previously cached that key - if not retrieve it with EncryptionHandlers.GetKeyRecord() and cache
                    '   then decrypt the stored values
                    If (AES_CARD_NUM <> "" Or AES_CARD_CODE <> "") And CHARGE_KEY_ID <> "" Then

                        ' Check to see if already cached key
                        tempkeyid = Int(Val(CHARGE_KEY_ID))
                        Dim found_key = (From k In key_list Where k.key_id = tempkeyid Select k).FirstOrDefault
                        If found_key Is Nothing Then

                            ' Get key
                            returnv = EncryptionHandlers.EncryptionHandlers.GetKeyRecord(tempkeyid, tempkey, tempkeypwd, sdebug, ConnS)
                            If debug Then Log_Message("  .. CACHE KEY ID # " & CHARGE_KEY_ID & ", Key Length Found: " & Str(tempkey.Length))

                            ' Add to cache
                            key_list.Add(New Aes_keys() With {.key_id = tempkeyid, .key = tempkey})
                        Else
                            tempkey = found_key.key
                            If debug Then Log_Message("  .. FOUND KEY ID # " & CHARGE_KEY_ID & ", Key Length Found: " & Str(tempkey.Length))
                        End If

                        ' Decrypt AES_CARD_NUM using the temp key
                        If AES_CARD_NUM <> "" And tempkey <> "" Then
                            ' Set parameters
                            post_values.Clear()
                            post_values.Add("input", AES_CARD_NUM)
                            post_values.Add("key", tempkey)
                            post_values.Add("Debug", sdebug)
                            Dim post_string As String = ""
                            For Each field As KeyValuePair(Of String, String) In post_values
                                post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                            Next
                            post_string = Strings.Left(post_string, Len(post_string) - 1)
                            'If debug Then Log_Message("  .. post_string: " & post_string)

                            ' Decrypt using AESDecryption
                            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                            Dim objRequest As HttpWebRequest = CType(WebRequest.Create(AESDecryption_service), HttpWebRequest)
                            objRequest.Method = "POST"
                            objRequest.ContentLength = post_string.Length
                            objRequest.ContentType = "application/x-www-form-urlencoded"

                            ' Post data is sent as a stream
                            Dim myWriter As StreamWriter = Nothing
                            myWriter = New StreamWriter(objRequest.GetRequestStream())
                            myWriter.Write(post_string)
                            myWriter.Close()

                            ' Returned values are returned as a stream, then read into a string
                            Dim objResponse As HttpWebResponse = CType(objRequest.GetResponse(), HttpWebResponse)
                            Dim responseStream As New StreamReader(objResponse.GetResponseStream())
                            Dim post_response As String = responseStream.ReadToEnd()
                            responseStream.Close()

                            ' Get value out of response
                            Dim doc As New XmlDocument
                            doc.LoadXml(post_response)
                            CARD_NUM = doc.InnerText
                            'If debug Then Log_Message("  .. CARD_NUM: " & CARD_NUM)
                        End If

                        ' Decrypt AES_CARD_CODE using the temp key
                        If AES_CARD_CODE <> "" And tempkey <> "" Then
                            ' Set parameters
                            post_values.Clear()
                            post_values.Add("input", AES_CARD_CODE)
                            post_values.Add("key", tempkey)
                            post_values.Add("Debug", sdebug)
                            Dim post_string As String = ""
                            For Each field As KeyValuePair(Of String, String) In post_values
                                post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                            Next
                            post_string = Strings.Left(post_string, Len(post_string) - 1)
                            'If debug Then Log_Message("  .. post_string: " & post_string)

                            ' Decrypt using AESDecryption
                            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                            Dim objRequest As HttpWebRequest = CType(WebRequest.Create(AESDecryption_service), HttpWebRequest)
                            objRequest.Method = "POST"
                            objRequest.ContentLength = post_string.Length
                            objRequest.ContentType = "application/x-www-form-urlencoded"

                            ' Post data is sent as a stream
                            Dim myWriter As StreamWriter = Nothing
                            myWriter = New StreamWriter(objRequest.GetRequestStream())
                            myWriter.Write(post_string)
                            myWriter.Close()

                            ' Returned values are returned as a stream, then read into a string
                            Dim objResponse As HttpWebResponse = CType(objRequest.GetResponse(), HttpWebResponse)
                            Dim responseStream As New StreamReader(objResponse.GetResponseStream())
                            Dim post_response As String = responseStream.ReadToEnd()
                            responseStream.Close()

                            ' Get value out of response
                            Dim doc As New XmlDocument
                            doc.LoadXml(post_response)
                            CARD_CODE = doc.InnerText
                            'If debug Then Log_Message("  .. CARD_CODE: " & CARD_CODE)
                        End If
                    End If

                    ' Encrypt the values with the new key
                    AES_CARD_NUM = ""
                    If CARD_NUM <> "" Then
                        ' Set parameters
                        post_values.Clear()
                        post_values.Add("input", CARD_NUM)
                        post_values.Add("key", newkey)
                        post_values.Add("Debug", sdebug)
                        Dim post_string As String = ""
                        For Each field As KeyValuePair(Of String, String) In post_values
                            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                        Next
                        post_string = Strings.Left(post_string, Len(post_string) - 1)
                        'If debug Then Log_Message("  .. post_string: " & post_string)

                        ' Encrypt using AESEncryption
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                        Dim objRequest As HttpWebRequest = CType(WebRequest.Create(AESEncryption_service), HttpWebRequest)
                        objRequest.Method = "POST"
                        objRequest.ContentLength = post_string.Length
                        objRequest.ContentType = "application/x-www-form-urlencoded"

                        ' Post data is sent as a stream
                        Dim myWriter As StreamWriter = Nothing
                        myWriter = New StreamWriter(objRequest.GetRequestStream())
                        myWriter.Write(post_string)
                        myWriter.Close()

                        ' Returned values are returned as a stream, then read into a string
                        Dim objResponse As HttpWebResponse = CType(objRequest.GetResponse(), HttpWebResponse)
                        Dim responseStream As New StreamReader(objResponse.GetResponseStream())
                        Dim post_response As String = responseStream.ReadToEnd()
                        responseStream.Close()

                        ' Get value out of response
                        Dim doc As New XmlDocument
                        doc.LoadXml(post_response)
                        AES_CARD_NUM = doc.InnerText
                        If AES_CARD_NUM <> "" Then success = True
                        'If debug Then Log_Message("  .. AES_CARD_NUM: " & AES_CARD_NUM)
                    End If

                    AES_CARD_CODE = ""
                    If CARD_CODE <> "" Then
                        post_values.Clear()
                        post_values.Add("input", CARD_CODE)
                        post_values.Add("key", newkey)
                        post_values.Add("Debug", sdebug)
                        Dim post_string As String = ""
                        For Each field As KeyValuePair(Of String, String) In post_values
                            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                        Next
                        post_string = Strings.Left(post_string, Len(post_string) - 1)
                        'If debug Then Log_Message("  .. post_string: " & post_string)

                        ' Encrypt using AESEncryption
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
                        Dim objRequest As HttpWebRequest = CType(WebRequest.Create(AESEncryption_service), HttpWebRequest)
                        objRequest.Method = "POST"
                        objRequest.ContentLength = post_string.Length
                        objRequest.ContentType = "application/x-www-form-urlencoded"

                        ' Post data is sent as a stream
                        Dim myWriter As StreamWriter = Nothing
                        myWriter = New StreamWriter(objRequest.GetRequestStream())
                        myWriter.Write(post_string)
                        myWriter.Close()

                        ' Returned values are returned as a stream, then read into a string
                        Dim objResponse As HttpWebResponse = CType(objRequest.GetResponse(), HttpWebResponse)
                        Dim responseStream As New StreamReader(objResponse.GetResponseStream())
                        Dim post_response As String = responseStream.ReadToEnd()
                        responseStream.Close()

                        ' Get value out of response
                        Dim doc As New XmlDocument
                        doc.LoadXml(post_response)
                        AES_CARD_CODE = doc.InnerText
                        If AES_CARD_CODE <> "" Then success = True
                        'If debug Then Log_Message("  .. AES_CARD_CODE: " & AES_CARD_CODE)
                    End If

                    ' Store the updated CCA_QUEUE record values to AES_CARD_NUM/AES_CARD_CODE/KEY_ID
                    If debug Then Log_Message("  .. success: " & success.ToString)
                    If success Then
                        CHARGE_KEY_ID = newkeyid.ToString
                        SqlS = "UPDATE PaymentDB.dbo.PAYMENT_QUEUE SET "
                        If AES_CARD_NUM <> "" Then SqlS = SqlS & "AES_CARD_NUM='" & AES_CARD_NUM & "'"
                        If AES_CARD_CODE <> "" Then
                            If AES_CARD_NUM <> "" Then SqlS = SqlS & ", "
                            SqlS = SqlS & "AES_CARD_CODE='" & AES_CARD_CODE & "'"
                        End If
                        SqlS = SqlS & ", KEY_ID=" & CHARGE_KEY_ID
                        SqlS = SqlS & " WHERE MS_IDENT=" & CHARGE_ID
                        If debug Then Log_Message(" > UPDATE CCA_QUEUE: " & SqlS)
                        Try
                            cmd3.CommandText = SqlS
                            returnv = cmd3.ExecuteNonQuery()
                            If returnv = 0 Then
                                errmsg = "Problem with updating CCA_QUEUE"
                                Log_Message(errmsg)
                                success = False
                            Else
                                success = True
                            End If
                        Catch ex As Exception
                            errmsg = "Problem with updating CCA_QUEUE: " & ex.Message
                            Log_Message(errmsg)
                            success = False
                        End Try
                    End If

                    ' Update record in Siebel
                    If success And ORDER_ID <> "" Then
                        SqlS = "UPDATE OrderDB.dbo.ORDERS SET DISCNT_REASON='" & AES_CARD_NUM & "' WHERE ROW_ID='" & ORDER_ID & "'"
                        If debug Then Log_Message(" > UPDATE S_ORDER: " & SqlS)
                        Try
                            cmd3.CommandText = SqlS
                            returnv = cmd3.ExecuteNonQuery()
                            If returnv = 0 Then
                                errmsg = "Problem with updating S_ORDER"
                                Log_Message(errmsg)
                                results = errmsg
                                GoTo CloseOut
                            End If
                        Catch ex As Exception
                            errmsg = "Problem with updating S_ORDER: " & ex.Message
                            Log_Message(errmsg)
                            results = errmsg
                            GoTo CloseOut
                        End Try

                        SqlS = "UPDATE OrderDB.dbo.ORDERS_X SET ATTRIB_42='" & AES_CARD_NUM & "' WHERE PAR_ROW_ID='" & ORDER_ID & "'"
                        If debug Then Log_Message(" > UPDATE S_ORDER_X: " & SqlS)
                        Try
                            cmd3.CommandText = SqlS
                            returnv = cmd3.ExecuteNonQuery()
                            If returnv = 0 Then
                                errmsg = "Problem with updating S_ORDER_X"
                                Log_Message(errmsg)
                                results = errmsg
                                GoTo CloseOut
                            End If
                        Catch ex As Exception
                            errmsg = "Problem with updating S_ORDER_X: " & ex.Message
                            Log_Message(errmsg)
                            results = errmsg
                            GoTo CloseOut
                        End Try
                    End If

                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                    results = errmsg
                    GoTo CloseOut
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            results = errmsg
            GoTo CloseOut
        End If
        dr.Close()

        ' ============================================
CloseOut:
        ' Set the new key in the parent
        SqlS = ""
        If success Then
            action = "GetCurrentAESKey"             ' Set action to force a key refresh in parent form
            SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                   "VALUES (" & Str(newkeyid) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Finished Activation')"
        Else
            SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                   "VALUES (" & Str(newkeyid) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Aborted Activation')"
        End If

        ' Log completion
        If debug Then Log_Message("UPDATE KEY_USAGE: " & SqlS)
        Try
            cmd3.CommandText = SqlS
            returnv = cmd3.ExecuteNonQuery()
            If returnv = 0 Then
                errmsg = "Problem with updating KEY_USAGE"
                Log_Message(errmsg)
                results = errmsg
            End If
        Catch ex As Exception
            errmsg = "Problem with updating KEY_USAGE: " & ex.Message
            Log_Message(errmsg)
            results = errmsg
        End Try

        ' Close database connections
        Try
            con2.Dispose()
            con2 = Nothing
            cmd2.Dispose()
            cmd2 = Nothing
            dr2 = Nothing
            con3.Dispose()
            con3 = Nothing
        Catch ex As Exception
            errmsg = errmsg & "Unable to close objects: " & ex.ToString
            Log_Message(errmsg)
        End Try
        Close_DB()

        ' Set cursor to default
        System.Windows.Forms.Cursor.Current = Cursors.Default

        ' Refresh screen
        If success Then
            'Init_Data()
            'DataGridView1.Refresh()
        End If

        ProcOut.Text = ""
        ProcOut.Refresh()

        Return results

    End Function

    ' ============================================
    ' LOGGING FUNCTIONS
    Sub Log_Message(ByVal Msg As String)
        'writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        writeoutputfs(fs, Msg)
        'writeoutputfs(fs, "")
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
        ' OPEN DATABASE
        errmsg = OpenDBConnection(ConnS, con, cmd)
        If errmsg <> "" Then
            MsgBox(errmsg)
            Exit Sub
        End If
    End Sub

    Sub Close_DB()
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

    Public Function CheckDBNull(ByVal obj As Object, Optional ByVal ObjectType As enumObjectType = enumObjectType.StrType) As Object
        ' Checks an object to determine if its null, and if so sets it to a not-null empty value
        Dim objReturn As Object
        objReturn = obj
        If ObjectType = enumObjectType.StrType And IsDBNull(obj) Then
            objReturn = ""
        ElseIf ObjectType = enumObjectType.IntType And IsDBNull(obj) Then
            objReturn = 0
        ElseIf ObjectType = enumObjectType.DblType And IsDBNull(obj) Then
            objReturn = 0.0
        End If
        Return objReturn
    End Function

End Class