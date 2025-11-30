using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeApi.Data;
using EmployeeApi.Models;


namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll()
        {
            var list = await _db.Employees
                .Select(e => new {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.DateOfBirth,
                    e.EducationLevel,
                    Age = CalculateAge(e.DateOfBirth)
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> Get(int id)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return NotFound();

            return Ok(new {
                e.Id,
                e.FirstName,
                e.LastName,
                e.DateOfBirth,
                e.EducationLevel,
                Age = CalculateAge(e.DateOfBirth)
            });
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Create([FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee update)
        {
            if (id != update.Id) return BadRequest("ID mismatch.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _db.Employees.FindAsync(id);
            if (existing == null) return NotFound();

            existing.FirstName = update.FirstName;
            existing.LastName = update.LastName;
            existing.DateOfBirth = update.DateOfBirth;
            existing.EducationLevel = update.EducationLevel;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return NotFound();

            _db.Employees.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        private int CalculateAge(DateTime dob)
        {
            var today = DateTime.UtcNow.Date;
            int age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
