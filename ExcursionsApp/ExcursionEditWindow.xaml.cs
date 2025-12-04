// ExcursionEditWindow.xaml.cs
using ExcursionsApp.Models;
using System.Windows;

namespace ExcursionsApp
{
    public partial class ExcursionEditWindow : Window
    {
        public Excursion Excursion { get; set; }

        public ExcursionEditWindow(Excursion exc = null)
        {
            InitializeComponent();
            Excursion = exc ?? new Excursion();
            TxtTitle.Text = Excursion.Title;
            TxtDesc.Text = Excursion.Description;
            TxtPrice.Text = Excursion.Price.ToString();
            TxtHours.Text = Excursion.DurationHours.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Excursion.Title = TxtTitle.Text;
            Excursion.Description = TxtDesc.Text;
            Excursion.Price = decimal.Parse(TxtPrice.Text);
            Excursion.DurationHours = int.Parse(TxtHours.Text);
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}