using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IPlanRepository
    {
        List<Plan> GetAll();
        Plan? GetById(int id);
        void Update(Plan plan);
        int SaveChanges();
    }
}
