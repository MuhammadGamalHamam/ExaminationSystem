using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القوائم العامة المستخدمة في باقي الشاشات
using Microsoft.Data.SqlClient; // استيراد SqlException لتمييز خطأ الاتصال بقاعدة البيانات
using System.Linq; // استيراد FirstOrDefault المستخدم في البحث عن المستخدم
using System.Text; // استيراد عمليات النصوص
using System.Threading.Tasks; // استيراد المهام غير المتزامنة
using System.Windows; // استيراد أساسيات واجهات WPF مثل Window و MessageBox
using System.Windows.Controls; // استيراد عناصر التحكم مثل الأزرار ومربعات النص
using System.Windows.Data; // استيراد ربط البيانات
using System.Windows.Documents; // استيراد عناصر المستندات
using System.Windows.Input; // استيراد أحداث الإدخال مثل النقر
using System.Windows.Media; // استيراد الوسائط والرسوم
using System.Windows.Media.Imaging; // استيراد التعامل مع الصور
using System.Windows.Navigation; // استيراد التنقل بين الصفحات
using System.Windows.Shapes; // استيراد الأشكال الرسومية

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // سياق قاعدة البيانات المستخدم في كل عمليات هذه الشاشة
        Context context = new Context();
        public MainWindow()
        {
            InitializeComponent();
            // عند فتح شاشة الدخول نحول أي كلمات سر قديمة plaintext إلى hash مرة واحدة
            try
            {
                PasswordMigration.MigrateAllPlaintextPasswords(context);
            }
            catch
            {
                // فشل التحويل الجماعي لا يمنع الدخول لأن الدخول نفسه سيحول كلمة السر عند نجاحه
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // زر الدخول نفسه: نعطله أثناء التحقق حتى لا تفتح ضغطة مزدوجة نافذتين
            var loginButton = sender as Button;
            if (loginButton != null)
            {
                loginButton.IsEnabled = false;
            }
            try
            {
                // نقرأ اسم المستخدم المدخل بعد حذف المسافات من الطرفين
                string username = user.Text.Trim();
                // ونقرأ كلمة السر المدخلة كما هي دون تعديل لأن المسافات جزء منها
                string password = pass.Password; // نقرأ كلمة السر من PasswordBox حتى لا تظهر على الشاشة
                // أي حقل فارغ يعني بيانات دخول غير صالحة فلا نكمل البحث في قاعدة البيانات
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("invalid username or password", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // نبحث عن المستخدم بالاسم فقط لأن كلمة السر لم تعد تقارن داخل قاعدة البيانات
                var loginUser = context.Login_User.FirstOrDefault(c => c.UserName == username);
                // عدم وجود المستخدم يعني بيانات دخول غير صالحة
                if (loginUser == null)
                {
                    MessageBox.Show("invalid username or password", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // متغير يحمل نتيجة التحقق من كلمة السر
                bool passwordOk;
                // إذا كانت القيمة المخزنة مشفرة نتحقق منها بدالة التحقق من الـ hash
                if (PasswordHasher.IsHashed(loginUser.Password))
                {
                    passwordOk = PasswordHasher.VerifyHashed(password, loginUser.Password);
                }
                else
                {
                    // القيمة القديمة plaintext تقارن مباشرة كما كان يحدث من قبل
                    passwordOk = (loginUser.Password == password);
                    // عند نجاح الدخول بكلمة سر قديمة نحولها فورا إلى hash حتى لا تبقى plaintext
                    if (passwordOk)
                    {
                        loginUser.Password = PasswordHasher.HashPassword(password);
                        try
                        {
                            // نحفظ التحويل في قاعدة البيانات
                            context.SaveChanges();
                        }
                        catch
                        {
                            // فشل الحفظ لا يمنع الدخول وسيعاد التحويل في الدخول التالي
                        }
                    }
                }
                // فشل التحقق من كلمة السر يعني بيانات دخول غير صالحة
                if (!passwordOk)
                {
                    MessageBox.Show("invalid username or password", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // رقم الدور يحدد أي شاشة تفتح بعد الدخول: 1 مدير و 2 مدرس و 3 طالب
                var query = loginUser.position_id;
                // رقم سجل الدخول يستخدم لربط المستخدم بسجل المدرس أو الطالب الخاص به
                var query2 = loginUser.ID;
                // بعد نجاح كلمة السر نتحقق أن الحساب مرتبط بسجل شخص موجود وغير محذوف،
                // فلا يفتح أحد شاشة برقم صفر ولا يدخل حساب محذوف
                int personId = 0;
                if (query == 1)
                {
                    // المدير مش مدرس: حساب المدير مرتبط بسجل في جدول المديرين المستقل
                    var person = context.Managers.FirstOrDefault(c => c.login_id == query2);
                    if (person == null)
                    {
                        MessageBox.Show("Your account is not linked to a manager record. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (person.isdeleted == true)
                    {
                        MessageBox.Show("This account is disabled. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    personId = person.Manager_Id;
                }
                else if (query == 2)
                {
                    var person = context.Instructors.FirstOrDefault(c => c.login_id == query2);
                    if (person == null)
                    {
                        MessageBox.Show("Your account is not linked to an instructor record. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (person.isdeleted == true)
                    {
                        MessageBox.Show("This account is disabled. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    personId = person.Instructor_Id;
                }
                else if (query == 3)
                {
                    var person = context.Students.FirstOrDefault(c => c.login_id == query2);
                    if (person == null)
                    {
                        MessageBox.Show("Your account is not linked to a student record. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (person.isdeleted == true)
                    {
                        MessageBox.Show("This account is disabled. Please contact the administrator.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    personId = person.Student_Id;
                }
                // نسجل الجلسة الحالية حتى تتحقق كل شاشة من الدور قبل أن تفتح
                Session.LoginId = loginUser.ID;
                Session.PositionId = query;
                Session.PersonId = personId;
                Session.UserName = username;
                if (query == 1)
                {
                    // نفتح شاشة المدير بسجل المدير المرتبط
                    manager m = new manager(personId);
                    m.Show();
                    // نخفي شاشة الدخول بدل تركها مفتوحة خلف الشاشة الجديدة
                    this.Hide();
                }
                else if (query == 2)
                {
                    // نفتح شاشة المدرس بسجل المدرس المرتبط
                    instructor ins = new instructor(personId);
                    ins.Show();
                    this.Hide();
                }
                else if (query == 3)
                {
                    // نفتح شاشة الطالب بسجل الطالب المرتبط
                    student s = new student(personId);
                    s.Show();
                    this.Hide();
                }
                else
                {
                    // أي رقم دور غير معروف يعني بيانات دخول غير صالحة
                    MessageBox.Show("invalid username or password", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (SqlException)
            {
                // خطأ اتصال بقاعدة البيانات يظهر رسالته الخاصة بدل رسالة الإدخال المضللة
                MessageBox.Show("Could not connect to the database. Please check that SQL Server is running and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception E)
            {
                // أي خطأ غير متوقع يظهر رسالة عامة دون كشف تفاصيل الخطأ للمستخدم
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // نعيد تفعيل زر الدخول في كل الأحوال حتى لا يبقى معطلًا بعد الفشل
                if (loginButton != null)
                {
                    loginButton.IsEnabled = true;
                }
            }
        }
    }
}
