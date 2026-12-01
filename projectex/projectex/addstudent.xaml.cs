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
    /// Interaction logic for addstudent.xaml
    /// </summary>
    public partial class addstudent : Window
    {
        Context context = new Context();
        public addstudent()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cmb1.ItemsSource = context.Branches.ToList();
                cmb1.DisplayMemberPath = "Branch_Name";
                cmb1.SelectedValue= "Branch_id";
                cmb1.SelectedIndex = 0;

                cmb2.ItemsSource = context.Tracks.ToList();
                cmb2.DisplayMemberPath = "Track_Name";
                cmb2.SelectedValue = "Track_Id";
                cmb2.SelectedIndex = 0;


                cmb3.ItemsSource = context.Intakes.ToList();
                cmb3.DisplayMemberPath = "Intake_Number";
                cmb3.SelectedValue = "Intake_Id";
                cmb3.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load branches, tracks and intakes. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            if(birth.SelectedDate != null && name.Text!="" && code.Text!="" && username.Text!="" && passwordtxt.Password!="" && cmb1.SelectedIndex!=-1 && cmb2.SelectedIndex!=-1 && cmb3.SelectedIndex!=-1)
            {
                var branchid = cmb1.SelectedItem as Branch;
                var trackid = cmb2.SelectedItem as Track;
                var intakeid = cmb3.SelectedItem as Intake;
                if (branchid == null || trackid == null || intakeid == null)
                {
                    MessageBox.Show("Please choose the branch, track and intake.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int branch_id1 = branchid.Branch_Id;
                int track_id1 = trackid.Track_Id;
                int intake_id1 = intakeid.Intake_Id;


                string Name = name.Text.Trim();
                DateTime date;


                    date = birth.SelectedDate.Value.Date;
                // تاريخ الميلاد لا يكون في المستقبل
                if (date > DateTime.Today)
                {
                    MessageBox.Show("Birth date cannot be in the future.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                string code1 = code.Text.Trim();

                string user = username.Text.Trim();
                string pass = passwordtxt.Password; // نقرأ كلمة السر من PasswordBox حتى لا تظهر على الشاشة
                // بعد حذف المسافات قد يبقى الاسم أو الكود أو اسم المستخدم فارغًا
                if (Name == "" || code1 == "" || user == "")
                {
                    MessageBox.Show("Please enter the student name, code and username.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var query = context.Login_User.Where(c => c.UserName == user).FirstOrDefault();
                if (query == null)
                {
                        var query2 = context.Students.Where(c => c.student_code == code1).FirstOrDefault();

                        if (query2 == null)
                        {
                            var login = new Login_User
                            {
                                UserName = user,
                                Password = PasswordHasher.HashPassword(pass), // نحفظ hash كلمة السر لا كلمة السر نفسها
                                Position = "student",
                                position_id = 3
                            };


                            var student = new Student
                            {
                                Student_Name = Name,
                                Student_BirthDate = date,
                                isdeleted = false,
                                student_code = code1,
                                Login_User = login,
                                Branch_Id = branch_id1,
                                Track_Id = track_id1,
                                Intake_Id = intake_id1
                            };
                            // نربط حساب الدخول بالطالب بخاصية التنقل ونحفظهما في حفظة واحدة:
                            // إن فشل أي جزء فشل الكل ولا يبقى حساب بلا ملف طالب
                            context.Login_User.Add(login);
                            context.Students.Add(student);
                            context.SaveChanges();
                            MessageBox.Show("student added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                            name.Text = "";
                            code.Text = "";
                            username.Text = "";
                            passwordtxt.Password = "";
                            cmb1.SelectedIndex = 0;
                            cmb2.SelectedIndex = 0;
                            cmb3.SelectedIndex = 0;
                        }
                        else
                        {
                            MessageBox.Show("this student  code added before!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);

                        }
                    }
                else
                {
                    MessageBox.Show("this username added before!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please , Fill all the fields first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
                        catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again","Error",MessageBoxButton.OK,MessageBoxImage.Error);
            }
}

        private void cmb1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cmb2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
         
        }
    }
}
