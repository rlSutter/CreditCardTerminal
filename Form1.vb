Imports System
Imports System.Web
Imports System.Xml
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Collections
Imports System.Configuration
Imports System.Math
Imports System.Text.RegularExpressions
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports Microsoft.VisualBasic
Imports System.Net
Imports System.Net.Sockets
Imports System.Security.Cryptography
Imports EncryptionHandlers.EncryptionHandlers

Public Class CCT

    Private ReadOnly key() As Byte = {90, 23, 49, 1, 17, 32, 77, 10, 74, 3, 102, 87, 13, 92, 200, 122, 145, 6, 65, 44, 59, 14, 90, 212}

    ' Instantiate the TripleDES encryption class with the arrays
    Private des As New cTripleDES(key)

    ' AES 256 encryption declarations
    Dim AESKey As String = ""
    Dim AESKey_Id As Int32 = 0
    Dim AESKey_Pwd As String = ""

    ' Database declarations
    Dim ConnS As String
    Dim con As SqlConnection
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader
    Dim SqlS As String
    Dim returnv As Integer
    Dim errmsg As String
    Dim AuthorizeNetLogin, AuthorizeNetPassword As String
    Dim post_url As String

    ' Logging
    Dim fs As FileStream
    Dim logfile As String
    Dim UserName As String = Environment.UserName
    Dim MachineName As String = Environment.MachineName
    Dim sdebug As String = "N"
    Dim debug As Boolean

    ' Web services declarations
    Dim post_values As New Dictionary(Of String, String)
    Dim AESDecryption_service, AESEncryption_service As String

    ' Enumerate objct used for validation
    Enum enumObjectType
        StrType = 0
        IntType = 1
        DblType = 2
    End Enum

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Get authorize.net configuration
        Dim appSettings = System.Configuration.ConfigurationManager.AppSettings
        AuthorizeNetLogin = appSettings.Get("AuthorizeNetLogin")
        If AuthorizeNetLogin = "" Then AuthorizeNetLogin = "YOUR_AUTHORIZE_NET_LOGIN_ID"
        AuthorizeNetPassword = appSettings.Get("AuthorizeNetPassword")
        If AuthorizeNetPassword = "" Then AuthorizeNetPassword = "YOUR_AUTHORIZE_NET_TRANSACTION_KEY"
        post_url = appSettings.Get("AuthorizeNetURL")
        If post_url = "" Then post_url = "https://secure2.authorize.net/gateway/transact.dll"

        ' Database configuration
        Try
            ConnS = System.Configuration.ConfigurationManager.ConnectionStrings("PaymentDB").ConnectionString
        Catch ex As Exception
        End Try
        If ConnS = "" Then ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;database=YOUR_DATABASE_NAME;Min Pool Size=3;Max Pool Size=3"

        ' Web services configuration
        AESDecryption_service = appSettings.Get("AESDecryption")
        If AESDecryption_service = "" Then AESDecryption_service = "http://your-encryption-server.local/EncryptionService/service.asmx/AESDecryption"
        AESEncryption_service = appSettings.Get("AESEncryption")
        If AESEncryption_service = "" Then AESEncryption_service = "http://your-encryption-server.local/EncryptionService/service.asmx/AESEncryption"

        ' Reset controls
        CARD_NUM.Text = ""
        AMOUNT.Text = ""
        CARD_CODE.Text = ""
        EXP_DATE.Text = Now
        TEST_MODE.Checked = False
        TRAN_TYPE.Text = "AUTH_ONLY"
        INV_NUM.Text = ""
        TRAN_ID.Text = ""
        lTRAN_ID.Text = ""
        lINV_NUM.Text = ""
        CUST_ID.Text = ""

        oRESPONSE_CODE.Text = ""
        oREASON_CODE.Text = ""
        oREASON_TEXT.Text = ""
        oAUTH_CODE.Text = ""
        oTRAN_ID.Text = ""
        oAVS_CODE.Text = ""
        lCARD_NUM.Text = ""
        lAMOUNT.Text = ""
        lEXP_DATE.Text = ""
        lCARD_CODE.Text = ""
        lTRAN_ID2.Text = ""
        lAUTH_CODE.Text = ""
        lCOMPLETED.Text = ""

        Open_DB()
        Log_Action("STARTED SESSION", "", "")
        Close_DB()

        ' ==========================
        ' OPEN LOG
        logfile = "C:\Logs\CCT.log"
        If File.Exists(logfile) Then
            fs = New FileStream(logfile, FileMode.Create, FileAccess.Write, FileShare.Write)
            writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        Else
            fs = New FileStream(logfile, FileMode.CreateNew, FileAccess.Write, FileShare.Write)
            writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        End If

        ' Get AES 
        Dim aesresults As String
        aesresults = GetCurrentAESKey()
        If aesresults = "Failure" Then
            Me.Close()
            Application.Exit()
        End If

    End Sub

    Private Sub Charge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Charge.Click

        ' ==========================
        ' DECLARATIONS
        Dim s As String
        Dim ENC_CARD_NUM, OBS_CARD_NUM, ENC_CARD_CODE, OBS_CARD_CODE As String
        Dim RESPONSE_CODE, AUTH_CODE, REASON_CODE, REASON_TEXT, AVS_CODE, CCTRAN_ID As String
        Dim post_values As New Dictionary(Of String, String)
        Dim CardCheck As New Card
        Dim ECARD_NUM, ECARD_CODE, AES_CARD_NUM, AES_CARD_CODE As String
        Dim success As Boolean = False
        Dim debug As Boolean = True
        Dim sdebug As String = "Y"

        ' SETUP DATA
        RESPONSE_CODE = ""
        REASON_CODE = ""
        REASON_TEXT = ""
        AUTH_CODE = ""
        CCTRAN_ID = ""
        AVS_CODE = ""
        ECARD_NUM = CARD_NUM.Text.Trim
        ECARD_NUM = Replace(ECARD_NUM, " ", "")
        ECARD_CODE = CARD_CODE.Text.Trim

        If debug Then Log_Message(vbCrLf & "MANUALLY CHARGING CARD======= ")

        ' VALIDATE DATA
        If ECARD_NUM = "" Then
            errmsg = "You must enter a credit card number before charging a card"
            MsgBox(errmsg)
            If debug Then Log_Message(errmsg)
            GoTo CloseOut
        End If
        If AMOUNT.Text = "" Then
            errmsg = "You must enter an amount before charging a card"
            MsgBox(errmsg)
            If debug Then Log_Message(errmsg)
            GoTo CloseOut
        End If
        If Not IsNumeric(AMOUNT.Text) Then
            errmsg = "The amount must be a number"
            MsgBox(errmsg)
            If debug Then Log_Message(errmsg)
            GoTo CloseOut
        End If

        'Set cursor to Hourglass
        System.Windows.Forms.Cursor.Current = Cursors.WaitCursor

        ' ==========================
        ' Check card number
        Try
            returnv = CardCheck.Checkroute(ECARD_NUM)
        Catch ex As Exception
            returnv = 0
        End Try
        If returnv = 0 Then
            errmsg = "The Card Number specified is incorrect or missing"
            MsgBox(errmsg)
            Log_Message(errmsg)
            GoTo CloseOut
        End If

        ' ==========================
        ' OPEN DATABASE
        Open_DB()

        ' ==========================
        ' Prepare transaction
        post_values.Clear()
        post_values.Add("x_login", AuthorizeNetLogin)
        post_values.Add("x_tran_key", AuthorizeNetPassword)
        post_values.Add("x_delim_data", "TRUE")
        post_values.Add("x_delim_char", "|")
        post_values.Add("x_relay_response", "FALSE")
        post_values.Add("x_card_num", ECARD_NUM)
        post_values.Add("x_amount", AMOUNT.Text)
        post_values.Add("x_exp_date", EXP_DATE.Text)
        If TRAN_TYPE.Text = "" Then TRAN_TYPE.Text = "AUTH_CAPTURE"
        post_values.Add("x_type", TRAN_TYPE.Text)
        If CheckNull(CARD_CODE.Text) <> "" Then post_values.Add("x_card_code", CARD_CODE.Text)

        If TRAN_ID.Text <> "" Then
            post_values.Add("x_trans_id", TRAN_ID.Text)
        Else
            post_values.Add("x_trans_id", "")
        End If
        If CUST_ID.Text <> "" Then
            post_values.Add("x_cust_id", CUST_ID.Text)
        Else
            post_values.Add("x_cust_id", "")
        End If
        If INV_NUM.Text <> "" Then
            post_values.Add("x_invoice_num", INV_NUM.Text)
        Else
            post_values.Add("x_invoice_num", "")
        End If
        If TEST_MODE.Checked = True Then
            post_values.Add("x_test_request", "T")
        Else
            post_values.Add("x_test_request", "F")
        End If

        Dim post_string As String = ""
        For Each field As KeyValuePair(Of String, String) In post_values
            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
        Next
        post_string = Strings.Left(post_string, Len(post_string) - 1)
        'If debug Then Log_Message("  .. post_string: " & post_string)

        ' ==========================
        ' Display a status message
        MSGS.Text = "Authorize.Net Processing Credit Card, Please wait . . ."
        oRESPONSE_CODE.Text = "Pending"
        oREASON_CODE.Text = "Pending"
        oREASON_TEXT.Text = "Pending"
        oAUTH_CODE.Text = "Pending"
        oTRAN_ID.Text = "Pending"
        oAVS_CODE.Text = "Pending"

        ' ==========================
        ' PROCESS CHARGE
        Try
            ' create an HttpWebRequest object to communicate with Authorize.net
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

            ' the response string is broken into an array
            Dim response_array As Array = Split(post_response, post_values("x_delim_char"), -1)

            ' Get results
            RESPONSE_CODE = response_array(0)
            AUTH_CODE = ""
            Select Case RESPONSE_CODE
                Case "1"
                    AUTH_CODE = response_array(4)
                Case "2"
                    AUTH_CODE = "Declined"
                Case "3"
                    AUTH_CODE = "Error"
                Case Else
                    AUTH_CODE = response_array(4)
            End Select
            CCTRAN_ID = response_array(6)
            REASON_CODE = response_array(2)
            REASON_TEXT = response_array(3)
            AVS_CODE = response_array(5)

            If debug Then
                Log_Message("  .. AUTH_CODE: " & AUTH_CODE)
                Log_Message("  .. CCTRAN_ID: " & CCTRAN_ID)
                Log_Message("  .. REASON_CODE: " & REASON_CODE)
                Log_Message("  .. REASON_TEXT: " & REASON_TEXT)
                Log_Message("  .. AVS_CODE: " & AVS_CODE)
            End If
            success = True

            ' Release all the system and memory resources
            Try
                objRequest = Nothing
                myWriter = Nothing
                response_array = Nothing
                objResponse = Nothing
                responseStream = Nothing
                post_response = Nothing
            Catch ex2 As Exception
            End Try
        Catch ex2 As Exception
            errmsg = "Problem with charging card: " & ex2.Message
            Log_Message(errmsg)
            success = False
        End Try

        ' ==========================
        ' ENCRYPT AND SAVE RESULTS
        If success Then
            ' ENCRYPT CARD
            ' Obfuscate values and DES encrypt as a fallback
            OBS_CARD_NUM = CARD_NUM.Text
            ENC_CARD_NUM = des.Encrypt(OBS_CARD_NUM)
            OBS_CARD_NUM = Mid(OBS_CARD_NUM, 1, 7) & "..."
            ENC_CARD_CODE = CARD_CODE.Text
            ENC_CARD_CODE = des.Encrypt(ENC_CARD_CODE)
            OBS_CARD_CODE = "XXX"
            If debug Then
                Log_Message("  .. OBS_CARD_NUM: " & OBS_CARD_NUM)
                Log_Message("  .. OBS_CARD_CODE: " & OBS_CARD_CODE)
            End If

            ' AES Encrypt values
            AES_CARD_NUM = ""
            If ECARD_NUM <> "" Then
                ' Set parameters
                post_values.Clear()
                post_values.Add("input", ECARD_NUM)
                post_values.Add("key", AESKey)
                post_values.Add("Debug", sdebug)
                post_string = ""
                For Each field As KeyValuePair(Of String, String) In post_values
                    post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                Next
                post_string = Strings.Left(post_string, Len(post_string) - 1)
                'If debug Then Log_Message("  .. post_string: " & post_string)
                Try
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

                    ' Release all the system and memory resources
                    Try
                        objRequest = Nothing
                        myWriter = Nothing
                        objResponse = Nothing
                        responseStream = Nothing
                        post_response = Nothing
                    Catch ex2 As Exception
                    End Try

                Catch ex As Exception
                    errmsg = "Error encrypting card number: " & ex.Message
                    Log_Message(errmsg)
                End Try
                If AES_CARD_NUM <> "" Then success = True
                If debug Then Log_Message("  .. AES_CARD_NUM: " & AES_CARD_NUM)
            End If

            AES_CARD_CODE = ""
            If ECARD_CODE <> "" Then
                post_values.Clear()
                post_values.Add("input", ECARD_CODE)
                post_values.Add("key", AESKey)
                post_values.Add("Debug", sdebug)
                post_string = ""
                For Each field As KeyValuePair(Of String, String) In post_values
                    post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                Next
                post_string = Strings.Left(post_string, Len(post_string) - 1)
                'If debug Then Log_Message("  .. post_string: " & post_string)
                Try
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

                    ' Release all the system and memory resources
                    Try
                        objRequest = Nothing
                        myWriter = Nothing
                        objResponse = Nothing
                        responseStream = Nothing
                        post_response = Nothing
                    Catch ex2 As Exception
                    End Try
                Catch ex As Exception
                    errmsg = "Error encrypting card code: " & ex.Message
                    Log_Message(errmsg)
                End Try
                If AES_CARD_CODE <> "" Then success = True
                If debug Then Log_Message("  .. AES_CARD_CODE: " & AES_CARD_CODE)
            End If

            If AES_CARD_NUM <> "" And ENC_CARD_NUM <> "" Then ENC_CARD_NUM = ""
            If AES_CARD_CODE <> "" And ENC_CARD_CODE <> "" Then ENC_CARD_CODE = ""

            ' Store the updated CCA_QUEUE record values to AES_CARD_NUM/AES_CARD_CODE/KEY_ID
            If debug Then Log_Message("  .. success: " & success.ToString)

            ' ==========================
            ' SAVE TRANSACTION
            If success Then
                SqlS = "INSERT INTO PaymentDB.dbo.PAYMENT_QUEUE " &
                    "(CARD_NUM, AMOUNT, EXP_DATE, TEST_MODE, TRAN_TYPE, CARD_CODE, INV_NUM, " &
                    "RESPONSE_CODE, REASON_CODE, REASON_TEXT, AUTH_CODE, TRAN_ID, AVS_CODE, " &
                    "CREATED_BY, ENC_CARD_NUM, COMPLETED, CUST_ID, ENC_CARD_CODE, " &
                    "AES_CARD_NUM, AES_CARD_CODE, KEY_ID) " &
                    "SELECT '" & OBS_CARD_NUM & "'," & AMOUNT.Text & ",'" & EXP_DATE.Text & "','" & IIf(TEST_MODE.Checked = True, "Y", "N") & "','" &
                    TRAN_TYPE.Text & "','" & OBS_CARD_CODE & "','" & INV_NUM.Text & "','" &
                    RESPONSE_CODE & "','" & REASON_CODE & "','" &
                    REASON_TEXT & " ','" & AUTH_CODE & "','" &
                    CCTRAN_ID & "','" & AVS_CODE & "','" &
                    MachineName & "','" & ENC_CARD_NUM & "',GETDATE(),'" & CUST_ID.Text & "','" & ENC_CARD_CODE & "','" &
                    AES_CARD_NUM & "','" & AES_CARD_CODE & "'," & AESKey_Id.ToString.Trim
                If debug Then Log_Message("SAVE TRANSACTION: " & SqlS & vbCrLf)
                Try
                    cmd.CommandText = SqlS
                    returnv = cmd.ExecuteNonQuery()
                    If returnv = 0 Then
                        success = False
                        errmsg = "Problem with storing transaction"
                        Log_Message(errmsg)
                    End If
                Catch ex As Exception
                    success = False
                    errmsg = "Problem with storing transaction: " & ex.Message
                    Log_Message(errmsg)
                End Try
            End If

            ' ==========================
            ' DISPLAY RESULTS
            s = ""
            If RESPONSE_CODE = "1" Then
                s = "Approved"
            ElseIf RESPONSE_CODE = "2" Then
                s = "Declined"
            ElseIf RESPONSE_CODE = "3" Then
                s = "Error"
            End If

            oRESPONSE_CODE.Text = RESPONSE_CODE + " - " + s
            oREASON_CODE.Text = REASON_CODE
            oREASON_TEXT.Text = REASON_TEXT
            oAUTH_CODE.Text = AUTH_CODE
            oTRAN_ID.Text = CCTRAN_ID
            oAVS_CODE.Text = AVS_CODE

            ' Log actions
            Log_Action("CHARGED CARD", OBS_CARD_NUM & ", $" & AMOUNT.Text, s)
            If success Then
                ' Log key action
                SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                       "VALUES (" & Str(AESKey_Id) & ",GETDATE(),'" & UserName & "','" & MachineName & "','Manual Charge')"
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
            End If
        End If

