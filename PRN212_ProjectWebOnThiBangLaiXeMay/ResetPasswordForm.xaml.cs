using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    /// <summary>
    /// Interaction logic for ResetPasswordForm.xaml
    /// </summary>
    public partial class ResetPasswordForm : Window
    {
        public ResetPasswordForm()
        {
            InitializeComponent();
        }

        private void LoginLink_Click(object sender, RoutedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text;
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không đúng định dạng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (IsEmailInDatabase(email))
            {
                NewPasswordForm newPasswordForm = new NewPasswordForm(email);
                newPasswordForm.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Email không tồn tại trong hệ thống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool IsEmailInDatabase(string email)
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                return context.Users.Any(user => user.Email == email);
            }
        }
    }
}
