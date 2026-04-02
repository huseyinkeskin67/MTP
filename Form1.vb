'Bismillahirrahmannirrahim.
Option Strict On
Option Explicit On

Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1

    '========================
    ' GLOBAL DEĞİŞKENLER
    '========================

    Dim Guc, FarkSicaklik, Emniyetkatsayisi As Integer
    Dim V As Double
    'Dim Caplar(18) As Text

    Public Structure Boru
        Dim No As Integer
        Dim Ad As String
        Dim icKesit As Double
        Dim MaksHiz As Double
    End Structure

    Dim Borular(13) As Boru


    '========================
    ' FORM LOAD
    '========================

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Me.TopMost = True 'Formun her zaman en üstte kalmasını sağlar.

        Borular(0).No = 1
        Borular(0).Ad = "1/2"""
        Borular(0).icKesit = 0.000193593
        Borular(0).MaksHiz = 0.45

        Borular(1).No = 2
        Borular(1).Ad = "3/4"""
        Borular(1).icKesit = 0.000349667116326178
        Borular(1).MaksHiz = 0.5

        Borular(2).No = 3
        Borular(2).Ad = "1"""
        Borular(2).icKesit = 0.000568321965016028
        Borular(2).MaksHiz = 0.55

        Borular(3).No = 4
        Borular(3).Ad = "1 1/4"""
        Borular(3).icKesit = 0.000973139740375974
        Borular(3).MaksHiz = 0.6

        Borular(4).No = 5
        Borular(4).Ad = "1 1/2"""
        Borular(4).icKesit = 0.00131382190171289
        Borular(4).MaksHiz = 0.75

        Borular(5).No = 6
        Borular(5).Ad = "2"""
        Borular(5).icKesit = 0.00216475368786422
        Borular(5).MaksHiz = 0.8

        Borular(6).No = 7
        Borular(6).Ad = "2 1/2"""
        Borular(6).icKesit = 0.00307778690679538
        Borular(6).MaksHiz = 0.9

        Borular(7).No = 8
        Borular(7).Ad = "3"""
        Borular(7).icKesit = 0.00476611806874271
        Borular(7).MaksHiz = 1

        Borular(8).No = 9
        Borular(8).Ad = "4"""
        Borular(8).icKesit = 0.00821941954542168
        Borular(8).MaksHiz = 1.1

        Borular(9).No = 10
        Borular(9).Ad = "5"""
        Borular(9).icKesit = 0.0128277825390644
        Borular(9).MaksHiz = 1.2

        Borular(10).No = 11
        Borular(10).Ad = "6"""
        Borular(10).icKesit = 0.0186507009605482
        Borular(10).MaksHiz = 1.4

        Borular(11).No = 12
        Borular(11).Ad = "8"""
        Borular(11).icKesit = 0.0322698821049783
        Borular(11).MaksHiz = 1.7

        Borular(12).No = 13
        Borular(12).Ad = "10"""
        Borular(12).icKesit = 0.0510705155749191
        Borular(12).MaksHiz = 1.9

        TextBox1.SelectAll()
        TextBox1.Focus()

        FarkSicaklik = CInt(NumericUpDown1.Value)
        Emniyetkatsayisi = CInt(NumericUpDown2.Value)

        If Not Integer.TryParse(TextBox1.Text, Guc) Then
            MessageBox.Show("Lütfen geçerli bir Güç değeri giriniz.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If




    End Sub



    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        FarkSicaklik = CInt(NumericUpDown1.Value)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Debi As Double

        Debi = Guc * 860 / FarkSicaklik 'Debi hesaplama formülü   

        For i As Integer = 0 To Borular.Length - 1
            If Debi <= Borular(i).icKesit * Borular(i).MaksHiz Then
                TextBox2.Text = Borular(i).Ad
                Exit For
            End If
        Next
    End Sub


End Class
