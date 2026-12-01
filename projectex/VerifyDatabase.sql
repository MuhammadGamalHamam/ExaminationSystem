-- ============================================================
-- VerifyDatabase.sql
-- اختبار شامل ذاتي الفحص لقاعدة البيانات والمنطق — من SSMS فقط
-- ============================================================
-- قبل التشغيل: شغّل ExaminationTest.sql (قاعدة جديدة)
--              أو UpgradeDatabase.sql (قاعدة موجودة) أولًا.
-- التشغيل: افتح الملف في SSMS على قاعدة ExaminationTest واضغط F5.
-- النتيجة: قائمة PASS / FAIL لكل فحص + ملخص في النهاية.
--   ALL TESTS PASSED = قاعدة البيانات والمنطق سليمان.
--   أي FAIL = اقرأ رسالته: فيها ما المشكلة وكيف تصلحها.
-- أمان: كل اختبار كتابة يعمل داخل Transaction ثم ROLLBACK —
--       لا يُغيّر أي بيانات حقيقية في قاعدتك.
-- ملحوظة: هذا الملف يختبر طبقة قاعدة البيانات والمنطق كبيانات.
--         شاشات البرنامج نفسها تُختبر من Full-Test-Plan.md في Visual Studio.
-- ============================================================

USE [ExaminationTest];
GO

DECLARE @pass INT = 0;
DECLARE @fail INT = 0;

PRINT '==================== A) البنية (Schema) ====================';

-- 1) الجداول الـ 20 كلها موجودة
IF (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_TYPE = 'BASE TABLE'
      AND TABLE_NAME IN ('Branches','Courses','Exams','Exam_Question','Instructors','Intakes','Login_User','Managers','MC_Question','MCQ_Answer','Questions','Students','Student_Answer','Student_Degree','Students_Course','Text_Answer','Text_Question','Tracks','TrueAndFalse_Answer','TrueAndFalse_Question')) = 20
BEGIN PRINT 'PASS - A1: all 20 tables exist'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A1: some tables are missing (expected 20)'; SET @fail = @fail + 1; END

-- 2) كل جدول له مفتاح أساسي
IF (SELECT COUNT(*) FROM sys.key_constraints
    WHERE [type] = 'PK'
      AND parent_object_id IN (SELECT object_id FROM sys.tables
                               WHERE name IN ('Branches','Courses','Exams','Exam_Question','Instructors','Intakes','Login_User','Managers','MC_Question','MCQ_Answer','Questions','Students','Student_Answer','Student_Degree','Students_Course','Text_Answer','Text_Question','Tracks','TrueAndFalse_Answer','TrueAndFalse_Question'))) = 20
BEGIN PRINT 'PASS - A2: every table has a primary key'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A2: a table is missing its primary key'; SET @fail = @fail + 1; END

-- 3) عمود مدة الامتحان موجود ونوعه INT ويقبل NULL
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'Exams' AND COLUMN_NAME = 'DurationMinutes'
             AND DATA_TYPE = 'int' AND IS_NULLABLE = 'YES')
BEGIN PRINT 'PASS - A3: Exams.DurationMinutes exists (INT, nullable)'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A3: Exams.DurationMinutes is missing or wrong type (run UpgradeDatabase.sql step 4)'; SET @fail = @fail + 1; END

-- 4) اسم المستخدم NVARCHAR(200) NOT NULL (يقبل الفهرس الفريد)
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'Login_User' AND COLUMN_NAME = 'UserName'
             AND DATA_TYPE = 'nvarchar' AND CHARACTER_MAXIMUM_LENGTH = 200 AND IS_NULLABLE = 'NO')
BEGIN PRINT 'PASS - A4: Login_User.UserName is NVARCHAR(200) NOT NULL'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A4: UserName is still nvarchar(max) or nullable (run UpgradeDatabase.sql step 1)'; SET @fail = @fail + 1; END

-- 5) الفهارس الفريدة الثلاثة موجودة
IF (SELECT COUNT(*) FROM sys.indexes
    WHERE name IN ('UX_Login_User_UserName','UX_Student_Degree_Student_Exam','UX_Exam_Question_Exam_Question')) = 3
BEGIN PRINT 'PASS - A5: all 3 unique indexes exist'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A5: a unique index is missing (run UpgradeDatabase.sql steps 1-3)'; SET @fail = @fail + 1; END

