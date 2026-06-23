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
    public partial class SaleWindow : Window
    {
        private PharmacyService _service;
        private List<ReceiptDetail> _details = new List<ReceiptDetail>();

        public SaleWindow(PharmacyService service)
        {
            InitializeComponent();
            _service = service;
            PharmacistCombo.ItemsSource = _service.GetPharmacists();
            DetailsGrid.ItemsSource = _details;
        }

        private void AddDetail_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new DetailDialog(_service);
            if (dialog.ShowDialog() == true)
            {
                var med = _service.GetMedications().First(m => m.Id == dialog.SelectedMedicationId);
                var detail = new ReceiptDetail
                {
                    MedicationId = med.Id,
                    Medication = med,
                    Quantity = dialog.Quantity,
                    PriceAtSale = med.Price,
                    Subtotal = med.Price * dialog.Quantity
                };
                _details.Add(detail);
                DetailsGrid.Items.Refresh();
            }
        }

        private void RemoveDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ReceiptDetail detail)
            {
                _details.Remove(detail);
                DetailsGrid.Items.Refresh();
            }
        }

        private void SaveReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReceiptNumberBox.Text))
            { MessageBox.Show("Введите номер чека."); return; }
            if (PharmacistCombo.SelectedItem == null)
            { MessageBox.Show("Выберите фармацевта."); return; }
            if (_details.Count == 0)
            { MessageBox.Show("Добавьте позиции."); return; }

            foreach (var d in _details)
            {
                var med = _service.GetMedications().First(m => m.Id == d.MedicationId);
                if (med.QuantityInStock < d.Quantity)
                {
                    MessageBox.Show($"Недостаточно {med.Name} (доступно: {med.QuantityInStock})");
                    return;
                }
            }

            var receipt = new Receipt
            {
                ReceiptNumber = ReceiptNumberBox.Text.Trim(),
                PharmacistId = (int)PharmacistCombo.SelectedValue
            };

            try
            {
                _service.CreateReceipt(receipt, _details);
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
