////using Microsoft.AspNetCore.Mvc;
////using Microsoft.EntityFrameworkCore;
////using API_CM.Models;

////namespace API_CM.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    public class MenuCategoryController : ControllerBase
////    {
////        private readonly CafeContext _context;

////        public MenuCategoryController(CafeContext context)
////        {
////            _context = context;
////        }

////        // ✅ GET: All menu categories with pagination + user info
////        [HttpGet("GetAll")]
////        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
////        {
////            try
////            {
////                if (page <= 0) page = 1;
////                if (pageSize <= 0) pageSize = 5;

////                var query = _context.MenuCategories
////                    .Include(mc => mc.User)
////                    .AsQueryable();

////                int totalRecords = await query.CountAsync();

////                var categories = await query
////                .OrderBy(mc => mc.MenuCategoryId)
////                .Skip((page - 1) * pageSize)
////                .Take(pageSize)
////                .Select(c => new MenuCategoryModel
////                {
////                    MenuCategoryId = c.MenuCategoryId,
////                    MenuCategoryType = c.MenuCategoryType,
////                    CreatedAt = c.CreatedAt,
////                    UserId = c.UserId,
////                    User = c.User,
////                })
////                .ToListAsync();

////                var response = new PaginatedResponseModel<MenuCategoryModel>
////                {
////                    Data = categories,
////                    Page = page,
////                    PageSize = pageSize,
////                    TotalRecords = totalRecords,
////                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
////                };

////                return Ok(response);



////                return Ok(response);
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error retrieving menu categories: {ex.Message}");
////            }
////        }

////        // ✅ GET: Get by ID
////        [HttpGet("{id}")]
////        public async Task<ActionResult> GetById(int id)
////        {
////            try
////            {
////                var category = await _context.MenuCategories
////                    .Include(mc => mc.User)
////                    .Where(mc => mc.MenuCategoryId == id)
////                    .Select(c => new
////                    {
////                        c.MenuCategoryId,
////                        c.MenuCategoryType,
////                        c.CreatedAt,
////                        c.UserId,
////                        UserName = c.User != null ? c.User.FullName : null
////                    })
////                    .FirstOrDefaultAsync();

////                if (category == null)
////                    return NotFound();

////                return Ok(category);
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error retrieving menu category: {ex.Message}");
////            }
////        }

////        // ✅ POST: Add
////        [HttpPost("Add")]
////        public async Task<ActionResult> Add(MenuCategoryModel model)
////        {
////            try
////            {
////                model.CreatedAt = DateTime.Now;
////                _context.MenuCategories.Add(model);
////                await _context.SaveChangesAsync();

////                return CreatedAtAction(nameof(GetById), new { id = model.MenuCategoryId }, model);
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error adding menu category: {ex.Message}");
////            }
////        }

////        // ✅ PUT: Update
////        [HttpPut("{id}")]
////        public async Task<ActionResult> Update(int id, MenuCategoryModel model)
////        {
////            if (id != model.MenuCategoryId)
////                return BadRequest("ID mismatch");

////            var existing = await _context.MenuCategories.FindAsync(id);
////            if (existing == null)
////                return NotFound();

////            existing.MenuCategoryType = model.MenuCategoryType;
////            existing.UserId = model.UserId;

////            try
////            {
////                await _context.SaveChangesAsync();
////                return NoContent();
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error updating menu category: {ex.Message}");
////            }
////        }

////        // ✅ DELETE: Delete
////        [HttpDelete("{id}")]
////        public async Task<ActionResult> Delete(int id)
////        {
////            try
////            {
////                var category = await _context.MenuCategories.FindAsync(id);
////                if (category == null)
////                    return NotFound();

////                _context.MenuCategories.Remove(category);
////                await _context.SaveChangesAsync();

////                return NoContent();
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error deleting menu category: {ex.Message}");
////            }
////        }

////        // ✅ GET: Dropdown - Users
////        [HttpGet("dropdown/users")]
////        public async Task<ActionResult> GetUsers()
////        {
////            try
////            {
////                var users = await _context.Users
////                    .Select(u => new { u.UserId, u.FullName })
////                    .ToListAsync();

////                return Ok(users);
////            }
////            catch (Exception ex)
////            {
////                return StatusCode(500, $"Error retrieving users: {ex.Message}");
////            }
////        }
////    }
////}

//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using API_CM.Models;

//namespace API_CM.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class MenuCategoryController : ControllerBase
//    {
//        private readonly CafeContext _context;

//        public MenuCategoryController(CafeContext context)
//        {
//            _context = context;
//        }

//        // ✅ GET: All menu categories with pagination + user info
//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
//        {
//            try
//            {
//                if (page <= 0) page = 1;
//                if (pageSize <= 0) pageSize = 5;

//                var query = _context.MenuCategories
//                    .Include(c => c.User)
//                    .AsQueryable();

//                int totalRecords = await query.CountAsync();

