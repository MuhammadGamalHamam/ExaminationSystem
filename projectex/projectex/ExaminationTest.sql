-- ============================================================
-- ExaminationTest.sql
-- ملف قاعدة البيانات الكامل لنظام الامتحانات — نسخة واحدة
-- ============================================================
-- ما هذا الملف؟
--   سكربت واحد ينشئ قاعدة البيانات ExaminationTest كاملة من الصفر:
--   الجداول الـ 20 كلها + المفاتيح الأجنبية + كل تعديلات وتحسينات
--   المراجعة الكاملة (اسم مستخدم فريد، فهارس فريدة، عمود مدة الامتحان)
--   + بيانات بداية صغيرة (حسابات دخول + فرع ودفعة ومسار ومدرس وطالب
--   وكورس وامتحان تجريبي) حتى يعمل البرنامج فورًا بعد التشغيل.
--
-- كيف يُشغَّل؟
--   1. افتح SSMS وافتح نافذة استعلام جديدة (على أي قاعدة، مثلًا master).
--   2. شغّل الملف كاملًا مرة واحدة (F5).
--   3. شغّل البرنامج وادخل بأحد الحسابات في الأسفل.
--
-- تنبيهات مهمة:
--   * السكربت آمن عند إعادة تشغيله: كل جدول وفهرس وصف بيانات
--     يُنشأ فقط إن لم يكن موجودًا، ولا يحذف أي بيانات موجودة.
--   * إن كانت قاعدة ExaminationTest موجودة لديك أصلًا ببياناتك
--     الحقيقية (من ملف .bak)، فلا تستخدم هذا الملف لترقيتها —
--     استخدم UpgradeDatabase.sql بدلًا منه (هو مسار الترقية)، لأن هذا
--     الملف ينشئ الجداول الناقصة فقط ولا يعدّل جدولًا موجودًا.
--   * لإنشاء قاعدة نظيفة من الصفر احذف القاعدة القديمة أولًا أو
--     غيّر اسمها، ثم شغّل هذا الملف.
--   * كلمات سر حسابات البداية مشفرة بنفس صيغة البرنامج
--     (PBKDF2-SHA256) ويمكن تغييرها من شاشة Update Login User.
--
-- حسابات الدخول التجريبية (بعد تشغيل السكربت):
--   المدير    admin        / admin123        (دور مدير، مرتبط بسجل مدير)
--   المدرس    instructor1  / inst123
--   الطالب    student1     / std123
-- ============================================================

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ---------- إنشاء قاعدة البيانات إن لم تكن موجودة ----------
IF DB_ID(N'ExaminationTest') IS NULL
BEGIN
    CREATE DATABASE [ExaminationTest];
END
GO

USE [ExaminationTest];
GO

-- ============================================================
-- 1) الجداول الأساسية (بلا مفاتيح أجنبية)
-- ============================================================

