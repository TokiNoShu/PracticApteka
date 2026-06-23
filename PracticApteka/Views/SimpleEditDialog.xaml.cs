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
    public partial class SimpleEditDialog : Window
    {
        public string Value1 => TextBox1.Text;
        public string Value2 => TextBox2.Text;

        public SimpleEditDialog(string title, string label1, string label2, string val1 = "", string val2 = "")
        {
            InitializeComponent();
            Title = title;
            Label1.Content = label1;
            TextBox1.Text = val1;
            if (!string.IsNullOrEmpty(label2))
            {
                Label2.Visibility = Visibility.Visible;
                TextBox2.Visibility = Visibility.Visible;
                Label2.Content = label2;
                TextBox2.Text = val2;
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text))
            { MessageBox.Show("Заполните поле."); return; }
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
