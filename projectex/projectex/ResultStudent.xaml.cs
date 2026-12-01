using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace projectex
{
    /// <summary>
    /// Interaction logic for ResultStudent.xaml
    /// </summary>
    public partial class ResultStudent : Window
    {
        List<Student_Degree> Degrees;
        List<StudentDegreeViewData> items = new List<StudentDegreeViewData>();
        int Id;
        public ResultStudent(int Id)
        {
            this.Id = Id;
            GetResult();
            setToList();
            InitializeComponent();
            lvStudent.ItemsSource = items;
        }

        public void GetResult()
        {
            Context context = new Context();

            var query =
                     (from s in context.Student_Degree
                      where s.Student_Id.Value == Id //Idstudent
                      where s.isenterd==1
                      select s).ToList();
            Degrees = query;
        }

        public void setToList()
        {
            try
            {
                foreach (var item in Degrees)
                {
                    // مجموع درجات الامتحان نفسه: عدد أسئلة كل نوع × درجة النوع
                    int mcqCount = item.Exam.Exam_Question.Count(eq => eq.Question.type == 1);
                    int tfCount = item.Exam.Exam_Question.Count(eq => eq.Question.type == 2);
                    int textCount = item.Exam.Exam_Question.Count(eq => eq.Question.type == 3);
                    int examTotal = (mcqCount * item.Exam.MCQ_Degree) + (tfCount * item.Exam.T_F_Degree) + (textCount * item.Exam.Text_Degree);

                    // حد النجاح للامتحان يتناسب مع حد نجاح الكورس:
                    // كورس حد نجاحه 50 من 100 وامتحان مجموعه 20 يعني حد نجاح 10 لا 50
                    int passMark = 0;
                    if (item.Exam.Course != null && item.Exam.Course.Max_Degree > 0 && examTotal > 0)
                    {
                        passMark = (int)Math.Round((double)item.Exam.Course.Min_Degree * examTotal / item.Exam.Course.Max_Degree);
                    }
                    int percent = examTotal > 0 ? (int)Math.Round((double)item.Degree * 100 / examTotal) : 0;
                    bool passed = item.Degree >= passMark;

                    items.Add(new StudentDegreeViewData
                    {
                        Title = item.Exam.Exam_Name,
                        Completion = item.Degree,
                        Degree = item.Degree,
                        color = passed ? "green" : "red",
                        max = examTotal,
                        min = passMark,
                        Percent = percent
                    });
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not load your results. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    class StudentDegreeViewData
    {
        public string Title { get; set; }
        public int Completion { get; set; }
        public int Degree { get; set; }
        public string color { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public int Percent { get; set; }
    }
}

