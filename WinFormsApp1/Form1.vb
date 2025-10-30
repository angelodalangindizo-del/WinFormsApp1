Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class Form1
    Inherits Form

    ' 🔗 MySQL connection string
    Private ReadOnly connectionString As String = "server=localhost;userid=root;password=;database=test2;Convert Zero Datetime=True;"
    Private conn As New MySqlConnection(connectionString)

    ' 📝 Declare controls
    Private txtFirstname As New TextBox()
    Private txtLastname As New TextBox()
    Private txtMiddlename As New TextBox()
    Private txtCourse As New TextBox()
    Private txtYear As New TextBox()
    Private txtAge As New TextBox()
    Private txtAddress As New TextBox()
    Private cmbGender As New ComboBox()
    Private cmbCivilStatus As New ComboBox()
    Private btnSave As New Button()

    Public Sub New()
        ' === Form Properties ===
        Me.Text = "Student Registration"
        Me.Size = New Size(850, 320)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.LightPink

        ' === Layout ===
        Dim labelWidth As Integer = 90
        Dim controlWidth As Integer = 150
        Dim rowHeight As Integer = 30
        Dim spacing As Integer = 25
        Dim topOffset As Integer = 20

        Dim col1X As Integer = 30
        Dim col2X As Integer = col1X + labelWidth + controlWidth + spacing
        Dim col3X As Integer = col2X + labelWidth + controlWidth + spacing

        ' === Row 1: Name Fields ===
        AddField("First Name", txtFirstname, col1X, topOffset)
        AddField("Last Name", txtLastname, col2X, topOffset)
        AddField("Middle Name", txtMiddlename, col3X, topOffset)

        ' === Row 2: Course, Year, Age ===
        topOffset += rowHeight
        AddField("Course", txtCourse, col1X, topOffset)
        AddField("Year", txtYear, col2X, topOffset)
        AddField("Age", txtAge, col3X, topOffset)

        ' === Row 3: Address ===
        topOffset += rowHeight
        Dim lblAddress As New Label()
        lblAddress.Text = "Address"
        lblAddress.Location = New Point(col1X, topOffset)
        lblAddress.Size = New Size(labelWidth, 20)
        txtAddress.Location = New Point(col1X + labelWidth + 5, topOffset)
        txtAddress.Size = New Size(580, 20)
        Me.Controls.Add(lblAddress)
        Me.Controls.Add(txtAddress)

        ' === Row 4: Gender & Civil Status ===
        topOffset += rowHeight
        AddField("Gender", cmbGender, col1X, topOffset)
        AddField("Civil Status", cmbCivilStatus, col2X, topOffset)

        ' === Row 5: Save Button ===
        topOffset += rowHeight + 10
        btnSave.Text = "Save"
        btnSave.Size = New Size(100, 30)
        btnSave.Location = New Point(col1X, topOffset)
        AddHandler btnSave.Click, AddressOf btnSave_Click
        Me.Controls.Add(btnSave)

        ' === ComboBox Options ===
        cmbGender.Items.AddRange(New String() {"Male", "Female"})
        cmbCivilStatus.Items.AddRange(New String() {"Single", "Married", "Widowed"})

        ' === Test connection when form loads ===
        AddHandler Me.Load, AddressOf Form1_Load
    End Sub

    ' === Helper function: Add label + input field ===
    Private Sub AddField(labelText As String, control As Control, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = labelText
        lbl.Location = New Point(x, y)
        lbl.Size = New Size(80, 20)
        control.Location = New Point(x + 85, y)
        control.Size = New Size(120, 20)
        Me.Controls.Add(lbl)
        Me.Controls.Add(control)
    End Sub

    ' === Test connection ===
    Private Sub Form1_Load(sender As Object, e As EventArgs)
        Try
            conn.Open()
            MessageBox.Show("✅ Connected to MySQL successfully.", "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Connection failed: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' === Save to database ===
    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        ' Validation
        If txtFirstname.Text.Trim() = "" OrElse txtLastname.Text.Trim() = "" OrElse txtAge.Text.Trim() = "" Then
            MessageBox.Show("⚠️ Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim ageValue As Integer
        If Not Integer.TryParse(txtAge.Text, ageValue) Then
            MessageBox.Show("⚠️ Please enter a valid numeric age.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "
                INSERT INTO person 
                (firstname, lastname, middlename, course, year, address, gender, civilstatus, age)
                VALUES 
                (@firstname, @lastname, @middlename, @course, @year, @address, @gender, @civilstatus, @age)
            "

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text.Trim())
                cmd.Parameters.AddWithValue("@lastname", txtLastname.Text.Trim())
                cmd.Parameters.AddWithValue("@middlename", txtMiddlename.Text.Trim())
                cmd.Parameters.AddWithValue("@course", txtCourse.Text.Trim())
                cmd.Parameters.AddWithValue("@year", txtYear.Text.Trim())
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())
                cmd.Parameters.AddWithValue("@gender", cmbGender.Text.Trim())
                cmd.Parameters.AddWithValue("@civilstatus", cmbCivilStatus.Text.Trim())
                cmd.Parameters.AddWithValue("@age", ageValue)

                Dim rows = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("✅ Student record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearFields()
                Else
                    MessageBox.Show("⚠️ Failed to insert record.", "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As MySqlException
            MessageBox.Show("❌ MySQL Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("❌ Unexpected error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' === Clears form fields ===
    Private Sub ClearFields()
        txtFirstname.Clear()
        txtLastname.Clear()
        txtMiddlename.Clear()
        txtCourse.Clear()
        txtYear.Clear()
        txtAddress.Clear()
        txtAge.Clear()
        cmbGender.SelectedIndex = -1
        cmbCivilStatus.SelectedIndex = -1
    End Sub
End Class
