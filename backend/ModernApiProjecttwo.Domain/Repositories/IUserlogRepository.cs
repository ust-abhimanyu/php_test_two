using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjecttwo.Domain.Entities;

namespace ModernApiProjecttwo.Domain.Repositories
{
    public interface IUserlogRepository
    {
        Task<Userlog?> GetByIdAsync(int id);
        Task<IEnumerable<Userlog>> GetAllAsync();
        Task<Userlog> AddAsync(Userlog userlog);
        Task<Userlog> UpdateAsync(Userlog userlog);
        Task<bool> DeleteAsync(int id);
    }
}