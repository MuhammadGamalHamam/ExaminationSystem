using System; // استيراد الأنواع الأساسية

// ملف جزئي منفصل حتى لا يضيع عند إعادة توليد Model/Exam.cs آليًا:
// يضيف حقل مدة الامتحان بالدقائق إلى كيان Exam دون المساس بالملف المولد
namespace projectex
{
    // الامتحان كيان جزئي (partial) فيمكن إضافة خصائصه من ملف آخر
    public partial class Exam
    {
        // مدة الامتحان بالدقائق؛ null تعني الافتراضي 90 دقيقة
        // يقابله عمود DurationMinutes في جدول Exams (يضاف بسكربت UpgradeDatabase.sql)
        public int? DurationMinutes { get; set; }
    }
}
