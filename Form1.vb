Imports System.Security.Cryptography

Public Class Form1
    'General
    'TextBox = txtArtworkTitle , txtArtistName, txtPrice
    'Combo Box = cbArt (Painting, Sculpture, Crafts, Digital Art, Photography)
    'List Box = lstItems (Artwork Title, Artist, Category, Price)
    'Button = btnAdd, btnCheck, btnClear

    'Outputs
    'btnCheck = checks total number of artworks recorded 
    'Average Price 'Highest Price (Title and artist) 'Lowest Price(Title and artist) 
    'Num of arts per category (LINQ or loop)

    'Function
    'LINQ list (Of Artwork) 'Display on Data Grid View(dgvItems)
    'Allow to clear or Reset data 
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbCategory.SelectedItem(1)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtArtTitle.Clear()
        txtArtistName.Clear()
        txtPrice.Clear()
        lstItems.Items.Clear()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim Format = {
  New With {.Category = cbCategory.SelectedIndex(), .Title = txtArtTitle.Text, .Artist = txtArtistName.Text, .Price = txtPrice.Text}
            Dim topCategories = Format _
            .GroupBy(Function(a) a.Category)

            For Each categories In Format
                lstItems.Items.Add($"Category: {categories.Category}, Artwork Title: {categories.Title}, Artist: {categories.Artist}, Price: PHP{categories.Price}")
            Next

        Catch ex As Exception

        End Try
    End Sub
End Class
