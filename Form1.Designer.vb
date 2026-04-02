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
        SIHHI = New TabControl()
        Pissu = New TabPage()
        Temiz_Su = New TabPage()
        Yagmur = New TabPage()
        Klima = New TabPage()
        GroupBox3 = New GroupBox()
        TextBox3 = New TextBox()
        TextBox2 = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        GroupBox1 = New GroupBox()
        Label6 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        NumericUpDown2 = New NumericUpDown()
        NumericUpDown1 = New NumericUpDown()
        GroupBox2 = New GroupBox()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        Panel1 = New Panel()
        Yangin = New TabPage()
        Button1 = New Button()
        SIHHI.SuspendLayout()
        Klima.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' SIHHI
        ' 
        SIHHI.Controls.Add(Pissu)
        SIHHI.Controls.Add(Temiz_Su)
        SIHHI.Controls.Add(Yagmur)
        SIHHI.Controls.Add(Klima)
        SIHHI.Controls.Add(Yangin)
        SIHHI.Location = New Point(108, 61)
        SIHHI.Name = "SIHHI"
        SIHHI.SelectedIndex = 0
        SIHHI.Size = New Size(613, 495)
        SIHHI.TabIndex = 0
        ' 
        ' Pissu
        ' 
        Pissu.Location = New Point(4, 29)
        Pissu.Name = "Pissu"
        Pissu.Padding = New Padding(3)
        Pissu.Size = New Size(605, 462)
        Pissu.TabIndex = 0
        Pissu.Text = "Pissu Tesisatı"
        Pissu.UseVisualStyleBackColor = True
        ' 
        ' Temiz_Su
        ' 
        Temiz_Su.Location = New Point(4, 29)
        Temiz_Su.Name = "Temiz_Su"
        Temiz_Su.Padding = New Padding(3)
        Temiz_Su.Size = New Size(605, 462)
        Temiz_Su.TabIndex = 1
        Temiz_Su.Text = "Temiz Su Tesisatı"
        Temiz_Su.UseVisualStyleBackColor = True
        ' 
        ' Yagmur
        ' 
        Yagmur.Location = New Point(4, 29)
        Yagmur.Name = "Yagmur"
        Yagmur.Size = New Size(605, 462)
        Yagmur.TabIndex = 2
        Yagmur.Text = "Yağmur Tesisatı"
        Yagmur.UseVisualStyleBackColor = True
        ' 
        ' Klima
        ' 
        Klima.AllowDrop = True
        Klima.BackColor = Color.Turquoise
        Klima.BackgroundImageLayout = ImageLayout.None
        Klima.Controls.Add(Button1)
        Klima.Controls.Add(GroupBox3)
        Klima.Controls.Add(GroupBox1)
        Klima.Controls.Add(GroupBox2)
        Klima.Controls.Add(Panel1)
        Klima.Location = New Point(4, 29)
        Klima.Name = "Klima"
        Klima.Size = New Size(605, 462)
        Klima.TabIndex = 3
        Klima.Text = "Klima Tesisatı"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Yellow
        GroupBox3.Controls.Add(TextBox3)
        GroupBox3.Controls.Add(TextBox2)
        GroupBox3.Controls.Add(Label5)
        GroupBox3.Controls.Add(Label4)
        GroupBox3.Location = New Point(26, 224)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(216, 130)
        GroupBox3.TabIndex = 10
        GroupBox3.TabStop = False
        GroupBox3.Text = "Sonuçlar"
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(109, 71)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(97, 27)
        TextBox3.TabIndex = 8
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(109, 26)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(97, 27)
        TextBox2.TabIndex = 8
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(22, 71)
        Label5.Name = "Label5"
        Label5.Size = New Size(66, 20)
        Label5.TabIndex = 7
        Label5.Text = "Akış Hızı"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(19, 24)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 20)
        Label4.TabIndex = 7
        Label4.Text = "Seçilen Çap"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Lime
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(TextBox1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(NumericUpDown2)
        GroupBox1.Controls.Add(NumericUpDown1)
        GroupBox1.Location = New Point(30, 25)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(208, 164)
        GroupBox1.TabIndex = 9
        GroupBox1.TabStop = False
        GroupBox1.Text = "Teknik Veriler"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("TechnicBold", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, CByte(2))
        Label6.Location = New Point(51, 85)
        Label6.Name = "Label6"
        Label6.Size = New Size(38, 17)
        Label6.TabIndex = 7
        Label6.Text = "(°C)"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(105, 41)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(97, 27)
        TextBox1.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Symbol", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(2))
        Label2.Location = New Point(18, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(26, 19)
        Label2.TabIndex = 7
        Label2.Text = "DT"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(11, 127)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 20)
        Label3.TabIndex = 7
        Label3.Text = "Emniyet %"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(15, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 20)
        Label1.TabIndex = 7
        Label1.Text = "Isıl Güç"
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.AllowDrop = True
        NumericUpDown2.AutoSize = True
        NumericUpDown2.ImeMode = ImeMode.NoControl
        NumericUpDown2.Location = New Point(108, 125)
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(88, 27)
        NumericUpDown2.TabIndex = 0
        NumericUpDown2.Tag = ""
        NumericUpDown2.TextAlign = HorizontalAlignment.Center
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(107, 85)
        NumericUpDown1.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(88, 27)
        NumericUpDown1.TabIndex = 0
        NumericUpDown1.TextAlign = HorizontalAlignment.Center
        NumericUpDown1.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Linen
        GroupBox2.Controls.Add(RadioButton2)
        GroupBox2.Controls.Add(RadioButton1)
        GroupBox2.Location = New Point(285, 41)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(219, 109)
        GroupBox2.TabIndex = 4
        GroupBox2.TabStop = False
        GroupBox2.Text = "Isıl Güç Birimi"
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Checked = True
        RadioButton2.Location = New Point(25, 56)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(83, 24)
        RadioButton2.TabIndex = 3
        RadioButton2.TabStop = True
        RadioButton2.Text = "kilowatt"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(25, 26)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(89, 24)
        RadioButton1.TabIndex = 3
        RadioButton1.TabStop = True
        RadioButton1.Text = "kcal/saat"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(917, 472)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(8, 8)
        Panel1.TabIndex = 1
        ' 
        ' Yangin
        ' 
        Yangin.BackColor = Color.IndianRed
        Yangin.Location = New Point(4, 29)
        Yangin.Name = "Yangin"
        Yangin.Size = New Size(605, 462)
        Yangin.TabIndex = 4
        Yangin.Text = "Yangın Tesisatı"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(382, 239)
        Button1.Name = "Button1"
        Button1.Size = New Size(84, 28)
        Button1.TabIndex = 11
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(912, 662)
        Controls.Add(SIHHI)
        Name = "Form1"
        Text = "MTP 1.0"
        SIHHI.ResumeLayout(False)
        Klima.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents SIHHI As TabControl
    Friend WithEvents Pissu As TabPage
    Friend WithEvents Temiz_Su As TabPage
    Friend WithEvents Yagmur As TabPage
    Friend WithEvents Yangin As TabPage
    Friend WithEvents Panel1 As Panel
    Public WithEvents Klima As TabPage
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox3 As TextBox
    Public WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents Button1 As Button

End Class
