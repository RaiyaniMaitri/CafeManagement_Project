using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly CafeContext _context;

        public OrderController(CafeContext context)
        {
            _context = context;
        }

        // ✅ GET: All orders with user info
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var orders = await _context.Orders
        //            .Include(o => o.User)
        //            .Select(o => new
        //            {
        //                o.OrderId,
        //                o.OrderType,
        //                o.Status,
        //                o.TotalAmount,
        //                o.PaymentMethod,
        //                o.OrderedAt,
        //                o.UserId,
        //                UserName = o.User != null ? o.User.FullName : null
        //            })
        //            .ToListAsync();

        //        return Ok(orders);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving orders: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.Orders
                    .Include(o => o.User)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var orders = await query
                    .OrderBy(o => o.OrderId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new OrderModel
                    {
                        OrderId = o.OrderId,
                        OrderType = o.OrderType,
                        Status = o.Status,
                        TotalAmount = o.TotalAmount,
                        PaymentMethod = o.PaymentMethod,
                        OrderedAt = o.OrderedAt,
                        UserId = o.UserId,
                        User = o.User // ✅ include full user object if your model allows
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<OrderModel>
                {
                    Data = orders,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving Orders: {ex.Message}");
            }
        }


        // ✅ GET: Get by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.User)
                    .Where(o => o.OrderId == id)
                    .Select(o => new
                    {
                        o.OrderId,
                        o.OrderType,
                        o.Status,
                        o.TotalAmount,
                        o.PaymentMethod,
                        o.OrderedAt,
                        o.UserId,
                        UserName = o.User != null ? o.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (order == null)
                    return NotFound();

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving order: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(OrderModel model)
        {
            try
            {
                model.OrderedAt = DateTime.Now;
                _context.Orders.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.OrderId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating order: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, OrderModel model)
        {
            if (id != model.OrderId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating order: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                    return NotFound();

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting order: {ex.Message}");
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
