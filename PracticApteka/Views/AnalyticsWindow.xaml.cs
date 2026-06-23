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
    public partial class AnalyticsWindow : Window
    {
        private PharmacyService _service;

        public AnalyticsWindow(PharmacyService service)
        {
            InitializeComponent();
            _service = service;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                TopMedGrid.ItemsSource = _service.GetTopMedications(5);
                RevenueGrid.ItemsSource = _service.GetRevenueByPharmacists();
                CategorySalesGrid.ItemsSource = _service.GetSalesByCategory();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка загрузки: {ex.Message}"); }
        }
    }
}