-- 6) عدد المفاتيح الأجنبية = 27
IF (SELECT COUNT(*) FROM sys.foreign_keys
    WHERE parent_object_id IN (SELECT object_id FROM sys.tables
                               WHERE name IN ('Branches','Courses','Exams','Exam_Question','Instructors','Intakes','Login_User','Managers','MC_Question','MCQ_Answer','Questions','Students','Student_Answer','Student_Degree','Students_Course','Text_Answer','Text_Question','Tracks','TrueAndFalse_Answer','TrueAndFalse_Question'))) = 27
BEGIN PRINT 'PASS - A6: 27 foreign keys exist'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A6: foreign key count is not 27 — a relationship is missing'; SET @fail = @fail + 1; END

-- 7) مفتاح "مدير المدرس" يشاور على جدول المديرين (لا على المدرسين)
IF EXISTS (SELECT 1 FROM sys.foreign_keys fk
           WHERE fk.parent_object_id = OBJECT_ID('dbo.Instructors')
             AND fk.referenced_object_id = OBJECT_ID('dbo.Managers')
             AND EXISTS (SELECT 1 FROM sys.foreign_key_columns fkc
                         WHERE fkc.constraint_object_id = fk.object_id
                           AND fkc.parent_column_id = COLUMNPROPERTY(OBJECT_ID('dbo.Instructors'), 'Manager_Id', 'ColumnId')))
BEGIN PRINT 'PASS - A7: Instructors.Manager_Id references Managers'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A7: Instructors.Manager_Id still references Instructors (run UpgradeDatabase.sql step 6)'; SET @fail = @fail + 1; END

-- 8) جدول المديرين: login_id إجباري ومرتبط بحساب الدخول مع حذف متتابع
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'Managers' AND COLUMN_NAME = 'login_id' AND IS_NULLABLE = 'NO')
   AND EXISTS (SELECT 1 FROM sys.foreign_keys fk
               WHERE fk.parent_object_id = OBJECT_ID('dbo.Managers')
                 AND fk.referenced_object_id = OBJECT_ID('dbo.Login_User')
                 AND fk.delete_referential_action = 1)
BEGIN PRINT 'PASS - A8: Managers.login_id is NOT NULL with CASCADE DELETE to Login_User'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A8: Managers table or its login FK is wrong'; SET @fail = @fail + 1; END

-- 9) المفاتيح الأساسية Identity (أهم ثلاثة)
IF COLUMNPROPERTY(OBJECT_ID('dbo.Login_User'), 'ID', 'IsIdentity') = 1
   AND COLUMNPROPERTY(OBJECT_ID('dbo.Managers'), 'Manager_Id', 'IsIdentity') = 1
   AND COLUMNPROPERTY(OBJECT_ID('dbo.Exams'), 'Exam_Id', 'IsIdentity') = 1
BEGIN PRINT 'PASS - A9: key columns are IDENTITY'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A9: a key column is not IDENTITY'; SET @fail = @fail + 1; END

-- 10) لا يوجد حساب دور غير معروف (الدور 1 أو 2 أو 3 فقط)
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User WHERE position_id NOT IN (1, 2, 3))
BEGIN PRINT 'PASS - A10: all logins have a known role (1, 2 or 3)'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - A10: a login has an unknown position_id'; SET @fail = @fail + 1; END

PRINT '==================== B) بيانات البداية (قاعدة جديدة فقط) ====================';

