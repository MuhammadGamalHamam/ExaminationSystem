using System; // استيراد الأنواع الأساسية مثل الاستثناءات
using System.Collections.Generic; // استيراد القوائم العامة
using System.Linq; // استيراد الاستعلامات مثل Where و FirstOrDefault
using System.Text; // استيراد عمليات النصوص
using System.Threading.Tasks; // استيراد المهام غير المتزامنة
using System.Windows; // استيراد أساسيات واجهات WPF مثل Window و MessageBox
using System.Windows.Controls; // استيراد عناصر التحكم مثل الأزرار ومربعات النص
using System.Windows.Data; // استيراد ربط البيانات
using System.Windows.Documents; // استيراد عناصر المستندات
using System.Windows.Input; // استيراد أحداث الإدخال مثل النقر
using System.Windows.Media; // استيراد الوسائط والرسوم
using System.Windows.Media.Imaging; // استيراد التعامل مع الصور
using System.Windows.Shapes; // استيراد الأشكال الرسومية

// مساحة الاسم نفسها المستخدمة في باقي المشروع
namespace projectex
{
    /// <summary>
    /// Interaction logic for iti.xaml
    /// </summary>
    public partial class iti : Window
    {
        Context context = new Context();
        public iti()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (trackname.Text != "")
                {
                    // نحذف المسافات قبل فحص التكرار حتى لا يُقبل "C# " و "C#" كمسارين
                    string ititrackname = trackname.Text.Trim();
                    if (ititrackname == "")
                    {
                        MessageBox.Show("Please , Enter Track name First", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var tracknamequery = context.Tracks.Where(c => c.Track_Name == ititrackname).
                     FirstOrDefault();

                    var track = new Track();
                    if (tracknamequery == null)
                    {
                        track.Track_Name = ititrackname;
                        context.Tracks.Add(track);
                        context.SaveChanges();
                        MessageBox.Show("track added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                        trackname.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("this track added before", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please , Enter Track name First", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the track. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (branchname.Text != "")
                {
                    string bname = branchname.Text.Trim();
                    if (bname == "")
                    {
                        MessageBox.Show("Please , enter a branch name", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var branchnamequery = context.Branches.Where(c => c.Branch_Name == bname).
                        FirstOrDefault();
                    var branch = new Branch();
                    if (branchnamequery == null)
                    {
                        branch.Branch_Name = bname;
                        context.Branches.Add(branch);
                        context.SaveChanges();
                        MessageBox.Show("Branch added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                        branchname.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("this Branch was added before", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please , enter a branch name", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the branch. Please check the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                if (intakenumber.Text != "")
                {
                    // رقم الدفعة يجب أن يكون رقمًا صحيحًا قبل أي بحث
                    int intakenum;
                    if (!int.TryParse(intakenumber.Text, out intakenum))
                    {
                        MessageBox.Show("Please enter a valid intake number.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var intakenumquery = context.Intakes.Where(c => c.Intake_Number == intakenum).
                       FirstOrDefault();
                    var intake = new Intake();
                    if (intakenumquery == null)
                    {

                        intake.Intake_Number = intakenum;
                        context.Intakes.Add(intake);
                        context.SaveChanges();
                        MessageBox.Show("Intake added successfully", "Successfully Completed", MessageBoxButton.OK, MessageBoxImage.Information);
                        intakenumber.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("this Intake track added before", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Please , Enter an Intake Number", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not complete the operation. Please check the data and the database connection and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
