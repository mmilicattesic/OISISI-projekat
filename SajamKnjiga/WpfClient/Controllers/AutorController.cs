using System.Collections.Generic;
using System.Linq;
using Core.Services;
using WpfClient.DTO;
using WpfClient.Observer;

namespace WpfClient.Controllers
{
    // Kontroler povezuje prozor i AutorService. Nema poslovnih pravila, ona su u servisu.
    // Nasljeđuje Subject, pa može da obavijesti prozor kad se podaci promijene.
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
    }
}