CloseOut:
        ' Set cursor to default
        System.Windows.Forms.Cursor.Current = Cursors.Default

        ' Display a status message
        MSGS.Text = "Authorize.Net Processing Complete."
        If debug And errmsg <> "" Then
            MsgBox(errmsg)
            Log_Message(errmsg)
        End If

        ' Close database and release system resources
        Close_DB()

    End Sub

    Function CheckNull(ByVal Instring As String) As String
        ' Check to see if a string is null
        If Instring Is Nothing Then
            CheckNull = ""
        Else
            CheckNull = Instring
        End If
    End Function

    Private Sub Lookup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lookup.Click

        ' ==========================
        ' DECLARATIONS
        Dim ENC_CARD_NUM, DEC_CARD_NUM, OBS_CARD_NUM, ENC_CARD_CODE, DEC_CARD_CODE, OBS_CARD_CODE As String
        Dim AES_CARD_NUM, AES_CARD_CODE As String
        Dim RESPONSE_CODE, REASON_CODE, REASON_TEXT, AUTH_CODE, CCTRAN_ID, AVS_CODE As String
        Dim REC_CNT As Integer

        ENC_CARD_NUM = ""
        ENC_CARD_CODE = ""
        DEC_CARD_NUM = ""
        DEC_CARD_CODE = ""
        OBS_CARD_NUM = ""
        OBS_CARD_CODE = ""
        REC_CNT = 0
        AES_CARD_NUM = ""
        AES_CARD_CODE = ""
        RESPONSE_CODE = ""
        REASON_CODE = ""
        REASON_TEXT = ""
        AUTH_CODE = ""
        CCTRAN_ID = ""
        AVS_CODE = ""
        errmsg = "Success"

        ' ==========================
        ' RESET OUTPUT
        lCARD_NUM.Text = ""
        lAMOUNT.Text = ""
        lEXP_DATE.Text = ""
        lCARD_CODE.Text = ""
        lTRAN_ID2.Text = ""
        lAUTH_CODE.Text = ""
        lCOMPLETED.Text = ""

        Open_DB()

        ' FIND NUMBER OF RECORDS
        SqlS = "SELECT COUNT(*) " &
            "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
            "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.ROW_ID=Q.JOB_ID " &
            "WHERE "
        If lTRAN_ID.Text <> "" Then
            SqlS = SqlS & "Q.TRAN_ID='" & lTRAN_ID.Text & "' AND "
        End If
        If lINV_NUM.Text <> "" Then
            SqlS = SqlS & "O.X_INVOICE_NUM='" & lINV_NUM.Text & "' "
        End If
        If Mid(SqlS, Len(SqlS) - 4) = " AND " Then
            SqlS = Mid(SqlS, 1, Len(SqlS) - 4)
        End If
        If debug Then Log_Message("FIND NUMBER OF RECORDS: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    REC_CNT = Trim(CheckDBNull(dr(0), enumObjectType.IntType)).ToString
                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            GoTo CloseOut
        End If
        dr.Close()

        If REC_CNT = 0 Then
            MsgBox("The order was not found")
            Log_Message("The order was not found")
        Else
            If REC_CNT = 1 Then
                ' ==========================
                ' RETRIEVE INFORMATION
                SqlS = "SELECT TOP 1 Q.ENC_CARD_NUM, Q.AMOUNT, Q.EXP_DATE, Q.CARD_CODE, Q.TRAN_ID, " &
                "Q.AUTH_CODE, Q.COMPLETED, O.X_INVOICE_NUM, Q.ENC_CARD_CODE, Q.AES_CARD_NUM, Q.AES_CARD_CODE, " &
                "Q.RESPONSE_CODE, Q.REASON_CODE, Q.REASON_TEXT, Q.AUTH_CODE, Q.TRAN_ID, Q.AVS_CODE " &
                "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
                "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.ROW_ID=Q.JOB_ID " &
                "WHERE "
                If lTRAN_ID.Text <> "" Then
                    SqlS = SqlS & "Q.TRAN_ID='" & lTRAN_ID.Text & "' AND "
                End If
                If lINV_NUM.Text <> "" Then
                    SqlS = SqlS & "O.X_INVOICE_NUM='" & lINV_NUM.Text & "' "
                End If
                If Mid(SqlS, Len(SqlS) - 4) = " AND " Then
                    SqlS = Mid(SqlS, 1, Len(SqlS) - 4)
                End If
                SqlS = SqlS & "ORDER BY Q.COMPLETED DESC"
                If debug Then Log_Message("RETRIEVE INFORMATION: " & SqlS)
                cmd.CommandText = SqlS
                dr = cmd.ExecuteReader()
                If Not dr Is Nothing Then
                    While dr.Read()
                        Try
                            ENC_CARD_NUM = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                            lAMOUNT.Text = Format(Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString, "Currency")
                            lEXP_DATE.Text = (dr(2))
                            lCARD_CODE.Text = Trim(CheckDBNull(dr(3), enumObjectType.StrType)).ToString
                            lTRAN_ID2.Text = Trim(CheckDBNull(dr(4), enumObjectType.StrType)).ToString
                            lAUTH_CODE.Text = Trim(CheckDBNull(dr(5), enumObjectType.StrType)).ToString
                            lCOMPLETED.Text = (dr(6))
                            dINV_NUM.Text = Trim(CheckDBNull(dr(7), enumObjectType.StrType)).ToString
                            ENC_CARD_CODE = Trim(CheckDBNull(dr(8), enumObjectType.StrType)).ToString
                            AES_CARD_NUM = Trim(CheckDBNull(dr(9), enumObjectType.StrType))
                            AES_CARD_CODE = Trim(CheckDBNull(dr(10), enumObjectType.StrType))
                            RESPONSE_CODE = Trim(CheckDBNull(dr(11), enumObjectType.StrType))
                            REASON_CODE = Trim(CheckDBNull(dr(12), enumObjectType.StrType))
                            REASON_TEXT = Trim(CheckDBNull(dr(13), enumObjectType.StrType))
                            AUTH_CODE = Trim(CheckDBNull(dr(14), enumObjectType.StrType))
                            CCTRAN_ID = Trim(CheckDBNull(dr(15), enumObjectType.StrType))
                            AVS_CODE = Trim(CheckDBNull(dr(16), enumObjectType.StrType))
                        Catch ex As Exception
                            errmsg = errmsg & "Error reading record. " & ex.ToString
                            Log_Message(errmsg)
                        End Try
                    End While
                Else
                    errmsg = errmsg & "The record was not found."
                    Log_Message(errmsg)
                    dr.Close()
                    GoTo CloseOut
                End If
                dr.Close()

                If ENC_CARD_NUM <> "" Then
                    DEC_CARD_NUM = des.Decrypt(ENC_CARD_NUM)
                    lCARD_NUM.Text = DEC_CARD_NUM
                Else
                    If AES_CARD_NUM = "" Then
                        MsgBox("The order was not found")
                        Log_Message("The order was not found")
                    End If
                End If

                If ENC_CARD_CODE <> "" Then
                    DEC_CARD_CODE = des.Decrypt(ENC_CARD_CODE)
                    lCARD_CODE.Text = DEC_CARD_CODE
                Else
                    If AES_CARD_CODE = "" Then
                        MsgBox("The card security code was not found")
                        Log_Message("The card security code was not found")
                    End If
                End If
            Else
                MsgBox(REC_CNT.ToString & " transactions were found with this invoice number/transaction id.  Press the 'OK' button to see the valid one")
                ' ==========================
                ' RETRIEVE INFORMATION
                SqlS = "SELECT TOP 1 Q.ENC_CARD_NUM, Q.AMOUNT, Q.EXP_DATE, Q.CARD_CODE, Q.TRAN_ID, " &
                "Q.AUTH_CODE, Q.COMPLETED, O.X_INVOICE_NUM, Q.ENC_CARD_CODE, Q.AES_CARD_NUM, Q.AES_CARD_CODE, " &
                "Q.RESPONSE_CODE, Q.REASON_CODE, Q.REASON_TEXT, Q.AUTH_CODE, Q.TRAN_ID, Q.AVS_CODE " &
                "FROM PaymentDB.dbo.PAYMENT_QUEUE Q " &
                "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.ROW_ID=Q.JOB_ID " &
                "WHERE "
                If lTRAN_ID.Text <> "" Then
                    SqlS = SqlS & "Q.TRAN_ID='" & lTRAN_ID.Text & "' AND "
                End If
                If lINV_NUM.Text <> "" Then
                    SqlS = SqlS & "O.X_INVOICE_NUM='" & lINV_NUM.Text & "' "
                End If
                If Mid(SqlS, Len(SqlS) - 4) = " AND " Then
                    SqlS = Mid(SqlS, 1, Len(SqlS) - 4)
                End If
                SqlS = SqlS & "ORDER BY Q.TRAN_ID DESC"
                If debug Then Log_Message("RETRIEVE INFORMATION: " & SqlS)
                cmd.CommandText = SqlS
                dr = cmd.ExecuteReader()
                If Not dr Is Nothing Then
                    While dr.Read()
                        Try
                            ENC_CARD_NUM = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                            lAMOUNT.Text = Format(Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString, "Currency")
                            lEXP_DATE.Text = (dr(2))
                            lCARD_CODE.Text = Trim(CheckDBNull(dr(3), enumObjectType.StrType)).ToString
                            lTRAN_ID2.Text = Trim(CheckDBNull(dr(4), enumObjectType.StrType)).ToString
                            lAUTH_CODE.Text = Trim(CheckDBNull(dr(5), enumObjectType.StrType)).ToString
                            lCOMPLETED.Text = (dr(6))
                            dINV_NUM.Text = Trim(CheckDBNull(dr(7), enumObjectType.StrType)).ToString
                            ENC_CARD_CODE = Trim(CheckDBNull(dr(8), enumObjectType.StrType)).ToString
                            AES_CARD_NUM = Trim(CheckDBNull(dr(9), enumObjectType.StrType))
                            AES_CARD_CODE = Trim(CheckDBNull(dr(10), enumObjectType.StrType))
                            RESPONSE_CODE = Trim(CheckDBNull(dr(11), enumObjectType.StrType))
                            REASON_CODE = Trim(CheckDBNull(dr(12), enumObjectType.StrType))
                            REASON_TEXT = Trim(CheckDBNull(dr(13), enumObjectType.StrType))
                            AUTH_CODE = Trim(CheckDBNull(dr(14), enumObjectType.StrType))
                            CCTRAN_ID = Trim(CheckDBNull(dr(15), enumObjectType.StrType))
                            AVS_CODE = Trim(CheckDBNull(dr(16), enumObjectType.StrType))
                        Catch ex As Exception
                            errmsg = errmsg & "Error reading record. " & ex.ToString
                            Log_Message(errmsg)
                        End Try
                    End While
                Else
                    errmsg = errmsg & "The record was not found."
                    Log_Message(errmsg)
                    dr.Close()
                    GoTo CloseOut
                End If
                dr.Close()
            End If
            If debug Then
                Log_Message(" .. RESPONSE_CODE: " & RESPONSE_CODE)
                Log_Message(" .. ENC_CARD_NUM: " & ENC_CARD_NUM)
                Log_Message(" .. ENC_CARD_CODE: " & ENC_CARD_CODE)
                Log_Message(" .. AES_CARD_NUM: " & AES_CARD_NUM)
                Log_Message(" .. AES_CARD_CODE: " & AES_CARD_CODE & vbCrLf)
            End If

            ' Decode card number
            If AES_CARD_NUM = "" Then
                ' Decode DES encrypted field
                If ENC_CARD_NUM <> "" Then
                    DEC_CARD_NUM = des.Decrypt(ENC_CARD_NUM)
                    lCARD_NUM.Text = DEC_CARD_NUM
                Else
                    MsgBox("The order was not found")
                    Log_Message("The order was not found")
                End If
            Else
                ' Use web service to decode AES encrypted field
                ' Set parameters
                post_values.Clear()
                post_values.Add("input", AES_CARD_NUM)
                post_values.Add("key", AESKey)
                post_values.Add("Debug", sdebug)
                Dim post_string As String = ""
                For Each field As KeyValuePair(Of String, String) In post_values
                    post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                Next
                post_string = Strings.Left(post_string, Len(post_string) - 1)
                If debug Then Log_Message("  .. post_string: " & post_string)

                Try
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
                    Dim xdoc As New XmlDocument
                    xdoc.LoadXml(post_response)
                    DEC_CARD_NUM = xdoc.InnerText
                Catch ex As Exception
                    errmsg = "Error calling service: " & ex.Message
                End Try

                If debug Then Log_Message("  .. DEC_CARD_NUM: " & DEC_CARD_NUM)
                lCARD_NUM.Text = DEC_CARD_NUM
            End If

            ' Decode card code
            If AES_CARD_CODE = "" Then
                ' Decode DES encrypted field
                If ENC_CARD_CODE <> "" Then
                    DEC_CARD_CODE = des.Decrypt(ENC_CARD_CODE)
                    lCARD_CODE.Text = DEC_CARD_CODE
                Else
                    MsgBox("The card security code was not found")
                    Log_Message("The card security code was not found")
                End If
            Else
                ' Use web service to decode AES encrypted field
                ' Set parameters
                post_values.Clear()
                post_values.Add("input", AES_CARD_CODE)
                post_values.Add("key", AESKey)
                post_values.Add("Debug", sdebug)
                Dim post_string As String = ""
                For Each field As KeyValuePair(Of String, String) In post_values
                    post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
                Next
                post_string = Strings.Left(post_string, Len(post_string) - 1)
                If debug Then Log_Message("  .. post_string: " & post_string)

                Try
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
                    Dim xdoc As New XmlDocument
                    xdoc.LoadXml(post_response)
                    DEC_CARD_CODE = xdoc.InnerText
                Catch ex As Exception
                    errmsg = "Error calling service: " & ex.Message
                End Try

                If debug Then Log_Message("  .. DEC_CARD_CODE: " & DEC_CARD_CODE)
                lCARD_CODE.Text = DEC_CARD_CODE
            End If

            Dim s As String
            s = ""
            If RESPONSE_CODE = "1" Then
                s = "Approved"
            ElseIf RESPONSE_CODE = "2" Then
                s = "Declined"
            ElseIf RESPONSE_CODE = "3" Then
                s = "Error"
            End If

            oRESPONSE_CODE.Text = RESPONSE_CODE + " - " + s
            oREASON_CODE.Text = REASON_CODE
            oREASON_TEXT.Text = REASON_TEXT
            oAUTH_CODE.Text = AUTH_CODE
            oTRAN_ID.Text = CCTRAN_ID
            oAVS_CODE.Text = AVS_CODE

        End If

CloseOut:
        If debug And errmsg <> "" Then
            Log_Message(errmsg)
            MsgBox(errmsg)
        End If

        ' Log action
        If errmsg = "" Then errmsg = "Success"

        If errmsg = "Success" And (ENC_CARD_NUM <> "") Then
            ' Log action
            SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                   "VALUES (" & Str(AESKey_Id) & ",GETDATE(),'" & UserName.ToUpper & "','" & MachineName.ToUpper & "','Decrypted inv # " & lINV_NUM.Text & "')"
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
        End If

        OBS_CARD_NUM = lCARD_NUM.Text
        OBS_CARD_NUM = Mid(OBS_CARD_NUM, 1, 7) & "..."
        OBS_CARD_CODE = "XXX"
        Log_Action("LOOKED UP CARD", OBS_CARD_NUM, errmsg)

        Close_DB()

        lTRAN_ID.Text = ""
        lINV_NUM.Text = ""

    End Sub

    Private Sub DebugToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DebugToolStripMenuItem.Click
        If debug = True Then
            sdebug = "N"
            debug = False
            DebugToolStripMenuItem.Checked = False
        Else
            sdebug = "Y"
            debug = True
            DebugToolStripMenuItem.Checked = True
        End If
    End Sub

    Private Sub Decrypt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Decrypt.Click

        ' Declarations
        Dim OBS_CARD_NUM, TempCardNum, AES_CARD_NUM As String
        TempCardNum = ""
        errmsg = "Success"

        ' Open database
        Open_DB()

        ' Decrypt the number using DES
        Try
            TempCardNum = des.Decrypt(eCARD_NUM.Text)
        Catch ex As Exception
            errmsg = errmsg & "Error reading record using DES. " & ex.ToString
            TempCardNum = eCARD_NUM.Text
        End Try

        ' Decrypt the number using current AES key
        If Not IsNumeric(TempCardNum) And AESKey <> "" Then
            AES_CARD_NUM = eCARD_NUM.Text
            ' Set parameters
            post_values.Clear()
            post_values.Add("input", AES_CARD_NUM)
            post_values.Add("key", AESKey)
            post_values.Add("Debug", sdebug)
            Dim post_string As String = ""
            For Each field As KeyValuePair(Of String, String) In post_values
                post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
            Next
            post_string = Strings.Left(post_string, Len(post_string) - 1)
            If debug Then Log_Message("  .. post_string: " & post_string)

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
            Dim xdoc As New XmlDocument
            xdoc.LoadXml(post_response)
            TempCardNum = xdoc.InnerText
            If debug Then Log_Message("  .. TempCardNum: " & TempCardNum)

            If IsNumeric(TempCardNum) Then
                ' Log action
                SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                       "VALUES (" & Str(AESKey_Id) & ",GETDATE(),'" & UserName.ToUpper & "','" & MachineName.ToUpper & "','Decrypted card num')"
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
            End If

        End If

        ' Log action
        dCARD_NUM.Text = TempCardNum
        OBS_CARD_NUM = dCARD_NUM.Text
        OBS_CARD_NUM = Mid(OBS_CARD_NUM, 1, 7) & "..."
        Log_Action("DECRYPTED CARD", OBS_CARD_NUM, errmsg)

        Close_DB()

    End Sub

    Private Sub ConvertLogToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertLogToolStripMenuItem.Click
        ' This is a one-time function to move all of the CC_LOG entries into CCA_QUEUE

        ' ==========================
        ' DECLARATIONS
        Dim errmsg As String
        Dim CARD_NUM, AMOUNT, EXP_DATE, TEST_MODE, TRAN_TYPE, CARD_CODE As String
        Dim CUST_ID, INV_NUM, RESPONSE_CODE, REASON_CODE, REASON_TEXT, AUTH_CODE As String
        Dim TRAN_ID, AVS_CODE, CREATED_DT, CREATED_BY, ENC_CARD_NUM As String

        ' Database declarations
        Dim con2 As SqlConnection
        Dim cmd2 As SqlCommand
        Dim SqlS As String
        Dim ConnS As String
        Dim returnv As Integer

        ' ==========================
        ' OPEN DATABASE
        SqlS = ""
        ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;Min Pool Size=1;Max Pool Size=2;Connect Timeout=10;database=reports"
        Open_DB()
        errmsg = OpenDBConnection(ConnS, con, cmd)
        errmsg = OpenDBConnection(ConnS, con2, cmd2)
        If errmsg <> "" Then
            Log_Message(errmsg)
            GoTo CloseOut
        End If

        ' ==========================
        ' TRANSLATE INFORMATION
        SqlS = "SELECT CARD_NUM,CAST(AMOUNT AS VARCHAR),CAST(EXP_DATE AS VARCHAR),TEST_MODE,TRAN_TYPE,CARD_CODE," &
        "CUST_ID,INV_NUM,RESPONSE_CODE,REASON_CODE,REASON_TEXT,AUTH_CODE," &
        "TRAN_ID,AVS_CODE,CONVERT(VARCHAR,CREATED,120),CREATED_BY " &
        "FROM reports.dbo.CC_LOG C " &
        "WHERE NOT EXISTS " &
        "(SELECT TRAN_ID FROM PaymentDB.dbo.PAYMENT_QUEUE WHERE TRAN_ID=C.TRAN_ID)"
        If debug Then Log_Message("TRANSLATE INFORMATION: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    ' Retrieve a record from CC_LOG
                    CARD_NUM = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                    AMOUNT = Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString
                    EXP_DATE = Trim(CheckDBNull(dr(2), enumObjectType.StrType)).ToString
                    TEST_MODE = Trim(CheckDBNull(dr(3), enumObjectType.StrType)).ToString
                    TRAN_TYPE = Trim(CheckDBNull(dr(4), enumObjectType.StrType)).ToString
                    CARD_CODE = Trim(CheckDBNull(dr(5), enumObjectType.StrType)).ToString
                    CUST_ID = Trim(CheckDBNull(dr(6), enumObjectType.StrType)).ToString
                    INV_NUM = Trim(CheckDBNull(dr(7), enumObjectType.StrType)).ToString
                    RESPONSE_CODE = Trim(CheckDBNull(dr(8), enumObjectType.StrType)).ToString
                    REASON_CODE = Trim(CheckDBNull(dr(9), enumObjectType.StrType)).ToString
                    REASON_TEXT = Trim(CheckDBNull(dr(10), enumObjectType.StrType)).ToString
                    AUTH_CODE = Trim(CheckDBNull(dr(11), enumObjectType.StrType)).ToString
                    TRAN_ID = Trim(CheckDBNull(dr(12), enumObjectType.StrType)).ToString
                    AVS_CODE = Trim(CheckDBNull(dr(13), enumObjectType.StrType)).ToString
                    CREATED_DT = Trim(CheckDBNull(dr(14), enumObjectType.StrType)).ToString
                    CREATED_BY = Trim(CheckDBNull(dr(15), enumObjectType.StrType)).ToString

                    ' Encrypt/obscure card
                    ENC_CARD_NUM = des.Encrypt(CARD_NUM)
                    CARD_NUM = Mid(CARD_NUM, 1, 7) & "..."

                    ' Create a new record in CCA_QUEUE
                    SqlS = "INSERT INTO PaymentDB.dbo.PAYMENT_QUEUE " &
                         "(CARD_NUM, AMOUNT, EXP_DATE, TEST_MODE, TRAN_TYPE, CARD_CODE, INV_NUM, " &
                         "RESPONSE_CODE, REASON_CODE, REASON_TEXT, AUTH_CODE, TRAN_ID, AVS_CODE, " &
                         "CREATED_BY, ENC_CARD_NUM, COMPLETED) " &
                         "SELECT '" & CARD_NUM & "'," & AMOUNT & ",'" & EXP_DATE & "','" & TEST_MODE & "','" &
                         TRAN_TYPE & "','" & CARD_CODE & "','" & INV_NUM & "','" &
                         RESPONSE_CODE & "','" & REASON_CODE & "','" &
                         REASON_TEXT & " ','" & AUTH_CODE & "','" &
                         TRAN_ID & "','" & AVS_CODE & "','" &
                         CREATED_BY & "','" & ENC_CARD_NUM & "','" & CREATED_DT & "'"
                    If debug Then Log_Message("Create a new record in CCA_QUEUE: " & SqlS)
                    Try
                        cmd2.CommandText = SqlS
                        returnv = cmd2.ExecuteNonQuery()
                        If returnv = 0 Then
                            errmsg = "Problem with storing transaction"
                            Log_Message(errmsg)
                        End If
                    Catch ex As Exception
                        errmsg = "Problem with storing transaction: " & ex.Message
                        Log_Message(errmsg)
                    End Try
                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            GoTo CloseOut
        End If
        dr.Close()

CloseOut:
        ' ============================================
        ' Close database connections
        Try
            con2.Dispose()
            con2 = Nothing
            cmd2.Dispose()
            cmd2 = Nothing
        Catch ex As Exception
            errmsg = errmsg & "Unable to close objects: " & ex.ToString
            Log_Message(errmsg)
        End Try
        Close_DB()

        If debug And errmsg <> "" Then
            MsgBox(errmsg)
            Log_Message(errmsg)
        End If

    End Sub

    Private Sub ConvertSiebelToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertSiebelToolStripMenuItem.Click
        ' This is a one-time function to encrypt any plaintext credit card numbers
        ' stored in Siebel

        ' ==========================
        ' DECLARATIONS
        Dim errmsg As String
        Dim CARD_NUM, EXP_DATE, TRAN_TYPE As String
        Dim CUST_ID, INV_NUM, AUTH_CODE As String
        Dim TRAN_ID, CREATED_DT, CREATED_BY, ENC_CARD_NUM As String
        Dim ROW_ID, JOB_ID, CON_ID, MS_IDENT As String
        Dim success As Boolean

        ' Database declarations
        Dim con2 As SqlConnection
        Dim cmd2 As SqlCommand
        Dim dr2 As SqlDataReader
        Dim con3 As SqlConnection
        Dim cmd3 As SqlCommand
        Dim SqlS As String
        Dim ConnS As String
        Dim returnv As Integer

        ' ==========================
        ' OPEN DATABASE
        SqlS = ""
        ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;Min Pool Size=1;Max Pool Size=2;Connect Timeout=10;database=reports"
        Open_DB()
        errmsg = OpenDBConnection(ConnS, con2, cmd2)
        errmsg = OpenDBConnection(ConnS, con3, cmd3)
        If errmsg <> "" Then
            Log_Message(errmsg)
            GoTo CloseOut
        End If
        Application.DoEvents()

        ' ==========================
        ' TRANSLATE INFORMATION
        SqlS = "SELECT X.ATTRIB_42 AS CARD_NUM, O.ROW_ID AS JOB_ID, X.ATTRIB_29 AS CREATED_DT, X.ATTRIB_41 AS TRAN_ID, " &
        "X.ATTRIB_40 AS TRAN_TYPE, O.CRDT_CRD_APPR_CD, CONVERT(VARCHAR,O.CRDT_CRD_EXP_DT,101) AS EXP_DATE, " &
        "O.X_INVOICE_NUM AS INV_NUM, X.ROW_ID AS UPD_ID, O.ACCNT_ID AS CUST_ID, O.CONTACT_ID AS CON_ID, E.LOGIN " &
        "FROM OrderDB.dbo.ORDERS_X X " &
        "LEFT OUTER JOIN OrderDB.dbo.ORDERS O ON O.ROW_ID=X.PAR_ROW_ID " &
        "LEFT OUTER JOIN siebeldb.dbo.S_EMPLOYEE E ON E.ROW_ID=O.CREATED_BY " &
        "WHERE X.ATTRIB_42 IS NOT NULL AND LEN(X.ATTRIB_42)<20"
        Log_Message("Reports: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    success = False

                    ' Retrieve a record from CC_LOG
                    CARD_NUM = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                    JOB_ID = Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString
                    CREATED_DT = Trim(CheckDBNull(dr(2), enumObjectType.StrType)).ToString
                    TRAN_ID = Trim(CheckDBNull(dr(3), enumObjectType.StrType)).ToString
                    TRAN_TYPE = Trim(CheckDBNull(dr(4), enumObjectType.StrType)).ToString
                    AUTH_CODE = Trim(CheckDBNull(dr(5), enumObjectType.StrType)).ToString
                    EXP_DATE = Trim(CheckDBNull(dr(6), enumObjectType.StrType)).ToString
                    INV_NUM = Trim(CheckDBNull(dr(7), enumObjectType.StrType)).ToString
                    ROW_ID = Trim(CheckDBNull(dr(8), enumObjectType.StrType)).ToString
                    CUST_ID = Trim(CheckDBNull(dr(9), enumObjectType.StrType)).ToString
                    CON_ID = Trim(CheckDBNull(dr(10), enumObjectType.StrType)).ToString
                    CREATED_BY = Trim(CheckDBNull(dr(11), enumObjectType.StrType)).ToString
                    MSGS.Text = "Processing " & JOB_ID

                    ' Encrypt/obscure card
                    ENC_CARD_NUM = des.Encrypt(CARD_NUM)
                    CARD_NUM = Mid(CARD_NUM, 1, 7) & "..."

                    ' See if the transaction is already in the system and log it
                    SqlS = "SELECT TOP 1 MS_IDENT " &
                    "FROM PaymentDB.dbo.PAYMENT_QUEUE " &
                    "WHERE TRAN_ID='" & TRAN_ID & "' AND JOB_ID='" & JOB_ID & "'"
                    If debug Then Log_Message("QUERY CCA_QUEUE: " & SqlS)
                    cmd2.CommandText = SqlS
                    dr2 = cmd2.ExecuteReader()
                    If Not dr2 Is Nothing Then
                        MS_IDENT = ""
                        While dr2.Read()
                            Try
                                MS_IDENT = Trim(CheckDBNull(dr2(0), enumObjectType.StrType)).ToString
                                ' If record found, update it
                                If MS_IDENT <> "" Then
                                    SqlS = "UPDATE PaymentDB.dbo.PAYMENT_QUEUE " &
                                    "SET CARD_NUM='" & CARD_NUM & "', ENC_CARD_NUM='" & ENC_CARD_NUM & "' " &
                                    "WHERE MS_IDENT=" & MS_IDENT
                                    If debug Then Log_Message("UPDATE CCA_QUEUE: " & SqlS)
                                    Try
                                        cmd3.CommandText = SqlS
                                        returnv = cmd3.ExecuteNonQuery()
                                        If returnv = 0 Then
                                            errmsg = "Problem with updating transaction"
                                        End If
                                    Catch ex As Exception
                                        errmsg = "Problem with updating transaction: " & ex.Message
                                    End Try
                                    success = True
                                End If
                            Catch ex As Exception
                                errmsg = "Problem with locating transaction: " & ex.Message
                                Log_Message(errmsg)
                            End Try
                        End While
                        If MS_IDENT = "" Then
                            ' If record NOT found, insert it
                            SqlS = "INSERT INTO PaymentDB.dbo.PAYMENT_QUEUE " &
                                 "(CARD_NUM, AMOUNT, EXP_DATE, TEST_MODE, TRAN_TYPE, INV_NUM, " &
                                 "AUTH_CODE, TRAN_ID, " &
                                 "CREATED_BY, ENC_CARD_NUM, COMPLETED) " &
                                 "SELECT '" & CARD_NUM & "',NULL,'" & EXP_DATE & "','N','" &
                                 TRAN_TYPE & "','" & INV_NUM & "','" &
                                 AUTH_CODE & "','" &
                                 TRAN_ID & "','" &
                                 CREATED_BY & "','" & ENC_CARD_NUM & "','" & CREATED_DT & "'"
                            If debug Then Log_Message("INSERT CCA_QUEUE: " & SqlS)
                            Try
                                cmd3.CommandText = SqlS
                                returnv = cmd3.ExecuteNonQuery()
                                If returnv = 0 Then
                                    errmsg = "Problem with storing transaction"
                                    Log_Message(errmsg)
                                End If
                            Catch ex As Exception
                                errmsg = "Problem with storing transaction: " & ex.Message
                                Log_Message(errmsg)
                            End Try
                            success = True
                        End If
                    End If
                    dr2.Close()

                    ' Update record in Siebel
                    If success Then
                        SqlS = "UPDATE OrderDB.dbo.ORDERS_X " &
                        "SET ATTRIB_42='" & ENC_CARD_NUM & "' WHERE ROW_ID='" & ROW_ID & "'"
                        If debug Then Log_Message("UPDATE S_ORDER_X: " & SqlS)
                        Try
                            cmd3.CommandText = SqlS
                            returnv = cmd3.ExecuteNonQuery()
                            If returnv = 0 Then
                                errmsg = "Problem with updating Siebel"
                                Log_Message(errmsg)
                            End If
                        Catch ex As Exception
                            errmsg = "Problem with updating Siebel: " & ex.Message
                            Log_Message(errmsg)
                        End Try
                    End If

                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            GoTo CloseOut
        End If
        dr.Close()

CloseOut:
        ' ============================================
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

        If debug And errmsg <> "" Then
            MsgBox(errmsg)
        End If
    End Sub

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

    Private Sub ConvertReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertReportsToolStripMenuItem.Click
        ' This is a one-time function to encrypt any plaintext credit card numbers
        ' stored in Siebel

        ' ==========================
        ' DECLARATIONS
        Dim errmsg As String
        Dim CARD_NUM, EXP_DATE, TRAN_TYPE As String
        Dim CUST_ID, INV_NUM, AUTH_CODE As String
        Dim TRAN_ID, CREATED_DT, CREATED_BY, ENC_CARD_NUM As String
        Dim ROW_ID, JOB_ID, CON_ID, MS_IDENT As String
        Dim success As Boolean

        ' Database declarations
        Dim con2 As SqlConnection
        Dim cmd2 As SqlCommand
        Dim dr2 As SqlDataReader
        Dim con3 As SqlConnection
        Dim cmd3 As SqlCommand
        Dim SqlS As String
        Dim ConnS As String
        Dim returnv As Integer

        ' ==========================
        ' OPEN DATABASE
        SqlS = ""
        ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;Min Pool Size=1;Max Pool Size=2;Connect Timeout=10;database=reports"
        Open_DB()
        errmsg = OpenDBConnection(ConnS, con2, cmd2)
        errmsg = OpenDBConnection(ConnS, con3, cmd3)
        If errmsg <> "" Then
            Log_Message(errmsg)
            GoTo CloseOut
        End If
        Application.DoEvents()

        ' ==========================
        ' TRANSLATE INFORMATION
        SqlS = "SELECT X.ATTRIB_42 AS CARD_NUM, O.ROW_ID AS JOB_ID, X.ATTRIB_29 AS CREATED_DT, X.ATTRIB_41 AS TRAN_ID, " &
        "X.ATTRIB_40 AS TRAN_TYPE, O.CRDT_CRD_APPR_CD, CONVERT(VARCHAR,O.CRDT_CRD_EXP_DT,101) AS EXP_DATE, " &
        "O.X_INVOICE_NUM AS INV_NUM, X.ROW_ID AS UPD_ID, O.ACCNT_ID AS CUST_ID, O.CONTACT_ID AS CON_ID, E.LOGIN " &
        "FROM reports.dbo.S_ORDER_X X " &
        "LEFT OUTER JOIN reports.dbo.S_ORDER O ON O.ROW_ID=X.PAR_ROW_ID " &
        "LEFT OUTER JOIN siebeldb.dbo.S_EMPLOYEE E ON E.ROW_ID=O.CREATED_BY " &
        "WHERE X.ATTRIB_42 IS NOT NULL AND LEN(X.ATTRIB_42)<20"
        If debug Then Log_Message("QUERY S_ORDER_X: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    success = False

                    ' Retrieve a record from CC_LOG
                    CARD_NUM = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                    JOB_ID = Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString
                    CREATED_DT = Trim(CheckDBNull(dr(2), enumObjectType.StrType)).ToString
                    TRAN_ID = Trim(CheckDBNull(dr(3), enumObjectType.StrType)).ToString
                    TRAN_TYPE = Trim(CheckDBNull(dr(4), enumObjectType.StrType)).ToString
                    AUTH_CODE = Trim(CheckDBNull(dr(5), enumObjectType.StrType)).ToString
                    EXP_DATE = Trim(CheckDBNull(dr(6), enumObjectType.StrType)).ToString
                    INV_NUM = Trim(CheckDBNull(dr(7), enumObjectType.StrType)).ToString
                    ROW_ID = Trim(CheckDBNull(dr(8), enumObjectType.StrType)).ToString
                    CUST_ID = Trim(CheckDBNull(dr(9), enumObjectType.StrType)).ToString
                    CON_ID = Trim(CheckDBNull(dr(10), enumObjectType.StrType)).ToString
                    CREATED_BY = Trim(CheckDBNull(dr(11), enumObjectType.StrType)).ToString
                    MSGS.Text = "Processing " & JOB_ID

                    ' Encrypt/obscure card
                    ENC_CARD_NUM = des.Encrypt(CARD_NUM)
                    CARD_NUM = Mid(CARD_NUM, 1, 7) & "..."

                    ' See if the transaction is already in the system and log it
                    SqlS = "SELECT TOP 1 MS_IDENT " &
                    "FROM PaymentDB.dbo.PAYMENT_QUEUE " &
                    "WHERE TRAN_ID='" & TRAN_ID & "' AND JOB_ID='" & JOB_ID & "'"
                    If debug Then Log_Message("QUERY CCA_QUEUE: " & SqlS)
                    cmd2.CommandText = SqlS
                    dr2 = cmd2.ExecuteReader()
                    If Not dr2 Is Nothing Then
                        MS_IDENT = ""
                        While dr2.Read()
                            Try
                                MS_IDENT = Trim(CheckDBNull(dr2(0), enumObjectType.StrType)).ToString
                                ' If record found, update it
                                If MS_IDENT <> "" Then
                                    success = True
                                End If
                            Catch ex As Exception
                                errmsg = "Problem with locating transaction: " & ex.Message
                                Log_Message(errmsg)
                            End Try
                        End While
                        If MS_IDENT = "" Then
                            ' If record NOT found, insert it
                            SqlS = "INSERT INTO PaymentDB.dbo.PAYMENT_QUEUE " &
                                 "(CARD_NUM, AMOUNT, EXP_DATE, TEST_MODE, TRAN_TYPE, INV_NUM, " &
                                 "AUTH_CODE, TRAN_ID, " &
                                 "CREATED_BY, ENC_CARD_NUM, COMPLETED) " &
                                 "SELECT '" & CARD_NUM & "',NULL,'" & EXP_DATE & "','N','" &
                                 TRAN_TYPE & "','" & INV_NUM & "','" &
                                 AUTH_CODE & "','" &
                                 TRAN_ID & "','" &
                                 CREATED_BY & "','" & ENC_CARD_NUM & "','" & CREATED_DT & "'"
                            If debug Then Log_Message("INSERT CCA_QUEUE: " & SqlS)
                            Try
                                cmd3.CommandText = SqlS
                                returnv = cmd3.ExecuteNonQuery()
                                If returnv = 0 Then
                                    errmsg = "Problem with storing transaction"
                                    Log_Message(errmsg)
                                End If
                            Catch ex As Exception
                                errmsg = "Problem with storing transaction: " & ex.Message
                                Log_Message(errmsg)
                            End Try
                            success = True
                        End If
                    End If
                    dr2.Close()

                    ' Update record in Siebel
                    If success Then
                        SqlS = "UPDATE reports.dbo.S_ORDER_X " &
                        "SET ATTRIB_42='" & ENC_CARD_NUM & "' WHERE ROW_ID='" & ROW_ID & "'"
                        If debug Then Log_Message("UPDATE S_ORDER_X: " & SqlS)
                        Try
                            cmd3.CommandText = SqlS
                            returnv = cmd3.ExecuteNonQuery()
                            If returnv = 0 Then
                                errmsg = "Problem with updating Siebel"
                                Log_Message(errmsg)
                            End If
                        Catch ex As Exception
                            errmsg = "Problem with updating Siebel: " & ex.Message
                            Log_Message(errmsg)
                        End Try
                    End If

                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            GoTo CloseOut
        End If
        dr.Close()

CloseOut:
        ' ============================================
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

        If debug And errmsg <> "" Then
            MsgBox(errmsg)
        End If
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

    Public Sub writeoutput(ByVal fs As StreamWriter, ByVal instring As String)
        ' This function writes a line to a previously opened streamwriter, and then flushes it
        ' promptly.  This assists in debugging services
        fs.WriteLine(instring)
        fs.Flush()
    End Sub

    Public Sub writeoutputfs(ByVal fs As FileStream, ByVal instring As String)
        ' This function writes a line to a previously opened filestream, and then flushes it
        ' promptly.  This assists in debugging services
        fs.Write(StringToBytes(instring), 0, Len(instring))
        fs.Write(StringToBytes(vbCrLf), 0, 2)
        fs.Flush()
    End Sub

    Sub Log_Message(ByVal Msg As String)
        'writeoutputfs(fs, MachineName & "/" & UserName & " at " & Now.ToString() & ":")
        writeoutputfs(fs, Msg)
        'writeoutputfs(fs, "")
    End Sub

    Sub Log_Action(ByVal ACTION As String, ByVal DATA As String, ByVal RESULT As String)

        ' PREPARE DATA
        ACTION = Trim(Strings.Left(ACTION, 50))
        DATA = Trim(Strings.Left(DATA, 50))
        RESULT = Trim(Strings.Left(RESULT, 100))

        ' LOG ACTION PERFORMED
        SqlS = "INSERT INTO PaymentDB.dbo.PAYMENT_ACTIONS " &
            "(USER_NAME, MACHINE_NAME, TIMESTAMP, ACTION, DATA, RESULT) " &
            "VALUES ('" & UserName & "', '" & MachineName & "',GETDATE(),'" & ACTION & "','" & DATA & "','" &
            RESULT & "')"
        If debug Then Log_Message("SqlS: " & SqlS)
        Try
            cmd.CommandText = SqlS
            returnv = cmd.ExecuteNonQuery()
            If returnv = 0 Then
                errmsg = "Problem with storing log entry"
                Log_Message(errmsg)
            End If
        Catch ex As Exception
            errmsg = "Problem with storing log entry: " & ex.Message
            Log_Message(errmsg)
        End Try
    End Sub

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

    Private Sub EncryptCSVToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EncryptCSVToolStripMenuItem.Click
        ' This is a one-time function to encrypt card codes stored in the CCA_QUEUE table

        ' ==========================
        ' DECLARATIONS
        Dim errmsg As String
        Dim MS_IDENT, CARD_CODE, ENC_CARD_CODE As String
        Dim JOB_ID As String

        ' Database declarations
        Dim con2 As SqlConnection
        Dim cmd2 As SqlCommand
        Dim dr2 As SqlDataReader
        Dim con3 As SqlConnection
        Dim cmd3 As SqlCommand
        Dim SqlS As String
        Dim ConnS As String
        Dim returnv As Integer

        ' ==========================
        ' OPEN DATABASE
        SqlS = ""
        ConnS = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;Min Pool Size=1;Max Pool Size=2;Connect Timeout=10;database=reports"
        Open_DB()
        errmsg = OpenDBConnection(ConnS, con2, cmd2)
        errmsg = OpenDBConnection(ConnS, con3, cmd3)
        If errmsg <> "" Then
            Log_Message(errmsg)
            GoTo CloseOut
        End If
        Application.DoEvents()

        ' ==========================
        ' TRANSLATE INFORMATION
        SqlS = "SELECT MS_IDENT, CARD_CODE FROM PaymentDB.dbo.PAYMENT_QUEUE WHERE ENC_CARD_CODE IS NULL AND CARD_CODE IS NOT NULL"
        If debug Then Log_Message("QUERY CCA_QUEUE: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    ' Retrieve a record from CCA_QUEUE
                    MS_IDENT = Trim(CheckDBNull(dr(0), enumObjectType.StrType)).ToString
                    CARD_CODE = Trim(CheckDBNull(dr(1), enumObjectType.StrType)).ToString
                    MSGS.Text = "Processing " & MS_IDENT

                    If MS_IDENT <> "" And CARD_CODE <> "" Then
                        ' Encrypt/obscure card
                        ENC_CARD_CODE = des.Encrypt(CARD_CODE)
                        CARD_CODE = "XXX"

                        ' See if the transaction is already in the system and log it
                        SqlS = "SELECT TOP 1 JOB_ID " &
                        "FROM PaymentDB.dbo.PAYMENT_QUEUE " &
                        "WHERE MS_IDENT='" & MS_IDENT & "'"
                        If debug Then Log_Message("QUERY CCA_QUEUE: " & SqlS)
                        cmd2.CommandText = SqlS
                        dr2 = cmd2.ExecuteReader()
                        If Not dr2 Is Nothing Then
                            While dr2.Read()
                                Try
                                    JOB_ID = Trim(CheckDBNull(dr2(0), enumObjectType.StrType)).ToString
                                    ' If record found, update it
                                    If JOB_ID <> "" Then
                                        SqlS = "UPDATE PaymentDB.dbo.PAYMENT_QUEUE " &
                                                 "SET ENC_CARD_CODE='" & ENC_CARD_CODE & "' " &
                                                 "WHERE MS_IDENT=" & MS_IDENT
                                        If debug Then Log_Message("UPDATE CCA_QUEUE: " & SqlS)
                                        Try
                                            cmd3.CommandText = SqlS
                                            returnv = cmd3.ExecuteNonQuery()
                                            If returnv = 0 Then
                                                errmsg = "Problem with updating transaction"
                                                Log_Message(errmsg)
                                            End If
                                        Catch ex As Exception
                                            errmsg = "Problem with updating transaction: " & ex.Message
                                            Log_Message(errmsg)
                                        End Try
                                    End If
                                Catch ex As Exception
                                    errmsg = "Problem with locating transaction: " & ex.Message
                                    Log_Message(errmsg)
                                End Try
                            End While
                        End If
                        dr2.Close()

                    End If
                Catch ex As Exception
                    errmsg = errmsg & "Error reading record. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        Else
            errmsg = errmsg & "The record was not found."
            Log_Message(errmsg)
            dr.Close()
            GoTo CloseOut
        End If
        dr.Close()

CloseOut:
        ' ============================================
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

        If debug And errmsg <> "" Then
            MsgBox(errmsg)
        End If
    End Sub

    Protected Overrides Sub Finalize()
        ' ==========================
        ' CLOSE LOG
        Try
            fs.Flush()
            fs.Close()
            fs.Dispose()
            fs = Nothing
        Catch ex As Exception
        End Try

        MyBase.Finalize()
    End Sub

    Private Sub ManageKeysToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ManageKeysToolStripMenuItem.Click

        Dim aeskeyuserpwd As String = ""
        Dim TryCount As Integer = 0

        ' Verify password
        Dim a As New PwdBox
ReTry:
        a.ShowDialog("Password", "Enter key password", "", aeskeyuserpwd, False)
        If aeskeyuserpwd <> AESKey_Pwd Then
            TryCount = TryCount + 1
            If TryCount < 3 Then
                MsgBox("That was incorrect... please re-enter")
                GoTo ReTry
            Else
                MsgBox("Excessive number of passwords entered - quitting")
            End If
        Else
            ' Show list
            Dim kl As New KeyList
            kl.debug = debug
            kl.deskey = key
            kl.ShowDialog()
            If kl.action = "GetCurrentAESKey" Then
                GetCurrentAESKey()
            End If
        End If

    End Sub

    ' =================================================
    ' AES256 CRYPTOGRAPHY FUNCTIONS
    Private Function GetCurrentAESKey() As String

        Dim aeskeyuserpwd, aseresults As String
        aseresults = ""
        aeskeyuserpwd = ""

        ' ==========================
        ' GET CURRENT KEY ID
        If con Is Nothing Then
            Open_DB()
        End If
        SqlS = "SELECT MS_IDENT FROM PaymentDB.dbo.KEY_LIST WHERE [CURRENT]='Y'"
        If debug Then Log_Message("QUERY KEY_LIST: " & SqlS)
        cmd.CommandText = SqlS
        dr = cmd.ExecuteReader()
        If Not dr Is Nothing Then
            While dr.Read()
                Try
                    AESKey_Id = CheckDBNull(dr(0), enumObjectType.DblType)
                Catch ex As Exception
                    errmsg = errmsg & "Error reading key. " & ex.ToString
                    Log_Message(errmsg)
                End Try
            End While
        End If
        dr.Close()

        ' ==========================
        ' GET KEY AND PASSWORD FOR VALIDATION
        Dim Results, TryCount As Integer
        If AESKey_Id <> 0 Then
            Results = EncryptionHandlers.EncryptionHandlers.GetKeyRecord(AESKey_Id, AESKey, AESKey_Pwd, debug, ConnS)
            If debug Then Log_Message("Key Length Found: " & Str(Results))

            ' Enter key password if key found
            If AESKey_Pwd <> "" Then
ReTry:
                SqlS = ""
                Dim a As New PwdBox
                a.ShowDialog("Password", "Enter key password", "", aeskeyuserpwd, False)
                If aeskeyuserpwd <> AESKey_Pwd Then
                    TryCount = TryCount + 1
                    If TryCount < 3 Then
                        MsgBox("That was incorrect... please re-enter")
                        GoTo ReTry
                    Else
                        MsgBox("Excessive number of passwords entered - quitting")
                        aseresults = "Failure"
                        SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                               "VALUES (" & Str(AESKey_Id) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Access Failure')"
                    End If
                Else
                    MsgBox("Successful login")
                    SqlS = "INSERT INTO PaymentDB.[dbo].[KEY_USAGE] ([KEY_ID],[ACCESS],[CREATED_BY],[MACHINE],[ACTION]) " &
                           "VALUES (" & Str(AESKey_Id) & ",GETDATE(),'" & UserName.ToUpper() & "','" & MachineName & "','Accessed')"
                End If

                ' Log login 
                If SqlS <> "" Then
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
                End If
            Else
                MsgBox("There is no valid key.  You may not view card information until this is created.")
            End If
        Else
            MsgBox("There is no valid key.  You may not view card information until this is created.")
        End If

CloseOut:
        Close_DB()
        If debug And errmsg <> "" Then
            MsgBox(errmsg)
        End If
        Return aseresults

    End Function

End Class


' =================================================
' TripleDES CRYPTOGRAPHY CLASS
Friend Class cTripleDES

    ' define the triple des provider
    Private m_des As New TripleDESCryptoServiceProvider

    ' define the string handler
    Private m_utf8 As New UTF8Encoding

    ' define the local property arrays
    Private m_key() As Byte
    Private m_iv() As Byte
    Private ivt() As Byte = {1, 1, 1, 1, 1, 1, 1, 1}

    ' Database declarations
    Dim ConnS As String = "server=YOUR_DATABASE_SERVER;uid=YOUR_DB_USER;pwd=YOUR_DB_PASSWORD;database=YOUR_DATABASE_NAME;Min Pool Size=1;Max Pool Size=2"
    Dim con As SqlConnection
    Dim cmd As SqlCommand
    Dim dr As SqlDataReader
    Dim SqlS As String
    Dim returnv As Integer
    Dim errmsg As String

    ' Logging
    Dim fs As FileStream
    Dim logfile As String
    Dim UserName As String = Environment.UserName
    Dim MachineName As String = Environment.MachineName

    Private Sub Enter_Login()
        Dim pwd As String
        Dim ofs As String
        Dim i As Integer

ReTry:
        'pwd = InputBox("Enter username", "Login", "", 100, 100)
        pwd = "YOUR_ENCRYPTION_USERNAME"
        ivt = ASCIIEncoding.ASCII.GetBytes(pwd)

        'ofs = InputBox("Enter password", "Login", "", 100, 100)
        ofs = "YOUR_ENCRYPTION_OFFSET"
        Try
            If IsNumeric(ofs) Then
                For i = 0 To ivt.Length - 1
                    ivt(i) = ivt(i) + Val(ofs)
                Next
            End If
        Catch ex As Exception
            MsgBox("That was incorrect... please re-enter")
            GoTo ReTry
        End Try
    End Sub

    Public Sub New(ByVal key() As Byte)
        Me.m_key = key
        Enter_Login()
        Me.m_iv = ivt
    End Sub

    Public Function Encrypt(ByVal input() As Byte) As Byte()
        Return Transform(input, m_des.CreateEncryptor(m_key, m_iv))
    End Function

    Public Function Decrypt(ByVal input() As Byte) As Byte()
        Return Transform(input, m_des.CreateDecryptor(m_key, m_iv))
    End Function

    Public Function Encrypt(ByVal text As String) As String
        Dim input() As Byte = m_utf8.GetBytes(text)
        Dim output() As Byte = Transform(input, m_des.CreateEncryptor(m_key, m_iv))
        Return Convert.ToBase64String(output)
    End Function

    Public Function Decrypt(ByVal text As String) As String
        Dim input() As Byte = Convert.FromBase64String(text)
        Dim output() As Byte = Transform(input, m_des.CreateDecryptor(m_key, m_iv))
        Return m_utf8.GetString(output)
    End Function

    Private Function Transform(ByVal input() As Byte,
        ByVal CryptoTransform As ICryptoTransform) As Byte()

        ' create the necessary streams
        Dim memStream As MemoryStream = New MemoryStream
        Dim cryptStream As CryptoStream = New CryptoStream(memStream, CryptoTransform, CryptoStreamMode.Write)

        ' transform the bytes as requested
        cryptStream.Write(input, 0, input.Length)
        cryptStream.FlushFinalBlock()

        ' Read the memory stream and convert it back into byte array
        memStream.Position = 0
        Dim result(CType(memStream.Length - 1, System.Int32)) As Byte
        memStream.Read(result, 0, CType(result.Length, System.Int32))

        ' close and release the streams
        memStream.Close()
        cryptStream.Close()

        ' hand back the encrypted buffer
        Return result
    End Function

End Class