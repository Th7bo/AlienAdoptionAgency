using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;
using AlienAdoptionAgency.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdoptionController
    {

        private readonly IAlienRepository _alienRepository;
        private readonly IAdoptionRepository _adoptionRepository;

        public AdoptionController(IAlienRepository alienRepository, IAdoptionRepository adoptionRepository)
        {
            _alienRepository = alienRepository;
            _adoptionRepository = adoptionRepository;
        }

        // Use attribute-based routing (POST to /api/Adoption)

        // Check if the alien with the given id exists
        // Check if IsAdopable is true
        //  If not: return 400
        // Save a new AdoptionRequest in the database 
        // toggle the status of the adopted alien
        //  return 200

        [HttpPost()]
        public IActionResult AdoptAlien([FromBody] AdoptionRequest request)
        {
            if (request is null) return new BadRequestResult();
            Alien? alien = _alienRepository.GetAlienById(request.AlienId);
            if (alien is null || !alien.IsAdoptable)
            {
                Console.WriteLine("Alien is null: " + alien == null);
                
                if (alien is not null) Console.WriteLine("Alien isAdoptable: " + alien.IsAdoptable);
                return new BadRequestResult();
            }
            _adoptionRepository.AddAdoptionRequest(request);
            _alienRepository.ToggleAlienAdoptionStatus(alien.AlienId);
            return new OkResult();
        }
    }
}
