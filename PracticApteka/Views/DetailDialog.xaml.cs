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
    public partial class DetailDialog : Window
    {
        public int SelectedMedicationId { get; private set; }
        public int Quantity { get; private set; }

        public DetailDialog(PharmacyService service)
        {
            InitializeComponent();
            MedicationCombo.ItemsSource = service.GetMedications();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (MedicationCombo.SelectedItem == null)
            { MessageBox.Show("Выберите лекарство."); return; }
            if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
            { MessageBox.Show("Введите количество (целое > 0)."); return; }

            SelectedMedicationId = (int)MedicationCombo.SelectedValue;
            Quantity = qty;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
