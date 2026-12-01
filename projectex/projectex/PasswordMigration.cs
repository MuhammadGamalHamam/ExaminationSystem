using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Linq; // استيراد ToList المستخدمة في جلب كل المستخدمين من قاعدة البيانات

// مساحة الاسم نفسها المستخدمة في باقي المشروع حتى ترى كل الشاشات هذا الكلاس بدون using إضافي
namespace projectex
{
    // كلاس ثابت مسؤول عن تحويل كلمات السر القديمة المخزنة plaintext إلى قيم مشفرة
    public static class PasswordMigration
    {
        // يحول كل كلمات السر القديمة إلى hash ويرجع عدد الحسابات التي تم تحويلها
        public static int MigrateAllPlaintextPasswords(Context context)
        {
            // لا نقبل سياق قاعدة بيانات null لأنها تعني خطأ برمجيا في الشاشة التي نادت الدالة
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            // عداد لعدد الحسابات التي تم تحويلها فعلا في هذه المرة
            int migrated = 0;
            // نجلب كل سجلات الدخول مرة واحدة حتى نفحصها سجلا سجلا
            var users = context.Login_User.ToList();
            // نمر على كل مستخدم من المستخدمين الذين جلبناهم
            foreach (var user in users)
            {
                // نتخطى أي سجل بلا كلمة سر لأنه لا يوجد ما نحوله فيه
                if (string.IsNullOrEmpty(user.Password))
                {
                    continue;
                }
                // نتخطى أي سجل مشفر بالفعل حتى لا نشفر قيمة مشفرة مرة أخرى
                if (PasswordHasher.IsHashed(user.Password))
                {
                    continue;
                }
                // نحول كلمة السر القديمة plaintext إلى hash ونحفظها مكانها في نفس السجل
                user.Password = PasswordHasher.HashPassword(user.Password);
                // نزيد العداد لأن هذا الحساب تم تحويله بنجاح
                migrated++;
            }

            // نحفظ التغييرات في قاعدة البيانات مرة واحدة فقط إذا حولنا حسابا واحدا على الأقل
            if (migrated > 0)
            {
                context.SaveChanges();
            }

            // نرجع عدد الحسابات المحولة حتى يعرف المتصل هل كان هناك ما يتحول أم لا
            return migrated;
        }
    }
}