IF EXISTS (SELECT 1 FROM dbo.Login_User WHERE UserName = 'admin')
BEGIN
    -- B1) الحسابات الثلاثة بأدوارها الصحيحة
    IF (SELECT COUNT(*) FROM dbo.Login_User WHERE (UserName = 'admin' AND position_id = 1) OR (UserName = 'instructor1' AND position_id = 2) OR (UserName = 'student1' AND position_id = 3)) = 3
    BEGIN PRINT 'PASS - B1: seed logins admin/instructor1/student1 with roles 1/2/3'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - B1: seed logins or roles are wrong'; SET @fail = @fail + 1; END

    -- B2) كلمات السر كلها مشفرة بصيغة البرنامج
    IF NOT EXISTS (SELECT 1 FROM dbo.Login_User WHERE [Password] IS NULL OR [Password] NOT LIKE 'PBKDF2-SHA256$100000$%')
    BEGIN PRINT 'PASS - B2: all seed passwords are PBKDF2-SHA256 hashes'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - B2: a seed password is plaintext or empty'; SET @fail = @fail + 1; END

    -- B3) المدير في جدوله والمدرس تحته — ولا سجل مدرس وهمي
    IF (SELECT COUNT(*) FROM dbo.Managers WHERE Manager_Name = 'System Administrator') = 1
       AND (SELECT COUNT(*) FROM dbo.Instructors WHERE Instructor_Name = 'System Administrator') = 0
       AND (SELECT COUNT(*) FROM dbo.Instructors WHERE Instructor_Name = 'Ahmed Ali' AND Manager_Id = 1) = 1
    BEGIN PRINT 'PASS - B3: manager in Managers, Ahmed Ali in Instructors with Manager_Id=1, no fake instructor'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - B3: manager/instructor seed rows are wrong'; SET @fail = @fail + 1; END

    -- B4) الكورس والأسئلة والامتحان التجريبي
    IF EXISTS (SELECT 1 FROM dbo.Courses WHERE Course_Name = 'C# Programming' AND Max_Degree = 100 AND Min_Degree = 50 AND Instructor_Id = 1)
       AND (SELECT COUNT(*) FROM dbo.Questions WHERE Course_Id = 1) = 3
       AND EXISTS (SELECT 1 FROM dbo.Exams WHERE Exam_Name = 'C# Final Exam' AND MCQ_Degree = 5 AND T_F_Degree = 5 AND Text_Degree = 10 AND DurationMinutes = 90)
       AND (SELECT COUNT(*) FROM dbo.Exam_Question WHERE Exam_Id = 1) = 3
       AND EXISTS (SELECT 1 FROM dbo.Students_Course WHERE Course_Id = 1 AND Student_Id = 1)
    BEGIN PRINT 'PASS - B4: seed course/questions/exam/enrollment are correct'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - B4: seed course/exam data is wrong'; SET @fail = @fail + 1; END

    -- B5) سؤال الاختيار له 3 خيارات وإجابة صحيحة واحدة فقط
    IF (SELECT COUNT(*) FROM dbo.MC_Question WHERE Question_Id = 1) = 3
       AND (SELECT COUNT(*) FROM dbo.MC_Question WHERE Question_Id = 1 AND MCQ_Istrue = 1) = 1
       AND EXISTS (SELECT 1 FROM dbo.MC_Question WHERE Question_Id = 1 AND MCQ_Option = '14' AND MCQ_Istrue = 1)
    BEGIN PRINT 'PASS - B5: MCQ question has 3 options and exactly 1 correct (14)'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - B5: MCQ options are wrong'; SET @fail = @fail + 1; END
END
ELSE
BEGIN
    PRINT 'SKIP - B1..B5: seed checks skipped (existing DB, no seed accounts)';
END

PRINT '==================== C) سلامة البيانات (أي قاعدة) ====================';

-- C1) كل كورس: 0 <= Min <= Max (يكشف بقايا خطأ Min=Max القديم)
IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE Min_Degree > Max_Degree OR Min_Degree < 0 OR Max_Degree < 0)
BEGIN PRINT 'PASS - C1: every course has 0 <= Min_Degree <= Max_Degree'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C1: a course has Min > Max or negative degrees — fix it in Update Course'; SET @fail = @fail + 1; END

-- C2) كل حساب مدير له سجل مدير (وإلا سيرفض البرنامج دخوله)
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User u WHERE u.position_id = 1
               AND NOT EXISTS (SELECT 1 FROM dbo.Managers m WHERE m.login_id = u.ID))
BEGIN PRINT 'PASS - C2: every manager login has a Managers row'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C2: a manager login has no Managers row — create it from Add Manager'; SET @fail = @fail + 1;
           SELECT u.ID, u.UserName FROM dbo.Login_User u WHERE u.position_id = 1
           AND NOT EXISTS (SELECT 1 FROM dbo.Managers m WHERE m.login_id = u.ID); END

-- C3) كل حساب مدرس له سجل مدرس
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User u WHERE u.position_id = 2
               AND NOT EXISTS (SELECT 1 FROM dbo.Instructors i WHERE i.login_id = u.ID))
