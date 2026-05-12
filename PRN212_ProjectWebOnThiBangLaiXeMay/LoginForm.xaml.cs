using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class LoginForm : Window
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void RegisterLink_Click(object sender, RoutedEventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.Show();
            this.Close();
        }

        private void ResetPasswordLink_Click(object sender, RoutedEventArgs e)
        {
            ResetPasswordForm resetPasswordForm = new ResetPasswordForm();
            resetPasswordForm.Show();
            this.Close();
        }

        private void ButtonLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    if (user.Role == "Admin")
                    {
                        AdminMainWindow adminMainWindow = new AdminMainWindow(user);
                        adminMainWindow.Show();
                    }
                    else
                    {
                        MainWindow mainWindow = new MainWindow(user);
                        mainWindow.Show();
                    }
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}