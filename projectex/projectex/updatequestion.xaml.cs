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
    /// Interaction logic for updatequestion.xaml
    /// </summary>
    public partial class updatequestion : Window
    {
        Context c = new Context();
        int userid;
        public updatequestion(int user_id)
        {
            InitializeComponent();
        
            userid = user_id;
        
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cmb1.ItemsSource = c.Courses.Where(c => c.Instructor_Id == userid).ToList();
                cmb1.DisplayMemberPath = "Course_Name";
                cmb1.SelectedValue = "Course_Id";
                cmb1.SelectedIndex = 0;
                loadedQuestion();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load courses. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void loadedQuestion()
        {
            // الكورس قد لا يكون مختارًا بعد (مدرس بلا كورسات): نخرج دون انهيار
            var course = cmb1.SelectedValue as Course;
            if (course == null)
            {
                DataGrid1.ItemsSource = null;
                return;
            }
            int courseid = course.Course_Id;
            var question1 = (from Question in c.Questions
                             where Question.Course_Id==courseid
                             select new
                             {
                                 Question.Question_Id,
                                 Question.Question_Body,
                                 Question.Question_Type,
                                 Question.Course_Id,

                             }).ToList();
            DataGrid1.ItemsSource = question1;
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataGrid1.SelectedItem != null)
            {
                object Item = DataGrid1.SelectedItem;
                Question_Body.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;
                // نحمّل خيارات السؤال المختار في قائمة الخيارات
                int questionId = Convert.ToInt32((DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text);
                var selectedQuestion = c.Questions.FirstOrDefault(q => q.Question_Id == questionId);
                if (selectedQuestion != null)
                {
                    LoadOptions(questionId, selectedQuestion.type);
                }




            }
        }

        // تعرض خيارات سؤال الاختيار من متعدد في القائمة؛ وغيره لا خيارات له
        private void LoadOptions(int questionId, int questionType)
        {
            if (questionType == 1)
            {
                var options = c.MC_Question.Where(m => m.Question_Id == questionId).ToList();
                Options_CmbBox.ItemsSource = options;
                Options_CmbBox.DisplayMemberPath = "MCQ_Option";
                Options_CmbBox.SelectedIndex = options.Count > 0 ? 0 : -1;
                SetCorrectOption_btn.IsEnabled = true;
                DeleteOption_btn.IsEnabled = true;
            }
            else
            {
                Options_CmbBox.ItemsSource = null;
                SetCorrectOption_btn.IsEnabled = false;
                DeleteOption_btn.IsEnabled = false;
            }
        }

        // يجعل الخيار المختار هو الإجابة الصحيحة الوحيدة للسؤال
        private void SetCorrectOption_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedOption = Options_CmbBox.SelectedItem as MC_Question;
                if (selectedOption == null)
                {
                    MessageBox.Show("Please select an option first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // إجابة سؤال مستخدم في امتحان لا تُغيَّر حتى لا يتغير تصحيح سابق
                bool used = c.Exam_Question.Any(eq => eq.Question_Id == selectedOption.Question_Id)
                    || c.Student_Answer.Any(sa => sa.Question_id == selectedOption.Question_Id);
                if (used)
                {
                    MessageBox.Show("This question is used in one or more exams and its correct answer cannot be changed.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var options = c.MC_Question.Where(m => m.Question_Id == selectedOption.Question_Id).ToList();
                foreach (var option in options)
                {
                    option.MCQ_Istrue = false;
                }
                var chosen = c.MC_Question.FirstOrDefault(m => m.id == selectedOption.id);
                if (chosen != null)
                {
                    chosen.MCQ_Istrue = true;
                }
                c.SaveChanges();
                MessageBox.Show("Correct answer updated.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadOptions(selectedOption.Question_Id, 1);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not update the correct answer. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // يحذف الخيار المختار مع حماية السؤال من البقاء بلا خيارات أو بلا إجابة صحيحة
        private void DeleteOption_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedOption = Options_CmbBox.SelectedItem as MC_Question;
                if (selectedOption == null)
                {
                    MessageBox.Show("Please select an option first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                bool used = c.Exam_Question.Any(eq => eq.Question_Id == selectedOption.Question_Id)
                    || c.Student_Answer.Any(sa => sa.Question_id == selectedOption.Question_Id);
                if (used)
                {
                    MessageBox.Show("This question is used in one or more exams and its options cannot be deleted.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var options = c.MC_Question.Where(m => m.Question_Id == selectedOption.Question_Id).ToList();
                if (options.Count <= 1)
                {
                    MessageBox.Show("Cannot delete the last option of a question.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (selectedOption.MCQ_Istrue && options.Count(o => o.MCQ_Istrue) <= 1)
                {
                    MessageBox.Show("Cannot delete the only correct answer. Set another option as correct first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!ConfirmDelete.Ask("Are you sure you want to delete this option?"))
                {
                    return;
                }
                var toDelete = c.MC_Question.FirstOrDefault(m => m.id == selectedOption.id);
                if (toDelete != null)
                {
                    c.MC_Question.Remove(toDelete);
                    c.SaveChanges();
                    MessageBox.Show("Option deleted.", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadOptions(selectedOption.Question_Id, 1);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not delete the option. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            if (Item != null)
            {
                var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                Question z = c.Questions.ToList().FirstOrDefault(c => c.Question_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // سؤال مستخدم في امتحان أو له إجابات مسجلة لا يُحذف حتى لا نكسر سجلات سابقة
                bool usedInExam = c.Exam_Question.Any(eq => eq.Question_Id == z.Question_Id);
                bool hasAnswers = c.Student_Answer.Any(sa => sa.Question_id == z.Question_Id);
                if (usedInExam || hasAnswers)
                {
                    MessageBox.Show("This question is used in one or more exams and cannot be deleted.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // تأكيد الحذف قبل أي حذف فعلي
                if (!ConfirmDelete.Ask("Are you sure you want to delete this question?"))
                {
                    return;
                }
                c.Questions.Remove(z);
                c.SaveChanges();
                    MessageBox.Show("Question Deleted successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    Question_Body.Text = "";
                    loadedQuestion();
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            if (Item != null)
            {
                var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                Question z = c.Questions.ToList().FirstOrDefault(c => c.Question_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // سؤال مستخدم في امتحان أو له إجابات مسجلة لا يُعدَّل نصه:
                // تعديله يغيّر امتحانات سابقة بأثر رجعي وإجابته تخص النص القديم
                bool used = c.Exam_Question.Any(eq => eq.Question_Id == z.Question_Id)
                    || c.Student_Answer.Any(sa => sa.Question_id == z.Question_Id);
                if (used)
                {
                    MessageBox.Show("This question is used in one or more exams and cannot be edited. Create a new question instead.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                string newBody = Question_Body.Text == null ? "" : Question_Body.Text.Trim();
                if (newBody == "")
                {
                    MessageBox.Show("Please enter the question text.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // نفس نص السؤال في نفس الكورس مكرر: نرفضه
                bool duplicate = c.Questions.Any(q => q.Question_Id != z.Question_Id && q.Course_Id == z.Course_Id && q.type == z.type && q.Question_Body == newBody);
                if (duplicate)
                {
                    MessageBox.Show("A question with the same text already exists in this course.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                z.Question_Body = newBody;


                c.SaveChanges();
                    MessageBox.Show("Question updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);

                    loadedQuestion();
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void cmb1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            loadedQuestion();
        }
    }
}