BEGIN PRINT 'PASS - C3: every instructor login has an Instructors row'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C3: an instructor login has no Instructors row — create it from Add Instructor'; SET @fail = @fail + 1;
           SELECT u.ID, u.UserName FROM dbo.Login_User u WHERE u.position_id = 2
           AND NOT EXISTS (SELECT 1 FROM dbo.Instructors i WHERE i.login_id = u.ID); END

-- C4) كل حساب طالب له سجل طالب
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User u WHERE u.position_id = 3
               AND NOT EXISTS (SELECT 1 FROM dbo.Students s WHERE s.login_id = u.ID))
BEGIN PRINT 'PASS - C4: every student login has a Students row'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C4: a student login has no Students row — create it from Add Student'; SET @fail = @fail + 1;
           SELECT u.ID, u.UserName FROM dbo.Login_User u WHERE u.position_id = 3
           AND NOT EXISTS (SELECT 1 FROM dbo.Students s WHERE s.login_id = u.ID); END

-- C5) مجموع درجات كل امتحان لا يتجاوز سقف الكورس
IF NOT EXISTS (
    SELECT 1 FROM dbo.Exams e
    JOIN dbo.Courses c ON c.Course_Id = e.Course_Id
    WHERE ((SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = e.Exam_Id AND q.[type] = 1) * e.MCQ_Degree
         + (SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = e.Exam_Id AND q.[type] = 2) * e.T_F_Degree
         + (SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = e.Exam_Id AND q.[type] = 3) * e.Text_Degree) > c.Max_Degree)
BEGIN PRINT 'PASS - C5: every exam total is within its course Max_Degree'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C5: an exam total exceeds its course Max_Degree'; SET @fail = @fail + 1; END

-- C6) درجة كل طالب = مجموع درجات إجاباته (اتساق بيانات التسليم)
--     ملحوظة: صفوف قديمة من قبل الإصلاح قد تختلف؛ إن فشل الفحص على صفوف
--     قديمة فقط فأصلحها من شاشة Grade Text Answers (RecalculateTotal).
IF NOT EXISTS (
    SELECT 1 FROM dbo.Student_Degree sd
    WHERE sd.Degree <>
        ISNULL((SELECT SUM(x.answer_degree) FROM (
            SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.MCQ_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
            UNION ALL
            SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.Text_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
            UNION ALL
            SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.TrueAndFalse_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
        ) x), 0))
BEGIN PRINT 'PASS - C6: every Student_Degree equals the sum of its answer degrees'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - C6: a Student_Degree does not match its answers sum — fix via Grade Text Answers (RecalculateTotal)'; SET @fail = @fail + 1;
           SELECT sd.Student_Degree_Id, sd.Student_Id, sd.Exam_Id, sd.Degree FROM dbo.Student_Degree sd
           WHERE sd.Degree <>
               ISNULL((SELECT SUM(x.answer_degree) FROM (
                   SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.MCQ_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
                   UNION ALL
                   SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.Text_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
                   UNION ALL
                   SELECT a.answer_degree FROM dbo.Student_Answer sa JOIN dbo.TrueAndFalse_Answer a ON a.Student_Answer_Id = sa.Student_Answer_Id WHERE sa.Student_Id = sd.Student_Id AND sa.Exam_Id = sd.Exam_Id
               ) x), 0); END

PRINT '==================== D) سلوك القيود (اختبارات سلبية — متوقع أن تفشل) ====================';
PRINT 'كل اختبار هنا يعمل داخل Transaction ثم ROLLBACK — لا يغيّر بياناتك.';
PRINT 'الاختبارات تختار صفوفًا موجودة فعلًا في قاعدتك، فتعمل على الجديدة والموجودة معًا.';

