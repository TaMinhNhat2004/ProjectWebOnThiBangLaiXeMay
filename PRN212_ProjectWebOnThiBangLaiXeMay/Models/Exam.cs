using System;
using System.Collections.Generic;

namespace PRN212_ProjectWebOnThiBangLaiXeMay.Models;

public partial class Exam
{
    public int ExamId { get; set; }

    public string ExamTitle { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ExamResult> ExamResults { get; set; } = new List<ExamResult>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
