using DataBinding.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DataBinding
{

    public partial class MainWindow : Window
    {
        //public List<Person> People { get; set; }
        public List<Person> People = new List<Person>
        {
            new Person{Name = "Denis", Age = 30},
            new Person{Name = "Stas", Age = 18},
            new Person{Name = "Grisha", Age = 19},
            new Person{Name = "Tim", Age = 20},
        };
        public MainWindow()
        {
            
            InitializeComponent();
            ListBoxNames.ItemsSource = People;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = ListBoxNames.SelectedItems;
            foreach (var item in selectedItems)
            {
                var person = (Person)item;  
                MessageBox.Show(person.Name);
            }
        }
    }
}