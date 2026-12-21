using System;
using System.Windows;
using System.Windows.Controls;
using WpfClient.Controllers;
using WpfClient.DTO;
using WpfClient.Utils;

namespace WpfClient.View
{
    // Modalni dijalog za dodavanje autora. "Potvrdi" je onemogućeno dok forma nije ispravna.
    public partial class DodajAutoraWindow : Window
    {
        private readonly AutorController _controller;

        public DodajAutoraWindow(AutorController controller)
        {
            InitializeComponent();
            _controller = controller;
            DatumRodjenjaPicker.SelectedDate = new DateTime(1980, 1, 1);
            Validate();
        }

        private void Field_TextChanged(object sender, TextChangedEventArgs e) => Validate();

        private void Date_Changed(object sender, SelectionChangedEventArgs e) => Validate();

        private void Validate()
        {
            if (PotvrdiButton == null)
                return;

            bool valid =
                !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
                DatumRodjenjaPicker.SelectedDate != null &&
                DatumRodjenjaPicker.SelectedDate <= DateTime.Today &&
                InputValidator.IsPhone(TelefonTextBox.Text) &&
                InputValidator.IsEmail(EmailTextBox.Text) &&
                !string.IsNullOrWhiteSpace(BrojLicneKarteTextBox.Text) &&
                InputValidator.IsInt(IskustvoTextBox.Text, 0, 80, out _) &&
                !string.IsNullOrWhiteSpace(UlicaTextBox.Text) &&
                !string.IsNullOrWhiteSpace(BrojTextBox.Text) &&
                !string.IsNullOrWhiteSpace(GradTextBox.Text) &&
                !string.IsNullOrWhiteSpace(DrzavaTextBox.Text);

            PotvrdiButton.IsEnabled = valid;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            InputValidator.IsInt(IskustvoTextBox.Text, 0, 80, out int iskustvo);

            var dto = new AutorDTO
            {
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value,
                Telefon = TelefonTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                BrojLicneKarte = BrojLicneKarteTextBox.Text.Trim(),
                GodineIskustva = iskustvo
            };

            _controller.Add(
                dto,
                UlicaTextBox.Text.Trim(),
                BrojTextBox.Text.Trim(),
                GradTextBox.Text.Trim(),
                DrzavaTextBox.Text.Trim());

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