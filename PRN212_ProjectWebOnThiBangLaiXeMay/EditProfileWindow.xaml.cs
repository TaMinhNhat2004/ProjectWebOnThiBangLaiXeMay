using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class EditProfileWindow : Window
    {
        private User _currentUser;

        public EditProfileWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DataContext = _currentUser;

            // Set CheckBox states based on the current user's gender
            if (_currentUser.Gender.Equals("Nam", StringComparison.OrdinalIgnoreCase))
            {
                chkMale.IsChecked = true;
                chkFemale.IsChecked = false;
            }
            else if (_currentUser.Gender.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                chkMale.IsChecked = false;
                chkFemale.IsChecked = true;
            }
            else
            {
                chkMale.IsChecked = false;
                chkFemale.IsChecked = false;
            }
        }

        private void SaveProfile_Button(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = txtFullName.Text.Trim();
                string username = txtUsername.Text.Trim();
                string email = txtEmail.Text.Trim();
                DateTime? dateOfBirth = ParseDate(txtDateOfBirth.Text);

                // Determine the gender based on CheckBox states
                string gender = "";
                if (chkMale.IsChecked == true && chkFemale.IsChecked == true)
                {
                    gender = "Khác";
                }
                else if (chkMale.IsChecked == true)
                {
                    gender = "Nam";
                }
                else if (chkFemale.IsChecked == true)
                {
                    gender = "Nữ";
                }

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || !dateOfBirth.HasValue || string.IsNullOrEmpty(gender))
                {
                    throw new Exception("Bạn không được để trống thông tin");
                }

                if (!IsValidEmail(email))
                {
                    throw new Exception("Email không hợp lệ.");
                }

                if (!IsOver18(dateOfBirth.Value))
                {
                    throw new Exception("Bạn phải đủ 18 tuổi.");
                }

                if (!IsValidGender(gender))
                {
                    throw new Exception("Giới tính không hợp lệ. Vui lòng chọn 'Nam', 'Nữ' hoặc 'Khác'.");
                }

                if (IsUsernameOrEmailExists(username, email, _currentUser.UserId))
                {
                    throw new Exception("Tên đăng nhập hoặc email đã tồn tại.");
                }

                MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn lưu thông tin không?", "Xác nhận lưu thông tin", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _currentUser.FullName = fullName;
                    _currentUser.Username = username;
                    _currentUser.Email = email;
                    _currentUser.DateOfBirth = dateOfBirth.HasValue ? DateOnly.FromDateTime(dateOfBirth.Value) : DateOnly.MinValue;
                    _currentUser.Gender = gender;

                    using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
                    {
                        context.Users.Update(_currentUser);
                        context.SaveChanges();
                    }

                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    ProfileWindow profileWindow = new ProfileWindow(_currentUser);
                    profileWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private DateTime? ParseDate(string date)
        {
            if (DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
            {
                return parsedDate;
            }
            return null;
        }

        private bool IsValidEmail(string email)
        {
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private bool IsOver18(DateTime dateOfBirth)
        {
            return (DateTime.Now - dateOfBirth).TotalDays / 365.25 >= 18;
        }

        private bool IsValidGender(string gender)
        {
            return gender.Equals("Nam", StringComparison.OrdinalIgnoreCase) || gender.Equals("Nữ", StringComparison.OrdinalIgnoreCase) || gender.Equals("Khác", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsUsernameOrEmailExists(string username, string email, int currentUserId)
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                bool usernameExists = context.Users.Any(u => u.Username == username && u.UserId != currentUserId);
                bool emailExists = context.Users.Any(u => u.Email == email && u.UserId != currentUserId);
                return usernameExists || emailExists;
            }
        }
    }
}
