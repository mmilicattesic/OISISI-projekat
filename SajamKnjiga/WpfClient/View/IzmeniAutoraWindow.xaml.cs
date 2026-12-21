using System;
using System.Windows;
using System.Windows.Controls;
using WpfClient.Controllers;
using WpfClient.DTO;
using WpfClient.Utils;

namespace WpfClient.View
{
    // Modalni dijalog za izmjenu autora. Polja se popune postojećim podacima,
    // a "Potvrdi" je onemogućeno dok forma nije ispravna.
    public partial class IzmeniAutoraWindow : Window
    {
        private readonly AutorController _controller;
        private readonly int _autorId;

        public IzmeniAutoraWindow(AutorController controller, AutorDTO autor)
        {
            InitializeComponent();
            _controller = controller;
            _autorId = autor.Id;

            ImeTextBox.Text = autor.Ime;
            PrezimeTextBox.Text = autor.Prezime;
            DatumRodjenjaPicker.SelectedDate = autor.DatumRodjenja;
            TelefonTextBox.Text = autor.Telefon;
            EmailTextBox.Text = autor.Email;
            BrojLicneKarteTextBox.Text = autor.BrojLicneKarte;
            IskustvoTextBox.Text = autor.GodineIskustva.ToString();

            var adresa = _controller.GetAdresa(autor.Id);
            if (adresa != null)
            {
                UlicaTextBox.Text = adresa.Ulica;
                BrojTextBox.Text = adresa.Broj;
                GradTextBox.Text = adresa.Grad;
                DrzavaTextBox.Text = adresa.Drzava;
            }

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

            // Pravi se novi DTO, pa tabela ne prikazuje izmjene ako snimanje ne uspije
            var dto = new AutorDTO
            {
                Id = _autorId,
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value,
                Telefon = TelefonTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                BrojLicneKarte = BrojLicneKarteTextBox.Text.Trim(),
                GodineIskustva = iskustvo
            };

            bool updated = _controller.Update(
                dto,
                UlicaTextBox.Text.Trim(),
                BrojTextBox.Text.Trim(),
                GradTextBox.Text.Trim(),
                DrzavaTextBox.Text.Trim());

            if (!updated)
            {
                MessageBox.Show("Izmena autora nije uspela.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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