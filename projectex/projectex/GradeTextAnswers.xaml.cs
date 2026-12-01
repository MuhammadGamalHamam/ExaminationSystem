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
    /// Interaction logic for GradeTextAnswers.xaml
    /// شاشة تصحيح يدوي جديدة للأسئلة النصية: تعرض إجابة الطالب والإجابة
    /// النموذجية، ويسمح للمدرس بضبط الدرجة ثم يعيد حساب مجموع الطالب.
    /// </summary>
    public partial class GradeTextAnswers : Window
    {
        Context context = new Context();
        int user_id;
        public GradeTextAnswers(int userid)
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
                LoadAnswers();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load exams. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbExams_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAnswers();
        }

        private void LoadAnswers()
        {
            try
            {
                var exam = cmbExams.SelectedItem as Exam;
                if (exam == null)
                {
                    DataGrid1.ItemsSource = null;
                    return;
                }
                // إجابات الأسئلة النصية لهذا الامتحان مع الإجابة النموذجية لكل سؤال
                var rows = (from sa in context.Student_Answer
                            join ta in context.Text_Answer on sa.Student_Answer_Id equals ta.Student_Answer_Id
                            join q in context.Questions on sa.Question_id equals q.Question_Id
                            join s in context.Students on sa.Student_Id equals s.Student_Id
                            join tq in context.Text_Question on q.Question_Id equals tq.Question_Id into modelAnswers
                            from tq in modelAnswers.DefaultIfEmpty()
                            where sa.Exam_Id == exam.Exam_Id
                            select new TextAnswerRow
                            {
                                TextAnswerId = ta.Text_Id,
                                StudentId = sa.Student_Id.Value,
                                StudentName = s.Student_Name,
                                QuestionText = q.Question_Body,
                                StudentAnswer = ta.Text_Answer1,
                                ModelAnswer = tq == null ? "" : tq.Text_Correct_Answer,
                                Degree = ta.answer_degree ?? 0,
                                MaxDegree = exam.Text_Degree
                            }).ToList();
                DataGrid1.ItemsSource = rows;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load text answers. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var row = DataGrid1.SelectedItem as TextAnswerRow;
            if (row != null)
            {
                txtDegree.Text = row.Degree.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = DataGrid1.SelectedItem as TextAnswerRow;
                var exam = cmbExams.SelectedItem as Exam;
                if (row == null || exam == null)
                {
                    MessageBox.Show("Please select an answer first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الدرجة يجب أن تكون رقمًا صحيحًا بين صفر ودرجة السؤال النصي
                int degree;
                if (!int.TryParse(txtDegree.Text, out degree) || degree < 0 || degree > row.MaxDegree)
                {
                    MessageBox.Show("Please enter a valid degree between 0 and " + row.MaxDegree + ".", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var textAnswer = context.Text_Answer.FirstOrDefault(t => t.Text_Id == row.TextAnswerId);
                if (textAnswer == null)
                {
                    MessageBox.Show("This answer no longer exists.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                textAnswer.answer_degree = degree;
                context.SaveChanges();
                // نعيد حساب مجموع الطالب الكلي من كل إجاباته بعد تعديل درجة النصي
                RecalculateTotal(row.StudentId, exam.Exam_Id);
                MessageBox.Show("Degree saved and total recalculated.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAnswers();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not save the degree. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // يعيد حساب مجموع الطالب من كل درجات إجاباته (اختيار وصح/خطأ ونصي)
        private void RecalculateTotal(int studentId, int examId)
        {
            var answerIds = context.Student_Answer
                .Where(sa => sa.Student_Id == studentId && sa.Exam_Id == examId)
                .Select(sa => sa.Student_Answer_Id)
                .ToList();
            int total = 0;
            total += context.MCQ_Answer.Where(a => a.Student_Answer_Id.HasValue && answerIds.Contains(a.Student_Answer_Id.Value)).Sum(a => (int?)a.answer_degree) ?? 0;
            total += context.TrueAndFalse_Answer.Where(a => a.Student_Answer_Id.HasValue && answerIds.Contains(a.Student_Answer_Id.Value)).Sum(a => (int?)a.answer_degree) ?? 0;
            total += context.Text_Answer.Where(a => a.Student_Answer_Id.HasValue && answerIds.Contains(a.Student_Answer_Id.Value)).Sum(a => (int?)a.answer_degree) ?? 0;
            var degreeRow = context.Student_Degree.FirstOrDefault(d => d.Student_Id == studentId && d.Exam_Id == examId);
            if (degreeRow != null)
            {
                degreeRow.Degree = total;
                context.SaveChanges();
            }
        }
    }

    // صف واحد في جدول إجابات النصي
    class TextAnswerRow
    {
        public int TextAnswerId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string QuestionText { get; set; }
        public string StudentAnswer { get; set; }
        public string ModelAnswer { get; set; }
        public int Degree { get; set; }
        public int MaxDegree { get; set; }
    }
}
