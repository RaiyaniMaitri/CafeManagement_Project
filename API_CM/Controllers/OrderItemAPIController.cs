using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly CafeContext _context;

        public OrderItemsController(CafeContext context)
        {
            _context = context;
        }

        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var items = await _context.OrderItems
        //            .Include(o => o.Order)
        //            .Include(o => o.MenuItem)
        //            .Include(o => o.User)
        //            .Select(o => new
        //            {
        //                o.OrderItemId,
        //                o.OrderId,
        //                o.MenuItemId,
        //                MenuItemName = o.MenuItem != null ? o.MenuItem.Name : null,
        //                o.Quantity,
        //                o.Price,
        //                o.CreatedAt,
        //                o.UserId,
        //                UserName = o.User != null ? o.User.FullName : null
        //            })
        //            .ToListAsync();

        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving order items: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.OrderItems
                    .Include(o => o.Order)
                    .Include(o => o.MenuItem)
                    .Include(o => o.User)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var items = await query
                    .OrderBy(o => o.OrderItemId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(o => new OrderItemModel
                    {
                        OrderItemId = o.OrderItemId,
                        OrderId = o.OrderId,
                        MenuItemId = o.MenuItemId,
                        Quantity = o.Quantity,
                        Price = o.Price,
                        CreatedAt = o.CreatedAt,
                        UserId = o.UserId,

                        // If you want navigation objects, include them:
                        MenuItem = o.MenuItem,
                        User = o.User,
                        Order = o.Order
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<OrderItemModel>
                {
                    Data = items,   // ✅ use items, not data
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving order items: {ex.Message}");
            }
        }



        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var item = await _context.OrderItems
                    .Include(o => o.Order)
                    .Include(o => o.MenuItem)
                    .Include(o => o.User)
                    .Where(o => o.OrderItemId == id)
                    .Select(o => new
                    {
                        o.OrderItemId,
                        o.OrderId,
                        o.MenuItemId,
                        MenuItemName = o.MenuItem != null ? o.MenuItem.Name : null,
                        o.Quantity,
                        o.Price,
                        o.CreatedAt,
                        o.UserId,
                        UserName = o.User != null ? o.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (item == null) return NotFound();
                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving order item: {ex.Message}");
            }
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add(OrderItemModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                _context.OrderItems.Add(model);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = model.OrderItemId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding order item: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, OrderItemModel model)
        {
            if (id != model.OrderItemId) return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating order item: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.OrderItems.FindAsync(id);
                if (item == null) return NotFound();

                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting order item: {ex.Message}");
            }
        }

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

        [HttpGet("dropdown/menuitems")]
        public async Task<ActionResult> GetMenuItems()
        {
            try
            {
                var menuItems = await _context.MenuItems
                    .Select(m => new { m.MenuItemId, m.Name })
                    .ToListAsync();

                return Ok(menuItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving menu items: {ex.Message}");
            }
        }

        [HttpGet("dropdown/orders")]
        public async Task<ActionResult> GetOrders()
        {
            try
            {
                var orders = await _context.Orders
                    .Select(o => new { o.OrderId })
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
