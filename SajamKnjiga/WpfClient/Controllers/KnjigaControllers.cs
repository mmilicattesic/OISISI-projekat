using System.Collections.Generic;
using System.Linq;
using Core.Services;
using WpfClient.DTO;
using WpfClient.Observer;

namespace WpfClient.Controllers
{
    public class KnjigaController : Subject
    {
        private readonly KnjigaService _service;

        public KnjigaController(KnjigaService service)
        {
            _service = service;
        }

        public List<KnjigaDTO> GetAll()
        {
            return _service.GetAll().Select(k => new KnjigaDTO(k)).ToList();
        }

        public void Add(KnjigaDTO dto)
        {
            _service.Add(dto.ToModel());
            NotifyObservers();
        }

        public void Update(KnjigaDTO dto)
        {
            var existing = _service.GetById(dto.Id);
            if (existing == null) return;

            existing.Isbn = dto.Isbn;
            existing.Naziv = dto.Naziv;
            existing.Zanr = dto.Zanr;
            existing.GodinaIzdanja = dto.GodinaIzdanja;
            existing.Cena = dto.Cena;
            existing.BrojStrana = dto.BrojStrana;

            _service.Update(existing);
            NotifyObservers();
        }

        public void Delete(int id)
        {
            _service.Delete(id);
            NotifyObservers();
        }
    }
}