using System;
using System.Collections.Generic;

namespace PRN212_ProjectWebOnThiBangLaiXeMay.Models;

public partial class Question
{
    public int QuestionId { get; set; }

    public int? ExamId { get; set; }

    public int? QuestionNo { get; set; }

    public string QuestionText { get; set; } = null!;

    public string AnswerOption1 { get; set; } = null!;

    public string AnswerOption2 { get; set; } = null!;

    public string? AnswerOption3 { get; set; }

    public string? AnswerOption4 { get; set; }

    public string CorrectAnswer { get; set; } = null!;

    public string? ImgUrl { get; set; }

    public virtual Exam? Exam { get; set; }

    public virtual ICollection<ExamResultDetail> ExamResultDetails { get; set; } = new List<ExamResultDetail>();
}