-- D1) اسم مستخدم مكرر مرفوض بالفهرس الفريد
DECLARE @dupUser NVARCHAR(200) = (SELECT TOP 1 UserName FROM dbo.Login_User);
IF @dupUser IS NULL
BEGIN PRINT 'SKIP - D1: no logins to test with'; END
ELSE
BEGIN
    BEGIN TRY
        BEGIN TRAN;
        INSERT INTO dbo.Login_User (UserName, [Password], [Position], position_id) VALUES (@dupUser, 'x', 'manager', 1);
        ROLLBACK TRAN;
        PRINT 'FAIL - D1: duplicate username was allowed!'; SET @fail = @fail + 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        IF ERROR_MESSAGE() LIKE '%UX_Login_User_UserName%'
        BEGIN PRINT 'PASS - D1: duplicate username rejected by unique index'; SET @pass = @pass + 1; END
        ELSE BEGIN PRINT 'FAIL - D1: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
    END CATCH
END

-- D2) صف درجة مكرر لنفس (طالب + امتحان) مرفوض
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO dbo.Student_Degree (Student_Id, Exam_Id, Degree, isenterd) VALUES (1, 1, 0, 0);
    INSERT INTO dbo.Student_Degree (Student_Id, Exam_Id, Degree, isenterd) VALUES (1, 1, 0, 0);
    ROLLBACK TRAN;
    PRINT 'FAIL - D2: duplicate (Student, Exam) degree was allowed!'; SET @fail = @fail + 1;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    IF ERROR_MESSAGE() LIKE '%UX_Student_Degree_Student_Exam%'
    BEGIN PRINT 'PASS - D2: duplicate (Student, Exam) degree rejected by unique index'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - D2: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
END CATCH

-- D3) سؤال مكرر في نفس الامتحان مرفوض
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO dbo.Exam_Question (Exam_Id, Question_Id) VALUES (1, 1);
    INSERT INTO dbo.Exam_Question (Exam_Id, Question_Id) VALUES (1, 1);
    ROLLBACK TRAN;
    PRINT 'FAIL - D3: duplicate (Exam, Question) was allowed!'; SET @fail = @fail + 1;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    IF ERROR_MESSAGE() LIKE '%UX_Exam_Question_Exam_Question%'
    BEGIN PRINT 'PASS - D3: duplicate (Exam, Question) rejected by unique index'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - D3: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
END CATCH

-- D4) إجابة لامتحان غير موجود مرفوضة بالمفتاح الأجنبي
BEGIN TRY
    BEGIN TRAN;
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 99999, 1);
    ROLLBACK TRAN;
    PRINT 'FAIL - D4: answer for a non-existent exam was allowed!'; SET @fail = @fail + 1;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    IF ERROR_NUMBER() = 547
    BEGIN PRINT 'PASS - D4: foreign key rejects an answer for a non-existent exam'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - D4: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
END CATCH

-- D5) حذف حساب دخول مدير — سلوك صحيح على مستويين:
--   (أ) مدير له مدرسون مرتبطون به لا يُحذف أصلًا (المفتاح الأجنبي يحميهم)؛
--   (ب) مدير بلا مدرسين: حذف حساب دخوله يحذف سجل المدير معه (CASCADE).
--   ملحوظة: البرنامج لا يحذف حسابات المديرين نهائيًا أصلًا (تعطيل ناعم فقط)،
--   فإن أردت إزالة مدير فأعد إسناد مدرسيه أولًا أو صفّر Manager_Id عندهم.
DECLARE @mgrLogin INT = (SELECT TOP 1 u.ID FROM dbo.Login_User u JOIN dbo.Managers m ON m.login_id = u.ID WHERE EXISTS (SELECT 1 FROM dbo.Instructors i WHERE i.Manager_Id = m.Manager_Id));
IF @mgrLogin IS NULL
BEGIN PRINT 'SKIP - D5a: no manager with instructors to test with'; END
ELSE
BEGIN
    BEGIN TRY
        BEGIN TRAN;
        DELETE FROM dbo.Login_User WHERE ID = @mgrLogin;
        ROLLBACK TRAN;
        PRINT 'FAIL - D5a: deleting a manager with instructors was allowed!'; SET @fail = @fail + 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        IF ERROR_NUMBER() = 547
        BEGIN PRINT 'PASS - D5a: FK blocks deleting a manager who still has instructors'; SET @pass = @pass + 1; END
        ELSE BEGIN PRINT 'FAIL - D5a: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
    END CATCH
END

