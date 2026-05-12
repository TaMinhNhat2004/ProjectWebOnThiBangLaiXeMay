using System;
using System.Collections.Generic;

namespace PRN212_ProjectWebOnThiBangLaiXeMay.Models;

public partial class ExamResult
{
    public int ResultId { get; set; }

    public int? UserId { get; set; }

    public int? ExamId { get; set; }

    public int? CorrectAnswers { get; set; }

    public DateTime? ExamDate { get; set; }

    public virtual Exam? Exam { get; set; }

    public virtual ICollection<ExamResultDetail> ExamResultDetails { get; set; } = new List<ExamResultDetail>();

    public virtual User? User { get; set; }
}
