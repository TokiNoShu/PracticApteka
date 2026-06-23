using PracticApteka.Data;
using PracticApteka.Models;
using PracticApteka.Services;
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
using PracticApteka.Views;
using MaterialDesignThemes.Wpf;

namespace PracticApteka
{
    public partial class MainWindow : Window
    {
        private PharmacyService _service;
        private List<Medication> _allMedications;
        private List<Receipt> _allReceipts;

        public MainWindow()
        {
            InitializeComponent();
            _service = new PharmacyService(new PharmacyContext());
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                _allMedications = _service.GetMedications();
                MedicationsGrid.ItemsSource = _allMedications;
                ManufacturersGrid.ItemsSource = _service.GetManufacturers();
                CategoriesGrid.ItemsSource = _service.GetCategories();
                PharmacistsGrid.ItemsSource = _service.GetPharmacists();
                _allReceipts = _service.GetReceipts();
                ReceiptsGrid.ItemsSource = _allReceipts;
                if (ReceiptsGrid.SelectedItem != null)
                    LoadReceiptDetails((Receipt)ReceiptsGrid.SelectedItem);
                else
                    ReceiptDetailsGrid.ItemsSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshAll_Click(object sender, RoutedEventArgs e) => LoadAllData();

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
                MedicationsGrid.ItemsSource = _allMedications;
            else
            {
                var filtered = _allMedications.Where(m => m.Name.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
                MedicationsGrid.ItemsSource = filtered;
            }
        }

        private void AddMedication_Click(object sender, RoutedEventArgs e)
        {
            var window = new MedicationEditWindow(_service, null);
            if (window.ShowDialog() == true) LoadAllData();
        }

        private void EditMedication_Click(object sender, RoutedEventArgs e)
        {
            if (MedicationsGrid.SelectedItem is Medication selected)
            {
                var window = new MedicationEditWindow(_service, selected);
                if (window.ShowDialog() == true) LoadAllData();
            }
            else MessageBox.Show("Выберите лекарство.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteMedication_Click(object sender, RoutedEventArgs e)
        {
            if (MedicationsGrid.SelectedItem is Medication selected)
            {
                if (MessageBox.Show($"Удалить {selected.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try { _service.DeleteMedication(selected.Id); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите лекарство.");
        }

        private void AddManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SimpleEditDialog("Производитель", "Название:", "Адрес:");
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _service.AddManufacturer(new Manufacturer { Name = dialog.Value1, Address = dialog.Value2 });
                    LoadAllData();
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void EditManufacturer_Click(object sender, RoutedEventArgs e)
        {
            if (ManufacturersGrid.SelectedItem is Manufacturer selected)
            {
                var dialog = new SimpleEditDialog("Редактирование", "Название:", "Адрес:", selected.Name, selected.Address);
                if (dialog.ShowDialog() == true)
                {
                    selected.Name = dialog.Value1;
                    selected.Address = dialog.Value2;
                    try { _service.UpdateManufacturer(selected); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите производителя.");
        }

        private void DeleteManufacturer_Click(object sender, RoutedEventArgs e)
        {
            if (ManufacturersGrid.SelectedItem is Manufacturer selected)
            {
                if (MessageBox.Show($"Удалить {selected.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try { _service.DeleteManufacturer(selected.Id); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите производителя.");
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SimpleEditDialog("Категория", "Название:", "Описание:");
            if (dialog.ShowDialog() == true)
            {
                try { _service.AddCategory(new Category { Name = dialog.Value1, Description = dialog.Value2 }); LoadAllData(); }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is Category selected)
            {
                var dialog = new SimpleEditDialog("Редактирование", "Название:", "Описание:", selected.Name, selected.Description);
                if (dialog.ShowDialog() == true)
                {
                    selected.Name = dialog.Value1;
                    selected.Description = dialog.Value2;
                    try { _service.UpdateCategory(selected); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите категорию.");
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is Category selected)
            {
                if (MessageBox.Show($"Удалить {selected.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try { _service.DeleteCategory(selected.Id); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите категорию.");
        }

        private void AddPharmacist_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SimpleEditDialog("Фармацевт", "ФИО:", null);
            if (dialog.ShowDialog() == true)
            {
                try { _service.AddPharmacist(new Pharmacist { FullName = dialog.Value1 }); LoadAllData(); }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void EditPharmacist_Click(object sender, RoutedEventArgs e)
        {
            if (PharmacistsGrid.SelectedItem is Pharmacist selected)
            {
                var dialog = new SimpleEditDialog("Редактирование", "ФИО:", null, selected.FullName);
                if (dialog.ShowDialog() == true)
                {
                    selected.FullName = dialog.Value1;
                    try { _service.UpdatePharmacist(selected); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите фармацевта.");
        }

        private void DeletePharmacist_Click(object sender, RoutedEventArgs e)
        {
            if (PharmacistsGrid.SelectedItem is Pharmacist selected)
            {
                if (MessageBox.Show($"Удалить {selected.FullName}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try { _service.DeletePharmacist(selected.Id); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите фармацевта.");
        }

        private void NewReceipt_Click(object sender, RoutedEventArgs e)
        {
            var window = new SaleWindow(_service);
            if (window.ShowDialog() == true) LoadAllData();
        }

        private void DeleteReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (ReceiptsGrid.SelectedItem is Receipt selected)
            {
                if (MessageBox.Show($"Удалить чек №{selected.ReceiptNumber}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try { _service.DeleteReceipt(selected.Id); LoadAllData(); }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
                }
            }
            else MessageBox.Show("Выберите чек.");
        }

        private void ReceiptsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ReceiptsGrid.SelectedItem is Receipt selected)
                LoadReceiptDetails(selected);
            else
                ReceiptDetailsGrid.ItemsSource = null;
        }

        private void LoadReceiptDetails(Receipt receipt)
        {
            try
            {
                var details = _service.GetReceiptDetails(receipt.Id);
                ReceiptDetailsGrid.ItemsSource = details;
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void Analytics_Click(object sender, RoutedEventArgs e)
        {
            var window = new AnalyticsWindow(_service);
            window.ShowDialog();
        }
    }
}