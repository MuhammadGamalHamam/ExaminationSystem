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
    /// Interaction logic for updatemanager.xaml
    /// </summary>
    public partial class updatemanager : Window
    {
        Context c = new Context();
        public updatemanager()
        {
            InitializeComponent();
        }

        private void DataGrid1_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadManagers();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load managers. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // تحميل قائمة المديرين في الجدول
        private void LoadManagers()
        {
            var managers = (from manager in c.Managers.ToList()
                            select new
                            {
                                manager.Manager_Id,
                                manager.Manager_Name,
                                manager.login_id,
                                manager.isdeleted
                            });
            DataGrid1.ItemsSource = managers;
        }

        private void DataGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (DataGrid1.SelectedItem != null)
                {
                    object Item = DataGrid1.SelectedItem;
                    Manager_Name.Text = (DataGrid1.SelectedCells[1].Column.GetCellContent(Item) as TextBlock).Text;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load the selected manager. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    Manager z = c.Managers.ToList().FirstOrDefault(c => c.Manager_Id == (Convert.ToInt32(Text)));
                    if (z == null)
                    {
                        MessageBox.Show("This manager no longer exists.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    // الاسم يجب ألا يكون فارغًا أو مسافات فقط
                    string managerName = Manager_Name.Text == null ? "" : Manager_Name.Text.Trim();
                    if (managerName == "")
                    {
                        MessageBox.Show("Please enter the manager name.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    z.Manager_Name = managerName;
                    c.SaveChanges();
                    MessageBox.Show("manager updated successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadManagers();
                }
                else
                {
                    MessageBox.Show("Please select a manager first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception)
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
                    Manager z = c.Managers.ToList().FirstOrDefault(c => c.Manager_Id == (Convert.ToInt32(Text)));
                    if (z == null)
                    {
                        MessageBox.Show("This manager no longer exists.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    // تأكيد التعطيل قبل أي تغيير؛ التعطيل الناعم لا يكسر ارتباط المدرسين بمديرهم
                    if (!ConfirmDelete.Ask("Are you sure you want to deactivate this manager?"))
                    {
                        return;
                    }
                    z.isdeleted = true;
                    c.SaveChanges();
                    MessageBox.Show("manager soft Deleted successfully", "successfully completed", MessageBoxButton.OK, MessageBoxImage.Information);
                    Manager_Name.Text = "";
                    LoadManagers();
                }
                else
                {
                    MessageBox.Show("Please select a manager first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
