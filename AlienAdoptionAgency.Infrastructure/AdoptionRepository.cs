using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;
using Microsoft.EntityFrameworkCore;

namespace AlienAdoptionAgency.Infrastructure
{
    public class AdoptionRepository : IAdoptionRepository
    {
        private readonly AgencyDbContext _dbContext;

        public AdoptionRepository(AgencyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddAdoptionRequest(AdoptionRequest request)
        {
            _dbContext.AdoptionRequests.Add(request);
            _dbContext.SaveChanges();
        }

        public IList<AdoptionRequest> GetAllAdoptionRequests()
        {
            // Return a list of AdoptionRequests
            // Sort this list on RequestDate, the NEWEST should be first! 
            // Make sure the returned requests have a FILLED IN Alien property! 
            return _dbContext.AdoptionRequests
                .Include(ar => ar.Alien)
                .OrderByDescending(ar => ar.RequestDate)
                .ToList();
        }
    }
}
