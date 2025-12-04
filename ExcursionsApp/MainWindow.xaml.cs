// MainWindow.xaml.cs
using ExcursionsApp.Helpers;
using ExcursionsApp.Models;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ExcursionsApp
{
    public partial class MainWindow : Window
    {
        public User CurrentUser { get; set; }
        private Excursion SelectedExcursion => ExcursionsList.SelectedItem as Excursion;

        public MainWindow(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            UserLabel.Text = $"{user.FullName} ({user.Role})";
            LoadExcursions();
            UpdateRoleVisibility();
        }

        private void UpdateRoleVisibility()
        {
            bool isAdmin = CurrentUser.Role == "admin";
            BtnAdd.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnEdit.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnDelete.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            BtnPhoto.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadExcursions()
        {
            try
            {
                ExcursionsList.ItemsSource = DatabaseHelper.GetExcursions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки экскурсий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddExcursion_Click(object sender, RoutedEventArgs e)
        {
            var win = new ExcursionEditWindow();
            if (win.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.AddExcursion(win.Excursion);
                    LoadExcursions();
                    MessageBox.Show("Экскурсия добавлена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void EditExcursion_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedExcursion == null)
            {
                MessageBox.Show("Выберите экскурсию для редактирования!");
                return;
            }

            var win = new ExcursionEditWindow(SelectedExcursion);
            if (win.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.UpdateExcursion(win.Excursion);
                    LoadExcursions();
                    MessageBox.Show("Экскурсия обновлена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void DeleteExcursion_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedExcursion == null)
            {
                MessageBox.Show("Выберите экскурсию для удаления!");
                return;
            }

            if (MessageBox.Show($"Удалить экскурсию \"{SelectedExcursion.Title}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteExcursion(SelectedExcursion.Id);
                    LoadExcursions();
                    MessageBox.Show("Экскурсия удалена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedExcursion == null)
            {
                MessageBox.Show("Выберите экскурсию для бронирования!");
                return;
            }

            try
            {
                DatabaseHelper.BookExcursion(CurrentUser.Id, SelectedExcursion.Id);
                MessageBox.Show($"Забронировано: {SelectedExcursion.Title}\nЦена: {SelectedExcursion.Price}₽",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка бронирования: {ex.Message}");
            }
        }

        private void OpenMap_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var excursions = DatabaseHelper.GetExcursions();
                new MapWindow(excursions).Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия карты: {ex.Message}");
            }
        }

        private void OpenProfile_Click(object sender, RoutedEventArgs e)
        {
            new ProfileWindow(CurrentUser).ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new LoginWindow().Show();
                Close();
            }
        }

        private void AddPhoto_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedExcursion == null)
            {
                MessageBox.Show("Выберите экскурсию для добавления фото!");
                return;
            }

            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Выберите фото экскурсии"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // Путь к папке bin/Debug
                    string appDir = AppDomain.CurrentDomain.BaseDirectory;
                    string photosDir = Path.Combine(appDir, "photos");

                    // Создаём папку photos, если нет
                    if (!Directory.Exists(photosDir))
                        Directory.CreateDirectory(photosDir);

                    // Уникальное имя файла
                    string fileName = Path.GetFileName(dlg.FileName);
                    string destFileName = fileName;
                    string destPath = Path.Combine(photosDir, destFileName);
                    int counter = 1;

                    while (File.Exists(destPath))
                    {
                        string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                        string ext = Path.GetExtension(fileName);
                        destFileName = $"{nameWithoutExt}_{counter}{ext}";
                        destPath = Path.Combine(photosDir, destFileName);
                        counter++;
                    }

                    // Копируем
                    File.Copy(dlg.FileName, destPath, true);

                    // Сохраняем относительный путь
                    SelectedExcursion.PhotoPath = $"photos/{destFileName}";

                    // Обновляем БД
                    DatabaseHelper.UpdateExcursion(SelectedExcursion);
                    LoadExcursions();

                    MessageBox.Show($"Фото добавлено!\nСохранено как: {destFileName}",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExcursionsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = SelectedExcursion != null;
            BtnEdit.IsEnabled = hasSelection;
            BtnDelete.IsEnabled = hasSelection;
            BtnPhoto.IsEnabled = hasSelection;
        }
    }
}