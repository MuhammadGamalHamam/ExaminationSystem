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
    /// Interaction logic for PickExam.xaml
    /// </summary>
    public partial class PickExam : Window
    {
        Context context = new Context();
        List<Question> questions = new List<Question>();
        int count;
        int user_id;
        public PickExam(int userid)
        {
            
            user_id = userid;
            count = 0;
            InitializeComponent();
          
            ShowCourses();
            ShowExams();
            showQuestions();

           
        }

        public void ShowExams()
        {
            try
            { 
            var query =
              (from e in context.Exams
               where e.Course_Id == ((Course)Courses_cmbBox.SelectedValue).Course_Id
               select e).ToList();
            Exams_cmbBox.ItemsSource = query;
            Exams_cmbBox.DisplayMemberPath = "Exam_Name";
            Exams_cmbBox.SelectedValue = "Exam_Id";
            Exams_cmbBox.SelectedIndex = 0;
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void ShowCourses()
        {
            Courses_cmbBox.ItemsSource = context.Courses.Where(c => c.Instructor_Id == user_id).ToList();
            Courses_cmbBox.DisplayMemberPath = "Course_Name";
            Courses_cmbBox.SelectedValue = "Course_Id";
            Courses_cmbBox.SelectedIndex = 0;
        }


        public void showQuestions()
        {
            try
            { 
            if (Courses_cmbBox.SelectedItem != null && Exams_cmbBox.SelectedItem != null)
            {
                var query =
                  (from q in context.Questions
                   where q.Course_Id == ((Course)Courses_cmbBox.SelectedValue).Course_Id
                   select q).ToList();
                questions_cmbBox.ItemsSource = query;
                questions_cmbBox.DisplayMemberPath = "Question_Body";
                questions_cmbBox.SelectedValue = "Question_Id";
                questions_cmbBox.SelectedIndex = 0;



                var MCQquery =
                       from q in context.Exam_Question
                       where q.Exam.Course_Id == ((Course)Courses_cmbBox.SelectedValue).Course_Id &&
                       q.Exam.Exam_Id == ((Exam)Exams_cmbBox.SelectedValue).Exam_Id &&
                       q.Question.type == 1
                       select new { q.Question_Id, q.Question.Question_Body, q.Question.Question_Type, q.Exam.MCQ_Degree };

                datagrid_showquestionsMCQ.ItemsSource = MCQquery.ToList();
                datagrid_showquestionsMCQ.SelectedIndex = 0;




                var TFquery =
                       from q in context.Exam_Question
                       where q.Exam.Course_Id == ((Course)Courses_cmbBox.SelectedValue).Course_Id &&
                       q.Exam.Exam_Id == ((Exam)Exams_cmbBox.SelectedValue).Exam_Id &&
                       q.Question.type == 2
                       select new { q.Question_Id, q.Question.Question_Body, q.Question.Question_Type, q.Exam.T_F_Degree };

                datagrid_showquestionsTF.ItemsSource = TFquery.ToList();
                datagrid_showquestionsTF.SelectedIndex = 0;


                var Textquery =
                       from q in context.Exam_Question
                       where q.Exam.Course_Id == ((Course)Courses_cmbBox.SelectedValue).Course_Id &&
                       q.Exam.Exam_Id == ((Exam)Exams_cmbBox.SelectedValue).Exam_Id &&
                       q.Question.type == 3
                       select new { q.Question_Id, q.Question.Question_Body, q.Question.Question_Type, q.Exam.Text_Degree };


                datagrid_showquestionsText.ItemsSource = Textquery.ToList();
                datagrid_showquestionsText.SelectedIndex = 0;
            }
   
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }








        public void AddQuestionToExam()
        {
            try
            { 
            // فحص الاختيار أولًا قبل أي استخدام للقيم، وإلا ظهرت رسالة ودية لا انهيار
            var selectedExam = Exams_cmbBox.SelectedItem as Exam;
            var selectedQuestion = questions_cmbBox.SelectedItem as Question;
            var selectedCourse = Courses_cmbBox.SelectedItem as Course;
            if (selectedExam == null || selectedQuestion == null || selectedCourse == null)
            {
                MessageBox.Show("Please Choose an exam and a question to add", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int MCQCouter = datagrid_showquestionsMCQ.Items.Count;
            int TFCouter = datagrid_showquestionsTF.Items.Count;
            int TextCouter = datagrid_showquestionsText.Items.Count;

            int MCQDegree = selectedExam.MCQ_Degree;
            int TFDegree = selectedExam.T_F_Degree;
            int TextDegree = selectedExam.Text_Degree;

            int type = selectedQuestion.type;
            int x = 0;

            if (type == 1)
            {
                x = selectedExam.MCQ_Degree;
            }
            else if (type == 2)
            {
                x = selectedExam.T_F_Degree;
            }
            else if (type == 3)
            {
                x = selectedExam.Text_Degree;
            }

            if (((MCQCouter * MCQDegree) + (TFCouter * TFDegree) + (TextCouter * TextDegree) + x) <= selectedCourse.Max_Degree)
            {
                int Question_Id = selectedQuestion.Question_Id;
                var query = context.Exam_Question.Where(c => c.Question_Id == Question_Id && c.Exam_Id == selectedExam.Exam_Id).FirstOrDefault();
                if (query == null)
                {
                    context.Exam_Question.Add(new Exam_Question
                    {
                        Exam_Id = selectedExam.Exam_Id,
                        Question_Id = selectedQuestion.Question_Id,
                    });
                    context.SaveChanges();
                    MessageBox.Show("The Question is added Successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    x = 0;
                }
                else
                {
                    MessageBox.Show("This Question is already added.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("The total degrees of exam exceeds the max degree of the course", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }





















            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void QuestionSelect_btn_Click(object sender, RoutedEventArgs e)
        {
            AddQuestionToExam();
            showQuestions();
        }

        // حذف السؤال المختار في القائمة من الامتحان المختار
        private void QuestionRemove_btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedExam = Exams_cmbBox.SelectedItem as Exam;
                var selectedQuestion = questions_cmbBox.SelectedItem as Question;
                if (selectedExam == null || selectedQuestion == null)
                {
                    MessageBox.Show("Please Choose an exam and a question to remove", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var link = context.Exam_Question.FirstOrDefault(eq => eq.Exam_Id == selectedExam.Exam_Id && eq.Question_Id == selectedQuestion.Question_Id);
                if (link == null)
                {
                    MessageBox.Show("This question is not in the exam.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // سؤال في امتحان أداه طلاب بالفعل لا يُحذف حتى لا يتغير ميزان إجابات سابقة
                bool hasTakenResults = context.Student_Degree.Any(d => d.Exam_Id == selectedExam.Exam_Id && d.isenterd == 1);
                if (hasTakenResults)
                {
                    MessageBox.Show("Questions cannot be removed after students have taken this exam.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!ConfirmDelete.Ask("Are you sure you want to remove this question from the exam?"))
                {
                    return;
                }
                context.Exam_Question.Remove(link);
                context.SaveChanges();
                MessageBox.Show("The Question is removed from the exam.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                showQuestions();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not remove the question. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Courses_cmbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowExams();
            showQuestions();
        }

        private void Exams_cmbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showQuestions();
        }
    }
}

