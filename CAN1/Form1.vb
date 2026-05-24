Public Class login
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Username.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles password.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        ' 用户名是 admin，密码是 123456
        Dim correctUsername As String = "admin"
        Dim correctPassword As String = "123456"

        If TextUsername.Text = correctUsername AndAlso TextPassword.Text = correctPassword Then

            ' 如果一致，弹出成功提示
            MessageBox.Show("登录成功！欢迎回来。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Else
            ' 如果不一致，弹出错误提示，并清空密码框让用户重新输入
            MessageBox.Show("用户名或密码错误，请重试！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TextPassword.Clear() ' 清空密码框
            TextUsername.Focus() ' 让光标重新回到用户名输入框
        End If
    End Sub

    Private Sub TextUsername_TextChanged(sender As Object, e As EventArgs) Handles TextUsername.TextChanged

    End Sub

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
