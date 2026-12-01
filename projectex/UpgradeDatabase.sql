-- ============================================================
-- UpgradeDatabase.sql
-- تغييرات قاعدة البيانات المصاحبة لإصلاحات المراجعة الكاملة
-- يُشغَّل مرة واحدة من SSMS على قاعدة ExaminationTest
-- بعد أخذ نسخة احتياطية، وقبل تشغيل النسخة المصححة من البرنامج
-- ============================================================

-- الخطوة 0: فحص التكرارات أولًا.
-- يجب أن تعيد الاستعلامات الثلاثة صفر صفوف قبل المتابعة.
-- إن أعادت صفوفًا فأصلح التكرار يدويًا (احذف أو أعد تسمية المكرر) ثم أعد التشغيل.
SELECT UserName, COUNT(*) AS DuplicateCount
FROM dbo.Login_User
GROUP BY UserName
HAVING COUNT(*) > 1;

SELECT Student_Id, Exam_Id, COUNT(*) AS DuplicateCount
FROM dbo.Student_Degree
GROUP BY Student_Id, Exam_Id
HAVING COUNT(*) > 1;

SELECT Exam_Id, Question_Id, COUNT(*) AS DuplicateCount
FROM dbo.Exam_Question
GROUP BY Exam_Id, Question_Id
HAVING COUNT(*) > 1;

-- الخطوة 1: اسم المستخدم يجب أن يكون قابلًا للفهرسة الفريدة.
-- العمود حاليًا nvarchar(max) فلا يقبل فهرسًا؛ نقصّره إلى 200 حرف.
-- تأكد أولًا أن أطول اسم مستخدم لا يتجاوز 200 حرف:
-- SELECT MAX(LEN(UserName)) FROM dbo.Login_User;
-- وإن وُجدت أسماء فارغة NULL عالجها أولًا لأن العمود سيصبح NOT NULL.
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.Login_User')
             AND name = 'UserName'
             AND max_length = -1)
BEGIN
    ALTER TABLE dbo.Login_User ALTER COLUMN UserName NVARCHAR(200) NOT NULL;
END
GO

-- فهرس فريد يمنع حسابين بنفس اسم المستخدم نهائيًا (قاعدة البيانات لا الكود فقط)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Login_User_UserName' AND object_id = OBJECT_ID('dbo.Login_User'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Login_User_UserName ON dbo.Login_User (UserName);
END
GO

-- الخطوة 2: صف درجة واحد فقط لكل (طالب + امتحان)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Student_Degree_Student_Exam' AND object_id = OBJECT_ID('dbo.Student_Degree'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Student_Degree_Student_Exam ON dbo.Student_Degree (Student_Id, Exam_Id);
END
GO

-- الخطوة 3: سؤال واحد فقط لكل (امتحان + سؤال)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Exam_Question_Exam_Question' AND object_id = OBJECT_ID('dbo.Exam_Question'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Exam_Question_Exam_Question ON dbo.Exam_Question (Exam_Id, Question_Id);
END
GO

-- الخطوة 4: عمود مدة الامتحان بالدقائق (الافتراضي 90 دقيقة)
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.Exams') AND name = 'DurationMinutes')
BEGIN
    ALTER TABLE dbo.Exams ADD DurationMinutes INT NULL;
    UPDATE dbo.Exams SET DurationMinutes = 90 WHERE DurationMinutes IS NULL;
END
GO

-- الخطوة 5: تحقق نهائي من الفهارس والعمود
SELECT name AS IndexName, type_desc AS IndexType
FROM sys.indexes
WHERE object_id IN (OBJECT_ID('dbo.Login_User'), OBJECT_ID('dbo.Student_Degree'), OBJECT_ID('dbo.Exam_Question'))
  AND name LIKE 'UX[_]%';

SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Exams' AND COLUMN_NAME = 'DurationMinutes';

-- الخطوة 6: جدول المديرين المستقل (المدير مش مدرس)
-- 6-أ: إنشاء الجدول إن لم يكن موجودًا
IF OBJECT_ID(N'dbo.Managers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Managers (
        Manager_Id   INT IDENTITY(1,1) NOT NULL,
        Manager_Name NVARCHAR(MAX) NULL,
        isdeleted    BIT NULL,
        login_id     INT NOT NULL,
        CONSTRAINT PK_Managers PRIMARY KEY CLUSTERED (Manager_Id ASC),
        CONSTRAINT FK_Managers_Login FOREIGN KEY (login_id) REFERENCES dbo.Login_User (ID) ON DELETE CASCADE
    );
END
GO

-- 6-ب: ترحيل حسابات المديرين الحالية: كل سجل مدرس مرتبط بحساب دخول
-- دوره مدير (position_id = 1) يتحول إلى سجل مدير بنفس الرقم، حتى تبقى
-- قيم Manager_Id في جدول المدرسين صحيحة بعد إعادة توجيه المفتاح الأجنبي.
-- سجلات المدرسين القديمة تبقى كما هي؛ إن كان أحدها مجرد سجل وهمي للدخول
-- ولا يدرّس أي كورس، احذفه يدويًا من شاشة Update Instructor بعد الترحيل.
SET IDENTITY_INSERT dbo.Managers ON;
INSERT INTO dbo.Managers (Manager_Id, Manager_Name, isdeleted, login_id)
SELECT i.Instructor_Id, i.Instructor_Name, i.isdeleted, i.login_id
FROM dbo.Instructors i
INNER JOIN dbo.Login_User u ON u.ID = i.login_id
WHERE u.position_id = 1
  AND NOT EXISTS (SELECT 1 FROM dbo.Managers m WHERE m.Manager_Id = i.Instructor_Id);
SET IDENTITY_INSERT dbo.Managers OFF;
GO

-- 6-ج: إعادة توجيه مفتاح "مدير المدرس" من جدول المدرسين إلى جدول المديرين.
-- أولًا نسقط القيد القديم (اسمه يختلف حسب قاعدة البيانات فنجده ديناميكيًا)،
-- ثم نصفّر أي قيمة مدير لا تقابل سجل مدير حقيقي حتى لا يفشل إنشاء القيد الجديد.
DECLARE @fkName NVARCHAR(128);
SELECT TOP 1 @fkName = fk.name
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
WHERE fk.parent_object_id = OBJECT_ID('dbo.Instructors')
  AND fkc.parent_column_id = COLUMNPROPERTY(OBJECT_ID('dbo.Instructors'), 'Manager_Id', 'ColumnId');
IF @fkName IS NOT NULL
BEGIN
    EXEC(N'ALTER TABLE dbo.Instructors DROP CONSTRAINT [' + @fkName + N']');
END
GO

UPDATE dbo.Instructors SET Manager_Id = NULL
WHERE Manager_Id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.Managers m WHERE m.Manager_Id = dbo.Instructors.Manager_Id);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Instructors_Managers_Manager_Id' AND parent_object_id = OBJECT_ID('dbo.Instructors'))
BEGIN
    ALTER TABLE dbo.Instructors ADD CONSTRAINT FK_Instructors_Managers_Manager_Id FOREIGN KEY (Manager_Id) REFERENCES dbo.Managers (Manager_Id);
END
GO

-- تحقق: عدد المديرين بعد الترحيل + القيد الجديد
SELECT COUNT(*) AS ManagersCount FROM dbo.Managers;
SELECT name AS FKName FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID('dbo.Instructors') AND name = 'FK_Instructors_Managers_Manager_Id';
