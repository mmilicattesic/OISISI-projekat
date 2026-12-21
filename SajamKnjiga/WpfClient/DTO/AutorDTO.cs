using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Models;

namespace WpfClient.DTO
{
    // DTO nosi podatke autora do prozora. Tabela prikazuje DTO, a ne model iz Core-a.
    public class AutorDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _ime = string.Empty;
        private string _prezime = string.Empty;
        private DateTime _datumRodjenja = DateTime.Now.AddYears(-30);
        private string _telefon = string.Empty;
        private string _email = string.Empty;
        private string _brojLicneKarte = string.Empty;
        private int _godineIskustva;
        private string _adresaPrikaz = string.Empty;
        private int? _adresaId;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public string Ime { get => _ime; set { _ime = value; OnPropertyChanged(); } }
        public string Prezime { get => _prezime; set { _prezime = value; OnPropertyChanged(); } }
        public DateTime DatumRodjenja { get => _datumRodjenja; set { _datumRodjenja = value; OnPropertyChanged(); } }
        public string Telefon { get => _telefon; set { _telefon = value; OnPropertyChanged(); } }
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        public string BrojLicneKarte { get => _brojLicneKarte; set { _brojLicneKarte = value; OnPropertyChanged(); } }
        public int GodineIskustva { get => _godineIskustva; set { _godineIskustva = value; OnPropertyChanged(); } }
        public string AdresaPrikaz { get => _adresaPrikaz; set { _adresaPrikaz = value; OnPropertyChanged(); } }
        public int? AdresaId { get => _adresaId; set { _adresaId = value; OnPropertyChanged(); } }

        public AutorDTO() { }

        public AutorDTO(Autor a)
        {
            Id = a.Id;
            Ime = a.Ime;
            Prezime = a.Prezime;
            DatumRodjenja = a.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            Telefon = a.Telefon;
            Email = a.Email;
            BrojLicneKarte = a.BrojLicneKarte;
            GodineIskustva = a.GodineIskustva;
            AdresaId = a.Adresa?.Id;
            AdresaPrikaz = a.Adresa != null
                ? $"{a.Adresa.Ulica} {a.Adresa.Broj}, {a.Adresa.Grad}"
                : "";
        }

        // Koristi se kasnije, kod dodavanja i izmjene autora
        public Autor ToModel(Adresa? adresa)
        {
            return new Autor
            {
                Id = Id,
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja),
                Telefon = Telefon,
                Email = Email,
                BrojLicneKarte = BrojLicneKarte,
                GodineIskustva = GodineIskustva,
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