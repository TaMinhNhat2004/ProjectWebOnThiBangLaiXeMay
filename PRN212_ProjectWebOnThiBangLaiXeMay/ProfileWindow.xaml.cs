using System;
using System.Globalization;
using System.Windows;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class ProfileWindow : Window
    {
        private User _currentUser;
        public ProfileWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DataContext = _currentUser;
            txtFullName.Text = _currentUser.FullName;
            txtUsername.Text = _currentUser.Username;
            txtEmail.Text = _currentUser.Email;
            txtDateOfBirth.Text = _currentUser.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            txtGender.Text = _currentUser.Gender;
            txtRole.Text = _currentUser.Role;
        }

        private void EditProfile_Button(object sender, RoutedEventArgs e)
        {
            EditProfileWindow editProfile = new EditProfileWindow(_currentUser);
            editProfile.Show();
            this.Close();
        }

        private void Back_Button(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có muốn quay lại không?", "Quay lại", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (_currentUser.Role == "Admin")
                {
                    AdminMainWindow adminMainWindow = new AdminMainWindow(_currentUser);
                    adminMainWindow.Show();
                }
                else
                {
                    MainWindow mainWindow = new MainWindow(_currentUser);
                    mainWindow.Show();
                }
                this.Close();
            }                
        }
    }
}