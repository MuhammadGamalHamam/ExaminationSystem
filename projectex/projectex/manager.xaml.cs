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
    /// Interaction logic for manager.xaml
    /// </summary>
    public partial class manager : Window
    {
        Context context = new Context();
        int user_id;
        public manager(int userid)
        {
            InitializeComponent();
            user_id = userid;
            // لا يفتح المدير إلا بجلسة مدير سارية لنفس الشخص، وإلا يُغلق فورًا
            if (userid == 0 || !Session.IsInRole(1) || Session.PersonId != userid)
            {
                MessageBox.Show("Access denied. Please log in again.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Loaded += (s, e) => this.Close();
                return;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            iti it = new iti();
            it.Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            addstudent addstud = new addstudent();
            addstud.Show();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // اسم الترحيب يأتي من جدول المديرين المستقل لا من جدول المدرسين
                var query = context.Managers.Where(c => c.Manager_Id == user_id).Select(c => c.Manager_Name).FirstOrDefault();
                // الاسم قد يكون غائبًا إن حُذف السجل بعد الدخول: نرحب دون اسم بدل الفراغ
                welcome.Text = "Welcome " + (query ?? "");
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load your data. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            addinstructor addins = new addinstructor(user_id);
            addins.Show();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            addcourse addcourse = new addcourse();
            addcourse.Show();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            makeexam makeexam = new makeexam(user_id);
            makeexam.Show();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            assignstudenttoexam assignstudenttoexam = new assignstudenttoexam(user_id);
            assignstudenttoexam.Show();
        }

        // تسجيل الخروج: نمسح الجلسة ونفتح شاشة الدخول من جديد
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.Clear();
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            updateinstructor ins = new updateinstructor();
            ins.Show();
        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            updatestudent updatestudent = new updatestudent();
            updatestudent.Show();
        }

        private void Button_Click_10(object sender, RoutedEventArgs e)
        {
            updatecourse updatecourse = new updatecourse();
            updatecourse.Show();
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            updatequestion updatequestion = new updatequestion(user_id);
            updatequestion.Show();
        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {
            updatelogin updatelogin = new updatelogin();
            updatelogin.Show();
        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {
            updateexam updateexam = new updateexam(user_id);
            updateexam.Show();
        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {
            addquestion addquestion = new addquestion(user_id);
            addquestion.Show();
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

        private void Button_Click_18(object sender, RoutedEventArgs e)
        {
            addmanager addManager = new addmanager();
            addManager.Show();
        }

        private void Button_Click_19(object sender, RoutedEventArgs e)
        {
            updatemanager updateManager = new updatemanager();
            updateManager.Show();
        }
    }
}
