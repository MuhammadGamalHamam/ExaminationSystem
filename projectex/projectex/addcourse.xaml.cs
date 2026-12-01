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
    /// Interaction logic for addcourse.xaml
    /// </summary>
    /// 
 
    public partial class addcourse : Window
    {

        Context context = new Context();
        public addcourse()
        {
            InitializeComponent();
        }
       
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cmb1.ItemsSource = context.Tracks.ToList();
                cmb1.DisplayMemberPath = "Track_Name";
                cmb1.SelectedValue = "Track_Id";
                cmb1.SelectedIndex = 0;

                // المدرسون المحذوفون لا يظهرون في قائمة اختيار مدرس الكورس
                cmb2.ItemsSource = context.Instructors.Where(i => i.isdeleted != true).ToList();
                cmb2.DisplayMemberPath = "Instructor_Name";
                cmb2.SelectedValue = "Instructor_Id";
                cmb2.SelectedIndex = 0;
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not load tracks and instructors. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            if (coursename.Text != "" && maxdegree.Text != "" && mindegree.Text != "" && discription.Text != "" && cmb1.SelectedIndex != -1 && cmb2.SelectedIndex != -1)
            {
                // نأخذ العناصر المختارة نفسها بدل قيمها النصية
                var trackid = cmb1.SelectedItem as Track;
                var instructoridx = cmb2.SelectedItem as Instructor;
                if (trackid == null || instructoridx == null)
                {
                    MessageBox.Show("Please choose the track and the instructor.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int track_id1 = trackid.Track_Id;
                int instructor_id1 = instructoridx.Instructor_Id;

                string course_name = coursename.Text.Trim();
                string coursediscribe = discription.Text.Trim();
                if (course_name == "" || coursediscribe == "")
                {
                    MessageBox.Show("Please enter the course name and description.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الدرجتان يجب أن تكونا رقمين صحيحين وأن يكون الحد الأدنى بين صفر والأقصى
                int max;
                int min;
                if (!int.TryParse(maxdegree.Text, out max) || !int.TryParse(mindegree.Text, out min) || max < 0 || min < 0 || min > max)
                {
                    MessageBox.Show("Please enter valid degrees (0 <= Min Degree <= Max Degree).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // كورس بنفس الاسم في نفس المسار مكرر: نرفضه
                bool nameExists = context.Courses.Any(c => c.Course_Name == course_name && c.Track_Id == track_id1);
                if (nameExists)
                {
                    MessageBox.Show("A course with this name already exists in this track.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var course = new Course
                {
                    Course_Name = course_name,
                    Course_eDiscription = coursediscribe,
                    Max_Degree = max,
                    Min_Degree = min,
                    Instructor_Id = instructor_id1,
                    Track_Id = track_id1
                };
                context.Courses.Add(course);
                context.SaveChanges();
                MessageBox.Show("Course added successfully", "successfully completed",MessageBoxButton.OK,MessageBoxImage.Information);
                coursename.Text = "";
                discription.Text = "";
                maxdegree.Text = "";
                mindegree.Text = "";
                cmb1.SelectedIndex = 0;
                cmb2.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Please , Fill all the fields First.","Warning",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }
                        catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again","Error",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

    
    }
}
