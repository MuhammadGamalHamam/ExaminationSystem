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
    /// Interaction logic for addmanager.xaml
    /// </summary>
    public partial class addmanager : Window
    {
        Context context = new Context();
        public addmanager()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (name.Text != "" && user.Text != "" && pass.Password != "")
                {
                    // الاسم واسم المستخدم بعد حذف المسافات قد يصبحان فارغين
                    string managerName = name.Text.Trim();
                    string username = user.Text.Trim();
                    string password = pass.Password; // نقرأ كلمة السر من PasswordBox حتى لا تظهر على الشاشة
                    if (managerName == "" || username == "")
                    {
                        MessageBox.Show("Please enter the manager name and username.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var query = context.Login_User.Where(c => c.UserName == username).FirstOrDefault();
                    if (query == null)
                    {
                        var login = new Login_User
                        {
                            UserName = username,
                            Password = PasswordHasher.HashPassword(password),
                            Position = "manager",
                            position_id = 1
                        };

                        var manager = new Manager
                        {
                            Manager_Name = managerName,
                            isdeleted = false,
                            Login_User = login
                        };
                        // نربط حساب الدخول بالمدير بخاصية التنقل ونحفظهما في حفظة واحدة:
                        // إن فشل أي جزء فشل الكل ولا يبقى حساب بلا سجل مدير
                        context.Login_User.Add(login);
                        context.Managers.Add(manager);
                        context.SaveChanges();
                        MessageBox.Show("manager added successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                        name.Text = "";
                        user.Text = "";
                        pass.Password = "";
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
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
