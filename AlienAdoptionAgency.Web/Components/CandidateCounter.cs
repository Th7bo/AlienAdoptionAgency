using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AlienAdoptionAgency.Web.Components
{
    public class CandidateCounter : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            var vm = new CandidateCounterViewModel();
            // TODO: set the Count property to the total of adoptable aliens
            vm.Count = 0;

            return View(vm);
        }
    }
}
