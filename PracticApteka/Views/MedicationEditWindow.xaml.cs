using PracticApteka.Models;
using PracticApteka.Services;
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

namespace PracticApteka.Views
{
    public partial class MedicationEditWindow : Window
    {
        private PharmacyService _service;
        private Medication _editing;

        public MedicationEditWindow(PharmacyService service, Medication edit = null)
        {
            InitializeComponent();
            _service = service;
            _editing = edit;

            LoadComboBoxes();

            if (_editing != null)
            {
                NameBox.Text = _editing.Name;
                ManufacturerCombo.SelectedValue = _editing.ManufacturerId;
                CategoryCombo.SelectedValue = _editing.CategoryId;
                PriceBox.Text = _editing.Price.ToString("F2");
                StockBox.Text = _editing.QuantityInStock.ToString();
                if (_editing.AnalogOfId.HasValue)
                {
                    var analogItem = AnalogCombo.Items.Cast<ComboBoxItem>()
                        .FirstOrDefault(a => (int)a.Tag == _editing.AnalogOfId.Value);
                    if (analogItem != null) AnalogCombo.SelectedItem = analogItem;
                }
                else AnalogCombo.SelectedIndex = 0;
            }
        }

        private void LoadComboBoxes()
        {
            ManufacturerCombo.ItemsSource = _service.GetManufacturers();
            CategoryCombo.ItemsSource = _service.GetCategories();

            var medications = _service.GetMedications();
            var analogItems = new List<ComboBoxItem>
            {
                new ComboBoxItem { Content = "(нет)", Tag = -1 }
            };
            foreach (var m in medications)
            {
                if (_editing != null && m.Id == _editing.Id) continue;
                analogItems.Add(new ComboBoxItem { Content = m.Name, Tag = m.Id });
            }
            AnalogCombo.ItemsSource = analogItems;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            { MessageBox.Show("Введите название."); return; }
            if (ManufacturerCombo.SelectedValue == null)
            { MessageBox.Show("Выберите производителя."); return; }
            if (CategoryCombo.SelectedValue == null)
            { MessageBox.Show("Выберите категорию."); return; }
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            { MessageBox.Show("Введите корректную цену."); return; }
            if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            { MessageBox.Show("Введите корректный остаток."); return; }

            int? analogId = null;
            if (AnalogCombo.SelectedItem is ComboBoxItem selected && (int)selected.Tag > 0)
                analogId = (int)selected.Tag;

            var med = new Medication
            {
                Name = NameBox.Text.Trim(),
                ManufacturerId = (int)ManufacturerCombo.SelectedValue,
                CategoryId = (int)CategoryCombo.SelectedValue,
                Price = price,
                QuantityInStock = stock,
                AnalogOfId = analogId
            };

            try
            {
                if (_editing == null) _service.AddMedication(med);
                else { med.Id = _editing.Id; _service.UpdateMedication(med); }
                DialogResult = true;
                Close();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