IF OBJECT_ID(N'dbo.Login_User', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Login_User (
        ID          INT IDENTITY(1,1) NOT NULL,
        UserName    NVARCHAR(200) NOT NULL,   -- كان nvarchar(max): قُصّر ليقبل الفهرس الفريد
        [Password]  NVARCHAR(MAX) NULL,       -- قيمة مشفرة PBKDF2-SHA256 (لا plaintext)
        [Position]  NVARCHAR(MAX) NULL,       -- manager / instructor / student
        position_id INT NOT NULL,             -- 1 = مدير، 2 = مدرس، 3 = طالب
        CONSTRAINT PK_Login_User PRIMARY KEY CLUSTERED (ID ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Branches', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Branches (
        Branch_Id       INT IDENTITY(1,1) NOT NULL,
        Branch_Name     NVARCHAR(MAX) NULL,
        Branch_Location NVARCHAR(MAX) NULL,
        CONSTRAINT PK_Branch PRIMARY KEY CLUSTERED (Branch_Id ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Intakes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Intakes (
        Intake_Id     INT IDENTITY(1,1) NOT NULL,
        Intake_Number INT NOT NULL,
        CONSTRAINT PK_Intake PRIMARY KEY CLUSTERED (Intake_Id ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.Tracks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tracks (
        Track_Id   INT IDENTITY(1,1) NOT NULL,
        Track_Name NVARCHAR(MAX) NULL,
        CONSTRAINT PK_Track PRIMARY KEY CLUSTERED (Track_Id ASC)
    );
END
GO

-- ============================================================
-- 2) المديرون والمدرسون والطلاب
-- ============================================================

-- جدول المديرين المستقل: المدير مش مدرس، فله سجل خاص به
IF OBJECT_ID(N'dbo.Managers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Managers (
        Manager_Id   INT IDENTITY(1,1) NOT NULL,
        Manager_Name NVARCHAR(MAX) NULL,
        isdeleted    BIT NULL,   -- حذف ناعم: 1 = معطّل
        login_id     INT NOT NULL,
        CONSTRAINT PK_Managers PRIMARY KEY CLUSTERED (Manager_Id ASC),
        CONSTRAINT FK_Managers_Login FOREIGN KEY (login_id) REFERENCES dbo.Login_User (ID) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.Instructors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Instructors (
        Instructor_Id       INT IDENTITY(1,1) NOT NULL,
        Instructor_Name     NVARCHAR(MAX) NULL,
        Instructor_Salary   REAL NOT NULL,
        Instructor_HireDate DATE NOT NULL,
        Branch_Id           INT NULL,
        Manager_Id          INT NULL,   -- مدير هذا المدرس (من جدول المديرين)
        isdeleted           BIT NULL,   -- حذف ناعم: 1 = معطّل
        login_id            INT NOT NULL,
        CONSTRAINT PK_Instructor PRIMARY KEY CLUSTERED (Instructor_Id ASC),
        CONSTRAINT FK_Instructor_Branch FOREIGN KEY (Branch_Id) REFERENCES dbo.Branches (Branch_Id),
        CONSTRAINT FK_Instructor_Manager FOREIGN KEY (Manager_Id) REFERENCES dbo.Managers (Manager_Id),
        CONSTRAINT FK_Instructor_Login FOREIGN KEY (login_id) REFERENCES dbo.Login_User (ID) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        Student_Id       INT IDENTITY(1,1) NOT NULL,
        Student_Name     NVARCHAR(MAX) NULL,
        Student_BirthDate DATE NOT NULL,
        student_code     NVARCHAR(450) NULL,
        isdeleted        BIT NULL,   -- حذف ناعم: 1 = معطّل
        login_id         INT NULL,
        Branch_Id        INT NOT NULL,
        Intake_Id        INT NOT NULL,
        Track_Id         INT NOT NULL,
        CONSTRAINT PK_Student PRIMARY KEY CLUSTERED (Student_Id ASC),
        CONSTRAINT FK_Student_Login FOREIGN KEY (login_id) REFERENCES dbo.Login_User (ID),
        CONSTRAINT FK_Student_Branch FOREIGN KEY (Branch_Id) REFERENCES dbo.Branches (Branch_Id) ON DELETE CASCADE,
        CONSTRAINT FK_Student_Intake FOREIGN KEY (Intake_Id) REFERENCES dbo.Intakes (Intake_Id) ON DELETE CASCADE,
        CONSTRAINT FK_Student_Track FOREIGN KEY (Track_Id) REFERENCES dbo.Tracks (Track_Id) ON DELETE CASCADE
    );
END
GO

-- ============================================================
-- 3) الكورسات والأسئلة والامتحانات
-- ============================================================

IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses (
        Course_Id          INT IDENTITY(1,1) NOT NULL,
        Course_Name        NVARCHAR(MAX) NULL,
        Course_eDiscription NVARCHAR(MAX) NULL,
        Max_Degree         INT NOT NULL,
        Min_Degree         INT NOT NULL,
        Instructor_Id      INT NULL,
        Track_Id           INT NULL,
        CONSTRAINT PK_Course PRIMARY KEY CLUSTERED (Course_Id ASC),
        CONSTRAINT FK_Course_Instructor FOREIGN KEY (Instructor_Id) REFERENCES dbo.Instructors (Instructor_Id),
        CONSTRAINT FK_Course_Track FOREIGN KEY (Track_Id) REFERENCES dbo.Tracks (Track_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Questions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Questions (
        Question_Id   INT IDENTITY(1,1) NOT NULL,
        Question_Body NVARCHAR(MAX) NULL,
        Question_Type NVARCHAR(MAX) NULL,  -- MCQ / TrueFalse / Text
        Course_Id     INT NULL,
        [type]        INT NOT NULL,        -- 1 = MCQ، 2 = صح/خطأ، 3 = نصي
        CONSTRAINT PK_Question PRIMARY KEY CLUSTERED (Question_Id ASC),
        CONSTRAINT FK_Question_Course FOREIGN KEY (Course_Id) REFERENCES dbo.Courses (Course_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Exams', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Exams (
        Exam_Id         INT IDENTITY(1,1) NOT NULL,
        Exam_Name       NVARCHAR(MAX) NULL,
        Course_Id       INT NULL,
        MCQ_Degree      INT NOT NULL,   -- درجة سؤال الاختيار الواحد
        T_F_Degree      INT NOT NULL,   -- درجة سؤال الصح/خطأ الواحد
        Text_Degree     INT NOT NULL,   -- درجة السؤال النصي الواحد
        DurationMinutes INT NULL,       -- مدة الامتحان بالدقائق (الافتراضي 90)
        CONSTRAINT PK_Exam PRIMARY KEY CLUSTERED (Exam_Id ASC),
        CONSTRAINT FK_Exam_Course FOREIGN KEY (Course_Id) REFERENCES dbo.Courses (Course_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Exam_Question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Exam_Question (
        Exam_Question_Id INT IDENTITY(1,1) NOT NULL,
        Exam_Id          INT NULL,
        Question_Id      INT NULL,
        CONSTRAINT PK_Exam_Question PRIMARY KEY CLUSTERED (Exam_Question_Id ASC),
        CONSTRAINT FK_Exam_Question_Exam FOREIGN KEY (Exam_Id) REFERENCES dbo.Exams (Exam_Id),
        CONSTRAINT FK_Exam_Question_Question FOREIGN KEY (Question_Id) REFERENCES dbo.Questions (Question_Id)
    );
END
GO

-- تفاصيل الأسئلة: إجابة صحيحة واحدة لكل سؤال، وحذف السؤال يحذف تفاصيله
IF OBJECT_ID(N'dbo.MC_Question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MC_Question (
        id          INT IDENTITY(1,1) NOT NULL,
        Question_Id INT NOT NULL,
        MCQ_Option  NVARCHAR(MAX) NULL,
        MCQ_Istrue  BIT NOT NULL,   -- 1 = هذا هو الخيار الصحيح الوحيد
        CONSTRAINT PK_MC_Question PRIMARY KEY CLUSTERED (id ASC),
        CONSTRAINT FK_MC_Question_Question FOREIGN KEY (Question_Id) REFERENCES dbo.Questions (Question_Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.Text_Question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Text_Question (
        id                  INT IDENTITY(1,1) NOT NULL,
        Question_Id         INT NOT NULL,
        Text_Correct_Answer NVARCHAR(MAX) NULL,
        CONSTRAINT PK_Text_Question PRIMARY KEY CLUSTERED (id ASC),
        CONSTRAINT FK_Text_Question_Question FOREIGN KEY (Question_Id) REFERENCES dbo.Questions (Question_Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.TrueAndFalse_Question', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrueAndFalse_Question (
        id                   INT IDENTITY(1,1) NOT NULL,
        Question_Id          INT NOT NULL,
        TAndF_Correct_Answer BIT NOT NULL,
        CONSTRAINT PK_TrueAndFalse_Question PRIMARY KEY CLUSTERED (id ASC),
        CONSTRAINT FK_TrueAndFalse_Question_Question FOREIGN KEY (Question_Id) REFERENCES dbo.Questions (Question_Id) ON DELETE CASCADE
    );
END
GO

-- ============================================================
-- 4) إجابات الطلاب ودرجاتهم وتسجيلاتهم
-- ============================================================

IF OBJECT_ID(N'dbo.Student_Answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Student_Answer (
        Student_Answer_Id INT IDENTITY(1,1) NOT NULL,
        Student_Id        INT NULL,
        Exam_Id           INT NULL,
        Question_id       INT NULL,
        CONSTRAINT PK_Student_Answer PRIMARY KEY CLUSTERED (Student_Answer_Id ASC),
        CONSTRAINT FK_Student_Answer_Student FOREIGN KEY (Student_Id) REFERENCES dbo.Students (Student_Id),
        CONSTRAINT FK_Student_Answer_Exam FOREIGN KEY (Exam_Id) REFERENCES dbo.Exams (Exam_Id),
        CONSTRAINT FK_Student_Answer_Question FOREIGN KEY (Question_id) REFERENCES dbo.Questions (Question_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Student_Degree', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Student_Degree (
        Student_Degree_Id INT IDENTITY(1,1) NOT NULL,
        Student_Id        INT NULL,
        Exam_Id           INT NULL,
        Degree            INT NOT NULL,   -- مجموع درجات الطالب في الامتحان
        isenterd          INT NOT NULL,   -- 1 = سلّم الامتحان (تُضبط عند التسليم الناجح فقط)
        CONSTRAINT PK_Student_Degree PRIMARY KEY CLUSTERED (Student_Degree_Id ASC),
        CONSTRAINT FK_Student_Degree_Student FOREIGN KEY (Student_Id) REFERENCES dbo.Students (Student_Id),
        CONSTRAINT FK_Student_Degree_Exam FOREIGN KEY (Exam_Id) REFERENCES dbo.Exams (Exam_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Students_Course', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students_Course (
        Studend_Course_Id INT IDENTITY(1,1) NOT NULL,
        Course_Id         INT NULL,
        Student_Id        INT NULL,
        CONSTRAINT PK_Students_Course PRIMARY KEY CLUSTERED (Studend_Course_Id ASC),
        CONSTRAINT FK_Students_Course_Course FOREIGN KEY (Course_Id) REFERENCES dbo.Courses (Course_Id),
        CONSTRAINT FK_Students_Course_Student FOREIGN KEY (Student_Id) REFERENCES dbo.Students (Student_Id)
    );
END
GO

-- تفاصيل إجابات الطالب (صف واحد لكل سؤال أجاب عنه، والدرجة تُحفظ هنا)
IF OBJECT_ID(N'dbo.MCQ_Answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MCQ_Answer (
        MCQ_Id           INT IDENTITY(1,1) NOT NULL,
        Answer           NVARCHAR(MAX) NULL,  -- نص الخيار الذي اختاره الطالب
        Student_Answer_Id INT NULL,
        answer_degree    INT NULL,
        CONSTRAINT PK_MCQ_Answer PRIMARY KEY CLUSTERED (MCQ_Id ASC),
        CONSTRAINT FK_MCQ_Answer_Student_Answer FOREIGN KEY (Student_Answer_Id) REFERENCES dbo.Student_Answer (Student_Answer_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Text_Answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Text_Answer (
        Text_Id          INT IDENTITY(1,1) NOT NULL,
        Text_Answer1     NVARCHAR(MAX) NULL,
        Student_Answer_Id INT NULL,
        answer_degree    INT NULL,
        CONSTRAINT PK_Text_Answer PRIMARY KEY CLUSTERED (Text_Id ASC),
        CONSTRAINT FK_Text_Answer_Student_Answer FOREIGN KEY (Student_Answer_Id) REFERENCES dbo.Student_Answer (Student_Answer_Id)
    );
END
GO

IF OBJECT_ID(N'dbo.TrueAndFalse_Answer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TrueAndFalse_Answer (
        TAndF_Id         INT IDENTITY(1,1) NOT NULL,
        TAndF_Answer     BIT NULL,
        Student_Answer_Id INT NULL,
        answer_degree    INT NULL,
        CONSTRAINT PK_TrueAndFalse_Answer PRIMARY KEY CLUSTERED (TAndF_Id ASC),
        CONSTRAINT FK_TrueAndFalse_Answer_Student_Answer FOREIGN KEY (Student_Answer_Id) REFERENCES dbo.Student_Answer (Student_Answer_Id)
    );
END
GO

-- ============================================================
-- 5) الفهارس الفريدة (من إصلاحات المراجعة الكاملة)
-- ============================================================

-- اسم مستخدم واحد فقط لكل حساب
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Login_User_UserName' AND object_id = OBJECT_ID('dbo.Login_User'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Login_User_UserName ON dbo.Login_User (UserName);
END
GO

-- صف درجة واحد فقط لكل (طالب + امتحان)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Student_Degree_Student_Exam' AND object_id = OBJECT_ID('dbo.Student_Degree'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Student_Degree_Student_Exam ON dbo.Student_Degree (Student_Id, Exam_Id);
END
GO

-- سؤال واحد فقط لكل (امتحان + سؤال)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Exam_Question_Exam_Question' AND object_id = OBJECT_ID('dbo.Exam_Question'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Exam_Question_Exam_Question ON dbo.Exam_Question (Exam_Id, Question_Id);
END
GO

-- ============================================================
-- 6) بيانات البداية (تُضاف فقط إن لم تكن موجودة)
--    كلمات السر مشفرة PBKDF2-SHA256 (100000 تكرار) — نفس صيغة البرنامج
-- ============================================================

-- حسابات الدخول: admin/admin123 (مدير)، instructor1/inst123، student1/std123
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User WHERE UserName = 'admin')
BEGIN
    SET IDENTITY_INSERT dbo.Login_User ON;
    INSERT INTO dbo.Login_User (ID, UserName, [Password], [Position], position_id) VALUES
    (1, 'admin', 'PBKDF2-SHA256$100000$e8qWgBkkUhPSGexLeMEw7g==$fraXtNvmifF5BDaZ9ygrMPtDfDfGLrhKBgwG7DD8BUE=', 'manager', 1),
    (2, 'instructor1', 'PBKDF2-SHA256$100000$8p45wOWlrT26T2idkzXcNw==$iR0zXnyDt0Qs+jpB+SeYVZR8kIYnQcYtG6mHoElAUtY=', 'instructor', 2),
    (3, 'student1', 'PBKDF2-SHA256$100000$SL0PnvuOGVPc6+WEBZ6Zjw==$2dxPCNSRSImUoJ73lXjyMtdJrIqex/cVjnKmd1JdiFM=', 'student', 3);
    SET IDENTITY_INSERT dbo.Login_User OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE Branch_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Branches ON;
    INSERT INTO dbo.Branches (Branch_Id, Branch_Name, Branch_Location) VALUES (1, 'Cairo', 'Cairo');
    SET IDENTITY_INSERT dbo.Branches OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Intakes WHERE Intake_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Intakes ON;
    INSERT INTO dbo.Intakes (Intake_Id, Intake_Number) VALUES (1, 45);
    SET IDENTITY_INSERT dbo.Intakes OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Tracks WHERE Track_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Tracks ON;
    INSERT INTO dbo.Tracks (Track_Id, Track_Name) VALUES (1, 'Full Stack .NET');
    SET IDENTITY_INSERT dbo.Tracks OFF;
END
GO

-- سجل المدير (جدول مستقل — المدير مش مدرس)
IF NOT EXISTS (SELECT 1 FROM dbo.Managers WHERE Manager_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Managers ON;
    INSERT INTO dbo.Managers (Manager_Id, Manager_Name, isdeleted, login_id) VALUES
    (1, 'System Administrator', 0, 1);
    SET IDENTITY_INSERT dbo.Managers OFF;
END
GO

-- المدرس (مديره هو المدير رقم 1 من جدول المديرين)
IF NOT EXISTS (SELECT 1 FROM dbo.Instructors WHERE Instructor_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Instructors ON;
    INSERT INTO dbo.Instructors (Instructor_Id, Instructor_Name, Instructor_Salary, Instructor_HireDate, Branch_Id, Manager_Id, isdeleted, login_id) VALUES
    (1, 'Ahmed Ali', 15000, '2021-03-01', 1, 1, 0, 2);
    SET IDENTITY_INSERT dbo.Instructors OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students WHERE Student_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Students ON;
    INSERT INTO dbo.Students (Student_Id, Student_Name, Student_BirthDate, student_code, isdeleted, login_id, Branch_Id, Intake_Id, Track_Id) VALUES
    (1, 'Mohamed Hassan', '2000-05-15', 'STD-001', 0, 3, 1, 1, 1);
    SET IDENTITY_INSERT dbo.Students OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE Course_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Courses ON;
    INSERT INTO dbo.Courses (Course_Id, Course_Name, Course_eDiscription, Max_Degree, Min_Degree, Instructor_Id, Track_Id) VALUES
    (1, 'C# Programming', 'Introduction to C# and .NET', 100, 50, 1, 1);
    SET IDENTITY_INSERT dbo.Courses OFF;
END
GO

-- 3 أسئلة تجريبية: اختيار من متعدد + صح/خطأ + نصي
IF NOT EXISTS (SELECT 1 FROM dbo.Questions WHERE Question_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Questions ON;
    INSERT INTO dbo.Questions (Question_Id, Question_Body, Question_Type, Course_Id, [type]) VALUES
    (1, 'What is the output of Console.WriteLine(2 + 3 * 4)?', 'MCQ', 1, 1),
    (2, 'C# is an object-oriented programming language.', 'TrueFalse', 1, 2),
    (3, 'What keyword is used to define a class in C#?', 'Text', 1, 3);
    SET IDENTITY_INSERT dbo.Questions OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MC_Question WHERE Question_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.MC_Question ON;
    INSERT INTO dbo.MC_Question (id, Question_Id, MCQ_Option, MCQ_Istrue) VALUES
    (1, 1, '14', 1),
    (2, 1, '20', 0),
    (3, 1, '24', 0);
    SET IDENTITY_INSERT dbo.MC_Question OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TrueAndFalse_Question WHERE Question_Id = 2)
BEGIN
    SET IDENTITY_INSERT dbo.TrueAndFalse_Question ON;
    INSERT INTO dbo.TrueAndFalse_Question (id, Question_Id, TAndF_Correct_Answer) VALUES (1, 2, 1);
    SET IDENTITY_INSERT dbo.TrueAndFalse_Question OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Text_Question WHERE Question_Id = 3)
BEGIN
    SET IDENTITY_INSERT dbo.Text_Question ON;
    INSERT INTO dbo.Text_Question (id, Question_Id, Text_Correct_Answer) VALUES (1, 3, 'class');
    SET IDENTITY_INSERT dbo.Text_Question OFF;
END
GO

-- امتحان تجريبي: مجموع درجاته 20 (5 + 5 + 10)، مدته 90 دقيقة
IF NOT EXISTS (SELECT 1 FROM dbo.Exams WHERE Exam_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Exams ON;
    INSERT INTO dbo.Exams (Exam_Id, Exam_Name, Course_Id, MCQ_Degree, T_F_Degree, Text_Degree, DurationMinutes) VALUES
    (1, 'C# Final Exam', 1, 5, 5, 10, 90);
    SET IDENTITY_INSERT dbo.Exams OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Exam_Question WHERE Exam_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Exam_Question ON;
    INSERT INTO dbo.Exam_Question (Exam_Question_Id, Exam_Id, Question_Id) VALUES
    (1, 1, 1),
    (2, 1, 2),
    (3, 1, 3);
    SET IDENTITY_INSERT dbo.Exam_Question OFF;
END
GO

-- تسجيل الطالب التجريبي في الكورس حتى يظهر له الامتحان
IF NOT EXISTS (SELECT 1 FROM dbo.Students_Course WHERE Course_Id = 1 AND Student_Id = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Students_Course ON;
    INSERT INTO dbo.Students_Course (Studend_Course_Id, Course_Id, Student_Id) VALUES (1, 1, 1);
    SET IDENTITY_INSERT dbo.Students_Course OFF;
END
GO

-- ============================================================
-- 7) تحقق نهائي: عدد الصفوف في كل جدول (يجب أن يظهر 20 جدولًا)
-- ============================================================
SELECT 'Branches' AS [Table], COUNT(*) AS [Rows] FROM dbo.Branches
UNION ALL SELECT 'Courses', COUNT(*) FROM dbo.Courses
UNION ALL SELECT 'Exams', COUNT(*) FROM dbo.Exams
UNION ALL SELECT 'Exam_Question', COUNT(*) FROM dbo.Exam_Question
UNION ALL SELECT 'Instructors', COUNT(*) FROM dbo.Instructors
UNION ALL SELECT 'Intakes', COUNT(*) FROM dbo.Intakes
UNION ALL SELECT 'Login_User', COUNT(*) FROM dbo.Login_User
UNION ALL SELECT 'Managers', COUNT(*) FROM dbo.Managers
UNION ALL SELECT 'MC_Question', COUNT(*) FROM dbo.MC_Question
UNION ALL SELECT 'MCQ_Answer', COUNT(*) FROM dbo.MCQ_Answer
UNION ALL SELECT 'Questions', COUNT(*) FROM dbo.Questions
UNION ALL SELECT 'Students', COUNT(*) FROM dbo.Students
UNION ALL SELECT 'Student_Answer', COUNT(*) FROM dbo.Student_Answer
UNION ALL SELECT 'Student_Degree', COUNT(*) FROM dbo.Student_Degree
UNION ALL SELECT 'Students_Course', COUNT(*) FROM dbo.Students_Course
UNION ALL SELECT 'Text_Answer', COUNT(*) FROM dbo.Text_Answer
UNION ALL SELECT 'Text_Question', COUNT(*) FROM dbo.Text_Question
UNION ALL SELECT 'Tracks', COUNT(*) FROM dbo.Tracks
UNION ALL SELECT 'TrueAndFalse_Answer', COUNT(*) FROM dbo.TrueAndFalse_Answer
UNION ALL SELECT 'TrueAndFalse_Question', COUNT(*) FROM dbo.TrueAndFalse_Question
ORDER BY [Table];
GO

-- الفهارس الفريدة وعمود المدة (يجب أن تظهر 3 فهارس وعمود واحد)
SELECT name AS IndexName FROM sys.indexes
WHERE name LIKE 'UX[_]%' AND object_id IN (OBJECT_ID('dbo.Login_User'), OBJECT_ID('dbo.Student_Degree'), OBJECT_ID('dbo.Exam_Question'));
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Exams' AND COLUMN_NAME = 'DurationMinutes';
GO
