using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using marketapi.Models;

namespace marketapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public EmployeeController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetEmployees")]
        public async Task<IEnumerable<Employees>> GetEmployees()
        {
            return await dbcontext.Employees.ToListAsync();
        }

        [HttpGet]
        [Route("GetEmployeesById/{id}")]
        public async Task<Employees> GetEmployeesById(int id)
        {
            return await dbcontext.FindAsync<Employees>(id);
        }
        [HttpPost]
        [Route("AddEmployees")]
        public async Task<Employees> AddEmployees(Employees employees)
        {
            dbcontext.Add(employees);
            await dbcontext.SaveChangesAsync();
            return employees;
        }

        [HttpPut]
        [Route("UpdateEmployees/{id}")]
        public async Task<Employees> UpdateEmployees(Employees employees)
        {
            dbcontext.Update(employees);
            await dbcontext.SaveChangesAsync();
            return employees;
        }

        [HttpDelete]
        [Route("DeleteEmployees/{id}")]
        public bool DeleteEmployees(int id)
        {
            var islem = false;
            var result = dbcontext.Employees.Find(id);
            if (result != null)
            {
                islem = true;
                dbcontext.Remove(result);
                dbcontext.SaveChanges();

            }
            else
            {
                return islem;
            }
            return islem;
        }
    }
}
