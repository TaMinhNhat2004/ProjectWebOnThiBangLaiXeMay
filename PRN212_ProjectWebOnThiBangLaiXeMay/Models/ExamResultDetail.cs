using System;
using System.Collections.Generic;

namespace PRN212_ProjectWebOnThiBangLaiXeMay.Models;

public partial class ExamResultDetail
{
    public int ResultDetailId { get; set; }

    public int? ResultId { get; set; }

    public int? QuestionId { get; set; }

    public string? SelectedAnswer { get; set; }

    public virtual Question? Question { get; set; }

    public virtual ExamResult? Result { get; set; }
}
