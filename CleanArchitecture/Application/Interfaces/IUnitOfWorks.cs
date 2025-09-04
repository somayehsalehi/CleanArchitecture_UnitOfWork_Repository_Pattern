using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUnitofWorks
    {
        public Task<int> SaveAsync();
        public int Save();
    }
}
