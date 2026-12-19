using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View
{
    public partial class IzmeniPosetiocaWindow : Window
    {
        private readonly PosetilacController _controller;
        private readonly PosetilacDTO _posetilac;

        public IzmeniPosetiocaWindow(PosetilacController controller, PosetilacDTO posetilac)
        {
            InitializeComponent();
            _controller = controller;
            _posetilac = posetilac;

            // Popuni polja postojećim podacima
            ImeTextBox.Text = posetilac.Ime;
            PrezimeTextBox.Text = posetilac.Prezime;
            DatumRodjenjaPicker.SelectedDate = posetilac.DatumRodjenja;
            TelefonTextBox.Text = posetilac.KontaktTelefon;
            EmailTextBox.Text = posetilac.Email;
            ClanskaKartaTextBox.Text = posetilac.BrojClanskeKarte;
            StatusComboBox.SelectedIndex = posetilac.Status == StatusPosetioca.VIP ? 1 : 0;
           
            if (!string.IsNullOrWhiteSpace(posetilac.AdresaPrikaz))
            {
                var adresa = _controller.GetAdresaById(posetilac.AdresaId);
                if (adresa != null)
                {
                    UlicaTextBox.Text = adresa.Ulica;
                    BrojTextBox.Text = adresa.Broj;
                    GradTextBox.Text = adresa.Grad;
                    DrzavaTextBox.Text = adresa.Drzava;
                }
            }

        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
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

            _posetilac.Ime = ImeTextBox.Text.Trim();
            _posetilac.Prezime = PrezimeTextBox.Text.Trim();
            _posetilac.DatumRodjenja = DatumRodjenjaPicker.SelectedDate.Value;
            _posetilac.KontaktTelefon = TelefonTextBox.Text.Trim();
            _posetilac.Email = EmailTextBox.Text.Trim();
            _posetilac.BrojClanskeKarte = ClanskaKartaTextBox.Text.Trim();
            _posetilac.Status = statusText == "VIP" ? StatusPosetioca.VIP : StatusPosetioca.Redovan;

            _controller.Update(
                _posetilac,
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