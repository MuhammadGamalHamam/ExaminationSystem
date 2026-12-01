using System; // استيراد الأنواع الأساسية مثل الاستثناءات والمقارنات النصية
using System.Security.Cryptography; // استيراد أدوات التشفير مثل PBKDF2 وتوليد الملح العشوائي

// مساحة الاسم نفسها المستخدمة في باقي المشروع حتى ترى كل الشاشات هذا الكلاس بدون using إضافي
namespace projectex
{
    // كلاس ثابت يجمع كل عمليات تشفير كلمات السر في مكان واحد حتى لا تتكرر في كل شاشة
    public static class PasswordHasher
    {
        // بادئة تميز القيم المشفرة عن كلمات السر القديمة المخزنة plaintext
        private const string Prefix = "PBKDF2-SHA256";
        // عدد مرات التكرار في PBKDF2: كلما زاد صار تخمين كلمة السر أبطأ على المهاجم
        private const int Iterations = 100000;
        // طول الملح العشوائي بالبايت: 16 بايت مختلفة لكل مستخدم
        private const int SaltSize = 16;
        // طول ناتج التشفير بالبايت: 32 بايت
        private const int HashSize = 32;

        // يحول كلمة سر نصية إلى قيمة مشفرة جاهزة للتخزين في قاعدة البيانات
        public static string HashPassword(string password)
        {
            // لا نقبل كلمة سر null لأنها تعني خطأ برمجيا في الشاشة التي نادت الدالة
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            // ولا نقبل كلمة سر فارغة أو مسافات فقط حتى لا ينشأ حساب بلا حماية
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password must not be empty.", "password");
            }

            // نجهز مصفوفة الملح العشوائي التي سنولدها لكل مستخدم على حدة
            byte[] salt = new byte[SaltSize];
            // مولد أرقام عشوائية آمن تشفيريا لتوليد ملح لا يمكن توقعه
            using (var rng = new RNGCryptoServiceProvider())
            {
                // نملأ مصفوفة الملح بقيم عشوائية جديدة
                rng.GetBytes(salt);
            }

            // مصفوفة ستحمل ناتج التشفير بعد حسابه
            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                // نستخرج 32 بايت كناتج نهائي للتشفير
                hash = pbkdf2.GetBytes(HashSize);
            }

            // نبني القيمة المخزنة بصيغة موصوفة ذاتيا: النوع ثم التكرارات ثم الملح ثم الناتج
            return Prefix + "$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        // يحدد هل القيمة المخزنة في قاعدة البيانات مشفرة بهذه الصيغة أم أنها plaintext قديمة
        public static bool IsHashed(string stored)
        {
            // القيمة الفارغة ليست مشفرة
            if (string.IsNullOrEmpty(stored))
            {
                return false;
            }
            // المشفر يبدأ دائما بالبادئة ثم علامة $ أما القديم فيبدأ بكلمة السر نفسها
            return stored.StartsWith(Prefix + "$", StringComparison.Ordinal);
        }

        // يتحقق من كلمة سر مدخلة مقابل قيمة مشفرة مخزنة ويرجع true عند التطابق فقط
        public static bool VerifyHashed(string password, string storedHash)
        {
            // أي مدخل ناقص يعني فشل التحقق بدون استثناء حتى لا تتعطل شاشة الدخول
            if (password == null || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            // نقسم القيمة المخزنة على $ لنستخرج أجزاءها الأربعة
            string[] parts = storedHash.Split('$');
            // الصيغة الصحيحة لها أربعة أجزاء بالضبط وأي عدد آخر يعني قيمة تالفة
            if (parts.Length != 4)
            {
                return false;
            }
            // الجزء الأول يجب أن يكون بادئة الصيغة نفسها
            if (parts[0] != Prefix)
            {
                return false;
            }
            // الجزء الثاني هو عدد التكرارات ويجب أن يكون رقما صحيحا
            int iterations;
            if (!int.TryParse(parts[1], out iterations))
            {
                return false;
            }

            // نجهز متغيرين للملح والناتج المتوقع بعد فك ترميز Base64
            byte[] salt;
            byte[] expectedHash;
            try
            {
                // نفك ترميز الملح من الجزء الثالث
                salt = Convert.FromBase64String(parts[2]);
                // ونفك ترميز الناتج المتوقع من الجزء الرابع
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                // أي قيمة Base64 غير صالحة تعني قيمة تالفة فيعامل التحقق كفاشل
                return false;
            }

            // مصفوفة ستحمل الناتج المحسوب من كلمة السر المدخلة
            byte[] computedHash;
            // نعيد حساب التشفير بنفس الملح ونفس عدد التكرارات ونفس الخوارزمية
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                // نحسب نفس عدد بايتات الناتج المتوقع لنقارن بينهما
                computedHash = pbkdf2.GetBytes(expectedHash.Length);
            }

            // نقارن الناتجين بمقارنة ثابتة الزمن حتى لا يسرب زمن المقارنة أي معلومة
            return FixedTimeEquals(computedHash, expectedHash);
        }

        // يقارن مصفوفتي بايت دون توقف مبكر عند أول اختلاف حتى لا يكشف التوقيت موضع الاختلاف
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            // أي مصفوفة ناقصة أو بطول مختلف تعني عدم تطابق فورا
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }
            // متغير يجمع كل الفروق بين البايتات المتقابلة
            int diff = 0;
            // نمر على كل بايت ونضيف فرقه إلى المتغير دون الخروج مبكرا
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            // التطابق الكامل وحده يجعل المتغير صفرا
            return diff == 0;
        }
    }
}
