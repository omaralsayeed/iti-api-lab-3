using APID3.Models;
using APID3.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace APID3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly GenericRepository<Department> _repository;
        private readonly ApplicationDbContext _context;

        public DepartmentController(GenericRepository<Department> repository, ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // GET: api/<DepartmentController>
        [HttpGet]
        public async Task<IEnumerable<Department>> Get()
        {
            return await _repository.GetAllAsync();
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAllDetails()
        {
            var departments = await _context.Departments
                .Include(d => d.Students)
                .ToListAsync();

            var result = departments.Select(d => new
            {
                DepartmentName = d.Name,
                EmployeeNames = d.Students.Select(s => s.FirstName + " " + s.LastName).ToList(),
                StatusAlert = d.Students.Count > 1 
                    ? "<script>alert('overloaded')</script>" 
                    : "<script>alert('normal')</script>"
            });

            return Ok(result);
        }

        // GET api/<DepartmentController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> Get(int id)
        {
            var department = await _repository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return department;
        }

        // POST api/<DepartmentController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Department value)
        {
            await _repository.AddAsync(value);
            return CreatedAtAction(nameof(Get), new { id = value.Id }, value);
        }

        // PUT api/<DepartmentController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Department value)
        {
            if (id != value.Id)
            {
                return BadRequest();
            }
            
            await _repository.UpdateAsync(value);
            return NoContent();
        }

        // DELETE api/<DepartmentController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _repository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            
            await _repository.RemoveAsync(department);
            return NoContent();
        }
    }
}
