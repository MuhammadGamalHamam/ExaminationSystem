using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القاموس المستخدم لحفظ إجابات الطالب
using System.Linq; // استيراد الاستعلامات مثل FirstOrDefault و Where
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
using System.Windows.Threading; // استيراد مؤقت الواجهة DispatcherTimer

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// Interaction logic for DisplayExam.xaml
    /// </summary>
    public partial class displayexam : Window
    {

        Context Context = new Context();
        Question[] Questions;
        MC_Question[] Chooses;
        Dictionary<int, string> Answer = new Dictionary<int, string>();
        int currentQuestion;


        int user_id;
        int ExamId;
        // علامة تمنع تنفيذ التسليم مرتين (ضغطة مزدوجة أو انتهاء المؤقت بعد التسليم)
        bool _submitted = false;
        public displayexam(int userid, int examid)
        {
            user_id = userid;
            currentQuestion = 0;
            Questions = getExamByIdCourse(examid);

            InitializeComponent();
            // امتحان بلا أسئلة لا يُفتح أصلًا: رسالة ثم إغلاق دون استهلاك المحاولة
            if (Questions.Length == 0)
            {
                MessageBox.Show("This exam has no questions yet. Please contact your instructor.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Loaded += (s, e) => this.Close();
                return;
            }
            setAnswerKey();
            createBody();
            time();

        }

        public void createBody()
        {
            // حماية دفاعية: لا شيء يُعرض إن لم توجد أسئلة
            if (Questions.Length == 0)
            {
                return;
            }
            Viewbox viewbox = new Viewbox();

            EXName.Content = Questions[0].Course.Course_Name + " Exam";

            if (currentQuestion < Questions.Length && currentQuestion > -1)
            {
                Label.Content = Questions[currentQuestion].Question_Body;
                if (Questions[currentQuestion].type == 1) //mcq
                {
                    Chooses = getChooses(Questions[currentQuestion].Question_Id);

                    for (int j = 0; j < Chooses.Length; j++)
                    {
                        RadioButton rb = new RadioButton()
                        {
                            Content = Chooses[j].MCQ_Option,
                            Tag = j,
                            FontSize = 20
                        };

                        stackPanel.Children.Add(rb);
                        if (Answer[currentQuestion] == rb.Content.ToString())
                        {
                            if (rb.IsChecked.HasValue)
                            {
                                rb.IsChecked = true;
                            }
                        }

                        rb.Checked += radioButton1_CheckedChanged;
                    }


                }
                else if (Questions[currentQuestion].type == 2) //true and false
                {
                    RadioButton t = new RadioButton() { Content = "True", FontSize = 20 };
                    RadioButton f = new RadioButton() { Content = "False", FontSize = 20 };

                    stackPanel.Children.Add(t);
                    stackPanel.Children.Add(f);
                    t.Checked += radioButton1_CheckedChanged;
                    f.Checked += radioButton1_CheckedChanged;
                    if (Answer[currentQuestion] != "")
                    {
                        if (Answer[currentQuestion] == "True")
                        {
                            t.IsChecked = true;
                        }
                        else if (Answer[currentQuestion] == "False")
                        {
                            f.IsChecked = true;
                        }
                    }
                }
                else if (Questions[currentQuestion].type == 3) //text
                {
                    TextBox text = new TextBox();
                    text.FontSize = 15;
                    text.Width = 1000;
                    text.MinHeight = 50;
                    stackPanel.Children.Add(text);
                    text.LostFocus += textBox1_LostFocus;
                    if (Answer[currentQuestion] != "")
                    {
                        text.Text = Answer[currentQuestion];
                    }
                }

            }
            else
            {
                MessageBox.Show("Finish");
            }



        }
        public void click_Next(object sender, RoutedEventArgs e)
        {
            if (currentQuestion < Questions.Length - 1)
            {
                currentQuestion++;
                stackPanel.Children.Clear();
                createBody();
            }
        }
        public void click_prev(object sender, RoutedEventArgs e)
        {
            if (currentQuestion != 0)
            {
                currentQuestion--;
                stackPanel.Children.Clear();
                createBody();
            }

        }

        public void radioButton1_CheckedChanged(Object sender, EventArgs e)
        {
            Answer[currentQuestion] = ((RadioButton)sender).Content.ToString();
        }
        private void textBox1_LostFocus(object sender, System.EventArgs e)
        {
            Answer[currentQuestion] = ((TextBox)sender).Text;
        }


        public Question[] getExamByIdCourse(int examid)
        {

            // نرتب الأسئلة بترتيب إضافتها حتى يراها كل طالب بنفس الترتيب
            var questions =
                (from e in Context.Exam_Question
                 where e.Exam_Id == examid
                 orderby e.Exam_Question_Id
                 select e.Question).ToArray();

            ExamId = examid;

            return questions;
        }
        public MC_Question[] getChooses(int IdQuestion)
        {
            var query =
                (from c in Context.MC_Question
                 where c.Question_Id == IdQuestion
                 select c).ToArray();
            return query;
        }
        public void setAnswerKey()
        {
            for (int i = 0; i < Questions.Length; i++)
            {
                Answer.Add(i, "");
            }
        }


        DispatcherTimer _timer;
        TimeSpan _time;
        public void time()
        {
            // مدة الامتحان من حقل DurationMinutes في الامتحان، والافتراضي 90 دقيقة إن لم تُضبط
            int minutes = 90;
            try
            {
                var examRow = Context.Exams.FirstOrDefault(e => e.Exam_Id == ExamId);
                if (examRow != null && examRow.DurationMinutes.HasValue && examRow.DurationMinutes.Value > 0)
                {
                    minutes = examRow.DurationMinutes.Value;
                }
            }
            catch
            {
                // أي خطأ في قراءة المدة يعيدنا للافتراضي دون منع الامتحان
            }
            _time = TimeSpan.FromMinutes(minutes);

            _timer = new DispatcherTimer(new TimeSpan(0, 0, 1), DispatcherPriority.Normal, delegate
            {

                lblTime.Content = _time.ToString("c");
                if (_time == TimeSpan.Zero)
                {
                    _timer.Stop();
                    save(null, null);

                }
                _time = _time.Add(TimeSpan.FromSeconds(-1));
            }, Application.Current.Dispatcher);

            _timer.Start();

        }

        // عند إغلاق النافذة نوقف المؤقت حتى لا يبقى حيًا بعدها ويعيد التسليم
        protected override void OnClosed(EventArgs e)
        {
            try
            {
                if (_timer != null)
                {
                    _timer.Stop();
                }
            }
            catch
            {
            }
            base.OnClosed(e);
        }

        private void save(object sender, RoutedEventArgs e)
        {
            // حارس التسليم المزدوج: أي استدعاء ثانٍ يخرج فورًا دون إعادة حفظ
            if (_submitted)
            {
                return;
            }
            _submitted = true;
            // نعطل زر Finish فورًا حتى لا تُضغط مرتين
            try
            {
                Finish.IsEnabled = false;
            }
            catch
            {
            }
            // نوقف المؤقت فور بدء التسليم حتى لا يعيد استدعاء save عند انتهاء الوقت
            try
            {
                if (_timer != null)
                {
                    _timer.Stop();
                }
            }
            catch
            {
            }

            try
            {
                // إن كان السؤال الحالي نصيًا والطالب ما زال يكتب فيه، نجمع نصه الآن
                // لأن حدث LostFocus قد لا يكون قد أُطلق بعد
                if (currentQuestion >= 0 && currentQuestion < Questions.Length && Questions[currentQuestion].type == 3)
                {
                    foreach (var child in stackPanel.Children)
                    {
                        var textBox = child as TextBox;
                        if (textBox != null)
                        {
                            Answer[currentQuestion] = textBox.Text;
                            break;
                        }
                    }
                }

                // التصحيح كله هنا في C# (بدل الإجراء المخزن الغائب):
                // اختيار من متعدد: تطابق نص الخيار المختار مع الخيار الصحيح الوحيد
                // صح/خطأ: تطابق القيمة مع الإجابة الصحيحة المخزنة
                // نصي: مطابقة حرفية بعد حذف المسافات وتجاهل حالة الأحرف،
                // ويمكن للمدرس تعديل درجته يدويًا لاحقًا من شاشة تصحيح النصي
                using (var db = new Context())
                {
                    var exam = db.Exams.FirstOrDefault(x => x.Exam_Id == ExamId);
                    if (exam == null)
                    {
                        MessageBox.Show("Exam not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        _submitted = false;
                        Finish.IsEnabled = true;
                        return;
                    }

                    int total = 0;
                    for (int i = 0; i < Questions.Length; i++)
                    {
                        var question = Questions[i];
                        string studentAnswer = Answer.ContainsKey(i) ? Answer[i] : "";
                        int degree = 0;

                        // ننشئ صف إجابة لكل سؤال حتى المتروك فارغًا (درجة صفر)
                        // حتى يراه المدرس في شاشة التصحيح ويميزه عن "لم يُعرض"
                        var studentAnswerRow = new Student_Answer
                        {
                            Student_Id = user_id,
                            Exam_Id = ExamId,
                            Question_id = question.Question_Id
                        };
                        db.Student_Answer.Add(studentAnswerRow);

                        if (question.type == 1) // اختيار من متعدد
                        {
                            var correctOption = db.MC_Question
                                .Where(c => c.Question_Id == question.Question_Id && c.MCQ_Istrue)
                                .Select(c => c.MCQ_Option)
                                .FirstOrDefault();
                            if (!string.IsNullOrEmpty(studentAnswer) && correctOption != null && studentAnswer == correctOption)
                            {
                                degree = exam.MCQ_Degree;
                            }
                            studentAnswerRow.MCQ_Answer.Add(new MCQ_Answer { Answer = studentAnswer, answer_degree = degree });
                        }
                        else if (question.type == 2) // صح / خطأ
                        {
                            var correctRow = db.TrueAndFalse_Question
                                .FirstOrDefault(c => c.Question_Id == question.Question_Id);
                            bool? studentBool = null;
                            if (studentAnswer == "True")
                            {
                                studentBool = true;
                            }
                            else if (studentAnswer == "False")
                            {
                                studentBool = false;
                            }
                            if (correctRow != null && studentBool.HasValue && studentBool.Value == correctRow.TAndF_Correct_Answer)
                            {
                                degree = exam.T_F_Degree;
                            }
                            studentAnswerRow.TrueAndFalse_Answer.Add(new TrueAndFalse_Answer { TAndF_Answer = studentBool, answer_degree = degree });
                        }
                        else // سؤال نصي
                        {
                            var correctRow = db.Text_Question
                                .FirstOrDefault(c => c.Question_Id == question.Question_Id);
                            if (!string.IsNullOrEmpty(studentAnswer) && correctRow != null && correctRow.Text_Correct_Answer != null
                                && string.Equals(studentAnswer.Trim(), correctRow.Text_Correct_Answer.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                degree = exam.Text_Degree;
                            }
                            studentAnswerRow.Text_Answer.Add(new Text_Answer { Text_Answer1 = studentAnswer, answer_degree = degree });
                        }

                        total += degree;
                    }

                    // نحدّث درجة الطالب ونعلّم الامتحان كمؤدًى هنا فقط بعد نجاح الحفظ
                    var degreeRow = db.Student_Degree.FirstOrDefault(d => d.Student_Id == user_id && d.Exam_Id == ExamId);
                    if (degreeRow == null)
                    {
                        degreeRow = new Student_Degree { Student_Id = user_id, Exam_Id = ExamId, Degree = 0, isenterd = 0 };
                        db.Student_Degree.Add(degreeRow);
                    }
                    degreeRow.Degree = total;
                    degreeRow.isenterd = 1;

                    // حفظة واحدة لكل الإجابات والدرجة: إما أن تُحفظ كلها أو لا شيء
                    db.SaveChanges();
                }

                ResultStudent result = new ResultStudent(user_id); //Id student
                result.Show();
                this.Close();
            }
            catch (Exception)
            {
                // فشل الحفظ لا يغلق النافذة: نسمح للطالب بإعادة المحاولة
                _submitted = false;
                try
                {
                    Finish.IsEnabled = true;
                }
                catch
                {
                }
                MessageBox.Show("Could not save your answers. Please check the connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
