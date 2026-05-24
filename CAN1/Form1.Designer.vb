<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class login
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
        Username = New Label()
        password = New Label()
        TextUsername = New TextBox()
        TextPassword = New TextBox()
        btnlogin = New Button()
        SuspendLayout()
        ' 
        ' Username
        ' 
        Username.AutoSize = True
        Username.Location = New Point(224, 154)
        Username.Name = "Username"
        Username.Size = New Size(82, 24)
        Username.TabIndex = 0
        Username.Text = "用户名："
        ' 
        ' password
        ' 
        password.AutoSize = True
        password.Location = New Point(242, 212)
        password.Name = "password"
        password.Size = New Size(64, 24)
        password.TabIndex = 1
        password.Text = "密码："
        ' 
        ' TextUsername
        ' 
        TextUsername.Location = New Point(330, 154)
        TextUsername.Name = "TextUsername"
        TextUsername.Size = New Size(150, 30)
        TextUsername.TabIndex = 2
        ' 
        ' TextPassword
        ' 
        TextPassword.Location = New Point(330, 212)
        TextPassword.Name = "TextPassword"
        TextPassword.PasswordChar = "*"c
        TextPassword.Size = New Size(150, 30)
        TextPassword.TabIndex = 3
        ' 
        ' btnlogin
        ' 
        btnlogin.Location = New Point(330, 278)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(112, 34)
        btnlogin.TabIndex = 4
        btnlogin.Text = "登录"
        btnlogin.UseVisualStyleBackColor = True
        ' 
        ' login
        ' 
        AutoScaleDimensions = New SizeF(11F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlLightLight
        BackgroundImage = My.Resources.Resources.fengjing
        ClientSize = New Size(800, 450)
        Controls.Add(btnlogin)
        Controls.Add(TextPassword)
        Controls.Add(TextUsername)
        Controls.Add(password)
        Controls.Add(Username)
        Name = "login"
        Text = "login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Username As Label
    Friend WithEvents password As Label
    Friend WithEvents TextUsername As TextBox
    Friend WithEvents TextPassword As TextBox
    Friend WithEvents btnlogin As Button

End Class
