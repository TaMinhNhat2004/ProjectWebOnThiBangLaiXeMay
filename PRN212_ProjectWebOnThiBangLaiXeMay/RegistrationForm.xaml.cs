
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class RegistrationForm : Window
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void LoginLink_Click(object sender, RoutedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void ButtonRegistration_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = txtFullname.Text.Trim();
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password.Trim();
                string confirmPassword = txtConfirmPassword.Password.Trim();
                string email = txtEmail.Text.Trim();
                DateTime? dateOfBirth = txtDateofBirth.SelectedDate;
                string gender = (txtGender.SelectedItem as ComboBoxItem)?.Content?.ToString() == "Nam" ? "Male" : "Female";

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                    string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(email) || !dateOfBirth.HasValue || string.IsNullOrEmpty(gender))
                {
                    throw new Exception("Bạn không được để trống thông tin");
                }

                if (password != confirmPassword)
                {
                    throw new Exception("Mật khẩu và xác nhận mật khẩu của bạn không trùng khớp");
                }

                if (!IsValidPassword(password))
                {
                    throw new Exception("Mật khẩu của bạn bắt buộc phải có 8 kí tự trong đó có ít nhất 1 chữ cái in hoa, 1 chữ cái in thường, 1 số");
                }

                if (!IsValidEmail(email))
                {
                    throw new Exception("Email của bạn không đúng định dạng");
                }

                if (!IsOver18(dateOfBirth.Value))
                {
                    throw new Exception("Bạn phải đủ 18 tuổi mới được đăng kí");
                }

                if (IsUsernameOrEmailExists(username, email))
                {
                    throw new Exception("Tên đăng nhập hoặc email đã tồn tại");
                }

                RegisterNewUser(username, password, confirmPassword, fullName, dateOfBirth.Value, email, gender);

                MessageBox.Show("Đăng kí thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
           
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterNewUser(string username, string password, string confirmPassword, string fullName, DateTime dateOfBirth, string email, string gender)
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                var user = new User
                {
                    Username = username,
                    Password = password,
                    Confirmpassword = confirmPassword,
                    FullName = fullName,
                    Email = email,
                    DateOfBirth = DateOnly.FromDateTime(dateOfBirth),
                    Gender = gender
                };
                context.Users.Add(user);
                context.SaveChanges();
            }
        }

        private bool IsValidEmail(string email)
        {
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private bool IsValidPassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit);
        }

        private bool IsOver18(DateTime dateOfBirth)
        {
            return (DateTime.Now - dateOfBirth).TotalDays / 365.25 >= 18;
        }

        private bool IsUsernameOrEmailExists(string username, string email)
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                bool usernameExists = context.Users.Any(u => u.Username == username);
                bool emailExists = context.Users.Any(u => u.Email == email);
                return usernameExists || emailExists;
            }
        }
    }
}