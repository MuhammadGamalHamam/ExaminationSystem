using Microsoft.EntityFrameworkCore;
using System;

namespace projectex
{
    public partial class Context : DbContext
    {
        // سلسلة الاتصال نفسها التي كان يستخدمها المشروع من قبل.
        // TrustServerCertificate=True ضرورية لأن Microsoft.Data.SqlClient
        // يشفّر الاتصال افتراضيًا، وشهادة SQL Server المحلية موقعة ذاتيًا.
        private const string ConnectionString =
            "data source=.;initial catalog=ExaminationTest;integrated security=True;TrustServerCertificate=True";

        public Context()
        {
        }

        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseSqlServer(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // بديل خاصية [Index(IsUnique = true)] القديمة على Student.student_code
            // (خاصية EF6 غير موجودة في EF Core).
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.student_code)
                .IsUnique();
        }

        // ملحوظة: قاعدة البيانات تُنشأ من سكربت الإنشاء (غير مضمّن في الريبو)
        // (بكل جداولها وبيانات البداية)، لذلك لا يوجد هنا إنشاء تلقائي
        // لقاعدة البيانات كما كان في EF6 — وإن لم توجد القاعدة يظهر
        // خطأ اتصال واضح عند الدخول بدل قاعدة فارغة بلا بيانات.

        public virtual DbSet<Branch> Branches { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Exam> Exams { get; set; }
        public virtual DbSet<Exam_Question> Exam_Question { get; set; }
        public virtual DbSet<Instructor> Instructors { get; set; }
        public virtual DbSet<Intake> Intakes { get; set; }
        public virtual DbSet<Login_User> Login_User { get; set; }
        public virtual DbSet<Manager> Managers { get; set; }
        public virtual DbSet<MC_Question> MC_Question { get; set; }
        public virtual DbSet<MCQ_Answer> MCQ_Answer { get; set; }
        public virtual DbSet<Question> Questions { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Student_Answer> Student_Answer { get; set; }
        public virtual DbSet<Student_Degree> Student_Degree { get; set; }
        public virtual DbSet<Students_Course> Students_Course { get; set; }
        public virtual DbSet<Text_Answer> Text_Answer { get; set; }
        public virtual DbSet<Text_Question> Text_Question { get; set; }
        public virtual DbSet<Track> Tracks { get; set; }
        public virtual DbSet<TrueAndFalse_Answer> TrueAndFalse_Answer { get; set; }
        public virtual DbSet<TrueAndFalse_Question> TrueAndFalse_Question { get; set; }
    }
}
