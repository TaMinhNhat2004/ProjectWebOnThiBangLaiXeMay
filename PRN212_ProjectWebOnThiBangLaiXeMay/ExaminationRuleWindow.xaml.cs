using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class ExaminationRuleWindow : Window
    {
        private User _currentUser;

        public ExaminationRuleWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DataContext = this;
        }

        public User CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        private void ChkConfirm_Checked(object sender, RoutedEventArgs e)
        {
            btnNext.IsEnabled = true;
            btnNext.Background = new SolidColorBrush(Colors.Blue);
            btnNext.Foreground = new SolidColorBrush(Colors.White);
            btnNext.BorderBrush = new SolidColorBrush(Colors.Gray);
        }

        private void ChkConfirm_Unchecked(object sender, RoutedEventArgs e)
        {
            btnNext.IsEnabled = false;
            btnNext.Background = new SolidColorBrush(Colors.Gray);
            btnNext.Foreground = new SolidColorBrush(Colors.LightGray);
            btnNext.BorderBrush = new SolidColorBrush(Colors.Gray);
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn đã chắc chắn muốn vào ôn luyện thi?", "Thông báo", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                ExaminationMainWindow examWindow = new ExaminationMainWindow(_currentUser);
                examWindow.Show();
                this.Close();
            }
        }
    }
}
