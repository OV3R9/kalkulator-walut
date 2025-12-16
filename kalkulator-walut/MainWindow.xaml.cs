using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace kalkulator_walut
{
    public partial class MainWindow : Window
    {
        private Dictionary<string, double> kursyWalut = new Dictionary<string, double>()
        {
            { "PLN", 1.00 },
            { "USD", 3.96 },
            { "EUR", 4.32 },
            { "GBP", 5.05 },
            { "CHF", 4.55 },
            { "JPY", 0.027 }
        };

        public MainWindow()
        {
            InitializeComponent();
            InicjalizacjaDanych();
        }

        private void InicjalizacjaDanych()
        {
            foreach (var waluta in kursyWalut.Keys)
            {
                FromCurrencyCombo.Items.Add(waluta);
                ToCurrencyCombo.Items.Add(waluta);
            }

            FromCurrencyCombo.SelectedIndex = 0;
            ToCurrencyCombo.SelectedIndex = 1;
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(AmountTextBox.Text, out double kwota))
            {
                string walutaPoczatkowa = FromCurrencyCombo.SelectedItem.ToString();
                string walutaDocelowa = ToCurrencyCombo.SelectedItem.ToString();

                double kursPoczatkowy = kursyWalut[walutaPoczatkowa];
                double kursDocelowy = kursyWalut[walutaDocelowa];

                double wynik = (kwota * kursPoczatkowy) / kursDocelowy;

                ResultTextBlock.Text = $"{wynik:N2} {walutaDocelowa}";
            }
            else
            {
                MessageBox.Show("Proszę wpisać poprawną kwotę liczbową.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}