//                var data = await query
//                    .OrderBy(c => c.MenuCategoryId)
//                    .Skip((page - 1) * pageSize)
//                    .Take(pageSize)
//                    .Select(c => new MenuCategoryModel
//                    {
//                        MenuCategoryId = c.MenuCategoryId,
//                        MenuCategoryType = c.MenuCategoryType,
//                        CreatedAt = c.CreatedAt,
//                        UserId = c.UserId,
//                        User = c.User
//                    })
//                    .ToListAsync();

//                var response = new PaginatedResponseModel<MenuCategoryModel>
//                {
//                    Data = data,
//                    Page = page,
//                    PageSize = pageSize,
//                    TotalRecords = totalRecords,
//                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
//                };

//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving menu categories: {ex.Message}");
//            }
//        }

//        // ✅ GET: Get by ID
//        [HttpGet("{id}")]
//        public async Task<ActionResult> GetById(int id)
//        {
//            try
//            {
//                var category = await _context.MenuCategories
//                    .Include(c => c.User)
//                    .Where(c => c.MenuCategoryId == id)
//                    .Select(c => new
//                    {
//                        c.MenuCategoryId,
//                        c.MenuCategoryType,
//                        c.CreatedAt,
//                        c.UserId,
//                        UserName = c.User != null ? c.User.FullName : null
//                    })
//                    .FirstOrDefaultAsync();

//                if (category == null)
//                    return NotFound();

//                return Ok(category);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving menu category: {ex.Message}");
//            }
//        }

//        // ✅ POST: Add
//        [HttpPost("Add")]
//        public async Task<IActionResult> Add(MenuCategoryModel model)
//        {
//            try
//            {
//                model.MenuCategoryId = 0; // ✅ ignore id from client
//                model.CreatedAt = DateTime.Now; // ✅ auto set date

//                _context.MenuCategories.Add(model);
//                await _context.SaveChangesAsync();

//                return Ok(model);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error: {ex.InnerException?.Message ?? ex.Message}");
//            }
//        }



//        // ✅ PUT: Update
//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> Update(int id, MenuCategoryModel model)
//        {
//            if (id != model.MenuCategoryId)
//                return BadRequest("Id mismatch");

//            var existing = await _context.MenuCategories.FindAsync(id);
//            if (existing == null) return NotFound();

//            // ✅ update only editable fields
//            existing.MenuCategoryType = model.MenuCategoryType;
//            existing.UserId = model.UserId;

//            // don’t touch CreatedAt (keep original)

//            await _context.SaveChangesAsync();
//            return Ok(existing);
//        }


//        // ✅ DELETE: Delete
//        [HttpDelete("{id}")]
//        public async Task<ActionResult> Delete(int id)
//        {
//            try
//            {
//                var item = await _context.MenuCategories.FindAsync(id);
//                if (item == null)
//                    return NotFound();

//                _context.MenuCategories.Remove(item);
//                await _context.SaveChangesAsync();

//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error deleting menu category: {ex.Message}");
//            }
//        }

//        // ✅ GET: Dropdown - Users
//        [HttpGet("dropdown/users")]
//        public async Task<ActionResult> GetUsers()
//        {
//            try
//            {
//                var users = await _context.Users
//                    .Select(u => new { u.UserId, u.FullName })
//                    .ToListAsync();

//                return Ok(users);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving users: {ex.Message}");
//            }
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuCategoryController : ControllerBase
    {
        private readonly CafeContext _context;

        public MenuCategoryController(CafeContext context)
        {
            _context = context;
        }

        // ✅ GET: All with pagination
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.MenuCategories
                    .Include(mc => mc.User)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var data = await query
                    .OrderBy(mc => mc.MenuCategoryId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(mc => new MenuCategoryModel
                    {
                        MenuCategoryId = mc.MenuCategoryId,
                        MenuCategoryType = mc.MenuCategoryType,
                        CreatedAt = mc.CreatedAt,
                        UserId = mc.UserId,
                        User = mc.User // include user info
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<MenuCategoryModel>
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
                return StatusCode(500, $"Error retrieving menu categories: {ex.Message}");
            }
        }

        // ✅ GET: By ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var category = await _context.MenuCategories
                    .Include(mc => mc.User)
                    .Where(mc => mc.MenuCategoryId == id)
                    .Select(mc => new
                    {
                        mc.MenuCategoryId,
                        mc.MenuCategoryType,
                        mc.CreatedAt,
                        mc.UserId,
                        UserName = mc.User != null ? mc.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (category == null)
                    return NotFound();

                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving menu category: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(MenuCategoryModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                _context.MenuCategories.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.MenuCategoryId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding menu category: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, MenuCategoryModel model)
        {
            if (id != model.MenuCategoryId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating menu category: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.MenuCategories.FindAsync(id);
                if (item == null)
                    return NotFound();

                _context.MenuCategories.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting menu category: {ex.Message}");
            }
        }

        // ✅ Dropdown - Users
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