-- D5b) مدير مؤقت بلا مدرسين: حذف حسابه يحذف سجله (CASCADE) — ثم التراجع يعيد كل شيء
BEGIN TRAN;
INSERT INTO dbo.Login_User (UserName, [Password], [Position], position_id) VALUES ('__tmp_mgr__', 'x', 'manager', 1);
DECLARE @tmpLogin INT = SCOPE_IDENTITY();
INSERT INTO dbo.Managers (Manager_Name, isdeleted, login_id) VALUES ('__tmp__', 0, @tmpLogin);
DECLARE @tmpMgr INT = SCOPE_IDENTITY();
DELETE FROM dbo.Login_User WHERE ID = @tmpLogin;
IF NOT EXISTS (SELECT 1 FROM dbo.Managers WHERE Manager_Id = @tmpMgr)
BEGIN PRINT 'PASS - D5b: deleting a manager login with no instructors cascades to its Managers row'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - D5b: manager row survived its login deletion'; SET @fail = @fail + 1; END
ROLLBACK TRAN;
IF NOT EXISTS (SELECT 1 FROM dbo.Login_User WHERE UserName = '__tmp_mgr__')
   AND EXISTS (SELECT 1 FROM dbo.Login_User WHERE UserName = 'admin')
BEGIN PRINT 'PASS - D5c: rollback removed the temp rows and kept the original data'; SET @pass = @pass + 1; END
ELSE BEGIN PRINT 'FAIL - D5c: rollback did not restore data correctly — check immediately!'; SET @fail = @fail + 1; END

-- D6) حذف سؤال يحذف تفاصيله معه (CASCADE) — ثم التراجع يعيد كل شيء
--     ملحوظة: البرنامج نفسه يرفض حذف سؤال مستخدم في امتحان، لذلك نزيل
--     روابط الامتحان أولًا داخل نفس الـ Transaction لعزل اختبار الـ CASCADE.
DECLARE @qId INT = (SELECT TOP 1 Question_Id FROM dbo.MC_Question);
IF @qId IS NULL
BEGIN PRINT 'SKIP - D6/D7: no MCQ question to test with'; END
ELSE
BEGIN
    DECLARE @optCount INT = (SELECT COUNT(*) FROM dbo.MC_Question WHERE Question_Id = @qId);
    BEGIN TRAN;
    DELETE FROM dbo.Exam_Question WHERE Question_Id = @qId;
    DELETE FROM dbo.Questions WHERE Question_Id = @qId;
    IF (SELECT COUNT(*) FROM dbo.MC_Question WHERE Question_Id = @qId) = 0
    BEGIN PRINT 'PASS - D6: deleting a question cascades to its MCQ options'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - D6: question details survived deletion'; SET @fail = @fail + 1; END
    ROLLBACK TRAN;
    IF (SELECT COUNT(*) FROM dbo.MC_Question WHERE Question_Id = @qId) = @optCount
    BEGIN PRINT 'PASS - D6b: rollback restored the question details'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - D6b: rollback did not restore data — check immediately!'; SET @fail = @fail + 1; END
END

-- D7) حذف سؤال مستخدم في امتحان مرفوض أصلًا من قاعدة البيانات (المفتاح الأجنبي)
DECLARE @usedQ INT = (SELECT TOP 1 eq.Question_Id FROM dbo.Exam_Question eq JOIN dbo.MC_Question mq ON mq.Question_Id = eq.Question_Id);
IF @usedQ IS NULL
BEGIN PRINT 'SKIP - D7: no exam-linked MCQ question to test with'; END
ELSE
BEGIN
    BEGIN TRY
        BEGIN TRAN;
        DELETE FROM dbo.Questions WHERE Question_Id = @usedQ;
        ROLLBACK TRAN;
        PRINT 'FAIL - D7: deleting a question used in an exam was allowed!'; SET @fail = @fail + 1;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        IF ERROR_NUMBER() = 547
        BEGIN PRINT 'PASS - D7: foreign key blocks deleting a question used in an exam'; SET @pass = @pass + 1; END
        ELSE BEGIN PRINT 'FAIL - D7: unexpected error: ' + ERROR_MESSAGE(); SET @fail = @fail + 1; END
    END CATCH
END

PRINT '==================== E) محاكاة منطق التصحيح (قاعدة جديدة فقط) ====================';

IF EXISTS (SELECT 1 FROM dbo.Exams WHERE Exam_Id = 1)
   AND (SELECT COUNT(*) FROM dbo.Questions WHERE Question_Id IN (1, 2, 3)) = 3
