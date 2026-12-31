using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffScheduleController : ControllerBase
    {
        private readonly CafeContext _context;

        public StaffScheduleController(CafeContext context)
        {
            _context = context;
        }

        // ✅ GET: api/StaffSchedule/GetAll
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var schedules = await _context.StaffSchedules
        //            .Include(s => s.Staff)
        //            .Select(s => new
        //            {
        //                s.ScheduleId,
        //                s.StaffId,
        //                s.ShiftDate,
        //                s.ShiftStart,
        //                s.ShiftEnd,
        //                StaffName = s.Staff != null ? s.Staff.FullName : null
        //            })
        //            .ToListAsync();

        //        return Ok(schedules);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving schedules: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.StaffSchedules
                    .Include(s => s.Staff)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var schedules = await query
                    .OrderBy(s => s.ScheduleId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new StaffScheduleModel
                    {
                        ScheduleId = s.ScheduleId,
                        StaffId = s.StaffId,
                        ShiftDate = s.ShiftDate,
                        ShiftStart = s.ShiftStart,
                        ShiftEnd = s.ShiftEnd,
                        Staff = s.Staff   // ✅ include navigation if needed
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<StaffScheduleModel>
                {
                    Data = schedules,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving schedules: {ex.Message}");
            }
        }


        // ✅ GET: api/StaffSchedule/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var schedule = await _context.StaffSchedules
                    .Include(s => s.Staff)
                    .Where(s => s.ScheduleId == id)
                    .Select(s => new
                    {
                        s.ScheduleId,
                        s.StaffId,
                        s.ShiftDate,
                        s.ShiftStart,
                        s.ShiftEnd,
                        StaffName = s.Staff != null ? s.Staff.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (schedule == null)
                    return NotFound();

                return Ok(schedule);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving schedule: {ex.Message}");
            }
        }

        // ✅ POST: api/StaffSchedule/Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(StaffScheduleModel model)
        {
            try
            {
                _context.StaffSchedules.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.ScheduleId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating schedule: {ex.Message}");
            }
        }

        // ✅ PUT: api/StaffSchedule/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, StaffScheduleModel model)
        {
            if (id != model.ScheduleId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating schedule: {ex.Message}");
            }
        }

        // ✅ DELETE: api/StaffSchedule/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var schedule = await _context.StaffSchedules.FindAsync(id);
                if (schedule == null)
                    return NotFound();

                _context.StaffSchedules.Remove(schedule);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting schedule: {ex.Message}");
            }
        }

        
        // ✅ GET: api/StaffSchedule/dropdown/staff
        [HttpGet("dropdown/user")]
        public async Task<ActionResult> GetStaffDropdown()
        {
            try
            {
                var staff = await _context.Users
                    .Select(u => new { u.UserId, u.FullName })
                    .ToListAsync();

                return Ok(staff);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving staff list: {ex.Message}");
            }
        }
    }
}
