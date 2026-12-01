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
    /// Interaction logic for updateinstructor.xaml
    /// </summary>
    public partial class updateinstructor : Window
    {
        Context c = new Context();
        public updateinstructor()
        {
            InitializeComponent();
        }

        private void DataGrid1_Loaded(object sender, RoutedEventArgs e)
        {
            try
            { 
            var instr = (from instruct in c.Instructors.ToList()
                         select new
                         {
                             instruct.Instructor_Id,
                             instruct.Instructor_Name,
                             instruct.Instructor_Salary,
                             instruct.Instructor_HireDate.Year,
                             instruct.Branch_Id,
                             instruct.login_id,
                             instruct.Manager_Id,
                             instruct.isdeleted
                         });
            DataGrid1.ItemsSource = instr;
            DataGrid1.Columns[3].Header = "HireDate";

            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            { 

            if (DataGrid1.SelectedItem != null)
            {
                var branch = c.Branches.ToList();
                object Item = DataGrid1.SelectedItem;
                Instructor_Name.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;

                Instructor_Salary.Text = (DataGrid1.SelectedCells[2].Column.GetCellContent(Item) as TextBlock).Text;
                Branch_Id.ItemsSource = branch;
                Branch_Id.DisplayMemberPath = "Branch_Name";
                Branch_Id.SelectedValue= "Branch_Id";
                int x= int.Parse((DataGrid1.SelectedCells[4].Column.GetCellContent(Item) as TextBlock).Text);

                Branch_Id.SelectedItem = c.Branches.Where(c => c.Branch_Id == x).FirstOrDefault();



            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void Save_Click_1(object sender, RoutedEventArgs e)
        {
            try
            { 
            object Item = DataGrid1.SelectedItem;
            if (Item != null)
            {
                var Text = (DataGrid1.SelectedCells[0].Column.GetCellContent(Item) as TextBlock).Text;
                Instructor z = c.Instructors.ToList().FirstOrDefault(c => c.Instructor_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // الاسم يجب ألا يكون فارغًا أو مسافات فقط
                string instructorName = Instructor_Name.Text == null ? "" : Instructor_Name.Text.Trim();
                if (instructorName == "")
                {
                    MessageBox.Show("Please enter the instructor name.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الراتب عشري في الإضافة فلازم يُقرأ عشريًا هنا أيضًا لا int.Parse
                float salary;
                if (!float.TryParse(Instructor_Salary.Text, out salary) || salary < 0)
                {
                    MessageBox.Show("Please enter a valid salary (zero or positive).", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                // الفرع يجب أن يكون مختارًا قبل الحفظ
                var branch = Branch_Id.SelectedItem as Branch;
                if (branch == null)
                {
                    MessageBox.Show("Please choose the branch.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                z.Instructor_Name = instructorName;
                z.Instructor_Salary = salary;
                z.Branch_Id = branch.Branch_Id;
                c.SaveChanges();
                    MessageBox.Show("instructor updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);

                    var instr = (from instruct in c.Instructors
                             select new
                             {
                                 instruct.Instructor_Id,
                                 instruct.Instructor_Name,
                                 instruct.Instructor_Salary,
                                 instruct.Instructor_HireDate.Year,
                                 instruct.Branch_Id,
                                 instruct.login_id,
                                 instruct.Manager_Id,
                                 instruct.isdeleted
                             });
                DataGrid1.ItemsSource = instr.ToList();
                DataGrid1.Columns[3].Header = "HireDate";
            }

            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                Instructor z = c.Instructors.ToList().FirstOrDefault(c => c.Instructor_Id == (Convert.ToInt32(Text)));
                if (z == null)
                {
                    return;
                }
                // تأكيد التعطيل قبل أي تغيير
                if (!ConfirmDelete.Ask("Are you sure you want to deactivate this instructor?"))
                {
                    return;
                }
                z.isdeleted = true;
                c.SaveChanges();
                    MessageBox.Show("instructor soft Deleted successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    Instructor_Name.Text = "";
                    Instructor_Salary.Text = "";
                    Branch_Id.SelectedIndex = -1;
                    var instr = (from instruct in c.Instructors
                             select new
                             {
                                 instruct.Instructor_Id,
                                 instruct.Instructor_Name,
                                 instruct.Instructor_Salary,
                                 instruct.Instructor_HireDate.Year,
                                 instruct.Branch_Id,
                                 instruct.login_id,
                                 instruct.Manager_Id,
                                 instruct.isdeleted
                             });
                DataGrid1.ItemsSource = instr.ToList();
                DataGrid1.Columns[3].Header = "HireDate";
            }
            }
            catch (Exception E)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
