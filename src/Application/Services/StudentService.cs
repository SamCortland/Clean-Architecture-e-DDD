using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _studentRepository;

        public StudentService(IRepository<Student> studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentViewModel> CreateAsync(StudentViewModel vm)
        {
            var entity = new Student(vm.FullName, vm.Email, vm.RegistrationNumber);
            await _studentRepository.AddAsync(entity);
            vm.Id = entity.Id;
            vm.CreatedAt = entity.CreatedAt;
            return vm;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _studentRepository.GetByIdAsync(id);
            if (entity == null) return;
            await _studentRepository.DeleteAsync(entity);
        }

        public async Task<IEnumerable<StudentViewModel>> GetAllAsync()
        {
            var list = await _studentRepository.GetAllAsync();
            return list.Select(s => new StudentViewModel
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                RegistrationNumber = s.RegistrationNumber,
                CreatedAt = s.CreatedAt
            });
        }

        public async Task<StudentViewModel?> GetByIdAsync(Guid id)
        {
            var s = await _studentRepository.GetByIdAsync(id);
            if (s == null) return null;
            return new StudentViewModel
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                RegistrationNumber = s.RegistrationNumber,
                CreatedAt = s.CreatedAt
            };
        }

        public async Task UpdateAsync(StudentViewModel vm)
        {
            var entity = await _studentRepository.GetByIdAsync(vm.Id);
            if (entity == null) throw new InvalidOperationException("Aluno não encontrado");
            entity.Update(vm.FullName, vm.Email);
            await _studentRepository.UpdateAsync(entity);
        }
    }
}
