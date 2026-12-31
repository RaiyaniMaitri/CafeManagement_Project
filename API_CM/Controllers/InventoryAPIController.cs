using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;
using Microsoft.AspNetCore.Authorization;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Owner,Chef,Manager,Staff")]

    public class InventoryController : ControllerBase
    {
        private readonly CafeContext _context;

        public InventoryController(CafeContext context)
        {
            _context = context;
        }

        [AllowAnonymous]

        // ✅ GET: All inventory items with user info4
        //[Authorize(Roles = "Manager")]
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var inventory = await _context.Inventories
        //            .Include(i => i.User)
        //            .Select(i => new
        //            {
        //                i.InventoryId,
        //                i.ItemName,
        //                i.Quantity,
        //                i.Unit,
        //                i.SupplierName,
        //                i.LastUpdated,
        //                i.CreatedAt,
        //                i.UserId,
        //                UserName = i.User != null ? i.User.FullName : null
        //            })
        //            .ToListAsync();

        //        return Ok(inventory);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving inventory: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var query = _context.Inventories
                .Include(i => i.User) // ✅ keep User info
                .AsQueryable();

            int totalRecords = await query.CountAsync();

            var data = await query
                .OrderBy(i => i.InventoryId) // ✅ always order before Skip/Take
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new InventoryModel
                {
                    InventoryId = i.InventoryId,
                    ItemName = i.ItemName,
                    Quantity = i.Quantity,
                    Unit = i.Unit,
                    SupplierName = i.SupplierName,
                    LastUpdated = i.LastUpdated,
                    CreatedAt = i.CreatedAt,
                    UserId = i.UserId,
                    User = i.User // if you want User object directly
                })
                .ToListAsync();

            var response = new PaginatedResponseModel<InventoryModel>
            {
                Data = data,
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };

            return Ok(response);
        }


        // ✅ GET: Get by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var item = await _context.Inventories
                    .Include(i => i.User)
                    .Where(i => i.InventoryId == id)
                    .Select(i => new
                    {
                        i.InventoryId,

                        i.ItemName,
                        i.Quantity,
                        i.Unit,
                        i.SupplierName,
                        i.LastUpdated,
                        i.CreatedAt,
                        i.UserId,
                        UserName = i.User != null ? i.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (item == null)
                    return NotFound();

                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving inventory item: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(InventoryModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                model.LastUpdated = DateTime.Now;
                _context.Inventories.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.InventoryId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding inventory item: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, InventoryModel model)
        {
            if (id != model.InventoryId)
                return BadRequest("ID mismatch");

            try
            {
                model.LastUpdated = DateTime.Now;
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating inventory item: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.Inventories.FindAsync(id);
                if (item == null)
                    return NotFound();

                _context.Inventories.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting inventory item: {ex.Message}");
            }
        }
        

        // ✅ GET: Dropdown - Users
        [HttpGet("dropdown/users")]
        public async Task<ActionResult> GetUsers()
        {
            try
            {
                var users = await _context.Users
                    .Select(u => new { u.UserId, u.FullName })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving users: {ex.Message}");
            }
        }
    }
}
