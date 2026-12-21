using System.Windows;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View
{
    public partial class DodajKnjiguWindow : Window
    {
        private readonly KnjigaController _controller;

        public DodajKnjiguWindow(KnjigaController controller)
        {
            InitializeComponent();
            _controller = controller;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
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

            var dto = new KnjigaDTO
            {
                Isbn = IsbnTextBox.Text.Trim(),
                Naziv = NazivTextBox.Text.Trim(),
                Zanr = ZanrTextBox.Text.Trim(),
                GodinaIzdanja = godina,
                Cena = cena,
                BrojStrana = brojStrana
            };

            _controller.Add(dto);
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