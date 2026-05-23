Public Class Form1

    Dim productNames(100) As String
    Dim categories(100) As String
    Dim prices(100) As Double
    Dim quantities(100) As Integer
    Dim suppliers(100) As String

    Dim productCount As Integer = 0


    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbCategory.Items.Add("Electronics")
        cmbCategory.Items.Add("Furniture")
        cmbCategory.Items.Add("Food")
        cmbCategory.Items.Add("Clothing")
        cmbCategory.Items.Add("Stationery")

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtProductName.Text = "" Then
            MessageBox.Show("Enter Product Name")
            Exit Sub
        End If

        If Not IsNumeric(txtPrice.Text) Then
            MessageBox.Show("Enter valid price")
            Exit Sub
        End If

        If Not IsNumeric(txtQuantity.Text) Then
            MessageBox.Show("Enter valid quantity")
            Exit Sub
        End If



        productNames(productCount) = txtProductName.Text
        categories(productCount) = cmbCategory.Text
        prices(productCount) = Double.Parse(txtPrice.Text)
        quantities(productCount) = Integer.Parse(txtQuantity.Text)
        suppliers(productCount) = txtSupplier.Text

        productCount += 1

        UpdateInventoryList()
        UpdateStatistics()

        btnClear.PerformClick()


        MessageBox.Show("Product Added Successfully")

        'lblTotalProducts.Text = productCount.ToString()

        'Dim totalValue As Double = 0

        'For i As Integer = 0 To productCount - 1
        '    totalValue += prices(i) * quantities(i)
        'Next

        'lblInventoryValue.Text = totalValue.ToString()

        'Dim lowStock As Integer = 0

        'For i As Integer = 0 To productCount - 1

        '    If quantities(i) < 5 Then
        '        lowStock += 1
        '    End If

        'Next

        'lblLowStock.Text = lowStock.ToString()




    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtProductName.Clear()
        txtPrice.Clear()
        txtQuantity.Clear()
        txtSupplier.Clear()

        cmbCategory.SelectedIndex = -1

        lstInventory.ClearSelected()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Dim found As Boolean = False

        For i As Integer = 0 To productCount - 1

            If productNames(i).ToLower() =
               txtSearch.Text.ToLower() Then

                MessageBox.Show(
                    "Product Found" &
                    vbCrLf &
                    "Name: " & productNames(i) &
                    vbCrLf &
                    "Price: " & prices(i) &
                    vbCrLf &
                    "Quantity: " & quantities(i)
                )

                found = True

            End If

        Next

        If found = False Then
            MessageBox.Show("Product Not Found")
        End If

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If lstInventory.SelectedIndex = -1 Then
            MessageBox.Show("Select a product first")
            Exit Sub
        End If

        Dim selectedIndex As Integer =
            lstInventory.SelectedIndex

        For i As Integer = selectedIndex To productCount - 2

            productNames(i) = productNames(i + 1)
            categories(i) = categories(i + 1)
            prices(i) = prices(i + 1)
            quantities(i) = quantities(i + 1)
            suppliers(i) = suppliers(i + 1)

        Next

        productCount -= 1

        UpdateInventoryList()
        UpdateStatistics()

        MessageBox.Show("Product Deleted")

    End Sub

    Private Sub UpdateStatistics()

        lblTotalProducts.Text = productCount.ToString()

        Dim totalValue As Double = 0

        For i As Integer = 0 To productCount - 1

            totalValue += prices(i) * quantities(i)

        Next

        lblInventoryValue.Text = totalValue.ToString()

        Dim lowStock As Integer = 0

        For i As Integer = 0 To productCount - 1

            If quantities(i) < 5 Then
                lowStock += 1
            End If

        Next

        lblLowStock.Text = lowStock.ToString()

    End Sub

    Private Sub UpdateInventoryList()

        lstInventory.Items.Clear()

        For i As Integer = 0 To productCount - 1

            lstInventory.Items.Add(
                productNames(i) &
                " | " &
                categories(i) &
                " | Ksh " &
                prices(i) &
                " | Qty: " &
                quantities(i)
            )

        Next

    End Sub

    Private Sub lstInventory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstInventory.SelectedIndexChanged
        If lstInventory.SelectedIndex = -1 Then
            Exit Sub
        End If

        Dim selectedIndex As Integer =
            lstInventory.SelectedIndex

        txtProductName.Text = productNames(selectedIndex)
        cmbCategory.Text = categories(selectedIndex)
        txtPrice.Text = prices(selectedIndex).ToString()
        txtQuantity.Text = quantities(selectedIndex).ToString()
        txtSupplier.Text = suppliers(selectedIndex)
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtProductName.Text = "" Then
            MessageBox.Show("Enter Product Name")
            Exit Sub
        End If

        If Not IsNumeric(txtPrice.Text) Then
            MessageBox.Show("Enter valid price")
            Exit Sub
        End If

        If Not IsNumeric(txtQuantity.Text) Then
            MessageBox.Show("Enter valid quantity")
            Exit Sub
        End If


        If lstInventory.SelectedIndex = -1 Then
            MessageBox.Show("Select a product to update")
            Exit Sub
        End If

        Dim selectedIndex As Integer =
            lstInventory.SelectedIndex

        productNames(selectedIndex) = txtProductName.Text
        categories(selectedIndex) = cmbCategory.Text
        prices(selectedIndex) = Double.Parse(txtPrice.Text)
        quantities(selectedIndex) = Integer.Parse(txtQuantity.Text)
        suppliers(selectedIndex) = txtSupplier.Text

        UpdateInventoryList()
        UpdateStatistics()

        MessageBox.Show("Product Updated Successfully")

    End Sub
End Class
