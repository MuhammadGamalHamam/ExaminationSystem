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
    /// Interaction logic for DesignExam.xaml
    /// </summary>
    public partial class DesignExam : Window
    {
        Context context = new Context();
        int user_id;
        public DesignExam(int userid)
        {
            user_id = userid;
            InitializeComponent();
            ShowCoursesInDesign();
           
        }
        private void ShowCoursesInDesign()
        {
            
            cmbBoxCourses.ItemsSource=context.Courses.Where(c => c.Instructor_Id == user_id).ToList();
            cmbBoxCourses.DisplayMemberPath = "Course_Name";
            cmbBoxCourses.SelectedValue = "Course_Id";
            cmbBoxCourses.SelectedIndex = 0;
        }

        private void collectExamInfo()
        {
            try
            {
                // الكورس المختار من القائمة نفسها
                var selectedCourse = cmbBoxCourses.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    MessageBox.Show("Please choose a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // اسم الامتحان يجب ألا يكون فارغًا أو مسافات فقط
                string examName = ExamName_txtBox.Text == null ? "" : ExamName_txtBox.Text.Trim();
                if (examName == "" || MCQDegree_txtBox.Text == "" || TandFDegree_txtBox.Text == "" || TextDegree_txtBox.Text == "")
                {
                    MessageBox.Show("Please , Enter all the fields", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الدرجات يجب أن تكون أرقامًا صحيحة صفرًا أو موجبة
                int mcqDegree;
                int tfDegree;
                int textDegree;
                if (!int.TryParse(MCQDegree_txtBox.Text, out mcqDegree) || !int.TryParse(TandFDegree_txtBox.Text, out tfDegree) || !int.TryParse(TextDegree_txtBox.Text, out textDegree)
                    || mcqDegree < 0 || tfDegree < 0 || textDegree < 0)
                {
                    MessageBox.Show("Please enter valid degrees (zero or positive whole numbers).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // مدة الامتحان بالدقائق: فارغة تعني 90 دقيقة، وإلا يجب أن تكون رقمًا موجبًا
                int durationMinutes = 90;
                if (!string.IsNullOrWhiteSpace(Duration_txtBox.Text))
                {
                    if (!int.TryParse(Duration_txtBox.Text, out durationMinutes) || durationMinutes <= 0)
                    {
                        MessageBox.Show("Please enter a valid duration in minutes (a positive whole number).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                // اسم الامتحان مكرر في نفس الكورس؟ نرفضه
                bool nameExists = context.Exams.Any(x => x.Course_Id == selectedCourse.Course_Id && x.Exam_Name == examName);
                if (nameExists)
                {
                    MessageBox.Show("An exam with this name already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                context.Exams.Add(new Exam
                {
                    Exam_Name = examName,
                    MCQ_Degree = mcqDegree,
                    T_F_Degree = tfDegree,
                    Text_Degree = textDegree,
                    Course_Id = selectedCourse.Course_Id,
                    DurationMinutes = durationMinutes
                });
                context.SaveChanges();
                MessageBox.Show("Exam added successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                ExamName_txtBox.Text = "";
                MCQDegree_txtBox.Text = "";
                TandFDegree_txtBox.Text = "";
                TextDegree_txtBox.Text = "";
                Duration_txtBox.Text = "90";
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not add the exam. Please check the data and the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddExam_Click(object sender, RoutedEventArgs e)
        {

                collectExamInfo();
        }

        private void PickExam_Click(object sender, RoutedEventArgs e)
        {
            PickExam pick = new PickExam(user_id);
            pick.Show();
            this.Close();
        }

     
    }
}
