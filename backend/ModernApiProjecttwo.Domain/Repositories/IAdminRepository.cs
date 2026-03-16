using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjecttwo.Domain.Entities;

namespace ModernApiProjecttwo.Domain.Repositories
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByIdAsync(int id);
        Task<IEnumerable<Admin>> GetAllAsync();
        Task<Admin> AddAsync(Admin admin);
        Task<Admin> UpdateAsync(Admin admin);
        Task<bool> DeleteAsync(int id);
    }
}