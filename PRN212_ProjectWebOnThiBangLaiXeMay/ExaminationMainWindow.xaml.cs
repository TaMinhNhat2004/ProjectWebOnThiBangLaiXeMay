using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class ExaminationMainWindow : Window
    {
        private User _currentUser;
        private Exam _currentExam;
        private List<Question> _questions;
        private int _currentQuestionIndex = 0;
        private DispatcherTimer _timer;
        private TimeSpan _examDuration = TimeSpan.FromMinutes(30);
        private TimeSpan _timeRemaining;
        private Dictionary<int, string> userAnswers = new Dictionary<int, string>();

        public ExaminationMainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _timeRemaining = _examDuration;
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            LoadRandomExam();
            LoadExamData();
            DisplayQuestion();
            UpdateProgressBar();
        }

        private void LoadRandomExam()
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                var randomExam = context.Exams.OrderBy(r => Guid.NewGuid()).FirstOrDefault();
                if (randomExam != null)
                {
                    _currentExam = randomExam;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy đề thi nào trong cơ sở dữ liệu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
        }

        private void LoadExamData()
        {
            if (_currentExam == null)
            {
                MessageBox.Show("Không có đề thi hiện tại để tải dữ liệu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                _questions = context.Questions.Where(q => q.ExamId == _currentExam.ExamId).ToList();
            }

            txtExamCode.Content = _currentExam.ExamId.ToString();
            txtExamTitle.Content = _currentExam.ExamTitle;
            txtTotalQuestions.Content = _questions?.Count.ToString() ?? "0";
            txtUserName.Content = _currentUser.FullName;
        }

        private void DisplayQuestion()
        {
            if (_questions == null || _currentQuestionIndex >= _questions.Count || _currentQuestionIndex < 0)
                return;

            var question = _questions[_currentQuestionIndex];
            txtQuestionText.Text = $"Câu {question.QuestionNo}: {question.QuestionText}";

            // Clear trước
            ClearCheckBoxSelection();

            // Set options
            SetOptionText(chkOptionA, txtOptionA, question.AnswerOption1, 'A');
            SetOptionText(chkOptionB, txtOptionB, question.AnswerOption2, 'B');
            SetOptionText(chkOptionC, txtOptionC, question.AnswerOption3, 'C');
            SetOptionText(chkOptionD, txtOptionD, question.AnswerOption4, 'D');

            // Hiển thị hình ảnh nếu có
            imgQuestion.Visibility = string.IsNullOrEmpty(question.ImgUrl) ? Visibility.Collapsed : Visibility.Visible;
            if (imgQuestion.Visibility == Visibility.Visible)
            {
                imgQuestion.Source = new BitmapImage(new Uri(question.ImgUrl));
            }

            // Khôi phục đáp án đã chọn
            RestoreSelectedAnswer(question.QuestionId);
        }

        private void RestoreSelectedAnswer(int questionId)
        {
            if (userAnswers.TryGetValue(questionId, out string userAnswer))
            {
                switch (userAnswer)
                {
                    case "A":
                        chkOptionA.IsChecked = true;
                        break;
                    case "B":
                        chkOptionB.IsChecked = true;
                        break;
                    case "C":
                        chkOptionC.IsChecked = true;
                        break;
                    case "D":
                        chkOptionD.IsChecked = true;
                        break;
                }
            }
        }

        private void SetOptionText(CheckBox checkBox, TextBlock textBlock, string answerOption, char optionChar)
        {
            if (!string.IsNullOrEmpty(answerOption))
            {
                checkBox.Visibility = Visibility.Visible;
                textBlock.Text = $"{optionChar}. {answerOption}";
            }
            else
            {
                checkBox.Visibility = Visibility.Collapsed;
                textBlock.Text = "";
            }
        }

        private void ClearCheckBoxSelection()
        {
            chkOptionA.IsChecked = false;
            chkOptionB.IsChecked = false;
            chkOptionC.IsChecked = false;
            chkOptionD.IsChecked = false;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));
            UpdateTimeDisplay();
            if (_timeRemaining <= TimeSpan.Zero)
            {
                MessageBox.Show("Đã hết thời gian làm bài!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                FinishAndSaveExamResult();
            }
        }

        private void UpdateTimeDisplay()
        {
            string timeString = $"{_timeRemaining.Minutes:00}:{_timeRemaining.Seconds:00}";
            lblTimeRemaining.Content = timeString;
        }

        private void UpdateProgressBar()
        {
            int answeredCount = userAnswers.Count;
            int totalQuestions = _questions?.Count ?? 0;

            if (totalQuestions > 0)
            {
                double percentage = (double)answeredCount / totalQuestions * 100;
                progressBar.Value = percentage;

                // Đổi màu thanh progress bar
                if (answeredCount == totalQuestions)
                {
                    // Màu xanh lá khi hoàn thành
                    progressBar.Foreground = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    // Màu xanh dương khi đang làm
                    progressBar.Foreground = new SolidColorBrush(Colors.DodgerBlue);
                }

                txtProgressLabel.Text = $"Tiến độ: {answeredCount}/{totalQuestions} câu";
            }
        }

        private void BtnPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuestionIndex > 0)
            {
                _currentQuestionIndex--;
                DisplayQuestion();
            }
            else
            {
                _currentQuestionIndex = _questions.Count - 1;
                DisplayQuestion();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuestionIndex < _questions.Count - 1)
            {
                _currentQuestionIndex++;
                DisplayQuestion();
            }
            else
            {
                _currentQuestionIndex = 0;
                DisplayQuestion();
            }
        }

        private void ChkConfirm_Checked(object sender, RoutedEventArgs e)
        {
            btnFinish.IsEnabled = true;
            btnFinish.Background = new SolidColorBrush(Colors.Blue);
            btnFinish.Foreground = new SolidColorBrush(Colors.White);
            btnFinish.BorderBrush = new SolidColorBrush(Colors.Gray);
        }

        private void ChkConfirm_Unchecked(object sender, RoutedEventArgs e)
        {
            btnFinish.IsEnabled = false;
            btnFinish.Background = new SolidColorBrush(Colors.Gray);
            btnFinish.Foreground = new SolidColorBrush(Colors.LightGray);
            btnFinish.BorderBrush = new SolidColorBrush(Colors.Gray);
        }

        private void BtnFinish_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn đã chắc chắn muốn nộp bài ôn luyện?", "Thông báo", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                FinishAndSaveExamResult();
            }
        }

        private void FinishAndSaveExamResult()
        {
            _timer.Stop();
            UpdateTimeDisplay();
            int correctAnswers = 0;
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                var allQuestions = context.Questions
                    .Where(q => q.ExamId == _currentExam.ExamId)
                    .ToList();

                foreach (var question in allQuestions)
                {
                    if (userAnswers.TryGetValue(question.QuestionId, out string userAnswer))
                    {
                        if (userAnswer == GetAnswerOptionLetter(question.CorrectAnswer, question))
                        {
                            correctAnswers++;
                        }
                    }
                }

                var examResult = new ExamResult
                {
                    UserId = _currentUser.UserId,
                    ExamId = _currentExam.ExamId,
                    ExamDate = DateTime.Now,
                    CorrectAnswers = correctAnswers,
                    ExamResultDetails = allQuestions.Select(q => new ExamResultDetail
                    {
                        QuestionId = q.QuestionId,
                        SelectedAnswer = userAnswers.ContainsKey(q.QuestionId) ? userAnswers[q.QuestionId] : null
                    }).ToList()
                };

                context.ExamResults.Add(examResult);
                context.SaveChanges();
            }

            MessageBox.Show($"Bạn đã hoàn thành bài thi!\n" +
                            $"Số câu đúng: {correctAnswers}/{_questions.Count}\n",
                            "Kết quả", MessageBoxButton.OK, MessageBoxImage.Information);

            MainWindow mainWindow = new MainWindow(_currentUser);
            mainWindow.Show();
            Close();
        }

        private string GetAnswerOptionLetter(string correctAnswer, Question question)
        {
            if (correctAnswer == question.AnswerOption1)
                return "A";
            else if (correctAnswer == question.AnswerOption2)
                return "B";
            else if (correctAnswer == question.AnswerOption3)
                return "C";
            else if (correctAnswer == question.AnswerOption4)
                return "D";

            return "";
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (_questions == null || _currentQuestionIndex >= _questions.Count)
                return;

            var question = _questions[_currentQuestionIndex];
            var checkBox = sender as CheckBox;

            if (checkBox != null)
            {
                string answer = checkBox.Content.ToString();

                // Lưu đáp án vào dictionary
                userAnswers[question.QuestionId] = answer;

                // Cập nhật progress bar
                UpdateProgressBar();
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_questions == null || _currentQuestionIndex >= _questions.Count)
                return;

            var question = _questions[_currentQuestionIndex];

            // Kiểm tra xem có checkbox nào đang được chọn không
            bool hasSelection = chkOptionA.IsChecked == true ||
                               chkOptionB.IsChecked == true ||
                               chkOptionC.IsChecked == true ||
                               chkOptionD.IsChecked == true;

            // Nếu không còn checkbox nào được chọn, xóa câu trả lời
            if (!hasSelection && userAnswers.ContainsKey(question.QuestionId))
            {
                userAnswers.Remove(question.QuestionId);
                UpdateProgressBar();
            }
        }
    }
}