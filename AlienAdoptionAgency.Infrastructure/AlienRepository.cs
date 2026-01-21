using AlienAdoptionAgency.AppLogic;
using AlienAdoptionAgency.Domain;

namespace AlienAdoptionAgency.Infrastructure
{
    public class AlienRepository : IAlienRepository
    {

        private readonly AgencyDbContext _dbContext;

        public AlienRepository(AgencyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IList<Alien> GetAllAliens(bool onlyAdoptables = false)
        {
            // Make a query that gets all Aliens
            // IMPORTANT: use the QUERY syntax to achieve this

            // The list is sorted by the name of the Alien

            // If onlyAdoptables is true: filter out aliens that 
            // are not adoptable
            // Return a sorted list of aliens
            return 
                (from alien in _dbContext.Aliens
                where !onlyAdoptables || alien.IsAdoptable
                orderby alien.Name
                select alien).ToList();
        }

        public Alien? GetAlienById(int id)
        {
            // Return the alien with the given Id
            // Return null if this alien does not exist.
            return _dbContext.Aliens
                .SingleOrDefault(a => a.AlienId == id);
        }

        public void ToggleAlienAdoptionStatus(int id)
        {
            // Change the IsAdoptable status of an alien
            // Get the alien by id, if the alien is not found: do nothing

            // Change the status from true to false or from false to true
            // Save the new status to the database
            Alien? alien = GetAlienById(id);
            if (alien != null)
            {
                alien.IsAdoptable = !alien.IsAdoptable;
                _dbContext.SaveChanges();
            }
        }

        public void AddAlien(Alien alien)
        {
            _dbContext.Aliens.Add(alien);
            _dbContext.SaveChanges();
        }

        public int GetTotalAlienCount()
        {
            // Return the total amount of aliens
            return _dbContext.Aliens.Count();
        }

        public IList<Alien> GetAliensPaged(int pagenumber = 0, int pageSize = 5)
        {
            // Return only the aliens associated with the pagenumber 
            // Sorted by name
            return _dbContext.Aliens
                .OrderBy(a => a.Name)
                .Skip(pagenumber * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}
