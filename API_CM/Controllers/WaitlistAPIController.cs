using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WaitlistController : ControllerBase
    {
        private readonly CafeContext _context;

        public WaitlistController(CafeContext context)
        {
            _context = context;
        }

        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    var waitlist = await _context.Waitlists
        //        .Include(w => w.User)
        //        .Select(w => new
        //        {
        //            w.WaitlistId,
        //            w.GuestsCount,
        //            w.AddedAt,
        //            w.UserId,
        //            UserName = w.User != null ? w.User.FullName : null
        //        })
        //        .ToListAsync();

        //    return Ok(waitlist);
        //}
        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.Waitlists
                    .Include(w => w.User)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var waitlist = await query
                    .OrderByDescending(w => w.AddedAt) // latest first
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(w => new WaitlistModel
                    {
                        WaitlistId = w.WaitlistId,
                        GuestsCount = w.GuestsCount,
                        AddedAt = w.AddedAt,
                        UserId = w.UserId,
                        User = w.User // ✅ assign navigation property
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<WaitlistModel>
                {
                    Data = waitlist,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving waitlist: {ex.Message}");
            }
        }



        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var entry = await _context.Waitlists
                .Include(w => w.User)
                .Where(w => w.WaitlistId == id)
                .Select(w => new
                {
                    w.WaitlistId,
                    w.GuestsCount,
                    w.AddedAt,
                    w.UserId,
                    UserName = w.User != null ? w.User.FullName : null
                })
                .FirstOrDefaultAsync();

            if (entry == null) return NotFound();
            return Ok(entry);
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(WaitlistModel model)
        {
            model.AddedAt = DateTime.Now;
            _context.Waitlists.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.WaitlistId }, model);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, WaitlistModel model)
        {
            if (id != model.WaitlistId) return BadRequest();
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _context.Waitlists.FindAsync(id);
            if (model == null) return NotFound();
            _context.Waitlists.Remove(model);
            await _context.SaveChangesAsync();
            return NoContent();
        }

       

        [HttpGet("dropdown/users")]
        public async Task<ActionResult> GetUsers()
        {
            var users = await _context.Users.Select(u => new { u.UserId, u.FullName }).ToListAsync();
            return Ok(users);
        }
    }
}
