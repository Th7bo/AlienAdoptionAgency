using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;
using AlienAdoptionAgency.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Controllers
{
    public class AliensController : Controller
    {

        private readonly IAlienRepository _alienRepository;

        public AliensController(IAlienRepository alienRepository)
        {
            _alienRepository = alienRepository;
        }

        public IActionResult Overview(int page = 0, int pageSize = 5)
        {
            // Tip: Use an OverviewViewModel (see Models folder)
            var viewModel = new OverviewViewModel()
            {
                Aliens = _alienRepository.GetAliensPaged(page, pageSize),
                TotalCount = _alienRepository.GetTotalAlienCount(),
                PageSize = pageSize,
                CurrentPage = page
            };
            return View(viewModel);
        }

        public IActionResult Adoptables()
        {
            IList<Alien> adoptableAliens = _alienRepository.GetAllAliens(onlyAdoptables: true);
            return View(adoptableAliens);
        }


        public IActionResult Details(int id)
        {
            Alien? alien = _alienRepository.GetAlienById(id);
            if (alien is null) return NotFound();
            return View(alien);
        }
    }
}
