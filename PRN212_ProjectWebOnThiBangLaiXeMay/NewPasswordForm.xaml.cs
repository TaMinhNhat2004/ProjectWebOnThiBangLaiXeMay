using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System;
using System.Linq;
using System.Windows;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    /// <summary>
    /// Interaction logic for NewPasswordForm.xaml
    /// </summary>
    public partial class NewPasswordForm : Window
    {
        public string Email { get; set; }

        public NewPasswordForm(string email)
        {
            InitializeComponent();
            Email = email;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = pwdNew.Password;
            string confirmPassword = pwdConfirm.Password;

            if (newPassword == confirmPassword)
            {
                if (UpdatePassword(Email, newPassword))
                {
                    MessageBox.Show("Mật khẩu đã được cập nhật thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra khi cập nhật mật khẩu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool UpdatePassword(string email, string newPassword)
        {
            try
            {
                using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Email == email);
                    if (user != null)
                    {
                        user.Password = newPassword;
                        context.SaveChanges();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }
    }
}
