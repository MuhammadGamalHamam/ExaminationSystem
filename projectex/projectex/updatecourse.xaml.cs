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
    /// Interaction logic for updatecourse.xaml
    /// </summary>
    public partial class updatecourse : Window
    {
        Context c = new Context();
        public updatecourse()
        {
            InitializeComponent();
        }
        public void loadedCourse()
        {
            var course1 = (from courses in c.Courses.ToList()
                           select new
                           {
                               courses.Course_Id,
                               courses.Course_Name,
                               courses.Course_eDiscription,
                               courses.Max_Degree,
                               courses.Min_Degree,
                               courses.Instructor_Id,
                               courses.Track_Id
                           });
            DataGrid1.ItemsSource = course1;
        }
        private void DataGrid1_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                loadedCourse();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load courses. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            { 
            if (DataGrid1.SelectedItem != null)
            {
                var branch = c.Branches.ToList();
                object Item = DataGrid1.SelectedItem;
                txtCourseName.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;

                txtCourse_EDiscription.Text = (DataGrid1.SelectedCells[2].Column.GetCellContent(Item) as TextBlock).Text;
                txtMax_Degree.Text = (DataGrid1.SelectedCells[3].Column.GetCellContent(Item) as TextBlock).Text;
                txtMin_Degree.Text = (DataGrid1.SelectedCells[4].Column.GetCellContent(Item) as TextBlock).Text;
                var instruct = c.Instructors.Where(i => i.isdeleted != true).ToList();
                Instructor_Id.ItemsSource = instruct;
                Instructor_Id.DisplayMemberPath = "Instructor_Name";
                Instructor_Id.SelectedValue = "Instructor_Id";
                int y = int.Parse((DataGrid1.SelectedCells[5].Column.GetCellContent(Item) as TextBlock).Text);

                Instructor_Id.SelectedItem = c.Instructors.Where(c => c.Instructor_Id == y).FirstOrDefault();
                var track = c.Tracks.ToList();
                Track_Id.ItemsSource = track;
                Track_Id.DisplayMemberPath = "Track_Name";
                Track_Id.SelectedValue = "Track_Id";
                int z = int.Parse((DataGrid1.SelectedCells[6].Column.GetCellContent(Item) as TextBlock).Text);

                Track_Id.SelectedItem = c.Tracks.Where(c => c.Track_Id == z).FirstOrDefault();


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
            if(txtCourseName.Text!="" && txtCourse_EDiscription.Text!="" && txtMax_Degree.Text!="" && txtMin_Degree.Text!="")
            {
                // نتحقق أن الدرجتين رقمان صحيحان وأن الحد الأدنى بين صفر والحد الأقصى
                int maxDegree;
                int minDegree;
                if (!int.TryParse(txtMax_Degree.Text, out maxDegree) || !int.TryParse(txtMin_Degree.Text, out minDegree) || maxDegree < 0 || minDegree < 0 || minDegree > maxDegree)
                {
                    MessageBox.Show("Please enter valid degrees (0 <= Min Degree <= Max Degree).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (Item != null)
                {
                    var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                    Course z = c.Courses.ToList().FirstOrDefault(c => c.Course_Id == (Convert.ToInt32(Text)));
                    if (z == null)
                    {
                        MessageBox.Show("This course no longer exists.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // الاسم والوصف يجب ألا يكونا فارغين بعد حذف المسافات
                    string courseName = txtCourseName.Text == null ? "" : txtCourseName.Text.Trim();
                    string courseDescription = txtCourse_EDiscription.Text == null ? "" : txtCourse_EDiscription.Text.Trim();
                    if (courseName == "" || courseDescription == "")
                    {
                        MessageBox.Show("Please enter the course name and description.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    // المدرس والمسار يجب أن يكونا مختارين قبل الحفظ
                    var selectedInstructor = Instructor_Id.SelectedItem as Instructor;
                    var selectedTrack = Track_Id.SelectedItem as Track;
                    if (selectedInstructor == null || selectedTrack == null)
                    {
                        MessageBox.Show("Please choose the instructor and the track.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    z.Course_Name = courseName;
                    z.Course_eDiscription = courseDescription;
                    z.Max_Degree = maxDegree;
                    z.Min_Degree = minDegree; // كان خطأ قديمًا: تُسند هنا قيمة الحد الأقصى بدل الأدنى
                    z.Instructor = selectedInstructor;
                    z.Track = selectedTrack;
                    c.SaveChanges();
                        MessageBox.Show("Course updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);

     
                    loadedCourse();
                }
                else
                {
                    MessageBox.Show("Please select a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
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
                Course z = c.Courses.ToList().FirstOrDefault(c => c.Course_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // كورس له امتحانات أو أسئلة أو طلاب مسجلون لا يُحذف حتى لا نكسر سجلات سابقة
                bool hasExams = c.Exams.Any(ex => ex.Course_Id == z.Course_Id);
                bool hasQuestions = c.Questions.Any(q => q.Course_Id == z.Course_Id);
                bool hasStudents = c.Students_Course.Any(sc => sc.Course_Id == z.Course_Id);
                if (hasExams || hasQuestions || hasStudents)
                {
                    MessageBox.Show("This course has exams, questions or enrolled students and cannot be deleted.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // تأكيد الحذف قبل أي حذف فعلي
                if (!ConfirmDelete.Ask("Are you sure you want to delete this course?"))
                {
                    return;
                }
                c.Courses.Remove(z);
                c.SaveChanges();
                MessageBox.Show("The Course is deleted", "Deleted Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                txtCourseName.Text = "";
                txtCourse_EDiscription.Text = "";
                txtMax_Degree.Text = "";
                txtMin_Degree.Text = "";
                    Instructor_Id.SelectedIndex = -1;
                    Track_Id.SelectedIndex = -1;
                    loadedCourse();

            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}

