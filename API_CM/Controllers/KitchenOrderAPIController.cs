using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitchenOrderController : ControllerBase
    {
        private readonly CafeContext _context;

        public KitchenOrderController(CafeContext context)
        {
            _context = context;
        }

         //✅ GET: All kitchen orders with order and user info
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var kitchenOrders = await _context.KitchenOrders
        //            .Include(k => k.User)
        //            .Include(k => k.Order)
        //            .Select(k => new
        //            {
        //                k.KitchenOrderId,
        //                k.OrderId,
        //                k.Status,
        //                k.UpdatedAt,
        //                k.UserId,
        //                UserName = k.User != null ? k.User.FullName : null
        //            })
        //            .ToListAsync();

        //        return Ok(kitchenOrders);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving kitchen orders: {ex.Message}");
        //    }
        //}


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.KitchenOrders
                    .Include(k => k.User)
                    .Include(k => k.Order)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var data = await query
                .OrderBy(k => k.KitchenOrderId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KitchenOrderModel
                {
                    KitchenOrderId = k.KitchenOrderId,
                    OrderId = k.OrderId,
                    Status = k.Status,
                    UpdatedAt = k.UpdatedAt,
                    UserId = k.UserId,
                    User = k.User,   // includes User object
                    Order = k.Order  // includes Order object
                })
                .ToListAsync();

                var response = new PaginatedResponseModel<KitchenOrderModel>
                {
                    Data = data,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };


                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving kitchen orders: {ex.Message}");
            }
        }



        // ✅ GET: Get by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var order = await _context.KitchenOrders
                    .Include(k => k.User)
                    .Include(k => k.Order)
                    .Where(k => k.KitchenOrderId == id)
                    .Select(k => new
                    {
                        k.KitchenOrderId,
                        k.OrderId,
                        k.Status,
                        k.UpdatedAt,
                        k.UserId,
                        UserName = k.User != null ? k.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (order == null)
                    return NotFound();

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving kitchen order: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(KitchenOrderModel model)
        {
            try
            {
                model.UpdatedAt = DateTime.Now;
                _context.KitchenOrders.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.KitchenOrderId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding kitchen order: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, KitchenOrderModel model)
        {
            if (id != model.KitchenOrderId)
                return BadRequest("ID mismatch");

            try
            {
                model.UpdatedAt = DateTime.Now;
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating kitchen order: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.KitchenOrders.FindAsync(id);
                if (item == null)
                    return NotFound();

                _context.KitchenOrders.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting kitchen order: {ex.Message}");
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

        // ✅ GET: Dropdown - Orders
        [HttpGet("dropdown/orders")]
        public async Task<ActionResult> GetOrders()
        {
            try
            {
                var orders = await _context.Orders
                    .Select(o => new { o.OrderId, o.TotalAmount })
                    .ToListAsync();

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving orders: {ex.Message}");
            }
        }
    }
}
