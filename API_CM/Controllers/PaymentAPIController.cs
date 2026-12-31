//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using API_CM.Models;

//namespace API_CM.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PaymentsController : ControllerBase
//    {
//        private readonly CafeContext _context;

//        public PaymentsController(CafeContext context)
//        {
//            _context = context;
//        }

//        // ✅ GET: All payments with user and order info
//        //[HttpGet("GetAll")]
//        //public async Task<ActionResult> GetAll()
//        //{
//        //    try
//        //    {
//        //        var payments = await _context.Payments
//        //            .Include(p => p.User)
//        //            .Include(p => p.Order)
//        //            .Select(p => new
//        //            {
//        //                p.PaymentId,
//        //                p.OrderId,
//        //                OrderDetails = p.Order != null ? $"Order #{p.Order.OrderId}" : null,
//        //                p.AmountPaid,
//        //                p.PaymentMode,
//        //                p.PaymentDate,
//        //                p.CreatedAt,
//        //                p.UserId,
//        //                UserName = p.User != null ? p.User.FullName : null
//        //            })
//        //            .ToListAsync();

//        //        return Ok(payments);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(500, $"Error retrieving payments: {ex.Message}");
//        //    }
//        //}

//        [HttpGet("GetAll")]
//        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
//        {
//            try
//            {
//                if (page <= 0) page = 1;
//                if (pageSize <= 0) pageSize = 5;

//                var query = _context.Payments
//                    .Include(p => p.User)
//                    .Include(p => p.Order)
//                    .AsQueryable();

//                int totalRecords = await query.CountAsync();

//                var payments = await query
//                    .OrderBy(p => p.PaymentId)
//                    .Skip((page - 1) * pageSize)
//                    .Take(pageSize)
//                    .Select(p => new PaymentModel
//                    {
//                        PaymentId = p.PaymentId,
//                        OrderId = p.OrderId,
//                        AmountPaid = p.AmountPaid,
//                        PaymentMode = p.PaymentMode,
//                        PaymentDate = p.PaymentDate,
//                        CreatedAt = p.CreatedAt,
//                        UserId = p.UserId,

//                        // ✅ include navigation properties if you need full objects
//                        Order = p.Order,
//                        User = p.User
//                    })
//                    .ToListAsync();

//                var response = new PaginatedResponseModel<PaymentModel>
//                {
//                    Data = payments,
//                    Page = page,
//                    PageSize = pageSize,
//                    TotalRecords = totalRecords,
//                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
//                };

//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving payments: {ex.Message}");
//            }
//        }


//        // ✅ GET: Get by ID
//        [HttpGet("{id}")]
//        public async Task<ActionResult> GetById(int id)
//        {
//            try
//            {
//                var payment = await _context.Payments
//                    .Include(p => p.User)
//                    .Include(p => p.Order)
//                    .Where(p => p.PaymentId == id)
//                    .Select(p => new
//                    {
//                        p.PaymentId,
//                        p.OrderId,
//                        OrderDetails = p.Order != null ? $"Order #{p.Order.OrderId}" : null,
//                        p.AmountPaid,
//                        p.PaymentMode,
//                        p.PaymentDate,
//                        p.CreatedAt,
//                        p.UserId,
//                        UserName = p.User != null ? p.User.FullName : null
//                    })
//                    .FirstOrDefaultAsync();

//                if (payment == null)
//                    return NotFound();

//                return Ok(payment);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving payment: {ex.Message}");
//            }
//        }

//        // ✅ POST: Add
//        [HttpPost("Add")]
//        public async Task<ActionResult> Add(PaymentModel model)
//        {
//            try
//            {
//                model.CreatedAt = DateTime.Now;
//                model.PaymentDate = DateTime.Now;

//                _context.Payments.Add(model);
//                await _context.SaveChangesAsync();

//                return CreatedAtAction(nameof(GetById), new { id = model.PaymentId }, model);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error adding payment: {ex.Message}");
//            }
//        }

//        // ✅ PUT: Update
//        [HttpPut("{id}")]
//        public async Task<ActionResult> Update(int id, PaymentModel model)
//        {
//            if (id != model.PaymentId)
//                return BadRequest("ID mismatch");

//            try
//            {
//                _context.Entry(model).State = EntityState.Modified;
//                await _context.SaveChangesAsync();

//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error updating payment: {ex.Message}");
//            }
//        }

//        // ✅ DELETE: Delete
//        [HttpDelete("{id}")]
//        public async Task<ActionResult> Delete(int id)
//        {
//            try
//            {
//                var payment = await _context.Payments.FindAsync(id);
//                if (payment == null)
//                    return NotFound();

//                _context.Payments.Remove(payment);
//                await _context.SaveChangesAsync();

//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error deleting payment: {ex.Message}");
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

//        // ✅ GET: Dropdown - Orders
//        [HttpGet("dropdown/orders")]
//        public async Task<ActionResult> GetOrders()
//        {
//            try
//            {
//                var orders = await _context.Orders
//                    .Select(o => new { o.OrderId, DisplayText = $"Order #{o.OrderId}" })
//                    .ToListAsync();

//                return Ok(orders);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving orders: {ex.Message}");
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
    public class PaymentController : ControllerBase
    {
        private readonly CafeContext _context;

        public PaymentController(CafeContext context)
        {
            _context = context;
        }

        // ✅ GET: All Payments (Paginated with User + Order info)
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.Payments
                    .Include(p => p.User)
                    .Include(p => p.Order)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var data = await query
                    .OrderBy(p => p.PaymentId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PaymentModel
                    {
                        PaymentId = p.PaymentId,
                        OrderId = p.OrderId,
                        AmountPaid = p.AmountPaid,
                        PaymentMode = p.PaymentMode,
                        PaymentDate = p.PaymentDate,
                        CreatedAt = p.CreatedAt,
                        UserId = p.UserId,
                        User = p.User,   // includes user object
                        Order = p.Order  // includes order object
                    })
                    .ToListAsync();

                var response = new PaginatedResponseModel<PaymentModel>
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
                return StatusCode(500, $"Error retrieving payments: {ex.Message}");
            }
        }

        // ✅ GET: Get By ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.User)
                    .Include(p => p.Order)
                    .Where(p => p.PaymentId == id)
                    .Select(p => new
                    {
                        p.PaymentId,
                        p.OrderId,
                        p.AmountPaid,
                        p.PaymentMode,
                        p.PaymentDate,
                        p.CreatedAt,
                        p.UserId,
                        UserName = p.User != null ? p.User.FullName : null
                    })
                    .FirstOrDefaultAsync();

                if (payment == null)
                    return NotFound();

                return Ok(payment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving payment: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(PaymentModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                if (model.PaymentDate == null)
                    model.PaymentDate = DateTime.Now;

                _context.Payments.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.PaymentId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding payment: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, PaymentModel model)
        {
            if (id != model.PaymentId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating payment: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.Payments.FindAsync(id);
                if (item == null)
                    return NotFound();

                _context.Payments.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting payment: {ex.Message}");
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

        // ✅ Dropdown - Orders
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

