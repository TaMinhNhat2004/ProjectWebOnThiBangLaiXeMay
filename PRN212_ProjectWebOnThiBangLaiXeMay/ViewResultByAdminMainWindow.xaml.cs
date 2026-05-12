using Microsoft.EntityFrameworkCore;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class ViewResultByAdminMainWindow : Window
    {
        private User _currentUser;
        private List<ExamResult> _examResults;

        public ViewResultByAdminMainWindow(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadData();
        }

        private void LoadData()
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                _examResults = context.ExamResults
                                      .Include(er => er.User)
                                      .Include(er => er.Exam)
                                      .ToList();
                dgExamResults.ItemsSource = _examResults;
            }
        }

        private void dgExamResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedResult = (ExamResult)dgExamResults.SelectedItem;
            if (selectedResult != null)
            {
                LoadExamResultDetails(selectedResult);
            }
        }

        private void LoadExamResultDetails(ExamResult examResult)
        {
            using (var context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext())
            {
                var detailedResults = context.ExamResults
                    .Include(er => er.Exam)
                    .ThenInclude(e => e.Questions)
                    .Include(er => er.ExamResultDetails)
                    .Where(er => er.ResultId == examResult.ResultId)
                    .Select(er => new
                    {
                        Questions = er.Exam.Questions.Select(q => new
                        {
                            QuestionText = q.QuestionText,
                            SelectedAnswer = GetAnswerContent(q, er.ExamResultDetails
                                .Where(erd => erd.QuestionId == q.QuestionId)
                                .Select(erd => erd.SelectedAnswer)
                                .FirstOrDefault()),
                            CorrectAnswer = q.CorrectAnswer,
                            Result = IsAnswerCorrect(
                                GetAnswerContent(q, er.ExamResultDetails
                                    .Where(erd => erd.QuestionId == q.QuestionId)
                                    .Select(erd => erd.SelectedAnswer)
                                    .FirstOrDefault()),
                                q.CorrectAnswer)
                        }).ToList()
                    })
                    .FirstOrDefault();

                if (detailedResults != null)
                {
                    dgExamResultDetails.ItemsSource = detailedResults.Questions;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin chi tiết.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private static string GetAnswerContent(Question question, string answerLetter)
        {
            return answerLetter switch
            {
                "A" => question.AnswerOption1,
                "B" => question.AnswerOption2,
                "C" => question.AnswerOption3 ?? "Không có thông tin",
                "D" => question.AnswerOption4 ?? "Không có thông tin",
                _ => "Không có thông tin"
            };
        }

        private static string IsAnswerCorrect(string selectedAnswer, string correctAnswer)
        {
            return selectedAnswer.Trim().Equals(correctAnswer.Trim(), System.StringComparison.OrdinalIgnoreCase) ? "Đúng" : "Sai";
        }

        private void BackToMainWindow_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có muốn quay lại không?", "Quay lại", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                AdminMainWindow mainWindow = new AdminMainWindow(_currentUser);
                mainWindow.Show();
                this.Close();
            }
        }
    }
}