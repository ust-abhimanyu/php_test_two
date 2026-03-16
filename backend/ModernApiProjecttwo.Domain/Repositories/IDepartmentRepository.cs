using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjecttwo.Domain.Entities;

namespace ModernApiProjecttwo.Domain.Repositories
{
    public interface IDepartmentRepository
    {
        Task<Department?> GetByIdAsync(int id);
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department> AddAsync(Department department);
        Task<Department> UpdateAsync(Department department);
        Task<bool> DeleteAsync(int id);
    }
}
