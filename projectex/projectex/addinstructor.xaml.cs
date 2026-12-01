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
/// Interaction logic for addinstructor.xaml
/// </summary>
    public partial class addinstructor : Window
    {
        Context context = new Context();
        int user_id;
        public addinstructor(int userid)
        {
            user_id = userid;
            InitializeComponent();

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            if(datebick.SelectedDate != null && name.Text!="" && salary.Text!="" && datebick.SelectedDate!=null && user.Text!="" && pass.Password!="" && cmb1.SelectedIndex!=-1)
            {
                var branchid = cmb1.SelectedItem as Branch;
                if (branchid == null)
                {
                    MessageBox.Show("Please choose the branch.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                int branch_id1 = branchid.Branch_Id;

                string Name = name.Text.Trim();
                DateTime date = datebick.SelectedDate.Value.Date;
                // تاريخ التعيين لا يكون في المستقبل
                if (date > DateTime.Today)
                {
                    MessageBox.Show("Hire date cannot be in the future.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الراتب يجب أن يكون رقمًا عشريًا صفرًا أو موجبًا قبل أي فحص آخر
                float instructorsalary;
                if (!float.TryParse(salary.Text, out instructorsalary) || instructorsalary < 0)
                {
                    MessageBox.Show("Please enter a valid salary (zero or positive).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string username = user.Text.Trim();
                string password = pass.Password; // نقرأ كلمة السر من PasswordBox حتى لا تظهر على الشاشة
                // بعد حذف المسافات قد يبقى الاسم أو اسم المستخدم فارغًا
                if (Name == "" || username == "")
                {
                    MessageBox.Show("Please enter the instructor name and username.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var query = context.Login_User.Where(c => c.UserName == username).FirstOrDefault();
                if (query == null)
                {
                    var login = new Login_User
                    {
                        UserName = username,
                        Password = PasswordHasher.HashPassword(password), // نحفظ hash كلمة السر لا كلمة السر نفسها
                        Position = "instructor",
                        position_id = 2
                    };


                    var instructor = new Instructor
                    {
                        Instructor_Name = Name,
                        Instructor_HireDate = date,
                        Instructor_Salary = instructorsalary,
                        isdeleted = false,
                        Login_User = login,
                        Branch_Id = branch_id1,
                        Manager_Id = user_id
                    };
                    // نربط حساب الدخول بالمدرس بخاصية التنقل ونحفظهما في حفظة واحدة:
                    // إن فشل أي جزء فشل الكل ولا يبقى حساب بلا ملف مدرس
                    context.Login_User.Add(login);
                    context.Instructors.Add(instructor);
                    context.SaveChanges();
                    MessageBox.Show("instructor added successfully","successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    name.Text = "";
                    salary.Text = "";
                    user.Text = "";
                    pass.Password = "";
                    cmb1.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("this username added before!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please , Fill all fields First.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
                        catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again","Error",MessageBoxButton.OK,MessageBoxImage.Error);
            }

}

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cmb1.ItemsSource = context.Branches.ToList();
                cmb1.DisplayMemberPath = "Branch_Name";
                cmb1.SelectedValue = "Branch_id";
                cmb1.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load branches. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
