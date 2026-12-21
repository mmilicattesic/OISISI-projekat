using System.Windows;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View
{
    public partial class IzmeniKnjiguWindow : Window
    {
        private readonly KnjigaController _controller;
        private readonly KnjigaDTO _knjiga;

        public IzmeniKnjiguWindow(KnjigaController controller, KnjigaDTO knjiga)
        {
            InitializeComponent();
            _controller = controller;
            _knjiga = knjiga;

            IsbnTextBox.Text = knjiga.Isbn;
            NazivTextBox.Text = knjiga.Naziv;
            ZanrTextBox.Text = knjiga.Zanr;
            GodinaTextBox.Text = knjiga.GodinaIzdanja.ToString();
            CenaTextBox.Text = knjiga.Cena.ToString();
            BrojStranaTextBox.Text = knjiga.BrojStrana.ToString();
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IsbnTextBox.Text) ||
                string.IsNullOrWhiteSpace(NazivTextBox.Text) ||
                !int.TryParse(GodinaTextBox.Text.Trim(), out int godina) ||
                !decimal.TryParse(CenaTextBox.Text.Trim(), out decimal cena) ||
                !int.TryParse(BrojStranaTextBox.Text.Trim(), out int brojStrana))
            {
                MessageBox.Show("Proverite sva polja (godina, cena i broj strana moraju biti brojevi).",
                    "Validacija", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _knjiga.Isbn = IsbnTextBox.Text.Trim();
            _knjiga.Naziv = NazivTextBox.Text.Trim();
            _knjiga.Zanr = ZanrTextBox.Text.Trim();
            _knjiga.GodinaIzdanja = godina;
            _knjiga.Cena = cena;
            _knjiga.BrojStrana = brojStrana;

            _controller.Update(_knjiga);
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