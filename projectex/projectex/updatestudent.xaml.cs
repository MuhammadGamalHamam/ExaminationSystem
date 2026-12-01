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
    /// Interaction logic for updatestudent.xaml
    /// </summary>
    public partial class updatestudent : Window
    {
        Context c = new Context();
        public updatestudent()
        {
            InitializeComponent();
        }

        public void loadtrainee()
        {
            try
            {
                var stud = (from student in c.Students.ToList()
                            select new
                            {
                                student.Student_Id,
                                student.Student_Name,
                                student.student_code,

                                student.Branch_Id,
                                student.Intake_Id,
                                student.Track_Id,
                                student.isdeleted
                            });
                DataGrid1.ItemsSource = stud;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load students. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DataGrid1_Loaded(object sender, RoutedEventArgs e)
        {
            loadtrainee();
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var branch = c.Branches.ToList();
                var intake = c.Intakes.ToList();
                var track = c.Tracks.ToList();
            if (DataGrid1.SelectedItem != null)
            {
                object Item = DataGrid1.SelectedItem;

                Student_Name.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;

                student_Code.Text = (DataGrid1.SelectedCells[2].Column.GetCellContent(Item) as TextBlock).Text;
                Branch_Id.ItemsSource = branch;
                Branch_Id.DisplayMemberPath = "Branch_Name";
                Branch_Id.SelectedValue = "Branch_id";

                int x = int.Parse((DataGrid1.SelectedCells[3].Column.GetCellContent(Item) as TextBlock).Text);

                Branch_Id.SelectedItem = c.Branches.Where(c => c.Branch_Id == x).FirstOrDefault();

                Intake_Id.ItemsSource = intake;
                Intake_Id.DisplayMemberPath = "Intake_Number";

                Intake_Id.SelectedValue = "Intake_Id";
                int y = int.Parse((DataGrid1.SelectedCells[4].Column.GetCellContent(Item) as TextBlock).Text);

                Intake_Id.SelectedItem = c.Intakes.Where(c => c.Intake_Id == y).FirstOrDefault();
                Track_Id.ItemsSource = track;
                Track_Id.DisplayMemberPath = "Track_Name";
                Track_Id.SelectedValue = "Track_Id";
                int z = int.Parse((DataGrid1.SelectedCells[5].Column.GetCellContent(Item) as TextBlock).Text);

                Track_Id.SelectedItem = c.Tracks.Where(c => c.Track_Id == z).FirstOrDefault();
            }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load the selected student. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
            Student z = c.Students.ToList().FirstOrDefault(c => c.Student_Id == (int.Parse(Text)));
            if (z != null)
            {
                // الاسم والكود يجب ألا يكونا فارغين أو مسافات فقط
                string studentName = Student_Name.Text == null ? "" : Student_Name.Text.Trim();
                string studentCode = student_Code.Text == null ? "" : student_Code.Text.Trim();
                if (studentName == "" || studentCode == "")
                {
                    MessageBox.Show("Please enter the student name and code.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الكود يجب أن يبقى فريدًا بين الطلاب الآخرين
                bool codeExists = c.Students.Any(s => s.Student_Id != z.Student_Id && s.student_code == studentCode);
                if (codeExists)
                {
                    MessageBox.Show("This student code already exists for another student.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // القوائم يجب أن تكون مختارة قبل الحفظ
                var branch = Branch_Id.SelectedItem as Branch;
                var intake = Intake_Id.SelectedItem as Intake;
                var track = Track_Id.SelectedItem as Track;
                if (branch == null || intake == null || track == null)
                {
                    MessageBox.Show("Please choose the branch, intake and track.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                z.Student_Name = studentName;
                z.student_code = studentCode;

                z.Branch_Id = branch.Branch_Id;
                z.Intake_Id = intake.Intake_Id;
                z.Track_Id = track.Track_Id;

                c.SaveChanges();
                    MessageBox.Show("Student Updated Successfully", "Updated Successfully", MessageBoxButton.OK, MessageBoxImage.Information);

                    loadtrainee();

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
            var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
            Student z = c.Students.ToList().FirstOrDefault(c => c.Student_Id == (int.Parse(Text)));
            if (z != null)
            {
                // تأكيد الحذف قبل أي حذف فعلي
                if (!ConfirmDelete.Ask("Are you sure you want to delete this student?"))
                {
                    return;
                }
                // طالب له سجلات امتحانات أو إجابات أو كورسات لا يُحذف نهائيًا:
                // نعطله فقط حتى تبقى سجلاته السابقة سليمة
                bool hasRecords = c.Student_Degree.Any(d => d.Student_Id == z.Student_Id)
                    || c.Student_Answer.Any(a => a.Student_Id == z.Student_Id)
                    || c.Students_Course.Any(sc => sc.Student_Id == z.Student_Id);
                if (hasRecords)
                {
                    z.isdeleted = true;
                    c.SaveChanges();
                    MessageBox.Show("Student deactivated (has exam records). The student can no longer log in.", "Deleted Successfully", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // حذف نهائي: نحذف حساب الدخول المرتبط معه حتى لا يبقى اسم مستخدم محجوزًا بلا ملف
                    if (z.login_id.HasValue)
                    {
                        var login = c.Login_User.FirstOrDefault(l => l.ID == z.login_id.Value);
                        if (login != null)
                        {
                            c.Login_User.Remove(login);
                        }
                    }
                    c.Students.Remove(z);
                    c.SaveChanges();
                    MessageBox.Show("Student Deleted Successfully", "Deleted Successfully", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                    Student_Name.Text = "";
                    student_Code.Text = "";
                    Branch_Id.SelectedIndex = -1;
                    Track_Id.SelectedIndex = -1;
                    Intake_Id.SelectedIndex = -1;
                    loadtrainee();


                }

            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
