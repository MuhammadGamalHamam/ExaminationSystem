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
    /// Interaction logic for updateexam.xaml
    /// </summary>
    public partial class updateexam : Window
    {
        Context c = new Context();
        int user_id;
        public updateexam(int userid)
        {
            user_id = userid;
            InitializeComponent();
            loadedExam();
      
        }
        public void loadedExam()
        {
            try
            { 
            var exam1 = (from exam in c.Exams 
                         where exam.Course.Instructor_Id==user_id
                         select new
                         {
                             exam.Exam_Id,
                             exam.Exam_Name,
                           
                             exam.MCQ_Degree,
                             exam.T_F_Degree,
                             exam.Text_Degree,
                         }).ToList();
            DataGrid1.ItemsSource = exam1;
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            { 
            if (DataGrid1.SelectedItem != null)
            {
                var exam = c.Exams.ToList();
                object Item = DataGrid1.SelectedItem;
                Exam_Name.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;
                MCQ_Degree.Text = (DataGrid1.SelectedCells[2].Column.GetCellContent(Item) as TextBlock).Text;
                T_F_Degree.Text = (DataGrid1.SelectedCells[3].Column.GetCellContent(Item) as TextBlock).Text;
                Text_Degree.Text = (DataGrid1.SelectedCells[4].Column.GetCellContent(Item) as TextBlock).Text;

            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            if (Item != null)
            {
                var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                Exam z = c.Exams.ToList().FirstOrDefault(c => c.Exam_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // اسم الامتحان يجب ألا يكون فارغًا أو مسافات فقط
                string examName = Exam_Name.Text == null ? "" : Exam_Name.Text.Trim();
                if (examName == "")
                {
                    MessageBox.Show("Please enter an exam name.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الدرجات يجب أن تكون أرقامًا صحيحة صفرًا أو موجبة
                int mcqDegree;
                int tfDegree;
                int textDegree;
                if (!int.TryParse(MCQ_Degree.Text, out mcqDegree) || !int.TryParse(T_F_Degree.Text, out tfDegree) || !int.TryParse(Text_Degree.Text, out textDegree)
                    || mcqDegree < 0 || tfDegree < 0 || textDegree < 0)
                {
                    MessageBox.Show("Please enter valid degrees (zero or positive whole numbers).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // اسم الامتحان مكرر في نفس الكورس؟ نرفضه
                bool nameExists = c.Exams.Any(ex => ex.Exam_Id != z.Exam_Id && ex.Course_Id == z.Course_Id && ex.Exam_Name == examName);
                if (nameExists)
                {
                    MessageBox.Show("An exam with this name already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // درجات امتحان أداه طلاب بالفعل لا تُغيَّر حتى لا يتغير ميزان إجابات سابقة
                bool hasTakenResults = c.Student_Degree.Any(d => d.Exam_Id == z.Exam_Id && d.isenterd == 1);
                if (hasTakenResults && (mcqDegree != z.MCQ_Degree || tfDegree != z.T_F_Degree || textDegree != z.Text_Degree))
                {
                    MessageBox.Show("Degrees cannot be changed after students have taken this exam.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // مجموع درجات أسئلة الامتحان يجب ألا يتجاوز الحد الأقصى للكورس
                int mcqCount = c.Exam_Question.Count(eq => eq.Exam_Id == z.Exam_Id && eq.Question.type == 1);
                int tfCount = c.Exam_Question.Count(eq => eq.Exam_Id == z.Exam_Id && eq.Question.type == 2);
                int textCount = c.Exam_Question.Count(eq => eq.Exam_Id == z.Exam_Id && eq.Question.type == 3);
                int totalDegree = (mcqCount * mcqDegree) + (tfCount * tfDegree) + (textCount * textDegree);
                var course = c.Courses.FirstOrDefault(cc => cc.Course_Id == z.Course_Id);
                if (course != null && totalDegree > course.Max_Degree)
                {
                    MessageBox.Show("The total degrees of the exam questions exceed the max degree of the course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                z.Exam_Name = examName;

                z.MCQ_Degree = mcqDegree;
                z.T_F_Degree = tfDegree;
                z.Text_Degree = textDegree;

                c.SaveChanges();
                    MessageBox.Show("Exam updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);

                    loadedExam();
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            if (Item != null)
            {
                var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                Exam z = c.Exams.ToList().FirstOrDefault(c => c.Exam_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // امتحان له أسئلة أو طلاب مسجلون أو إجابات لا يُحذف حتى لا نكسر سجلات سابقة
                bool hasQuestions = c.Exam_Question.Any(eq => eq.Exam_Id == z.Exam_Id);
                bool hasStudents = c.Student_Degree.Any(d => d.Exam_Id == z.Exam_Id);
                bool hasAnswers = c.Student_Answer.Any(sa => sa.Exam_Id == z.Exam_Id);
                if (hasQuestions || hasStudents || hasAnswers)
                {
                    MessageBox.Show("This exam has questions or assigned students and cannot be deleted.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // تأكيد الحذف قبل أي حذف فعلي
                if (!ConfirmDelete.Ask("Are you sure you want to delete this exam?"))
                {
                    return;
                }
                c.Exams.Remove(z);
                c.SaveChanges();
                    MessageBox.Show("Exam Deleted successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    MCQ_Degree.Text = "";
                    T_F_Degree.Text = "";
                    Text_Degree.Text = "";
                    Exam_Name.Text = "";
                    loadedExam();
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

