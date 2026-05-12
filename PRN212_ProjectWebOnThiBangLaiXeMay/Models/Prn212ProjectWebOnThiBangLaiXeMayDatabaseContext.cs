using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace PRN212_ProjectWebOnThiBangLaiXeMay.Models;

public partial class Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext : DbContext
{
    public Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext()
    {
    }

    public Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext(DbContextOptions<Prn212ProjectWebOnThiBangLaiXeMayDatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamResult> ExamResults { get; set; }

    public virtual DbSet<ExamResultDetail> ExamResultDetails { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var builder = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        IConfigurationRoot configuration = builder.Build();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("MyCnn"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Exams__9C8C7BE94EF21A9D");

            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ExamTitle)
                .HasMaxLength(100)
                .HasColumnName("exam_title");
        });

        modelBuilder.Entity<ExamResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__ExamResu__AFB3C31664282F90");

            entity.Property(e => e.ResultId).HasColumnName("result_id");
            entity.Property(e => e.CorrectAnswers).HasColumnName("correct_answers");
            entity.Property(e => e.ExamDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("exam_date");
            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Exam).WithMany(p => p.ExamResults)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK__ExamResul__exam___151B244E");

            entity.HasOne(d => d.User).WithMany(p => p.ExamResults)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ExamResul__user___14270015");
        });

        modelBuilder.Entity<ExamResultDetail>(entity =>
        {
            entity.HasKey(e => e.ResultDetailId).HasName("PK__ExamResu__68FFD0FB92241767");

            entity.ToTable("ExamResultDetail");

            entity.Property(e => e.ResultDetailId).HasColumnName("result_detail_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.ResultId).HasColumnName("result_id");
            entity.Property(e => e.SelectedAnswer).HasColumnName("selected_answer");

            entity.HasOne(d => d.Question).WithMany(p => p.ExamResultDetails)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK__ExamResul__quest__18EBB532");

            entity.HasOne(d => d.Result).WithMany(p => p.ExamResultDetails)
                .HasForeignKey(d => d.ResultId)
                .HasConstraintName("FK__ExamResul__resul__17F790F9");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__2EC215497DF40A0C");

            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.AnswerOption1).HasColumnName("answer_option1");
            entity.Property(e => e.AnswerOption2).HasColumnName("answer_option2");
            entity.Property(e => e.AnswerOption3).HasColumnName("answer_option3");
            entity.Property(e => e.AnswerOption4).HasColumnName("answer_option4");
            entity.Property(e => e.CorrectAnswer).HasColumnName("correct_answer");
            entity.Property(e => e.ExamId).HasColumnName("exam_id");
            entity.Property(e => e.ImgUrl).HasColumnName("imgUrl");
            entity.Property(e => e.QuestionNo).HasColumnName("question_no");
            entity.Property(e => e.QuestionText).HasColumnName("question_text");

            entity.HasOne(d => d.Exam).WithMany(p => p.Questions)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK__Questions__exam___2E1BDC42");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370FC4921BB4");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E6164CABC1097").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC572F5F26822").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Confirmpassword)
                .HasMaxLength(100)
                .HasColumnName("confirmpassword");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DateOfBirth).HasColumnName("date_of_birth");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.Gender).HasColumnName("gender");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("User")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
