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
    /// Interaction logic for assignstudenttoexam.xaml
    /// </summary>
    public partial class assignstudenttoexam : Window
    {
        Context context = new Context();
        int user_id;
        public assignstudenttoexam(int userid)
        {
            user_id = userid;
            InitializeComponent();
       
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            { 
            // الطلاب المحذوفون لا يظهرون في قائمة التسجيل
            gridstudent.ItemsSource =( from students in context.Students
                                      where students.isdeleted != true
                                      select new
                                      {
                                          students.Student_Id,
                                          students.Student_Name,
                                          students.student_code,
                                          students.Branch.Branch_Name,
                                          students.Track.Track_Name,
                                          students.Intake.Intake_Number

                                      }).ToList();


      

            cmb2.ItemsSource = context.Exams.Where(c=>c.Course.Instructor_Id==user_id).ToList();
            cmb2.DisplayMemberPath = "Exam_Name";
            cmb2.SelectedValue = "Exam_Id";
            cmb2.SelectedIndex = 0;
        }
                        catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again","Error",MessageBoxButton.OK,MessageBoxImage.Error);
            }

}

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            // يجب اختيار طالب من الجدول وامتحان من القائمة قبل الحفظ
            if (gridstudent.SelectedItem == null || cmb2.SelectedItem == null)
            {
                MessageBox.Show("Please choose a student and an exam first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            object Item = gridstudent.SelectedItem;
            int stdid = int.Parse((gridstudent.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text);

            var exam = (Exam)cmb2.SelectedItem;
            int examid = exam.Exam_Id;

            // الطالب يجب أن يكون مسجلًا في كورس الامتحان لا في أي تراك آخر
            bool enrolled = context.Students_Course.Any(sc => sc.Student_Id == stdid && sc.Course_Id == exam.Course_Id);
            if (!enrolled)
            {
                MessageBox.Show("This student is not enrolled in the course of this exam.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var query = context.Student_Degree.Where(c => c.Exam_Id == examid && c.Student_Id == stdid).FirstOrDefault();
            if (query == null)
            {
                Student_Degree stdeg = new Student_Degree
                {
                    Exam_Id = examid,
                    Student_Id = stdid,
                    Degree = 0,
                    isenterd=0
                };
                context.Student_Degree.Add(stdeg);
                context.SaveChanges();
                MessageBox.Show("assigned", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("assigned before", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
                        catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again","Error",MessageBoxButton.OK,MessageBoxImage.Error);
            }
}

        private void gridstudent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
        }

        // إلغاء تسجيل طالب من امتحان لم يؤدِّه بعد
        private void Unassign_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (gridstudent.SelectedItem == null || cmb2.SelectedItem == null)
                {
                    MessageBox.Show("Please choose a student and an exam first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                object Item = gridstudent.SelectedItem;
                int stdid = int.Parse((gridstudent.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text);
                var exam = (Exam)cmb2.SelectedItem;
                int examid = exam.Exam_Id;

                var assignment = context.Student_Degree.FirstOrDefault(c => c.Exam_Id == examid && c.Student_Id == stdid);
                if (assignment == null)
                {
                    MessageBox.Show("This student is not assigned to this exam.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // طالب أدى الامتحان لا يُلغى تسجيله حتى لا تضيع نتيجته
                if (assignment.isenterd == 1)
                {
                    MessageBox.Show("This student has already taken the exam and cannot be unassigned.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!ConfirmDelete.Ask("Are you sure you want to unassign this student from the exam?"))
                {
                    return;
                }
                context.Student_Degree.Remove(assignment);
                context.SaveChanges();
                MessageBox.Show("Student unassigned.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not unassign the student. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
