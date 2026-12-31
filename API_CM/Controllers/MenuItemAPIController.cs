using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly CafeContext _context;

        public MenuItemController(CafeContext context)
        {
            _context = context;
        }

        // ✅ GET: Get all menu items
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var items = await _context.MenuItems
        //            .Include(mi => mi.MenuCategory)
        //            .Include(mi => mi.User)
        //            .Select(mi => new
        //            {
        //                mi.MenuItemId,
        //                mi.Name,
        //                mi.Description,
        //                mi.Price,
        //                mi.MenuCategoryId,
        //                MenuCategoryType = mi.MenuCategory != null ? mi.MenuCategory.MenuCategoryType : null,
        //                mi.UserId,
        //                UserName = mi.User != null ? mi.User.FullName : null,
        //                mi.IsAvailable,
        //                mi.CreatedAt
        //            })
        //            .ToListAsync();

        //        return Ok(items);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving Menu Items: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.MenuItems
                    .Include(mi => mi.MenuCategory)
                    .Include(mi => mi.User)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var items = await query
                    .OrderBy(mi => mi.MenuItemId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(mi => new MenuItemModel
                    {
                        MenuItemId = mi.MenuItemId,
                        Name = mi.Name,
                        Description = mi.Description,
                        Price = mi.Price,
                        MenuCategoryId = mi.MenuCategoryId,
                        MenuCategory = mi.MenuCategory, // ✅ full object if included in model
                        UserId = mi.UserId,
                        User = mi.User, // ✅ full object if included in model
                        IsAvailable = mi.IsAvailable,
                        CreatedAt = mi.CreatedAt
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<MenuItemModel>
                {
                    Data = items,
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving Menu Items: {ex.Message}");
            }
        }

        // ✅ GET: Get menu item by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var item = await _context.MenuItems
                    .Include(mi => mi.MenuCategory)
                    .Include(mi => mi.User)
                    .Where(mi => mi.MenuItemId == id)
                    .Select(mi => new
                    {
                        mi.MenuItemId,
                        mi.Name,
                        mi.Description,
                        mi.Price,
                        mi.MenuCategoryId,
                        MenuCategoryType = mi.MenuCategory != null ? mi.MenuCategory.MenuCategoryType : null,
                        mi.UserId,
                        UserName = mi.User != null ? mi.User.FullName : null,
                        mi.IsAvailable,
                        mi.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (item == null)
                    return NotFound();

                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving Menu Item: {ex.Message}");
            }
        }

        // ✅ POST: Add new menu item
        [HttpPost("Add")]
        public async Task<ActionResult> Add(MenuItemModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                _context.MenuItems.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.MenuItemId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating Menu Item: {ex.Message}");
            }
        }

        // ✅ PUT: Update menu item
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, MenuItemModel model)
        {
            if (id != model.MenuItemId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating Menu Item: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete menu item
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.MenuItems.FindAsync(id);
                if (item == null)
                    return NotFound();

                _context.MenuItems.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting Menu Item: {ex.Message}");
            }
        }

        

        // ✅ GET: Dropdown - Menu Categories
        [HttpGet("dropdown/menucategories")]
        public async Task<ActionResult> GetMenuCategories()
        {
            try
            {
                var categories = await _context.MenuCategories
                    .Select(mc => new { mc.MenuCategoryId, mc.MenuCategoryType })
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving Menu Categories: {ex.Message}");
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
                return StatusCode(500, $"Error retrieving Users: {ex.Message}");
            }
        }

        //[HttpGet("Filter")]
        //public async Task<ActionResult> Filter(
        //    [FromQuery] string? name,
        //    [FromQuery] int? categoryId,
        //    [FromQuery] decimal? minPrice,
        //    [FromQuery] decimal? maxPrice,
        //    [FromQuery] bool? isAvailable,
        //    [FromQuery] int? userId,
        //    [FromQuery] DateTime? createdDate,
        //    [FromQuery] string? search
        //)
        //{
        //    try
        //    {
        //        var query = _context.MenuItems
        //            .Include(m => m.MenuCategory)
        //            .Include(m => m.User)
        //            .AsQueryable();

        //        if (!string.IsNullOrWhiteSpace(name))
        //            query = query.Where(m => m.Name != null && EF.Functions.Like(m.Name, $"%{name}%"));

        //        if (categoryId.HasValue)
        //            query = query.Where(m => m.MenuCategoryId == categoryId.Value);

        //        if (minPrice.HasValue)
        //            query = query.Where(m => m.Price >= minPrice.Value);

        //        if (maxPrice.HasValue)
        //            query = query.Where(m => m.Price <= maxPrice.Value);

        //        if (isAvailable.HasValue)
        //            query = query.Where(m => m.IsAvailable == isAvailable.Value);

        //        if (userId.HasValue)
        //            query = query.Where(m => m.UserId == userId.Value);

        //        if (createdDate.HasValue)
        //            query = query.Where(m => m.CreatedAt.HasValue &&
        //                                     m.CreatedAt.Value.Date == createdDate.Value.Date);

        //        if (!string.IsNullOrWhiteSpace(search))
        //        {
        //            string searchLower = search.ToLower();
        //            query = query.Where(m =>
        //                (m.Name != null && m.Name.ToLower().Contains(searchLower)) ||
        //                (m.Description != null && m.Description.ToLower().Contains(searchLower)) ||
        //                (m.MenuCategory != null && m.MenuCategory.MenuCategoryType.ToLower().Contains(searchLower)) ||
        //                (m.User != null && m.User.FullName.ToLower().Contains(searchLower))
        //            );
        //        }

        //        var result = await query.Select(m => new
        //        {
        //            m.MenuItemId,
        //            //m.ImageUrl,
        //            m.Name,
        //            m.Description,
        //            m.Price,
        //            m.IsAvailable,
        //            m.CreatedAt,
        //            m.MenuCategoryId,
        //            MenuCategory = m.MenuCategory != null ? m.MenuCategory.MenuCategoryType : null,
        //            m.UserId,
        //            UserName = m.User != null ? m.User.FullName : null
        //        }).ToListAsync();

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error filtering menu items: {ex.Message}");
        //    }
        //}

        //[HttpGet("details/{id}")]
        //public async Task<IActionResult> Details(int id)
        //{
        //    var item = await _context.MenuItems
        //        .Include(m => m.MenuCategory)
        //        .Include(m => m.User)
        //        .FirstOrDefaultAsync(m => m.MenuItemId == id);

        //    if (item == null)
        //        return NotFound();

        //    return Ok(item);
        //}

        //// ✅ POST: DeleteMany
        //[HttpPost("DeleteMany")]
        //public async Task<IActionResult> DeleteMany([FromBody] List<int> ids)
        //{
        //    try
        //    {
        //        if (ids == null || !ids.Any())
        //            return BadRequest("No IDs provided for deletion.");

        //        var items = await _context.MenuItems
        //            .Where(m => ids.Contains(m.MenuItemId))
        //            .ToListAsync();

        //        if (items == null || items.Count == 0)
        //            return NotFound("No matching records found.");

        //        _context.MenuItems.RemoveRange(items);
        //        await _context.SaveChangesAsync();

        //        return Ok(new { Message = $"{items.Count} record(s) deleted successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error deleting menu items: {ex.Message}");
        //    }
        //}


    }
}