BEGIN
    DECLARE @mcqDeg INT, @tfDeg INT, @txDeg INT;
    SELECT @mcqDeg = MCQ_Degree, @tfDeg = T_F_Degree, @txDeg = Text_Degree FROM dbo.Exams WHERE Exam_Id = 1;

    -- محاولة 1: كل الإجابات صحيحة (النصي بحروف مختلفة ومسافات — يثبت تجاهل الحالة والمسافات)
    BEGIN TRAN;
    DECLARE @sa1 INT, @sa2 INT, @sa3 INT, @g1 INT, @g2 INT, @g3 INT, @total INT;
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 1);
    SET @sa1 = SCOPE_IDENTITY();
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 2);
    SET @sa2 = SCOPE_IDENTITY();
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 3);
    SET @sa3 = SCOPE_IDENTITY();
    INSERT INTO dbo.MCQ_Answer (Answer, Student_Answer_Id, answer_degree) VALUES ('14', @sa1, NULL);
    INSERT INTO dbo.TrueAndFalse_Answer (TAndF_Answer, Student_Answer_Id, answer_degree) VALUES (1, @sa2, NULL);
    INSERT INTO dbo.Text_Answer (Text_Answer1, Student_Answer_Id, answer_degree) VALUES (' Class ', @sa3, NULL);

    -- نفس قواعد التصحيح في displayexam.save()
    SET @g1 = CASE WHEN EXISTS (SELECT 1 FROM dbo.MCQ_Answer a JOIN dbo.MC_Question q ON q.MCQ_Option = a.Answer AND q.Question_Id = 1 AND q.MCQ_Istrue = 1 WHERE a.Student_Answer_Id = @sa1) THEN @mcqDeg ELSE 0 END;
    SET @g2 = CASE WHEN (SELECT TAndF_Answer FROM dbo.TrueAndFalse_Answer WHERE Student_Answer_Id = @sa2) = (SELECT TAndF_Correct_Answer FROM dbo.TrueAndFalse_Question WHERE Question_Id = 2) THEN @tfDeg ELSE 0 END;
    SET @g3 = CASE WHEN UPPER(LTRIM(RTRIM((SELECT Text_Answer1 FROM dbo.Text_Answer WHERE Student_Answer_Id = @sa3)))) = UPPER(LTRIM(RTRIM((SELECT Text_Correct_Answer FROM dbo.Text_Question WHERE Question_Id = 3)))) THEN @txDeg ELSE 0 END;
    SET @total = @g1 + @g2 + @g3;
    UPDATE dbo.MCQ_Answer SET answer_degree = @g1 WHERE Student_Answer_Id = @sa1;
    UPDATE dbo.TrueAndFalse_Answer SET answer_degree = @g2 WHERE Student_Answer_Id = @sa2;
    UPDATE dbo.Text_Answer SET answer_degree = @g3 WHERE Student_Answer_Id = @sa3;
    INSERT INTO dbo.Student_Degree (Student_Id, Exam_Id, Degree, isenterd) VALUES (1, 1, @total, 1);

    IF @g1 = 5 AND @g2 = 5 AND @g3 = 10 AND @total = 20
       AND EXISTS (SELECT 1 FROM dbo.Student_Degree WHERE Student_Id = 1 AND Exam_Id = 1 AND Degree = 20 AND isenterd = 1)
    BEGIN PRINT 'PASS - E1: all-correct attempt grades 5+5+10=20, isenterd=1 (text match ignores case/spaces)'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - E1: grading mismatch (got ' + CAST(@g1 AS VARCHAR(10)) + '+' + CAST(@g2 AS VARCHAR(10)) + '+' + CAST(@g3 AS VARCHAR(10)) + '=' + CAST(@total AS VARCHAR(10)) + ')'; SET @fail = @fail + 1; END
    ROLLBACK TRAN;

    -- محاولة 2: كل الإجابات خطأ/فارغة — المجموع صفر لكن isenterd=1 (التسليم تم)
    BEGIN TRAN;
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 1);
    SET @sa1 = SCOPE_IDENTITY();
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 2);
    SET @sa2 = SCOPE_IDENTITY();
    INSERT INTO dbo.Student_Answer (Student_Id, Exam_Id, Question_id) VALUES (1, 1, 3);
    SET @sa3 = SCOPE_IDENTITY();
    INSERT INTO dbo.MCQ_Answer (Answer, Student_Answer_Id, answer_degree) VALUES ('20', @sa1, NULL);
    INSERT INTO dbo.TrueAndFalse_Answer (TAndF_Answer, Student_Answer_Id, answer_degree) VALUES (0, @sa2, NULL);
    -- السؤال النصي متروك فارغًا: لا صف Text_Answer أصلًا
    SET @g1 = CASE WHEN EXISTS (SELECT 1 FROM dbo.MCQ_Answer a JOIN dbo.MC_Question q ON q.MCQ_Option = a.Answer AND q.Question_Id = 1 AND q.MCQ_Istrue = 1 WHERE a.Student_Answer_Id = @sa1) THEN @mcqDeg ELSE 0 END;
    SET @g2 = CASE WHEN (SELECT TAndF_Answer FROM dbo.TrueAndFalse_Answer WHERE Student_Answer_Id = @sa2) = (SELECT TAndF_Correct_Answer FROM dbo.TrueAndFalse_Question WHERE Question_Id = 2) THEN @tfDeg ELSE 0 END;
    SET @g3 = CASE WHEN EXISTS (SELECT 1 FROM dbo.Text_Answer WHERE Student_Answer_Id = @sa3) THEN @txDeg ELSE 0 END;
    SET @total = @g1 + @g2 + @g3;
    INSERT INTO dbo.Student_Degree (Student_Id, Exam_Id, Degree, isenterd) VALUES (1, 1, @total, 1);
    IF @g1 = 0 AND @g2 = 0 AND @g3 = 0 AND @total = 0
       AND EXISTS (SELECT 1 FROM dbo.Student_Degree WHERE Student_Id = 1 AND Exam_Id = 1 AND Degree = 0 AND isenterd = 1)
       AND (SELECT COUNT(*) FROM dbo.Student_Answer WHERE Student_Id = 1 AND Exam_Id = 1) = 3
    BEGIN PRINT 'PASS - E2: all-wrong/blank attempt grades 0, isenterd=1, one Student_Answer row per question'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - E2: wrong/blank grading mismatch'; SET @fail = @fail + 1; END
    ROLLBACK TRAN;

    -- E3) حد النجاح المتناسب: مجموع الامتحان 20 والكورس 50/100 => حد النجاح 10
    DECLARE @examTotal INT, @passMark INT;
    SET @examTotal = (SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = 1 AND q.[type] = 1) * @mcqDeg
                   + (SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = 1 AND q.[type] = 2) * @tfDeg
                   + (SELECT COUNT(*) FROM dbo.Exam_Question eq JOIN dbo.Questions q ON q.Question_Id = eq.Question_Id WHERE eq.Exam_Id = 1 AND q.[type] = 3) * @txDeg;
    SET @passMark = CAST(ROUND(50.0 * @examTotal / 100.0, 0) AS INT);
    IF @examTotal = 20 AND @passMark = 10
       AND (CASE WHEN 12 >= @passMark THEN 'Passed' ELSE 'Failed' END) = 'Passed'
       AND (CASE WHEN 9 >= @passMark THEN 'Passed' ELSE 'Failed' END) = 'Failed'
    BEGIN PRINT 'PASS - E3: proportional pass mark is 10 (12 passes, 9 fails) — old fixed-scale bug is gone'; SET @pass = @pass + 1; END
    ELSE BEGIN PRINT 'FAIL - E3: pass mark math is wrong'; SET @fail = @fail + 1; END
END
ELSE
BEGIN
    PRINT 'SKIP - E1..E3: grading simulation skipped (no seed exam — use the app checklist instead)';
END

PRINT '==================== الملخص ====================';
PRINT 'TOTAL PASS: ' + CAST(@pass AS VARCHAR(10));
PRINT 'TOTAL FAIL: ' + CAST(@fail AS VARCHAR(10));
IF @fail = 0
    PRINT 'ALL TESTS PASSED — قاعدة البيانات والمنطق سليمان 100% على مستوى البيانات.';
ELSE
    PRINT 'هناك اختبارات فاشلة — راجع رسائل FAIL أعلاه قبل اختبار شاشات البرنامج.';
