using Microsoft.AspNetCore.Mvc;
using EmployeeApi.Services;
using EmployeeApi.Models;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _svc;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IEmployeeService svc, ILogger<EmployeeController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAll()
            => Ok(await _svc.GetAllAsync());

        [HttpGet("{id}", Name = "GetEmployee")]
        public async Task<ActionResult<Employee>> Get(int id)
        {
            var emp = await _svc.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Create(Employee employee)
        {
            var created = await _svc.AddAsync(employee);
            return CreatedAtRoute("GetEmployee", new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (id != employee.Id) return BadRequest();
            var ok = await _svc.UpdateAsync(id, employee);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}