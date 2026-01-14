Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListView1.GridLines = True
        ListView1.View = View.Details
        ListView1.Columns.Add("NIM")
        ListView1.Columns.Add("NAMA", 115)
        ListView1.Columns.Add("PRODI", 110)
        TextBox1.Text = 1
        TextBox2.Focus()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim ARR(2) As String
        ARR(0) = TextBox1.Text
        ARR(1) = TextBox2.Text
        ARR(2) = TextBox3.Text

        Dim listitem As ListViewItem
        listitem = New ListViewItem
        listitem = ListView1.Items.Add(ARR(0))
        listitem.SubItems.Add(ARR(1))
        listitem.SubItems.Add(ARR(2))

        TextBox1.Text = TextBox1.Text + 1
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox2.Focus()
    End Sub
End Class
