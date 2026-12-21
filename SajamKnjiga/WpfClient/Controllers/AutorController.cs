using System.Collections.Generic;
using System.Linq;
using Core.Models;
using Core.Services;
using WpfClient.DTO;
using WpfClient.Observer;

namespace WpfClient.Controllers
{
    // Kontroler povezuje prozore i AutorService. Poslovna pravila su u servisu.
    // Nasljeđuje Subject, pa poslije svake izmjene obavijesti glavni prozor da osvježi tabelu.
    public class AutorController : Subject
    {
        private readonly AutorService _service;

        public AutorController(AutorService service)
        {
            _service = service;
        }

        public List<AutorDTO> GetAll()
        {
            return _service.GetAll().Select(a => new AutorDTO(a)).ToList();
        }

        // Adresa autora, potrebna za popunjavanje dijaloga za izmjenu
        public Adresa? GetAdresa(int autorId)
        {
            return _service.GetById(autorId)?.Adresa;
        }

        public void Add(AutorDTO dto, string ulica, string broj, string grad, string drzava)
        {
            var adresa = new Adresa { Ulica = ulica, Broj = broj, Grad = grad, Drzava = drzava };
            var autor = dto.ToModel(adresa);
            _service.Add(autor, adresa);
            NotifyObservers();
        }

        public bool Update(AutorDTO dto, string ulica, string broj, string grad, string drzava)
        {
            var existing = _service.GetById(dto.Id);
            if (existing == null)
                return false;

            var adresa = new Adresa { Ulica = ulica, Broj = broj, Grad = grad, Drzava = drzava };
            var autor = dto.ToModel(adresa);
            autor.AdresaId = existing.AdresaId;   // adresa se mijenja, ne pravi se nova

            bool updated = _service.Update(autor, adresa);
            NotifyObservers();
            return updated;
        }

        public bool Delete(int id)
        {
            bool deleted = _service.Delete(id);
            NotifyObservers();
            return deleted;
        }
    }
}