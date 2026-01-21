using AlienAdoptionAgency.AppLogic;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Controllers
{
    public class AdoptionsController : Controller
    {

        private readonly IAdoptionRepository _adoptionRepository;

        public AdoptionsController(IAdoptionRepository adoptionRepository)
        {
            _adoptionRepository = adoptionRepository;
        }

        public IActionResult Adopted()
        {
            return View(_adoptionRepository.GetAllAdoptionRequests());
        }
    }
}
