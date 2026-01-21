using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;
using AlienAdoptionAgency.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Controllers
{
    public class AliensController : Controller
    {
        public IActionResult Overview(int page = 0, int pageSize = 5)
        {
            // Tip: Use an OverviewViewModel (see Models folder)
            throw new NotImplementedException();
        }

        public IActionResult Adoptables()
        {
            throw new NotImplementedException();
        }


        public IActionResult Details(int id)
        {
            throw new NotImplementedException();
        }
    }
}
