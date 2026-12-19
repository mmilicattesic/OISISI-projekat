using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _brojClanskeKarte = string.Empty;
        private string _ime = string.Empty;
        private string _prezime = string.Empty;
        private DateTime _datumRodjenja = DateTime.Now.AddYears(-20);
        private string _kontaktTelefon = string.Empty;
        private string _email = string.Empty;
        private int _trenutnaGodinaClanstva = DateTime.Now.Year;
        private StatusPosetioca _status = StatusPosetioca.Redovan;
        private string _adresaPrikaz = string.Empty;
        private int? _adresaId;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string BrojClanskeKarte
        {
            get => _brojClanskeKarte;
            set { _brojClanskeKarte = value; OnPropertyChanged(); }
        }

        public string Ime
        {
            get => _ime;
            set { _ime = value; OnPropertyChanged(); }
        }

        public string Prezime
        {
            get => _prezime;
            set { _prezime = value; OnPropertyChanged(); }
        }

        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set { _datumRodjenja = value; OnPropertyChanged(); }
        }

        public string KontaktTelefon
        {
            get => _kontaktTelefon;
            set { _kontaktTelefon = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public int TrenutnaGodinaClanstva
        {
            get => _trenutnaGodinaClanstva;
            set { _trenutnaGodinaClanstva = value; OnPropertyChanged(); }
        }

        public StatusPosetioca Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public string AdresaPrikaz
        {
            get => _adresaPrikaz;
            set { _adresaPrikaz = value; OnPropertyChanged(); }
        }

        public int? AdresaId
        {
            get => _adresaId;
            set { _adresaId = value; OnPropertyChanged(); }
        }

        public PosetilacDTO() { }

        public PosetilacDTO(Posetilac p)
        {
            Id = p.Id;
            BrojClanskeKarte = p.BrojClanskeKarte;
            Ime = p.Ime;
            Prezime = p.Prezime;
            DatumRodjenja = p.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            KontaktTelefon = p.KontaktTelefon;
            Email = p.Email;
            TrenutnaGodinaClanstva = p.TrenutnaGodinaClanstva;
            Status = p.Status;
            AdresaId = p.Adresa?.Id;
            AdresaPrikaz = p.Adresa != null
                ? $"{p.Adresa.Ulica} {p.Adresa.Broj}, {p.Adresa.Grad}"
                : "";
        }

        public Posetilac ToModel(Adresa? adresa)
        {
            return new Posetilac
            {
                Id = Id,
                BrojClanskeKarte = BrojClanskeKarte,
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja),
                KontaktTelefon = KontaktTelefon,
                Email = Email,
                TrenutnaGodinaClanstva = TrenutnaGodinaClanstva,
                Status = Status,
                Adresa = adresa
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}



