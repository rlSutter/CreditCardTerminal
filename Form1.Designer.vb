<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CCT
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.ChargeCard = New System.Windows.Forms.GroupBox()
        Me.AMOUNT = New System.Windows.Forms.TextBox()
        Me.CUST_ID = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.MSGS = New System.Windows.Forms.Label()
        Me.Charge = New System.Windows.Forms.Button()
        Me.TEST_MODE = New System.Windows.Forms.CheckBox()
        Me.TRAN_ID = New System.Windows.Forms.MaskedTextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.INV_NUM = New System.Windows.Forms.MaskedTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TRAN_TYPE = New System.Windows.Forms.ListBox()
        Me.CARD_CODE = New System.Windows.Forms.MaskedTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.EXP_DATE = New System.Windows.Forms.DateTimePicker()
        Me.CARD_NUM = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LookupCard = New System.Windows.Forms.GroupBox()
        Me.dINV_NUM = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.lCOMPLETED = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.lCARD_CODE = New System.Windows.Forms.TextBox()
        Me.lAMOUNT = New System.Windows.Forms.TextBox()
        Me.lCARD_NUM = New System.Windows.Forms.TextBox()
        Me.lEXP_DATE = New System.Windows.Forms.TextBox()
        Me.lTRAN_ID2 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.lAUTH_CODE = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Lookup = New System.Windows.Forms.Button()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.lTRAN_ID = New System.Windows.Forms.MaskedTextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.lINV_NUM = New System.Windows.Forms.MaskedTextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.CCMenu = New System.Windows.Forms.MenuStrip()
        Me.SpecialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DebugToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConvertLogToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConvertSiebelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConvertReportsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EncryptCSVToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ManageKeysToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Decrypt = New System.Windows.Forms.Button()
        Me.dCARD_NUM = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.eCARD_NUM = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.oREASON_TEXT = New System.Windows.Forms.Label()
        Me.oAVS_CODE = New System.Windows.Forms.Label()
        Me.oTRAN_ID = New System.Windows.Forms.Label()
        Me.oAUTH_CODE = New System.Windows.Forms.Label()
        Me.oREASON_CODE = New System.Windows.Forms.Label()
        Me.oRESPONSE_CODE = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ChargeCard.SuspendLayout()
        Me.LookupCard.SuspendLayout()
        Me.CCMenu.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'ChargeCard
        '
        Me.ChargeCard.Controls.Add(Me.AMOUNT)
        Me.ChargeCard.Controls.Add(Me.CUST_ID)
        Me.ChargeCard.Controls.Add(Me.Label21)
        Me.ChargeCard.Controls.Add(Me.MSGS)
        Me.ChargeCard.Controls.Add(Me.Charge)
        Me.ChargeCard.Controls.Add(Me.TEST_MODE)
        Me.ChargeCard.Controls.Add(Me.TRAN_ID)
        Me.ChargeCard.Controls.Add(Me.Label7)
        Me.ChargeCard.Controls.Add(Me.INV_NUM)
        Me.ChargeCard.Controls.Add(Me.Label6)
        Me.ChargeCard.Controls.Add(Me.Label5)
        Me.ChargeCard.Controls.Add(Me.TRAN_TYPE)
        Me.ChargeCard.Controls.Add(Me.CARD_CODE)
        Me.ChargeCard.Controls.Add(Me.Label4)
        Me.ChargeCard.Controls.Add(Me.Label3)
        Me.ChargeCard.Controls.Add(Me.EXP_DATE)
        Me.ChargeCard.Controls.Add(Me.CARD_NUM)
        Me.ChargeCard.Controls.Add(Me.Label2)
        Me.ChargeCard.Controls.Add(Me.Label1)
        Me.ChargeCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChargeCard.Location = New System.Drawing.Point(12, 43)
        Me.ChargeCard.Name = "ChargeCard"
        Me.ChargeCard.Size = New System.Drawing.Size(396, 261)
        Me.ChargeCard.TabIndex = 0
        Me.ChargeCard.TabStop = False
        Me.ChargeCard.Text = "Charge a Card"
        '
        'AMOUNT
        '
        Me.AMOUNT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AMOUNT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AMOUNT.Location = New System.Drawing.Point(96, 77)
        Me.AMOUNT.Name = "AMOUNT"
        Me.AMOUNT.Size = New System.Drawing.Size(91, 21)
        Me.AMOUNT.TabIndex = 34
        '
        'CUST_ID
        '
        Me.CUST_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CUST_ID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CUST_ID.Location = New System.Drawing.Point(96, 181)
        Me.CUST_ID.MaxLength = 16
        Me.CUST_ID.Name = "CUST_ID"
        Me.CUST_ID.Size = New System.Drawing.Size(113, 21)
        Me.CUST_ID.TabIndex = 8
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(6, 184)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(63, 15)
        Me.Label21.TabIndex = 31
        Me.Label21.Text = "Account #:"
        '
        'MSGS
        '
        Me.MSGS.AutoSize = True
        Me.MSGS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MSGS.Location = New System.Drawing.Point(10, 234)
        Me.MSGS.Name = "MSGS"
        Me.MSGS.Size = New System.Drawing.Size(0, 15)
        Me.MSGS.TabIndex = 29
        '
        'Charge
        '
        Me.Charge.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Charge.Location = New System.Drawing.Point(251, 200)
        Me.Charge.Name = "Charge"
        Me.Charge.Size = New System.Drawing.Size(101, 27)
        Me.Charge.TabIndex = 10
        Me.Charge.Text = "Charge Card"
        Me.Charge.UseVisualStyleBackColor = True
        '
        'TEST_MODE
        '
        Me.TEST_MODE.AutoSize = True
        Me.TEST_MODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TEST_MODE.Location = New System.Drawing.Point(96, 208)
        Me.TEST_MODE.Name = "TEST_MODE"
        Me.TEST_MODE.Size = New System.Drawing.Size(84, 19)
        Me.TEST_MODE.TabIndex = 9
        Me.TEST_MODE.Text = "Test Mode"
        Me.TEST_MODE.UseVisualStyleBackColor = True
        '
        'TRAN_ID
        '
        Me.TRAN_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TRAN_ID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TRAN_ID.Location = New System.Drawing.Point(96, 154)
        Me.TRAN_ID.Mask = "9999999999999"
        Me.TRAN_ID.Name = "TRAN_ID"
        Me.TRAN_ID.Size = New System.Drawing.Size(77, 21)
        Me.TRAN_ID.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(6, 158)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(76, 15)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "CC Trans. Id:"
        '
        'INV_NUM
        '
        Me.INV_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.INV_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.INV_NUM.Location = New System.Drawing.Point(96, 128)
        Me.INV_NUM.Mask = "9999999"
        Me.INV_NUM.Name = "INV_NUM"
        Me.INV_NUM.Size = New System.Drawing.Size(67, 21)
        Me.INV_NUM.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 132)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 15)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Our Invoice #:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(6, 106)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 15)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Charge Type:"
        '
        'TRAN_TYPE
        '
        Me.TRAN_TYPE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TRAN_TYPE.FormattingEnabled = True
        Me.TRAN_TYPE.ItemHeight = 15
        Me.TRAN_TYPE.Items.AddRange(New Object() {"AUTH_CAPTURE", "AUTH_ONLY", "CAPTURE_ONLY", "CREDIT", "VOID", "PRIOR_AUTH_CAPTURE"})
        Me.TRAN_TYPE.Location = New System.Drawing.Point(96, 104)
        Me.TRAN_TYPE.Name = "TRAN_TYPE"
        Me.TRAN_TYPE.Size = New System.Drawing.Size(166, 19)
        Me.TRAN_TYPE.TabIndex = 5
        '
        'CARD_CODE
        '
        Me.CARD_CODE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CARD_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CARD_CODE.Location = New System.Drawing.Point(258, 78)
        Me.CARD_CODE.Mask = "9999"
        Me.CARD_CODE.Name = "CARD_CODE"
        Me.CARD_CODE.Size = New System.Drawing.Size(39, 21)
        Me.CARD_CODE.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(219, 80)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(33, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "CSV:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 80)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 15)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Amount:"
        '
        'EXP_DATE
        '
        Me.EXP_DATE.CustomFormat = "mm/dd/yyyy"
        Me.EXP_DATE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EXP_DATE.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EXP_DATE.Location = New System.Drawing.Point(96, 52)
        Me.EXP_DATE.Name = "EXP_DATE"
        Me.EXP_DATE.Size = New System.Drawing.Size(93, 21)
        Me.EXP_DATE.TabIndex = 2
        Me.EXP_DATE.Value = New Date(2014, 4, 2, 0, 0, 0, 0)
        '
        'CARD_NUM
        '
        Me.CARD_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CARD_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CARD_NUM.Location = New System.Drawing.Point(96, 25)
        Me.CARD_NUM.MaxLength = 30
        Me.CARD_NUM.Name = "CARD_NUM"
        Me.CARD_NUM.Size = New System.Drawing.Size(234, 21)
        Me.CARD_NUM.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 15)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Exp. Date:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Card Number:"
        '
        'LookupCard
        '
        Me.LookupCard.Controls.Add(Me.dINV_NUM)
        Me.LookupCard.Controls.Add(Me.Label28)
        Me.LookupCard.Controls.Add(Me.lCOMPLETED)
        Me.LookupCard.Controls.Add(Me.Label22)
        Me.LookupCard.Controls.Add(Me.lCARD_CODE)
        Me.LookupCard.Controls.Add(Me.lAMOUNT)
        Me.LookupCard.Controls.Add(Me.lCARD_NUM)
        Me.LookupCard.Controls.Add(Me.lEXP_DATE)
        Me.LookupCard.Controls.Add(Me.lTRAN_ID2)
        Me.LookupCard.Controls.Add(Me.Label24)
        Me.LookupCard.Controls.Add(Me.lAUTH_CODE)
        Me.LookupCard.Controls.Add(Me.Label23)
        Me.LookupCard.Controls.Add(Me.Label18)
        Me.LookupCard.Controls.Add(Me.Label19)
        Me.LookupCard.Controls.Add(Me.Label20)
        Me.LookupCard.Controls.Add(Me.Label17)
        Me.LookupCard.Controls.Add(Me.Lookup)
        Me.LookupCard.Controls.Add(Me.Label16)
        Me.LookupCard.Controls.Add(Me.lTRAN_ID)
        Me.LookupCard.Controls.Add(Me.Label15)
        Me.LookupCard.Controls.Add(Me.lINV_NUM)
        Me.LookupCard.Controls.Add(Me.Label14)
        Me.LookupCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LookupCard.Location = New System.Drawing.Point(12, 310)
        Me.LookupCard.Name = "LookupCard"
        Me.LookupCard.Size = New System.Drawing.Size(895, 185)
        Me.LookupCard.TabIndex = 1
        Me.LookupCard.TabStop = False
        Me.LookupCard.Text = "Lookup an Order and Card"
        '
        'dINV_NUM
        '
        Me.dINV_NUM.AutoSize = True
        Me.dINV_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dINV_NUM.Location = New System.Drawing.Point(555, 129)
        Me.dINV_NUM.Name = "dINV_NUM"
        Me.dINV_NUM.Size = New System.Drawing.Size(0, 15)
        Me.dINV_NUM.TabIndex = 38
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(491, 129)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(58, 15)
        Me.Label28.TabIndex = 37
        Me.Label28.Text = "Invoice #:"
        '
        'lCOMPLETED
        '
        Me.lCOMPLETED.AutoSize = True
        Me.lCOMPLETED.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lCOMPLETED.Location = New System.Drawing.Point(412, 153)
        Me.lCOMPLETED.Name = "lCOMPLETED"
        Me.lCOMPLETED.Size = New System.Drawing.Size(63, 15)
        Me.lCOMPLETED.TabIndex = 36
        Me.lCOMPLETED.Text = "1/1/2015"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(289, 153)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(79, 15)
        Me.Label22.TabIndex = 35
        Me.Label22.Text = "Charge Date:"
        '
        'lCARD_CODE
        '
        Me.lCARD_CODE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lCARD_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lCARD_CODE.Location = New System.Drawing.Point(541, 73)
        Me.lCARD_CODE.Name = "lCARD_CODE"
        Me.lCARD_CODE.Size = New System.Drawing.Size(51, 21)
        Me.lCARD_CODE.TabIndex = 34
        '
        'lAMOUNT
        '
        Me.lAMOUNT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lAMOUNT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lAMOUNT.Location = New System.Drawing.Point(414, 73)
        Me.lAMOUNT.Name = "lAMOUNT"
        Me.lAMOUNT.Size = New System.Drawing.Size(82, 21)
        Me.lAMOUNT.TabIndex = 33
        '
        'lCARD_NUM
        '
        Me.lCARD_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lCARD_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lCARD_NUM.Location = New System.Drawing.Point(414, 21)
        Me.lCARD_NUM.Name = "lCARD_NUM"
        Me.lCARD_NUM.Size = New System.Drawing.Size(199, 21)
        Me.lCARD_NUM.TabIndex = 32
        '
        'lEXP_DATE
        '
        Me.lEXP_DATE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lEXP_DATE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lEXP_DATE.Location = New System.Drawing.Point(414, 47)
        Me.lEXP_DATE.Name = "lEXP_DATE"
        Me.lEXP_DATE.Size = New System.Drawing.Size(82, 21)
        Me.lEXP_DATE.TabIndex = 31
        '
        'lTRAN_ID2
        '
        Me.lTRAN_ID2.AutoSize = True
        Me.lTRAN_ID2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lTRAN_ID2.Location = New System.Drawing.Point(411, 103)
        Me.lTRAN_ID2.Name = "lTRAN_ID2"
        Me.lTRAN_ID2.Size = New System.Drawing.Size(0, 15)
        Me.lTRAN_ID2.TabIndex = 30
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(288, 103)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(76, 15)
        Me.Label24.TabIndex = 29
        Me.Label24.Text = "CC Trans. Id:"
        '
        'lAUTH_CODE
        '
        Me.lAUTH_CODE.AutoSize = True
        Me.lAUTH_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lAUTH_CODE.Location = New System.Drawing.Point(412, 129)
        Me.lAUTH_CODE.Name = "lAUTH_CODE"
        Me.lAUTH_CODE.Size = New System.Drawing.Size(0, 15)
        Me.lAUTH_CODE.TabIndex = 28
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(289, 129)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(113, 15)
        Me.Label23.TabIndex = 27
        Me.Label23.Text = "Authorization Code:"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(502, 76)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(33, 15)
        Me.Label18.TabIndex = 24
        Me.Label18.Text = "CSV:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(289, 76)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(52, 15)
        Me.Label19.TabIndex = 23
        Me.Label19.Text = "Amount:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(289, 50)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(63, 15)
        Me.Label20.TabIndex = 19
        Me.Label20.Text = "Exp. Date:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(289, 24)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(84, 15)
        Me.Label17.TabIndex = 17
        Me.Label17.Text = "Card Number:"
        '
        'Lookup
        '
        Me.Lookup.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lookup.Location = New System.Drawing.Point(96, 143)
        Me.Lookup.Name = "Lookup"
        Me.Lookup.Size = New System.Drawing.Size(101, 25)
        Me.Lookup.TabIndex = 13
        Me.Lookup.Text = "Lookup"
        Me.Lookup.UseVisualStyleBackColor = True
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(57, 73)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(30, 15)
        Me.Label16.TabIndex = 16
        Me.Label16.Text = "-or-"
        '
        'lTRAN_ID
        '
        Me.lTRAN_ID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lTRAN_ID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lTRAN_ID.Location = New System.Drawing.Point(99, 103)
        Me.lTRAN_ID.Mask = "99999999999"
        Me.lTRAN_ID.Name = "lTRAN_ID"
        Me.lTRAN_ID.Size = New System.Drawing.Size(98, 21)
        Me.lTRAN_ID.TabIndex = 12
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(9, 107)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(76, 15)
        Me.Label15.TabIndex = 14
        Me.Label15.Text = "CC Trans. Id:"
        '
        'lINV_NUM
        '
        Me.lINV_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lINV_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lINV_NUM.Location = New System.Drawing.Point(99, 38)
        Me.lINV_NUM.Mask = "9999999"
        Me.lINV_NUM.Name = "lINV_NUM"
        Me.lINV_NUM.Size = New System.Drawing.Size(67, 21)
        Me.lINV_NUM.TabIndex = 11
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(9, 42)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(81, 15)
        Me.Label14.TabIndex = 12
        Me.Label14.Text = "Our Invoice #:"
        '
        'CCMenu
        '
        Me.CCMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SpecialToolStripMenuItem})
        Me.CCMenu.Location = New System.Drawing.Point(0, 0)
        Me.CCMenu.Name = "CCMenu"
        Me.CCMenu.Size = New System.Drawing.Size(919, 24)
        Me.CCMenu.TabIndex = 2
        Me.CCMenu.Text = "MenuStrip1"
        '
        'SpecialToolStripMenuItem
        '
        Me.SpecialToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DebugToolStripMenuItem, Me.ConvertLogToolStripMenuItem, Me.ConvertSiebelToolStripMenuItem, Me.ConvertReportsToolStripMenuItem, Me.EncryptCSVToolStripMenuItem, Me.ManageKeysToolStripMenuItem})
        Me.SpecialToolStripMenuItem.Name = "SpecialToolStripMenuItem"
        Me.SpecialToolStripMenuItem.Size = New System.Drawing.Size(56, 20)
        Me.SpecialToolStripMenuItem.Text = "Special"
        '
        'DebugToolStripMenuItem
        '
        Me.DebugToolStripMenuItem.CheckOnClick = True
        Me.DebugToolStripMenuItem.Name = "DebugToolStripMenuItem"
        Me.DebugToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.DebugToolStripMenuItem.Text = "Debug"
        '
        'ConvertLogToolStripMenuItem
        '
        Me.ConvertLogToolStripMenuItem.Name = "ConvertLogToolStripMenuItem"
        Me.ConvertLogToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.ConvertLogToolStripMenuItem.Text = "Convert Log"
        Me.ConvertLogToolStripMenuItem.Visible = False
        '
        'ConvertSiebelToolStripMenuItem
        '
        Me.ConvertSiebelToolStripMenuItem.Name = "ConvertSiebelToolStripMenuItem"
        Me.ConvertSiebelToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.ConvertSiebelToolStripMenuItem.Text = "Convert Siebel"
        Me.ConvertSiebelToolStripMenuItem.Visible = False
        '
        'ConvertReportsToolStripMenuItem
        '
        Me.ConvertReportsToolStripMenuItem.Name = "ConvertReportsToolStripMenuItem"
        Me.ConvertReportsToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.ConvertReportsToolStripMenuItem.Text = "Convert Reports"
        Me.ConvertReportsToolStripMenuItem.Visible = False
        '
        'EncryptCSVToolStripMenuItem
        '
        Me.EncryptCSVToolStripMenuItem.Name = "EncryptCSVToolStripMenuItem"
        Me.EncryptCSVToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.EncryptCSVToolStripMenuItem.Text = "Encrypt CSV"
        Me.EncryptCSVToolStripMenuItem.Visible = False
        '
        'ManageKeysToolStripMenuItem
        '
        Me.ManageKeysToolStripMenuItem.Name = "ManageKeysToolStripMenuItem"
        Me.ManageKeysToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.ManageKeysToolStripMenuItem.Text = "Manage Keys"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Decrypt)
        Me.GroupBox1.Controls.Add(Me.dCARD_NUM)
        Me.GroupBox1.Controls.Add(Me.Label26)
        Me.GroupBox1.Controls.Add(Me.eCARD_NUM)
        Me.GroupBox1.Controls.Add(Me.Label25)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(11, 501)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(895, 82)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Decrypt Card Number"
        '
        'Decrypt
        '
        Me.Decrypt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Decrypt.Location = New System.Drawing.Point(228, 53)
        Me.Decrypt.Name = "Decrypt"
        Me.Decrypt.Size = New System.Drawing.Size(101, 25)
        Me.Decrypt.TabIndex = 14
        Me.Decrypt.Text = "Decrypt Card"
        Me.Decrypt.UseVisualStyleBackColor = True
        '
        'dCARD_NUM
        '
        Me.dCARD_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dCARD_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dCARD_NUM.Location = New System.Drawing.Point(493, 26)
        Me.dCARD_NUM.MaxLength = 30
        Me.dCARD_NUM.Name = "dCARD_NUM"
        Me.dCARD_NUM.Size = New System.Drawing.Size(234, 21)
        Me.dCARD_NUM.TabIndex = 5
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(403, 29)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(75, 15)
        Me.Label26.TabIndex = 4
        Me.Label26.Text = "Decrypted #:"
        '
        'eCARD_NUM
        '
        Me.eCARD_NUM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.eCARD_NUM.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.eCARD_NUM.Location = New System.Drawing.Point(90, 26)
        Me.eCARD_NUM.MaxLength = 100
        Me.eCARD_NUM.Name = "eCARD_NUM"
        Me.eCARD_NUM.Size = New System.Drawing.Size(307, 21)
        Me.eCARD_NUM.TabIndex = 3
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(10, 29)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(74, 15)
        Me.Label25.TabIndex = 2
        Me.Label25.Text = "Encrypted #:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.oREASON_TEXT)
        Me.GroupBox2.Controls.Add(Me.oAVS_CODE)
        Me.GroupBox2.Controls.Add(Me.oTRAN_ID)
        Me.GroupBox2.Controls.Add(Me.oAUTH_CODE)
        Me.GroupBox2.Controls.Add(Me.oREASON_CODE)
        Me.GroupBox2.Controls.Add(Me.oRESPONSE_CODE)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(414, 43)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(491, 260)
        Me.GroupBox2.TabIndex = 4
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Authorize.Net Response"
        '
        'oREASON_TEXT
        '
        Me.oREASON_TEXT.AutoEllipsis = True
        Me.oREASON_TEXT.AutoSize = True
        Me.oREASON_TEXT.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oREASON_TEXT.Location = New System.Drawing.Point(97, 110)
        Me.oREASON_TEXT.Name = "oREASON_TEXT"
        Me.oREASON_TEXT.Size = New System.Drawing.Size(50, 15)
        Me.oREASON_TEXT.TabIndex = 45
        Me.oREASON_TEXT.Text = "Reason"
        '
        'oAVS_CODE
        '
        Me.oAVS_CODE.AutoSize = True
        Me.oAVS_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oAVS_CODE.Location = New System.Drawing.Point(130, 212)
        Me.oAVS_CODE.Name = "oAVS_CODE"
        Me.oAVS_CODE.Size = New System.Drawing.Size(0, 15)
        Me.oAVS_CODE.TabIndex = 44
        '
        'oTRAN_ID
        '
        Me.oTRAN_ID.AutoSize = True
        Me.oTRAN_ID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oTRAN_ID.Location = New System.Drawing.Point(130, 185)
        Me.oTRAN_ID.Name = "oTRAN_ID"
        Me.oTRAN_ID.Size = New System.Drawing.Size(0, 15)
        Me.oTRAN_ID.TabIndex = 43
        '
        'oAUTH_CODE
        '
        Me.oAUTH_CODE.AutoSize = True
        Me.oAUTH_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oAUTH_CODE.Location = New System.Drawing.Point(129, 161)
        Me.oAUTH_CODE.Name = "oAUTH_CODE"
        Me.oAUTH_CODE.Size = New System.Drawing.Size(0, 15)
        Me.oAUTH_CODE.TabIndex = 42
        '
        'oREASON_CODE
        '
        Me.oREASON_CODE.AutoSize = True
        Me.oREASON_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oREASON_CODE.Location = New System.Drawing.Point(129, 83)
        Me.oREASON_CODE.Name = "oREASON_CODE"
        Me.oREASON_CODE.Size = New System.Drawing.Size(0, 15)
        Me.oREASON_CODE.TabIndex = 41
        '
        'oRESPONSE_CODE
        '
        Me.oRESPONSE_CODE.AutoSize = True
        Me.oRESPONSE_CODE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.oRESPONSE_CODE.Location = New System.Drawing.Point(129, 56)
        Me.oRESPONSE_CODE.Name = "oRESPONSE_CODE"
        Me.oRESPONSE_CODE.Size = New System.Drawing.Size(0, 15)
        Me.oRESPONSE_CODE.TabIndex = 40
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(5, 212)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(64, 15)
        Me.Label13.TabIndex = 39
        Me.Label13.Text = "AVS Code:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(5, 185)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(84, 15)
        Me.Label12.TabIndex = 38
        Me.Label12.Text = "Transaction Id"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(5, 158)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(113, 15)
        Me.Label11.TabIndex = 37
        Me.Label11.Text = "Authorization Code:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(6, 110)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(79, 15)
        Me.Label10.TabIndex = 36
        Me.Label10.Text = "Reason Text:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(6, 83)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(85, 15)
        Me.Label9.TabIndex = 35
        Me.Label9.Text = "Reason Code:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(6, 56)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(98, 15)
        Me.Label8.TabIndex = 34
        Me.Label8.Text = "Response Code:"
        '
        'CCT
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(919, 594)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LookupCard)
        Me.Controls.Add(Me.CCMenu)
        Me.Controls.Add(Me.ChargeCard)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MainMenuStrip = Me.CCMenu
        Me.Name = "CCT"
        Me.Text = "Credit Card Terminal"
        Me.ChargeCard.ResumeLayout(False)
        Me.ChargeCard.PerformLayout()
        Me.LookupCard.ResumeLayout(False)
        Me.LookupCard.PerformLayout()
        Me.CCMenu.ResumeLayout(False)
        Me.CCMenu.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ChargeCard As System.Windows.Forms.GroupBox
    Friend WithEvents LookupCard As System.Windows.Forms.GroupBox
    Friend WithEvents EXP_DATE As System.Windows.Forms.DateTimePicker
    Friend WithEvents CARD_NUM As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TRAN_TYPE As System.Windows.Forms.ListBox
    Friend WithEvents CARD_CODE As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TRAN_ID As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents INV_NUM As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Charge As System.Windows.Forms.Button
    Friend WithEvents TEST_MODE As System.Windows.Forms.CheckBox
    Friend WithEvents MSGS As System.Windows.Forms.Label
    Friend WithEvents Lookup As System.Windows.Forms.Button
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents lTRAN_ID As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents lINV_NUM As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents lTRAN_ID2 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents lAUTH_CODE As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents lCARD_NUM As System.Windows.Forms.TextBox
    Friend WithEvents lEXP_DATE As System.Windows.Forms.TextBox
    Friend WithEvents lCARD_CODE As System.Windows.Forms.TextBox
    Friend WithEvents lAMOUNT As System.Windows.Forms.TextBox
    Friend WithEvents lCOMPLETED As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents CCMenu As System.Windows.Forms.MenuStrip
    Friend WithEvents SpecialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DebugToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ConvertLogToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CUST_ID As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents AMOUNT As System.Windows.Forms.TextBox
    Friend WithEvents ConvertSiebelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Decrypt As System.Windows.Forms.Button
    Friend WithEvents dCARD_NUM As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents eCARD_NUM As System.Windows.Forms.TextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents ConvertReportsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dINV_NUM As System.Windows.Forms.Label
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents EncryptCSVToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ManageKeysToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents oREASON_TEXT As Label
    Friend WithEvents oAVS_CODE As Label
    Friend WithEvents oTRAN_ID As Label
    Friend WithEvents oAUTH_CODE As Label
    Friend WithEvents oREASON_CODE As Label
    Friend WithEvents oRESPONSE_CODE As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
End Class
