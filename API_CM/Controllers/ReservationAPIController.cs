//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using API_CM.Models;

//namespace API_CM.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ReservationsController : ControllerBase
//    {
//        private readonly CafeContext _context;

//        public ReservationsController(CafeContext context)
//        {
//            _context = context;
//        }

//        // ✅ GET: All reservations with user info
//        //[HttpGet("GetAll")]
//        //public async Task<ActionResult> GetAll()
//        //{
//        //    try
//        //    {
//        //        var reservations = await _context.Reservations
//        //            .Include(r => r.User)
//        //            .Select(r => new
//        //            {
//        //                r.ReservationId,
//        //                r.UserId,
//        //                UserName = r.User != null ? r.User.FullName : null,
//        //                r.TableNumber,
//        //                r.GuestsCount,
//        //                r.ReservationDate,
//        //                r.Status
//        //            })
//        //            .ToListAsync();

//        //        return Ok(reservations);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        return StatusCode(500, $"Error retrieving reservations: {ex.Message}");
//        //    }
//        //}

//        [HttpGet("GetAll")]
//        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
//        {
//            try
//            {
//                if (page <= 0) page = 1;
//                if (pageSize <= 0) pageSize = 5;

//                var query = _context.Reservations
//                    .Include(r => r.User)
//                    .AsQueryable();

//                int totalRecords = await query.CountAsync();

//                var reservations = await query
//                    .OrderBy(r => r.ReservationId)
//                    .Skip((page - 1) * pageSize)
//                    .Take(pageSize)
//                    .Select(r => new ReservationModel
//                    {
//                        ReservationId = r.ReservationId,
//                        UserId = r.UserId,
//                        TableNumber = r.TableNumber,
//                        GuestsCount = r.GuestsCount,
//                        ReservationDate = r.ReservationDate,
//                        Status = r.Status,

//                        // ✅ include navigation if you want full user object
//                        User = r.User
//                    })
//                    .ToListAsync();

//                var response = new PaginatedResponseModel<ReservationModel>
//                {
//                    Data = reservations,
//                    Page = page,
//                    PageSize = pageSize,
//                    TotalRecords = totalRecords,
//                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
//                };

//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error retrieving reservations: {ex.Message}");
//            }
//        }


//        // ✅ GET: Get by ID
//        [HttpGet("{id}")]
//        public async Task<ActionResult> GetById(int id)
//        {
//            var reservation = await _context.Reservations
//                .Include(r => r.User)
//                .Where(r => r.ReservationId == id)
//                .Select(r => new
//                {
//                    r.ReservationId,
//                    r.UserId,
//                    UserName = r.User != null ? r.User.FullName : null,
//                    r.TableNumber,
//                    r.GuestsCount,
//                    r.ReservationDate,
//                    r.Status
//                })
//                .FirstOrDefaultAsync();

//            if (reservation == null)
//                return NotFound();

//            return Ok(reservation);
//        }

//        // ✅ POST: Add
//        [HttpPost("Add")]
//        public async Task<ActionResult> Add(ReservationModel model)
//        {
//            try
//            {
//                model.ReservationDate = DateTime.Now;
//                _context.Reservations.Add(model);
//                await _context.SaveChangesAsync();

//                return CreatedAtAction(nameof(GetById), new { id = model.ReservationId }, model);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error adding reservation: {ex.Message}");
//            }
//        }

//        // ✅ PUT: Update
//        [HttpPut("{id}")]
//        public async Task<ActionResult> Update(int id, ReservationModel model)
//        {
//            if (id != model.ReservationId)
//                return BadRequest("ID mismatch");

//            try
//            {
//                _context.Entry(model).State = EntityState.Modified;
//                await _context.SaveChangesAsync();

//                return NoContent();
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, $"Error updating reservation: {ex.Message}");
//            }
//        }

//        // ✅ DELETE: Delete
//        [HttpDelete("{id}")]
//        public async Task<ActionResult> Delete(int id)
//        {
//            var reservation = await _context.Reservations.FindAsync(id);
//            if (reservation == null)
//                return NotFound();

//            _context.Reservations.Remove(reservation);
//            await _context.SaveChangesAsync();

