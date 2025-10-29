using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentViewModel>> GetAllAsync();
        Task<StudentViewModel?> GetByIdAsync(Guid id);
        Task<StudentViewModel> CreateAsync(StudentViewModel vm);
        Task UpdateAsync(StudentViewModel vm);
        Task DeleteAsync(Guid id);
    }
}
