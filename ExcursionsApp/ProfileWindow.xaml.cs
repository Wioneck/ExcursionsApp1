// ProfileWindow.xaml.cs
using ExcursionsApp.Models;
using System.Windows;

namespace ExcursionsApp
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow(User user)
        {
            InitializeComponent();
            LblName.Text = $"Имя: {user.FullName}";
            LblPhone.Text = $"Телефон: {user.Phone}";
        }

        private void ViewBookings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Список бронирований (в будущем)");
        }
    }
}