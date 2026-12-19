using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View
{
    public partial class DodajPosetiocaWindow : Window
    {
        private readonly PosetilacController _controller;

        public DodajPosetiocaWindow(PosetilacController controller)
        {
            InitializeComponent();
            _controller = controller;
            DatumRodjenjaPicker.SelectedDate = new DateTime(2000, 1, 1);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ImeTextBox.Text) ||
                string.IsNullOrWhiteSpace(PrezimeTextBox.Text) ||
                string.IsNullOrWhiteSpace(ClanskaKartaTextBox.Text))
            {
                MessageBox.Show("Ime, prezime i broj članske karte su obavezna polja.",
                    "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DatumRodjenjaPicker.SelectedDate == null)
            {
                MessageBox.Show("Izaberite datum rođenja.",
                    "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var statusText = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Redovan";
            var status = statusText == "VIP" ? StatusPosetioca.VIP : StatusPosetioca.Redovan;

            var dto = new PosetilacDTO
            {
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                DatumRodjenja = DatumRodjenjaPicker.SelectedDate.Value,
                KontaktTelefon = TelefonTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                BrojClanskeKarte = ClanskaKartaTextBox.Text.Trim(),
                Status = status
            };

            _controller.Add(
                dto,
                UlicaTextBox.Text.Trim(),
                BrojTextBox.Text.Trim(),
                GradTextBox.Text.Trim(),
                DrzavaTextBox.Text.Trim()
            );

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}