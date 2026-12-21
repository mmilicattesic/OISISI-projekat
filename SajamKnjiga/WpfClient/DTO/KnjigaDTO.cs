using Core.Models;

namespace WpfClient.DTO
{
    public class KnjigaDTO
    {
        public int Id { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Naziv { get; set; } = string.Empty;
        public string Zanr { get; set; } = string.Empty;
        public int GodinaIzdanja { get; set; }
        public decimal Cena { get; set; }
        public int BrojStrana { get; set; }

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga k)
        {
            Id = k.Id;
            Isbn = k.Isbn;
            Naziv = k.Naziv;
            Zanr = k.Zanr;
            GodinaIzdanja = k.GodinaIzdanja;
            Cena = k.Cena;
            BrojStrana = k.BrojStrana;
        }

        public Knjiga ToModel()
        {
            return new Knjiga
            {
                Id = Id,
                Isbn = Isbn,
                Naziv = Naziv,
                Zanr = Zanr,
                GodinaIzdanja = GodinaIzdanja,
                Cena = Cena,
                BrojStrana = BrojStrana
            };
        }
    }
}