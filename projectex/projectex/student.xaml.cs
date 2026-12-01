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
    /// Interaction logic for student.xaml
    /// </summary>
    public partial class student : Window
    {
        Context context = new Context();
        int user_id;
        public student(int userid)
        {
            InitializeComponent();
            user_id = userid;
            // لا يفتح الطالب إلا بجلسة طالب سارية لنفس الشخص، وإلا يُغلق فورًا
            if (userid == 0 || !Session.IsInRole(3) || Session.PersonId != userid)
            {
                MessageBox.Show("Access denied. Please log in again.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Loaded += (s, e) => this.Close();
                return;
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {



            displayexam();

        }

        public void displayexam()
        {
            // تحميل قائمة الامتحانات بحماية: قاعدة بيانات متوقفة تظهر رسالة ولا تسقط البرنامج
            try
            {
                var query = (from c in context.Student_Degree
                             join s in context.Exams
                             on c.Exam_Id equals s.Exam_Id
                             where c.Student_Id == user_id
                             where c.isenterd == 0
                             select s).ToList();

                cmb1.ItemsSource = query;
                cmb1.DisplayMemberPath = "Exam_Name";
                cmb1.SelectedValue = "Exam_Id";
                cmb1.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load your exams. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmb1.SelectedItem != null)
            {
                // نأخذ الامتحان من العنصر المختار نفسه (النمط الصحيح بدل SelectedValue)
                var ex = (Exam)cmb1.SelectedItem;
                int examid = ex.Exam_Id;
                var std = context.Student_Degree.Where(c => c.Student_Id == user_id && c.Exam_Id == examid).FirstOrDefault();
                // قد يُحذف سجل التسجيل بين العرض والضغط: نفحص null قبل الاستخدام
                if (std == null)
                {
                    MessageBox.Show("This exam assignment no longer exists.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    displayexam();
                    return;
                }
                // امتحان بلا أسئلة لا يُفتح أصلًا ولا يُحتسب كمؤدًى
                bool hasQuestions = context.Exam_Question.Any(q => q.Exam_Id == examid);
                if (!hasQuestions)
                {
                    MessageBox.Show("This exam has no questions yet. Please contact your instructor.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // علامة isenterd تُضبط عند التسليم الناجح داخل displayexam لا هنا
                displayexam displayexams = new displayexam(user_id, examid);
                displayexams.Show();

                displayexam();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ResultStudent res = new ResultStudent(user_id);
            res.Show();
        }
    }
}
