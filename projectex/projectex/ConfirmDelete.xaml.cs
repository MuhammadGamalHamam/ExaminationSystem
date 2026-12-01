using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القوائم العامة
using System.Linq; // استيراد الاستعلامات
using System.Text; // استيراد عمليات النصوص
using System.Threading.Tasks; // استيراد المهام غير المتزامنة
using System.Windows; // استيراد أساسيات واجهات WPF مثل Window و MessageBox
using System.Windows.Controls; // استيراد عناصر التحكم مثل الأزرار ومربعات النص
using System.Windows.Data; // استيراد ربط البيانات
using System.Windows.Documents; // استيراد عناصر المستندات
using System.Windows.Input; // استيراد أحداث الإدخال مثل النقر
using System.Windows.Media; // استيراد الوسائط والرسوم
using System.Windows.Media.Imaging; // استيراد التعامل مع الصور
using System.Windows.Shapes; // استيراد الأشكال الرسومية

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// Interaction logic for ConfirmDelete.xaml
    /// نافذة تأكيد عامة للحذف: تعرض رسالة وتعيد true فقط عند ضغط Yes.
    /// كان الخطأ القديم أن حقلي context و id لا يُسندان أبدًا فينفجر زر Yes
    /// بـ NullReferenceException، فأصبحت النافذة تأكيدًا فقط دون أي حذف داخلها.
    /// </summary>
    public partial class ConfirmDelete : Window
    {
        // هل ضغط المستخدم Yes أم أغلق النافذة بأي طريقة أخرى
        public bool Confirmed { get; private set; }

        public ConfirmDelete()
        {
            InitializeComponent();
        }

        // منشئ يستقبل رسالة التأكيد المراد عرضها
        public ConfirmDelete(string message) : this()
        {
            if (!string.IsNullOrEmpty(message))
            {
                confirmText.Text = message;
            }
        }

        // دالة مساعدة: تعرض النافذة وتعطّل ما خلفها حتى يختار المستخدم
        public static bool Ask(string message)
        {
            var dialog = new ConfirmDelete(message);
            dialog.ShowDialog();
            return dialog.Confirmed;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Confirmed = true;
            Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
