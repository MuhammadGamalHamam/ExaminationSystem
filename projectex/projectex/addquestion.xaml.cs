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
    /// Interaction logic for addquestion.xaml
    /// </summary>
    public partial class addquestion : Window
    {
        List<Course> courses;
        Context context = new Context();
        int user_id;
        public addquestion(int userid)
        {
        
            user_id = userid;
            InitializeComponent();
            ShowCourses();
            showMCQ();
            showTandFQues();
            showTextQues();
        
        }

      
        private void ShowCourses()
        {
            try
            { 
            Courses_CmbBox.ItemsSource = context.Courses.Where(c => c.Instructor_Id == user_id).ToList();
            Courses_CmbBox.DisplayMemberPath = "Course_Name";
            Courses_CmbBox.SelectedValue = "Course_Id";
            Courses_CmbBox.SelectedIndex = 0;
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showMCQ(int? selectQuestionId = null)
        {
            try
            {
                // الكورس قد لا يكون مختارًا بعد: نخرج دون انهيار
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    MCQ_CmbBox.ItemsSource = null;
                    return;
                }
                var query =
                  (from s in context.Questions
                   where (s.type == 1 && s.Course_Id == selectedCourse.Course_Id)
                   select s).ToArray();
                MCQ_CmbBox.ItemsSource = query;
                MCQ_CmbBox.DisplayMemberPath = "Question_Body";
                MCQ_CmbBox.SelectedValue = "Question_Id";
                // بعد إضافة سؤال جديد نختار السؤال الجديد نفسه لا أول سؤال في القائمة
                if (selectQuestionId.HasValue)
                {
                    var added = query.FirstOrDefault(q => q.Question_Id == selectQuestionId.Value);
                    MCQ_CmbBox.SelectedItem = added;
                }
                else
                {
                    MCQ_CmbBox.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not load MCQ questions. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showTandFQues(int? selectQuestionId = null)
        {
            try
            {
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    TandFQues_CmbBox.ItemsSource = null;
                    return;
                }
                var query =
                  (from s in context.Questions
                   where (s.type == 2 && s.Course_Id == selectedCourse.Course_Id)
                   select s).ToList();
                TandFQues_CmbBox.ItemsSource = query;
                TandFQues_CmbBox.DisplayMemberPath = "Question_Body";
                TandFQues_CmbBox.SelectedValue = "Question_Id";
                if (selectQuestionId.HasValue)
                {
                    var added = query.FirstOrDefault(q => q.Question_Id == selectQuestionId.Value);
                    TandFQues_CmbBox.SelectedItem = added;
                }
                else
                {
                    TandFQues_CmbBox.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not load True/False questions. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void showTextQues(int? selectQuestionId = null)
        {
            try
            {
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    TextQues_CmbBox.ItemsSource = null;
                    return;
                }
                var query =
                  (from s in context.Questions
                   where (s.type == 3 && s.Course_Id == selectedCourse.Course_Id)
                   select s).ToList();
                TextQues_CmbBox.ItemsSource = query;
                TextQues_CmbBox.DisplayMemberPath = "Question_Body";
                TextQues_CmbBox.SelectedValue = "Question_Id";
                if (selectQuestionId.HasValue)
                {
                    var added = query.FirstOrDefault(q => q.Question_Id == selectQuestionId.Value);
                    TextQues_CmbBox.SelectedItem = added;
                }
                else
                {
                    TextQues_CmbBox.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not load text questions. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تعيد رقم السؤال الجديد حتى تختاره القائمة بعده، أو صفرًا عند الفشل
        private int AddMCQQuestion()
        {
            try
            {
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    MessageBox.Show("Please choose a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return 0;
                }
                string body = MCQBody_txtBox.Text == null ? "" : MCQBody_txtBox.Text.Trim();
                if (body != "")
                {
                    // نفس نص السؤال في نفس الكورس مكرر: نحذر ونرفض
                    bool duplicate = context.Questions.Any(q => q.Course_Id == selectedCourse.Course_Id && q.type == 1 && q.Question_Body == body);
                    if (duplicate)
                    {
                        MessageBox.Show("A question with the same text already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return 0;
                    }
                    Question question = new Question();
                    question.Course_Id = selectedCourse.Course_Id;
                    question.Question_Body = body;
                    question.Question_Type = "MCQ";
                    question.type = 1;
                    context.Questions.Add(question);
                    context.SaveChanges();
                    MessageBox.Show("The Question is added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    MCQBody_txtBox.Text = "";
                    return question.Question_Id;
                }
                else
                {
                    MessageBox.Show("Please , Enter a question!!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not add the question. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return 0;
        }

        private void AddMCQOption()
        {
            try
            {
                // يجب اختيار سؤال أولًا قبل إضافة خيار له
                var selectedQuestion = MCQ_CmbBox.SelectedItem as Question;
                if (selectedQuestion == null)
                {
                    MessageBox.Show("Please select a question first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MCQOption_txtBox.Text != "")
                {
                    string optionText = MCQOption_txtBox.Text.Trim();
                    if (optionText == "")
                    {
                        MessageBox.Show("Please , Enter an option!!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    // نفس نص الخيار لنفس السؤال مكرر: نرفضه
                    bool optionExists = context.MC_Question.Any(m => m.Question_Id == selectedQuestion.Question_Id && m.MCQ_Option == optionText);
                    if (optionExists)
                    {
                        MessageBox.Show("This option already exists for this question.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    MC_Question mc_Question = new MC_Question();
                    mc_Question.Question_Id = selectedQuestion.Question_Id;
                    mc_Question.MCQ_Option = optionText;
                    if (IsTrue_CmbBox.SelectedIndex != -1)
                    {
                        bool isCorrect = false;
                        if (IsTrue_CmbBox.SelectedIndex == 0)
                        {
                            isCorrect = true;
                        }
                        else if (IsTrue_CmbBox.SelectedIndex == 1)
                        {
                            isCorrect = false;
                        }

                        // سؤال الاختيار من متعدد له إجابة صحيحة واحدة فقط:
                        // إضافة إجابة صحيحة ثانية مرفوضة
                        if (isCorrect)
                        {
                            bool alreadyHasCorrect = context.MC_Question.Any(m => m.Question_Id == selectedQuestion.Question_Id && m.MCQ_Istrue);
                            if (alreadyHasCorrect)
                            {
                                MessageBox.Show("This question already has a correct answer. Delete the old one first if you want to change it.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                        }
                        mc_Question.MCQ_Istrue = isCorrect;

                        context.MC_Question.Add(mc_Question);
                        context.SaveChanges();
                        MessageBox.Show("The Option is added Successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                        MCQOption_txtBox.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Please , Choose if the option is True or Not!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please , Enter an option!!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

            }
            catch (Exception E)
            {
                MessageBox.Show("Could not add the option. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تعيد رقم السؤال الجديد حتى تختاره القائمة بعده، أو صفرًا عند الفشل
        private int AddTandFQuestion()
        {
            try
            {
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    MessageBox.Show("Please choose a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return 0;
                }
                string body = TandFBody_txtBox.Text == null ? "" : TandFBody_txtBox.Text.Trim();
                if (body != "")
                {
                    bool duplicate = context.Questions.Any(q => q.Course_Id == selectedCourse.Course_Id && q.type == 2 && q.Question_Body == body);
                    if (duplicate)
                    {
                        MessageBox.Show("A question with the same text already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return 0;
                    }
                    Question question = new Question();
                    question.Course_Id = selectedCourse.Course_Id;
                    question.Question_Body = body;
                    question.Question_Type = "True and False";
                    question.type = 2;
                    context.Questions.Add(question);
                    context.SaveChanges();
                    MessageBox.Show("The Question is added Successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    TandFBody_txtBox.Text = "";
                    return question.Question_Id;
                }
                else
                {
                    MessageBox.Show("please , Enter A Question!!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not add the question. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return 0;
        }

        private void addCorrectAnswer()
        {
            try
            {
                // يجب اختيار سؤال وتحديد الإجابة الصحيحة قبل الحفظ
                var selectedQuestion = TandFQues_CmbBox.SelectedItem as Question;
                if (selectedQuestion == null)
                {
                    MessageBox.Show("Please select a question first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (IsTrue2_CmbBox.SelectedIndex != 0 && IsTrue2_CmbBox.SelectedIndex != 1)
                {
                    MessageBox.Show("Please choose True or False.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                bool correctAnswer = IsTrue2_CmbBox.SelectedIndex == 0;
                // لكل سؤال صح/خطأ صف إجابة صحيحة واحد فقط: نحدّث الموجود بدل إضافة صف جديد
                var existing = context.TrueAndFalse_Question.FirstOrDefault(t => t.Question_Id == selectedQuestion.Question_Id);
                if (existing == null)
                {
                    TrueAndFalse_Question trueAndFalse_Question = new TrueAndFalse_Question();
                    trueAndFalse_Question.Question_Id = selectedQuestion.Question_Id;
                    trueAndFalse_Question.TAndF_Correct_Answer = correctAnswer;
                    context.TrueAndFalse_Question.Add(trueAndFalse_Question);
                }
                else
                {
                    existing.TAndF_Correct_Answer = correctAnswer;
                }
                context.SaveChanges();
                MessageBox.Show("The answer is added successfully.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                // لا نمسح حقل السؤال النصي هنا: كان خطأ نسخ ولصق يمحو سؤالًا نصيًا يُكتب
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not save the answer. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تعيد رقم السؤال الجديد حتى تختاره القائمة بعده، أو صفرًا عند الفشل
        private int addTextQuestion()
        {
            try
            {
                var selectedCourse = Courses_CmbBox.SelectedItem as Course;
                if (selectedCourse == null)
                {
                    MessageBox.Show("Please choose a course first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return 0;
                }
                string body = TextQues_txtBox.Text == null ? "" : TextQues_txtBox.Text.Trim();
                if (body != "")
                {
                    bool duplicate = context.Questions.Any(q => q.Course_Id == selectedCourse.Course_Id && q.type == 3 && q.Question_Body == body);
                    if (duplicate)
                    {
                        MessageBox.Show("A question with the same text already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return 0;
                    }
                    Question question = new Question();
                    question.Course_Id = selectedCourse.Course_Id;
                    question.Question_Body = body;
                    question.Question_Type = "Text";
                    question.type = 3;
                    context.Questions.Add(question);
                    context.SaveChanges();
                    MessageBox.Show("The Question is added succesfully", "Succefully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    TextQues_txtBox.Text = "";
                    return question.Question_Id;
                }
                else
                {
                    MessageBox.Show("please , Enter A Question!!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not add the question. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return 0;
        }


        private void AddTextCorrectAnswer()
        {
            try
            {
                var selectedQuestion = TextQues_CmbBox.SelectedItem as Question;
                if (selectedQuestion == null || TextQuesCorrectAnswer_txtBox.Text == "")
                {
                    MessageBox.Show("please , select a question and Enter A correct Answer!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                string correctAnswer = TextQuesCorrectAnswer_txtBox.Text.Trim();
                if (correctAnswer == "")
                {
                    MessageBox.Show("please , select a question and Enter A correct Answer!!!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // لكل سؤال نصي صف إجابة نموذجية واحد فقط: نحدّث الموجود بدل إضافة صف جديد
                var existing = context.Text_Question.FirstOrDefault(t => t.Question_Id == selectedQuestion.Question_Id);
                if (existing == null)
                {
                    Text_Question text_Question = new Text_Question();
                    text_Question.Question_Id = selectedQuestion.Question_Id;
                    text_Question.Text_Correct_Answer = correctAnswer;
                    context.Text_Question.Add(text_Question);
                }
                else
                {
                    existing.Text_Correct_Answer = correctAnswer;
                }
                context.SaveChanges();
                MessageBox.Show("The answer is added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                TextQuesCorrectAnswer_txtBox.Text = "";
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not save the answer. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Button_Click_addAnswer(object sender, RoutedEventArgs e)
        {
            AddTextCorrectAnswer();
        }

        private void btn_addOption(object sender, RoutedEventArgs e)
        {
            AddMCQOption();
            context.SaveChanges();
        }

        private void btn_addMCQ(object sender, RoutedEventArgs e)
        {
            int newQuestionId = AddMCQQuestion();
            showMCQ(newQuestionId > 0 ? (int?)newQuestionId : null);
        }

        private void btn_addTandFQ(object sender, RoutedEventArgs e)
        {
            int newQuestionId = AddTandFQuestion();
            showTandFQues(newQuestionId > 0 ? (int?)newQuestionId : null);
        }

        private void btn_addCorrectAnswer(object sender, RoutedEventArgs e)
        {
            addCorrectAnswer();
            showTandFQues();
        }

        private void btn_addTextQues(object sender, RoutedEventArgs e)
        {
            int newQuestionId = addTextQuestion();
            showTextQues(newQuestionId > 0 ? (int?)newQuestionId : null);
        }


        private void Courses_CmbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            showMCQ();
            showTandFQues();
            showTextQues();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            IsTrue_CmbBox.SelectedIndex = 0;
            IsTrue2_CmbBox.SelectedIndex = 0;
           
        }

    }
}

