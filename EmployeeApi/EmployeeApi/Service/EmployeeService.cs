using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _db;
        public EmployeeService(AppDbContext db) => _db = db;

        public async Task<List<Employee>> GetAllAsync()
            => await _db.Employees.AsNoTracking().ToListAsync();

        public async Task<Employee?> GetByIdAsync(int id)
            => await _db.Employees.FindAsync(id);

        public async Task<Employee> AddAsync(Employee employee)
        {
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> UpdateAsync(int id, Employee employee)
        {
            var exists = await _db.Employees.FindAsync(id);
            if (exists == null) return false;
            exists.Name = employee.Name;
            exists.Address = employee.Address;
            exists.Salary = employee.Salary;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _db.Employees.FindAsync(id);
            if (exists == null) return false;
            _db.Employees.Remove(exists);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