//            return NoContent();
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
using Microsoft.AspNetCore.Authorization;
using System;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Owner,Chef,Manager,Staff")]
    public class ReservationController : ControllerBase
    {
        private readonly CafeContext _context;

        public ReservationController(CafeContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        // GET: api/Reservation/GetAll?page=1&pageSize=5
        //[HttpGet("GetAll")]
        //public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
        //{
        //    if (page <= 0) page = 1;
        //    if (pageSize <= 0) pageSize = 5;

        //    var query = _context.Reservations
        //        .Include(r => r.User)
        //        .AsQueryable();

        //    int totalRecords = await query.CountAsync();

        //    var data = await query
        //        .OrderBy(r => r.ReservationId)
        //        .Skip((page - 1) * pageSize)
        //        .Take(pageSize)
        //        .Select(r => new ReservationModel
        //        {
        //            ReservationId = r.ReservationId,
        //            UserId = r.UserId,
        //            TableNumber = r.TableNumber,
        //            GuestsCount = r.GuestsCount,
        //            ReservationDate = r.ReservationDate,
        //            Status = r.Status,
        //            User = r.User
        //        })
        //        .ToListAsync();

        //    var response = new PaginatedResponseModel<ReservationModel>
        //    {
        //        Data = data,
        //        Page = page,
        //        PageSize = pageSize,
        //        TotalRecords = totalRecords,
        //        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
        //    };

        //    return Ok(response);
        //}

        //// GET: api/Reservation/5
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetById(int id)
        //{
        //    var reservation = await _context.Reservations
        //        .Include(r => r.User)
        //        .Where(r => r.ReservationId == id)
        //        .Select(r => new
        //        {
        //            r.ReservationId,
        //            r.UserId,
        //            r.TableNumber,
        //            r.GuestsCount,
        //            r.ReservationDate,
        //            r.Status,
        //            UserName = r.User != null ? r.User.FullName : null
        //        })
        //        .FirstOrDefaultAsync();

        //    if (reservation == null)
        //        return NotFound();

        //    return Ok(reservation);
        //}

        //// POST: api/Reservation/Add
        //[HttpPost("Add")]
        //public async Task<IActionResult> Add(ReservationModel model)
        //{
        //    try
        //    {
        //        _context.Reservations.Add(model);
        //        await _context.SaveChangesAsync();
        //        return CreatedAtAction(nameof(GetById), new { id = model.ReservationId }, model);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error adding reservation: {ex.Message}");
        //    }
        //}

        //// PUT: api/Reservation/5
        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, ReservationModel model)
        //{
        //    if (id != model.ReservationId)
        //        return BadRequest("ID mismatch");

        //    try
        //    {
        //        _context.Entry(model).State = EntityState.Modified;
        //        await _context.SaveChangesAsync();
        //        return NoContent();
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error updating reservation: {ex.Message}");
        //    }
        //}

        //// DELETE: api/Reservation/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var reservation = await _context.Reservations.FindAsync(id);
        //    if (reservation == null)
        //        return NotFound();

        //    try
        //    {
        //        _context.Reservations.Remove(reservation);
        //        await _context.SaveChangesAsync();
        //        return NoContent();
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error deleting reservation: {ex.Message}");
        //    }
        //}

        //// GET: api/Reservation/dropdown/users
        //[HttpGet("dropdown/users")]
        //public async Task<IActionResult> GetUsers()
        //{
        //    try
        //    {
        //        var users = await _context.Users
        //            .Select(u => new { u.UserId, u.FullName })
        //            .ToListAsync();

        //        return Ok(users);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving users: {ex.Message}");
        //    }
        //}

            [HttpGet("GetAll")]
            public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5)
            {
                var total = await _context.Payments.CountAsync();
                var data = await _context.Payments
                            .OrderByDescending(p => p.PaymentId)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync();

                return Ok(new PaginatedResponseModel<PaymentModel>
                {
                    Data = data,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(total / (double)pageSize)
                });
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                var payment = await _context.Payments.FindAsync(id);
                if (payment == null) return NotFound();
                return Ok(payment);
            }

            [HttpPost("Add")]
            public async Task<IActionResult> Add([FromBody] PaymentModel model)
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                _context.Payments.Add(model);
                await _context.SaveChangesAsync();
                return Ok(model);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] PaymentModel model)
            {
                if (id != model.PaymentId) return BadRequest();
                if (!ModelState.IsValid) return BadRequest(ModelState);

                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return Ok(model);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var payment = await _context.Payments.FindAsync(id);
                if (payment == null) return NotFound();

                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
                return Ok();
            }

            [HttpGet("dropdown/users")]
            public async Task<IActionResult> GetUsersDropdown()
            {
                var users = await _context.Users.ToListAsync();
                return Ok(users);
            }

            [HttpGet("dropdown/orders")]
            public async Task<IActionResult> GetOrdersDropdown()
            {
                var orders = await _context.Orders.ToListAsync();
                return Ok(orders);
            }
        }

    }


