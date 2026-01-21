using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;
using AlienAdoptionAgency.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Controllers.Api
{
    public class AdoptionController
    {
        // Use attribute-based routing (POST to /api/Adoption)

        // Check if the alien with the given id exists
        // Check if IsAdopable is true
        //  If not: return 400
        // Save a new AdoptionRequest in the database 
        // toggle the status of the adopted alien
        //  return 200
    }
}
