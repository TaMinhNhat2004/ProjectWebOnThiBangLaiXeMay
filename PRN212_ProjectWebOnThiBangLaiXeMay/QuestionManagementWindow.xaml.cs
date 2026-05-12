using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using PRN212_ProjectWebOnThiBangLaiXeMay.Models;

namespace PRN212_ProjectWebOnThiBangLaiXeMay
{
    public partial class QuestionManagementWindow : Window
    {
        private User? _currentUser;
        private Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext context;
        private bool isSortAscending = true;
        private List<Question> questions = new List<Question>();
        private List<Question> filteredQuestions = new List<Question>();
        private string currentSortContext = "all";

        public QuestionManagementWindow(User? user)
        {
            InitializeComponent();
            InitializeDataContext();
            _currentUser = user;
            LoadDatas();
            LoadExams();
        }

        private void InitializeDataContext()
        {
            context = new Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có muốn quay lại không?", "Quay lại", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                AdminMainWindow adminMainWindow = new AdminMainWindow(_currentUser);
                adminMainWindow.Show();
                this.Close();
            }
        }

        private void AddQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string questionText = txtQuestion.Text.Trim();
                string answer1 = txtAnswer1.Text.Trim();
                string answer2 = txtAnswer2.Text.Trim();
                string answer3 = txtAnswer3.Text.Trim();
                string answer4 = txtAnswer4.Text.Trim();
                string correctAnswer = txtCorrectAnswer.Text.Trim();
                string imgUrl = (txtCurrentImage.Source as BitmapImage)?.UriSource?.AbsoluteUri ?? string.Empty;

                if (txtExamChoose.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn đề thi.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(questionText) || string.IsNullOrEmpty(answer1) || string.IsNullOrEmpty(answer2)
                    || string.IsNullOrEmpty(answer3) || string.IsNullOrEmpty(answer4) || string.IsNullOrEmpty(correctAnswer))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin câu hỏi và đáp án đúng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn thêm câu hỏi này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    int examId = (int)txtExamChoose.SelectedItem;
                    var maxQuestionNo = context.Questions
                        .Where(q => q.ExamId == examId)
                        .OrderByDescending(q => q.QuestionNo)
                        .Select(q => q.QuestionNo)
                        .FirstOrDefault();
                    Question newQuestion = new Question
                    {
                        ExamId = examId,
                        QuestionText = questionText,
                        AnswerOption1 = answer1,
                        AnswerOption2 = answer2,
                        AnswerOption3 = answer3,
                        AnswerOption4 = answer4,
                        CorrectAnswer = correctAnswer,
                        ImgUrl = imgUrl,
                        QuestionNo = maxQuestionNo + 1
                    };
                    context.Questions.Add(newQuestion);
                    context.SaveChanges();
                    LoadQuestions(examId);
                    ResetForm();

