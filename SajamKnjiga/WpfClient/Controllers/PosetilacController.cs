using System.Collections.Generic;
using System.Linq;
using Core.DAO;
using Core.Models;
using Core.Services;
using WpfClient.DTO;
using WpfClient.Observer;

namespace WpfClient.Controllers
{
    public class PosetilacController : Subject
    {
        private readonly PosetilacService _service;
        private readonly AdresaDao _adresaDao;

        public PosetilacController(PosetilacService service, AdresaDao adresaDao)
        {
            _service = service;
            _adresaDao = adresaDao;
        }

        public List<PosetilacDTO> GetAll()
        {
            return _service.GetAll().Select(p => new PosetilacDTO(p)).ToList();
        }

        public void Add(PosetilacDTO dto, string ulica, string broj, string grad, string drzava)
        {
            var adresa = new Adresa { Ulica = ulica, Broj = broj, Grad = grad, Drzava = drzava };
            var model = dto.ToModel(adresa);
            _service.Add(model, adresa);
            NotifyObservers();
        }

        public void Update(PosetilacDTO dto, string ulica, string broj, string grad, string drzava)
        {
            var existing = _service.GetById(dto.Id);
            if (existing == null) return;

            var adresa = existing.Adresa ?? new Adresa();
            adresa.Ulica = ulica;
            adresa.Broj = broj;
            adresa.Grad = grad;
            adresa.Drzava = drzava;

            var updated = dto.ToModel(adresa);
            _service.Update(updated, adresa);
            NotifyObservers();
        }

        public void Delete(int id)
        {
            _service.Delete(id);
            NotifyObservers();
        }
    }
}