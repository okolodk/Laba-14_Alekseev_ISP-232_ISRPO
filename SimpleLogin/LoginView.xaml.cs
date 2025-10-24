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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleLogin
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void OnLoginBthClicked(object sender, RoutedEventArgs e)
        {
            if (TextName.Text == "student" && PasswordBox.Password == "pass123")
            {
                string name = TextName.Text;
                MessageBox.Show("Добро пожаловать!");
                TextName.Clear();
                PasswordBox.Clear();
                MessageBox.Show($"Добро пожаловать, {name}");

            }
            else
            {
                MessageBox.Show("Неверные данные");
            }
        }
    }
}