                    MessageBox.Show("Thêm câu hỏi thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi thêm mới câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgQuestions.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn câu hỏi cần cập nhật.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                dynamic selectedQuestion = dgQuestions.SelectedItem;
                int questionNo = selectedQuestion.question_no;
                int? examId = txtExamChoose.SelectedItem as int?;
                var questionToUpdate = context.Questions.FirstOrDefault(q => q.QuestionNo == questionNo && (examId == null || q.ExamId == examId));
                if (questionToUpdate == null)
                {
                    MessageBox.Show("Không tìm thấy câu hỏi cần cập nhật.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn cập nhật câu hỏi này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    int? originalExamId = questionToUpdate.ExamId;
                    int? newExamId = txtExamChoose.SelectedItem as int?;
                    questionToUpdate.ExamId = newExamId ?? questionToUpdate.ExamId;
                    questionToUpdate.QuestionText = txtQuestion.Text.Trim();
                    questionToUpdate.AnswerOption1 = txtAnswer1.Text.Trim();
                    questionToUpdate.AnswerOption2 = txtAnswer2.Text.Trim();
                    questionToUpdate.AnswerOption3 = txtAnswer3.Text.Trim();
                    questionToUpdate.AnswerOption4 = txtAnswer4.Text.Trim();
                    questionToUpdate.CorrectAnswer = txtCorrectAnswer.Text.Trim();
                    questionToUpdate.ImgUrl = (txtCurrentImage.Source as BitmapImage)?.UriSource?.AbsoluteUri ?? string.Empty;
                    context.SaveChanges();
                    if (originalExamId != newExamId)
                    {
                        if (originalExamId.HasValue)
                            UpdateQuestionNumbers(originalExamId.Value);
                        if (newExamId.HasValue)
                            UpdateQuestionNumbers(newExamId.Value);
                    }
                    if (newExamId.HasValue)
                    {
                        LoadQuestions(newExamId.Value);
                    }
                    else
                    {
                        LoadDatas();
                    }

                    ResetForm();
                    MessageBox.Show("Cập nhật câu hỏi thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật câu hỏi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgQuestions.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn câu hỏi cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                dynamic selectedQuestion = dgQuestions.SelectedItem;
                int questionNo = selectedQuestion.question_no;
                int? examId = txtExamChoose.SelectedItem as int?;
                var questionToDelete = context.Questions.FirstOrDefault(q => q.QuestionNo == questionNo && (examId == null || q.ExamId == examId));
                if (questionToDelete == null)
                {
                    MessageBox.Show("Không tìm thấy câu hỏi cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa câu hỏi này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    int? deletedExamId = questionToDelete.ExamId;
                    context.Questions.Remove(questionToDelete);
                    context.SaveChanges();
                    if (deletedExamId.HasValue)
                    {
                        UpdateQuestionNumbers(deletedExamId.Value);
                    }
                    if (examId.HasValue)
                    {
                        LoadQuestions(examId.Value);
                    }
                    else
                    {
                        LoadDatas();
                    }
                    ResetForm();
                    MessageBox.Show("Xóa câu hỏi thành công.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi xóa câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateQuestionNumbers(int examId)
        {
            var questions = context.Questions.Where(q => q.ExamId == examId).OrderBy(q => q.QuestionNo).ToList();
            for (int i = 0; i < questions.Count; i++)
            {
                questions[i].QuestionNo = i + 1;
            }
            context.SaveChanges();
        }

        private void LoadExams()
        {
            try
            {
                var exams = context.Exams.Select(e => e.ExamId).ToList();
                txtExamChoose.ItemsSource = exams;
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi load dữ liệu đề thi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtQuestion.Text = string.Empty;
            txtAnswer1.Text = string.Empty;
            txtAnswer2.Text = string.Empty;
            txtAnswer3.Text = string.Empty;
            txtAnswer4.Text = string.Empty;
            txtCorrectAnswer.Text = string.Empty;
            txtCurrentImage.Source = null;
        }

        private void LoadDatas()
        {
            try
            {
                ResetForm();
                questions = context.Questions.ToList();
                dgQuestions.ItemsSource = questions.Select(q => new
                {
                    question_no = q.QuestionNo,
                    question_text = q.QuestionText,
                    answer_option1 = q.AnswerOption1,
                    answer_option2 = q.AnswerOption2,
                    answer_option3 = q.AnswerOption3,
                    answer_option4 = q.AnswerOption4,
                    correct_answer = q.CorrectAnswer,
                    imgUrl = q.ImgUrl
                }).ToList();
                currentSortContext = "all";
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi load dữ liệu câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDatas();
            txtExamChoose.SelectedItem = null;
        }

        private void txtExamChoose_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtExamChoose.SelectedItem != null && txtExamChoose.SelectedItem is int selectedExamId)
            {
                LoadQuestions(selectedExamId);
            }
            else
            {
                LoadDatas();
            }
        }

        private void LoadQuestions(int examId)
        {
            try
            {
                filteredQuestions = context.Questions.Where(q => q.ExamId == examId).ToList();
                dgQuestions.ItemsSource = filteredQuestions.Select(q => new
                {
                    question_no = q.QuestionNo,
                    question_text = q.QuestionText,
                    answer_option1 = q.AnswerOption1,
                    answer_option2 = q.AnswerOption2,
                    answer_option3 = q.AnswerOption3,
                    answer_option4 = q.AnswerOption4,
                    correct_answer = q.CorrectAnswer,
                    imgUrl = q.ImgUrl
                }).ToList();
                currentSortContext = "exam";
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi load dữ liệu câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgQuestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgQuestions.SelectedItem != null)
            {
                dynamic selectedQuestion = dgQuestions.SelectedItem;
                txtQuestion.Text = selectedQuestion.question_text;
                txtAnswer1.Text = selectedQuestion.answer_option1;
                txtAnswer2.Text = selectedQuestion.answer_option2;
                txtAnswer3.Text = selectedQuestion.answer_option3;
                txtAnswer4.Text = selectedQuestion.answer_option4;
                txtCorrectAnswer.Text = selectedQuestion.correct_answer;
                if (!string.IsNullOrEmpty(selectedQuestion.imgUrl))
                {
                    txtCurrentImage.Source = new BitmapImage(new Uri(selectedQuestion.imgUrl));
                }
                else
                {
                    txtCurrentImage.Source = null;
                }
            }
        }

        private void ChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.gif)|*.jpg; *.jpeg; *.png; *.gif";
            if (openFileDialog.ShowDialog() == true)
            {
                string imagePath = openFileDialog.FileName;
                txtCurrentImage.Source = new BitmapImage(new Uri(imagePath));
            }
        }

        private void SearchButton_Click(object obj, RoutedEventArgs e)
        {
            try
            {
                string searchText = txtQuestion.Text.Trim();
                if (currentSortContext == "exam" && txtExamChoose.SelectedItem is int selectedExamId)
                {
                    filteredQuestions = context.Questions
                        .Where(q => q.ExamId == selectedExamId && q.QuestionText.Contains(searchText))
                        .ToList();
                }
                else
                {
                    filteredQuestions = context.Questions
                        .Where(q => q.QuestionText.Contains(searchText))
                        .ToList();
                }
                dgQuestions.ItemsSource = filteredQuestions.Select(q => new
                {
                    question_no = q.QuestionNo,
                    question_text = q.QuestionText,
                    answer_option1 = q.AnswerOption1,
                    answer_option2 = q.AnswerOption2,
                    answer_option3 = q.AnswerOption3,
                    answer_option4 = q.AnswerOption4,
                    correct_answer = q.CorrectAnswer,
                    imgUrl = q.ImgUrl
                }).ToList();
                currentSortContext = "search";
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi tìm kiếm câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SortButton_Click(object obj, RoutedEventArgs e)
        {
            try
            {
                IEnumerable<Question> sortedQuestions;
                switch (currentSortContext)
                {
                    case "exam":
                    case "search":
                        sortedQuestions = filteredQuestions;
                        break;
                    default:
                        sortedQuestions = questions;
                        break;
                }
                if (isSortAscending)
                {
                    sortedQuestions = sortedQuestions.OrderBy(q => q.QuestionText.Substring(0, 1));
                }
                else
                {
                    sortedQuestions = sortedQuestions.OrderByDescending(q => q.QuestionText.Substring(0, 1));
                }
                dgQuestions.ItemsSource = sortedQuestions.Select(q => new
                {
                    question_no = q.QuestionNo,
                    question_text = q.QuestionText,
                    answer_option1 = q.AnswerOption1,
                    answer_option2 = q.AnswerOption2,
                    answer_option3 = q.AnswerOption3,
                    answer_option4 = q.AnswerOption4,
                    correct_answer = q.CorrectAnswer,
                    imgUrl = q.ImgUrl
                }).ToList();
                isSortAscending = !isSortAscending;
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi khi sắp xếp câu hỏi", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
