using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القوائم العامة
using System.Linq; // استيراد الاستعلامات مثل Where و FirstOrDefault
using System.Text; // استيراد عمليات النصوص
using System.Threading.Tasks; // استيراد المهام غير المتزامنة
using System.Windows; // استيراد أساسيات واجهات WPF مثل Window و MessageBox
using System.Windows.Controls; // استيراد عناصر التحكم مثل الأزرار والقوائم
using System.Windows.Data; // استيراد ربط البيانات
using System.Windows.Documents; // استيراد عناصر المستندات
using System.Windows.Input; // استيراد أحداث الإدخال مثل النقر
using System.Windows.Media; // استيراد الوسائط والرسوم
using System.Windows.Media.Imaging; // استيراد التعامل مع الصور
using System.Windows.Shapes; // استيراد الأشكال الرسومية

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// Interaction logic for CourseResults.xaml
    /// شاشة نتائج جديدة للمدرس والمدير: تعرض نتائج كل الطلاب المسجلين
    /// في امتحان من امتحانات كورساته مع النسبة وحد النجاح الصحيح.
    /// </summary>
    public partial class CourseResults : Window
    {
        Context context = new Context();
        int user_id;
        public CourseResults(int userid)
        {
            user_id = userid;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // امتحانات كورسات المدرس فقط
                var exams = context.Exams.Where(x => x.Course.Instructor_Id == user_id).ToList();
                cmbExams.ItemsSource = exams;
                cmbExams.DisplayMemberPath = "Exam_Name";
                cmbExams.SelectedValue = "Exam_Id";
                cmbExams.SelectedIndex = 0;
                LoadResults();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load exams. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbExams_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadResults();
        }

        private void LoadResults()
        {
            try
            {
                var exam = cmbExams.SelectedItem as Exam;
                if (exam == null)
                {
                    DataGrid1.ItemsSource = null;
                    return;
                }
                // مجموع درجات الامتحان نفسه: عدد أسئلة كل نوع × درجة النوع
                int mcqCount = context.Exam_Question.Count(eq => eq.Exam_Id == exam.Exam_Id && eq.Question.type == 1);
                int tfCount = context.Exam_Question.Count(eq => eq.Exam_Id == exam.Exam_Id && eq.Question.type == 2);
                int textCount = context.Exam_Question.Count(eq => eq.Exam_Id == exam.Exam_Id && eq.Question.type == 3);
                int examTotal = (mcqCount * exam.MCQ_Degree) + (tfCount * exam.T_F_Degree) + (textCount * exam.Text_Degree);
                // حد النجاح للامتحان يتناسب مع حد نجاح الكورس
                int passMark = 0;
                var course = context.Courses.FirstOrDefault(c => c.Course_Id == exam.Course_Id);
                if (course != null && course.Max_Degree > 0 && examTotal > 0)
                {
                    passMark = (int)Math.Round((double)course.Min_Degree * examTotal / course.Max_Degree);
                }

                var rows = (from d in context.Student_Degree
                            join s in context.Students on d.Student_Id equals s.Student_Id
                            where d.Exam_Id == exam.Exam_Id
                            select new CourseResultRow
                            {
                                StudentName = s.Student_Name,
                                Degree = d.Degree,
                                ExamTotal = examTotal,
                                Percent = d.isenterd == 1 && examTotal > 0 ? (int)Math.Round((double)d.Degree * 100 / examTotal) : 0,
                                PassMark = passMark,
                                Status = d.isenterd == 1 ? "Taken" : "Not taken yet",
                                Result = d.isenterd == 1 ? (d.Degree >= passMark ? "Passed" : "Failed") : "-"
                            }).ToList();
                DataGrid1.ItemsSource = rows;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load results. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // صف واحد في جدول النتائج
    class CourseResultRow
    {
        public string StudentName { get; set; }
        public int Degree { get; set; }
        public int ExamTotal { get; set; }
        public int Percent { get; set; }
        public int PassMark { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
    }
}
