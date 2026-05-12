using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System.ComponentModel;
using System.Windows;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class AdminMainWindow : Window, INotifyPropertyChanged
    {
        private User? _currentUser;
        public User? CurrentUser
        {
            get { return _currentUser; }
            set
            {
                if (_currentUser != value)
                {
                    _currentUser = value;
                    OnPropertyChanged(nameof(CurrentUser));
                    OnPropertyChanged(nameof(FullName));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public AdminMainWindow(User? user)
        {
            InitializeComponent();
            CurrentUser = user;
            DataContext = this;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }        

        public string FullName => CurrentUser?.FullName ?? "Unknown";

        private void LogOutAccount_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có muốn đăng xuất tài khoản của mình không?", "Đăng xuất", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser != null)
            {
                ProfileWindow profileWindow = new ProfileWindow(CurrentUser);
                profileWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Không thể mở cửa sổ hồ sơ", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void QuestionManagement_Click(object sender, RoutedEventArgs e)
        {
            QuestionManagementWindow questionManagement = new QuestionManagementWindow(CurrentUser);
            questionManagement.Show();
            this.Close();
        }
        private void ViewResult_Click(object sender, RoutedEventArgs e)
        {
            ViewResultByAdminMainWindow viewResult = new ViewResultByAdminMainWindow(CurrentUser);
            viewResult.Show();
            this.Close();
        }
    }
}
