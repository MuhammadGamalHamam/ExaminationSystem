using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القوائم العامة
using System.Linq; // استيراد الاستعلامات مثل Where و OrderBy و Take
using System.Text; // استيراد عمليات النصوص
using System.Threading.Tasks; // استيراد المهام غير المتزامنة
using System.Windows; // استيراد أساسيات واجهات WPF مثل Window و MessageBox
using System.Windows.Controls; // استيراد عناصر التحكم مثل الأزرار ومربعات النص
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
    /// Interaction logic for makeexam.xaml
    /// </summary>
    public partial class makeexam : Window
    {
        Context context = new Context();
        int user_id;
        public makeexam(int userid)
        {
            InitializeComponent();
            user_id = userid;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cmb1.ItemsSource = context.Courses.Where(c => c.Instructor_Id == user_id).ToList();
                cmb1.DisplayMemberPath = "Course_Name";
                cmb1.SelectedValue = "Course_Id";
                cmb1.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load courses. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // الكورس المختار من القائمة (العنصر نفسه لا قيمته النصية)
                var course = cmb1.SelectedItem as Course;
                if (course == null)
                {
                    MessageBox.Show("Please choose a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int courseid = course.Course_Id;

                // اسم الامتحان يجب ألا يكون فارغًا أو مسافات فقط
                string examName = exam.Text == null ? "" : exam.Text.Trim();
                if (examName == "")
                {
                    MessageBox.Show("Please enter an exam name.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // اسم الامتحان مكرر في نفس الكورس؟ نرفضه حتى لا يلتبس على الطلاب
                bool nameExists = context.Exams.Any(x => x.Course_Id == courseid && x.Exam_Name == examName);
                if (nameExists)
                {
                    MessageBox.Show("An exam with this name already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // نقرأ الدرجات والأعداد بتحويل آمن بدل int.Parse الذي ينهار على أي حرف
                int mcq_deg;
                int tf_deg;
                int txt_deg;
                int mcq_no;
                int tf_no;
                int txt_no;
                if (!int.TryParse(mcqdeg.Text, out mcq_deg) || !int.TryParse(tfdeg.Text, out tf_deg) || !int.TryParse(txtdeg.Text, out txt_deg)
                    || !int.TryParse(mcqno.Text, out mcq_no) || !int.TryParse(tfno.Text, out tf_no) || !int.TryParse(txtno.Text, out txt_no))
                {
                    MessageBox.Show("Please enter whole numbers only in all degree and count fields.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الدرجات والأعداد يجب أن تكون موجبة أو صفرًا لا سالبة
                if (mcq_deg < 0 || tf_deg < 0 || txt_deg < 0 || mcq_no < 0 || tf_no < 0 || txt_no < 0)
                {
                    MessageBox.Show("Degrees and counts must be zero or positive.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // يجب طلب سؤال واحد على الأقل وإلا أنشأنا امتحانًا فارغًا
                if (mcq_no + tf_no + txt_no == 0)
                {
                    MessageBox.Show("Please request at least one question.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // مدة الامتحان بالدقائق: فارغة تعني 90 دقيقة، وإلا يجب أن تكون رقمًا موجبًا
                int durationMinutes = 90;
                if (!string.IsNullOrWhiteSpace(duration.Text))
                {
                    if (!int.TryParse(duration.Text, out durationMinutes) || durationMinutes <= 0)
                    {
                        MessageBox.Show("Please enter a valid duration in minutes (a positive whole number).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // مجموع درجات الامتحان يجب ألا يتجاوز الحد الأقصى للكورس
                int totalDegree = (mcq_no * mcq_deg) + (tf_no * tf_deg) + (txt_no * txt_deg);
                if (totalDegree > course.Max_Degree)
                {
                    MessageBox.Show("Exam exceeds the max degree of the course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Hand);
                    return;
                }

                // نتحقق أن بنك الأسئلة فيه ما يكفي من كل نوع قبل إنشاء أي شيء
                int availableMcq = context.Questions.Count(q => q.Course_Id == courseid && q.type == 1);
                int availableTf = context.Questions.Count(q => q.Course_Id == courseid && q.type == 2);
                int availableTxt = context.Questions.Count(q => q.Course_Id == courseid && q.type == 3);
                if (mcq_no > availableMcq || tf_no > availableTf || txt_no > availableTxt)
                {
                    MessageBox.Show("Not enough questions in the bank for this course (MCQ: " + availableMcq + ", True/False: " + availableTf + ", Text: " + availableTxt + ").", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ننشئ الامتحان هنا في C# بدل الإجراء المخزن الغائب:
                // نختار الأسئلة عشوائيًا من بنك أسئلة الكورس لكل نوع ثم نربطها بالامتحان
                var newExam = new Exam
                {
                    Exam_Name = examName,
                    MCQ_Degree = mcq_deg,
                    T_F_Degree = tf_deg,
                    Text_Degree = txt_deg,
                    Course_Id = courseid,
                    DurationMinutes = durationMinutes
                };
                context.Exams.Add(newExam);
                context.SaveChanges();

                AddRandomQuestions(newExam.Exam_Id, courseid, 1, mcq_no);
                AddRandomQuestions(newExam.Exam_Id, courseid, 2, tf_no);
                AddRandomQuestions(newExam.Exam_Id, courseid, 3, txt_no);
                context.SaveChanges();

                MessageBox.Show("Exam and exam questions added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not create the exam. Please check the data and the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تختار عددًا من أسئلة نوع معين عشوائيًا من كورس وتربطها بالامتحان
        private void AddRandomQuestions(int examId, int courseId, int questionType, int count)
        {
            if (count <= 0)
            {
                return;
            }
            // الترتيب بـ Guid.NewGuid يترجم في SQL إلى NEWID فيختار الصفوف عشوائيًا
            var picked = context.Questions
                .Where(q => q.Course_Id == courseId && q.type == questionType)
                .OrderBy(q => Guid.NewGuid())
                .Take(count)
                .ToList();
            foreach (var question in picked)
            {
                context.Exam_Question.Add(new Exam_Question
                {
                    Exam_Id = examId,
                    Question_Id = question.Question_Id
                });
            }
        }
    }
}
