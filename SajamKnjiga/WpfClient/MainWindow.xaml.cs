using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Core.DAO;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.DTO;
using WpfClient.Observer;

namespace WpfClient
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly PosetilacController _posetilacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;

        public ObservableCollection<PosetilacDTO> Posetioci { get; set; } = new ObservableCollection<PosetilacDTO>();
        public ObservableCollection<AutorDTO> Autori { get; set; } = new ObservableCollection<AutorDTO>();
        public ObservableCollection<KnjigaDTO> Knjige { get; set; } = new ObservableCollection<KnjigaDTO>();

        public MainWindow()
        {
            InitializeComponent();

            // 3/4 širine i visine ekrana (tačka 8.5)
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            // Povezivanje sa Core slojem
            var adresaDao = new AdresaDao();
            var autorDao = new AutorDao(adresaDao);
            var knjigaDao = new KnjigaDao(autorDao);
            var posetilacDao = new PosetilacDao(adresaDao);
            var kupovinaDao = new KupovinaDao(posetilacDao, knjigaDao);
            var izdavacDao = new IzdavacDao(autorDao);
            knjigaDao.ConnectPublishers(izdavacDao);
            posetilacDao.ConnectWishLists(knjigaDao);

            var posetilacService = new PosetilacService(posetilacDao, adresaDao, kupovinaDao, knjigaDao);
            var autorService = new AutorService(autorDao, adresaDao, knjigaDao, izdavacDao);
            var knjigaService = new KnjigaService(knjigaDao, autorDao, kupovinaDao, posetilacDao);

            _posetilacController = new PosetilacController(posetilacService, adresaDao);
            _posetilacController.Subscribe(this);
            _autorController = new AutorController(autorService);
            _autorController.Subscribe(this);
            _knjigaController = new KnjigaController(knjigaService);
            _knjigaController.Subscribe(this);

            PosetiociGrid.ItemsSource = Posetioci;
            AutoriGrid.ItemsSource = Autori;
            KnjigeGrid.ItemsSource = Knjige;
            Update();

            // Sat u Status Bar-u (tačka 8.8)
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => StatusClockText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            timer.Start();
            StatusClockText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
        }

        public void Update()
        {
            Posetioci.Clear();
            foreach (var p in _posetilacController.GetAll())
                Posetioci.Add(p);

            Autori.Clear();
            foreach (var a in _autorController.GetAll())
                Autori.Add(a);

            Knjige.Clear();
            foreach (var k in _knjigaController.GetAll())
                Knjige.Add(k);
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusTabText == null || MainTabControl.SelectedItem is not TabItem tab) return;
            StatusTabText.Text = $"Sajam knjiga - {tab.Header}";
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedIndex = 0;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedIndex = 1;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedIndex = 2;
        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Prozor za izdavače dolazi uskoro.");

        private void MenuSave_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Podaci su automatski sačuvani u CSV datotekama.");
        private void MenuClose_Click(object sender, RoutedEventArgs e) => Close();
        private void MenuAbout_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Sajam knjiga v1.0\nOISISI Projekat", "About");

        private void MenuNew_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                var win = new View.DodajPosetiocaWindow(_posetilacController) { Owner = this };
                win.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                var win = new View.DodajAutoraWindow(_autorController) { Owner = this };
                win.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                var win = new View.DodajKnjiguWindow(_knjigaController) { Owner = this };
                win.ShowDialog();
            }
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0 && PosetiociGrid.SelectedItem is PosetilacDTO selected)
            {
                var win = new View.IzmeniPosetiocaWindow(_posetilacController, selected) { Owner = this };
                win.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 0)
            {
                MessageBox.Show("Izaberite posetioca za izmenu.", "Upozorenje");
            }
            else if (MainTabControl.SelectedIndex == 1 && AutoriGrid.SelectedItem is AutorDTO selectedAutor)
            {
                var win = new View.IzmeniAutoraWindow(_autorController, selectedAutor) { Owner = this };
                win.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                MessageBox.Show("Izaberite autora za izmenu.", "Upozorenje");
            }
            else if (MainTabControl.SelectedIndex == 2 && KnjigeGrid.SelectedItem is KnjigaDTO selectedKnjiga)
            {
                var win = new View.IzmeniKnjiguWindow(_knjigaController, selectedKnjiga) { Owner = this };
                win.ShowDialog();
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                MessageBox.Show("Izaberite knjigu za izmenu.", "Upozorenje");
            }
        }

        private void MenuDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0 && PosetiociGrid.SelectedItem is PosetilacDTO selected)
            {
                var res = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res == MessageBoxResult.Yes)
                    _posetilacController.Delete(selected.Id);
            }
            else if (MainTabControl.SelectedIndex == 0)
            {
                MessageBox.Show("Izaberite posetioca za brisanje.", "Upozorenje");
            }
            else if (MainTabControl.SelectedIndex == 1 && AutoriGrid.SelectedItem is AutorDTO selectedAutor)
            {
                var res = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete autora?",
                    "Brisanje autora",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res == MessageBoxResult.Yes && !_autorController.Delete(selectedAutor.Id))
                    MessageBox.Show("Brisanje autora nije uspelo.", "Greška",
                        MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (MainTabControl.SelectedIndex == 1)
            {
                MessageBox.Show("Izaberite autora za brisanje.", "Upozorenje");
            }
            else if (MainTabControl.SelectedIndex == 2 && KnjigeGrid.SelectedItem is KnjigaDTO selectedKnjiga)
            {
                var res = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete knjigu '{selectedKnjiga.Naziv}'?",
                    "Brisanje knjige",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (res == MessageBoxResult.Yes)
                    _knjigaController.Delete(selectedKnjiga.Id);
            }
            else if (MainTabControl.SelectedIndex == 2)
            {
                MessageBox.Show("Izaberite knjigu za brisanje.", "Upozorenje");
            }
        }
    }
}