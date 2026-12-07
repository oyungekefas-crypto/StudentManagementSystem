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
        lblTitle = New Label()
        btnAddSrudent = New Button()
        btnViewStudents = New Button()
        grpStudentDetails = New GroupBox()
        cmbGender = New ComboBox()
        txtEmail = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        txtPhone = New TextBox()
        txtAdmission = New TextBox()
        lblEmail = New Label()
        lblPhone = New Label()
        lblGender = New Label()
        lblLastName = New Label()
        lblFirstName = New Label()
        lblAdmission = New Label()
        grpStudentDetails.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(230, 25)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(650, 55)
        lblTitle.TabIndex = 0
        lblTitle.Text = "STUDENT MANAGEMENT SYSTEM"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnAddSrudent
        ' 
        btnAddSrudent.BackColor = Color.SteelBlue
        btnAddSrudent.FlatStyle = FlatStyle.Flat
        btnAddSrudent.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAddSrudent.ForeColor = Color.White
        btnAddSrudent.Location = New Point(80, 110)
        btnAddSrudent.Name = "btnAddSrudent"
        btnAddSrudent.Size = New Size(180, 45)
        btnAddSrudent.TabIndex = 1
        btnAddSrudent.Text = "Add Sudent"
        btnAddSrudent.UseVisualStyleBackColor = False
        ' 
        ' btnViewStudents
        ' 
        btnViewStudents.BackColor = Color.SteelBlue
        btnViewStudents.FlatStyle = FlatStyle.Flat
        btnViewStudents.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnViewStudents.ForeColor = Color.White
        btnViewStudents.Location = New Point(280, 110)
        btnViewStudents.Name = "btnViewStudents"
        btnViewStudents.Size = New Size(180, 45)
        btnViewStudents.TabIndex = 2
        btnViewStudents.Text = "View Students"
        btnViewStudents.UseVisualStyleBackColor = False
        ' 
        ' grpStudentDetails
        ' 
        grpStudentDetails.BackColor = Color.White
        grpStudentDetails.Controls.Add(cmbGender)
        grpStudentDetails.Controls.Add(txtEmail)
        grpStudentDetails.Controls.Add(txtLastName)
        grpStudentDetails.Controls.Add(txtFirstName)
        grpStudentDetails.Controls.Add(txtPhone)
        grpStudentDetails.Controls.Add(txtAdmission)
        grpStudentDetails.Controls.Add(lblEmail)
        grpStudentDetails.Controls.Add(lblPhone)
        grpStudentDetails.Controls.Add(lblGender)
        grpStudentDetails.Controls.Add(lblLastName)
        grpStudentDetails.Controls.Add(lblFirstName)
        grpStudentDetails.Controls.Add(lblAdmission)
        grpStudentDetails.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpStudentDetails.Location = New Point(50, 180)
        grpStudentDetails.Name = "grpStudentDetails"
        grpStudentDetails.Size = New Size(980, 350)
        grpStudentDetails.TabIndex = 3
        grpStudentDetails.TabStop = False
        grpStudentDetails.Text = "Student Registration"
        ' 
        ' cmbGender
        ' 
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGender.FormattingEnabled = True
        cmbGender.Location = New Point(650, 50)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(260, 28)
        cmbGender.TabIndex = 12
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        txtEmail.Location = New Point(650, 170)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(260, 25)
        txtEmail.TabIndex = 11
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        txtLastName.Location = New Point(180, 170)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(260, 25)
        txtLastName.TabIndex = 10
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtFirstName.Location = New Point(180, 110)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(260, 25)
        txtFirstName.TabIndex = 9
        ' 
        ' txtPhone
        ' 
        txtPhone.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        txtPhone.Location = New Point(650, 110)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(260, 25)
        txtPhone.TabIndex = 7
        ' 
        ' txtAdmission
        ' 
        txtAdmission.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtAdmission.Location = New Point(180, 50)
        txtAdmission.Name = "txtAdmission"
        txtAdmission.Size = New Size(260, 25)
        txtAdmission.TabIndex = 6
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblEmail.Location = New Point(510, 170)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(95, 17)
        lblEmail.TabIndex = 5
        lblEmail.Text = "Email Address"
        lblEmail.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPhone.Location = New Point(510, 110)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(101, 17)
        lblPhone.TabIndex = 4
        lblPhone.Text = "Phone Number"
        lblPhone.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblGender.Location = New Point(510, 50)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(52, 17)
        lblGender.TabIndex = 3
        lblGender.Text = "Gender"
        lblGender.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLastName.Location = New Point(30, 170)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(73, 17)
        lblLastName.TabIndex = 2
        lblLastName.Text = "Last Name"
        lblLastName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFirstName.Location = New Point(30, 110)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(75, 17)
        lblFirstName.TabIndex = 1
        lblFirstName.Text = "First Name"
        lblFirstName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAdmission
        ' 
        lblAdmission.AutoSize = True
        lblAdmission.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAdmission.Location = New Point(30, 50)
        lblAdmission.Name = "lblAdmission"
        lblAdmission.Size = New Size(127, 17)
        lblAdmission.TabIndex = 0
        lblAdmission.Text = "Admission Number"
        lblAdmission.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1084, 661)
        Controls.Add(grpStudentDetails)
        Controls.Add(btnViewStudents)
        Controls.Add(btnAddSrudent)
        Controls.Add(lblTitle)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Management System"
        grpStudentDetails.ResumeLayout(False)
        grpStudentDetails.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnAddSrudent As Button
    Friend WithEvents btnViewStudents As Button
    Friend WithEvents grpStudentDetails As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblAdmission As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtAdmission As TextBox
    Friend WithEvents cmbGender As ComboBox

End Class
