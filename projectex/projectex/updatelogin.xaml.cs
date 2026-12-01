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
    /// Interaction logic for updatelogin.xaml
    /// </summary>
    public partial class updatelogin : Window
    {
        Context c = new Context();
        public updatelogin()
        {
            InitializeComponent();
            loadedLoginUser();
        }
        public void loadedLoginUser()
        {
            var loginuser1 = (from loginuser in c.Login_User.ToList()
                              select new
                              {
                                  loginuser.ID,
                                  loginuser.UserName,
                                  loginuser.Position,
                                  loginuser.position_id,
                              });
            DataGrid1.ItemsSource = loginuser1;
        }
        private void DataGrid1_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            try
            { 
            if (DataGrid1.SelectedItem != null)
            {
                object Item = DataGrid1.SelectedItem;
                UserName.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;

                // نترك خانة كلمة السر فارغة: الفارغ يعني إبقاء كلمة السر الحالية دون تغيير
                Password.Password = "";
                int cell = int.Parse((DataGrid1.SelectedCells[3].Column.GetCellContent(Item) as TextBlock).Text);
                if (cell == 1)
                {
                    Position.SelectedIndex = 0;
                }
                else if (cell == 2)
                {
                    Position.SelectedIndex = 1;
                }
                else if (cell == 3)
                {
                    Position.SelectedIndex = 2;
                }

                //// login_id.Text = (DataGrid1.SelectedCells[5].Column.GetCellContent(Item) as TextBlock).Text;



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
                Login_User z = c.Login_User.ToList().FirstOrDefault(c => c.ID == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // اسم المستخدم يجب ألا يكون فارغًا أو مسافات فقط
                string newUserName = UserName.Text == null ? "" : UserName.Text.Trim();
                if (newUserName == "")
                {
                    MessageBox.Show("Please enter a username.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // اسم المستخدم يجب أن يبقى فريدًا بين الحسابات الأخرى
                bool nameExists = c.Login_User.Any(l => l.ID != z.ID && l.UserName == newUserName);
                if (nameExists)
                {
                    MessageBox.Show("This username already exists for another account.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // نحدد الدور الجديد من القائمة قبل أي تعديل
                int newPositionId = z.position_id;
                if (Position.SelectedIndex == 0)
                {
                    newPositionId = 1;
                }
                else if (Position.SelectedIndex == 1)
                {
                    newPositionId = 2;
                }
                else if (Position.SelectedIndex == 2)
                {
                    newPositionId = 3;
                }
                // تغيير الدور مسموح فقط إن وُجد ملف شخص مرتبط بالدور الجديد،
                // وإلا يدخل المستخدم شاشة برقم صفر بعد تغيير الدور
                if (newPositionId != z.position_id)
                {
                    bool hasProfile = newPositionId == 3
                        ? c.Students.Any(s => s.login_id == z.ID)
                        : c.Instructors.Any(i => i.login_id == z.ID);
                    if (!hasProfile)
                    {
                        MessageBox.Show("Cannot change the role: this account has no linked student or instructor record for the new role.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                z.UserName = newUserName;
                // نغير كلمة السر فقط إذا كتب المدير كلمة جديدة وإلا نبقي الحالية كما هي
                if (!string.IsNullOrWhiteSpace(Password.Password))
                {
                    z.Password = PasswordHasher.HashPassword(Password.Password);
                }
                z.position_id = newPositionId;
                if (z.position_id == 1)
                {
                    Position.SelectedIndex = 0;
                    z.Position = "Manager";

                }
                if (z.position_id == 2)
                {
                    Position.SelectedIndex = 1;
                    z.Position = "Instructor";

                }
                if (z.position_id == 3)
                {
                    Position.SelectedIndex = 2;
                    z.Position = "Student";

                }

                c.SaveChanges();
                    MessageBox.Show("Login user updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);

                    loadedLoginUser();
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
                Login_User z = c.Login_User.ToList().FirstOrDefault(c => c.ID == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // حساب مرتبط بملف مدرس أو طالب أو مدير لا يُحذف حتى لا يبقى الملف بلا حساب دخول
                bool hasProfile = c.Instructors.Any(i => i.login_id == z.ID) || c.Students.Any(s => s.login_id == z.ID) || c.Managers.Any(m => m.login_id == z.ID);
                if (hasProfile)
                {
                    MessageBox.Show("This login is linked to an instructor, student or manager record. Delete that record first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // تأكيد الحذف قبل أي حذف فعلي
                if (!ConfirmDelete.Ask("Are you sure you want to delete this login user?"))
                {
                    return;
                }
                c.Login_User.Remove(z);
                c.SaveChanges();
                    MessageBox.Show("Login user Deleted successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserName.Text = "";
                    Password.Password = "";
                    Position.SelectedIndex = -1;
                        loadedLoginUser();
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}