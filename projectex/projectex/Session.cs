using System; // استيراد الأنواع الأساسية

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// الجلسة الحالية: هوية المستخدم بعد الدخول الناجح.
    /// كل شاشة دور (مدير/مدرس/طالب) تتحقق منها في المنشئ قبل أن تفتح،
    /// فلا يمكن فتح أي شاشة برقم شخص عشوائي أو بدون دخول.
    /// الأدوار: 1 مدير، 2 مدرس، 3 طالب.
    /// </summary>
    public static class Session
    {
        // رقم سجل الدخول في جدول Login_User
        public static int LoginId { get; set; }
        // رقم الدور: 1 مدير، 2 مدرس، 3 طالب
        public static int PositionId { get; set; }
        // رقم سجل الشخص (Instructor_Id أو Student_Id) لا رقم الدخول
        public static int PersonId { get; set; }
        // اسم المستخدم المعروض
        public static string UserName { get; set; }

        // هل يوجد مستخدم مسجل دخوله حاليًا بالدور المطلوب
        public static bool IsInRole(int positionId)
        {
            return LoginId != 0 && PositionId == positionId;
        }

        // يمسح الجلسة عند تسجيل الخروج
        public static void Clear()
        {
            LoginId = 0;
            PositionId = 0;
            PersonId = 0;
            UserName = null;
        }
    }
}
