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
    /// Interaction logic for instructor.xaml
    /// </summary>
    public partial class instructor : Window
    {
        int user_id;
        public instructor(int userid)
        {
            InitializeComponent();
            user_id = userid;
            // لا يفتح المدرس إلا بجلسة مدرس سارية لنفس الشخص، وإلا يُغلق فورًا
            if (userid == 0 || !Session.IsInRole(2) || Session.PersonId != userid)
            {
                MessageBox.Show("Access denied. Please log in again.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Loaded += (s, e) => this.Close();
                return;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var query = new Context().Instructors.Where(c => c.Instructor_Id == user_id).Select(c => c.Instructor_Name).FirstOrDefault();
                welcome.Text = "Welcome " + (query ?? "");
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load your data. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تسجيل الخروج: نمسح الجلسة ونفتح شاشة الدخول من جديد
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.Clear();
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            assignstudenttoexam assignstudenttoexam = new assignstudenttoexam(user_id);
            assignstudenttoexam.Show();
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            updatequestion updatequestion = new updatequestion(user_id);
            updatequestion.Show();
        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {
            addquestion addquestion = new addquestion(user_id);
            addquestion.Show();
        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {
            updateexam updateexam = new updateexam(user_id);
            updateexam.Show();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            makeexam makeexam = new makeexam(user_id);
            makeexam.Show();
        }

        private void Button_Click_15(object sender, RoutedEventArgs e)
        {
            DesignExam designExam = new DesignExam(user_id);
            designExam.Show();
        }

        private void Button_Click_16(object sender, RoutedEventArgs e)
        {
            CourseResults results = new CourseResults(user_id);
            results.Show();
        }

        private void Button_Click_17(object sender, RoutedEventArgs e)
        {
            GradeTextAnswers grading = new GradeTextAnswers(user_id);
            grading.Show();
        }
    }
}
