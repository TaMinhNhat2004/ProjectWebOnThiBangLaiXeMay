using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private User? _currentUser;
        public event PropertyChangedEventHandler? PropertyChanged;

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

        public string FullName => CurrentUser?.FullName ?? "Unknown";

        public MainWindow(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            DataContext = this;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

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

        private void StartExam_Click(object sender, RoutedEventArgs e)
        {
            ExaminationRuleWindow examinationRuleWindow = new ExaminationRuleWindow(_currentUser);
            examinationRuleWindow.Show();
            this.Close();
        }

        private void ViewResult_Click(object sender, RoutedEventArgs e)
        {
            ViewResultByUserMainWindow viewResultByUser = new ViewResultByUserMainWindow(_currentUser);
            viewResultByUser.Show();
            this.Close();
        }
    }
}