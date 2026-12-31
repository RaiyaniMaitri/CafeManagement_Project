using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTypeController : ControllerBase
    {
        private readonly CafeContext _context;

        public UserTypeController(CafeContext context)
        {
            _context = context;
        }

        // ✅ Get all user types
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserTypeModel>>> GetAll()
        {
            var list = await _context.UserTypes.ToListAsync();
            return Ok(list);
        }

        // ✅ Get user type by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<UserTypeModel>> GetById(int id)
        {
            var userType = await _context.UserTypes.FindAsync(id);
            return userType == null ? NotFound() : Ok(userType);
        }

        

        // ✅ Create a new user type
        [HttpPost]
        public async Task<ActionResult<UserTypeModel>> Create(UserTypeModel userType)
        {
            userType.CreatedAt ??= DateTime.Now;

            _context.UserTypes.Add(userType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = userType.UserTypeId }, userType);
        }

        // ✅ Update an existing user type
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserTypeModel userType)
        {
            if (id != userType.UserTypeId)
                return BadRequest();

            var existing = await _context.UserTypes.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.UserTypeName = userType.UserTypeName;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ Delete a user type
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userType = await _context.UserTypes.FindAsync(id);
            if (userType == null)
                return NotFound();

            _context.UserTypes.Remove(userType);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ Dropdown: UserTypeId and UserTypeName
        [HttpGet("dropdown")]
        public async Task<ActionResult<IEnumerable<object>>> GetDropdown()
        {
            return await _context.UserTypes
                .Select(u => new
                {
                    u.UserTypeId,
                    u.UserTypeName
                })
                .ToListAsync();
        }
    }
}
