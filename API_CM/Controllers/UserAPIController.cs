using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CM.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json.Linq;

namespace API_CM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly CafeContext _context;
        private readonly IConfiguration _configuration;

        public UserController(CafeContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }



        private string GenerateJwtToken(UserLoginModel user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.FullName ?? string.Empty),
                new Claim(ClaimTypes.Role, user.UserType ?? string.Empty),
                new Claim("Email", user.Email ?? string.Empty),
                new Claim("PasswordHash", user.PasswordHash ?? string.Empty)

            };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginModel loginUser)
        {
            var user = await _context.Users
                .Include(u => u.UserType) 
                .FirstOrDefaultAsync(u =>
                    u.FullName == loginUser.FullName &&
                    u.PasswordHash == loginUser.PasswordHash &&
                    u.UserType.UserTypeName == loginUser.UserType &&
                    u.Email == loginUser.Email);

            //if (user == null)
            //    return Unauthorized(new { message = "Invalid username or password" });

            if (loginUser.UserType != null &&
            !string.Equals(user.UserType?.UserTypeName, loginUser.UserType, StringComparison.OrdinalIgnoreCase))
            {
                return Unauthorized(new { message = "Invalid role" });
            }

            var userLogin = new UserLoginModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                UserType = user.UserType?.UserTypeName
            };

            var token = GenerateJwtToken(userLogin);

            return Ok(new
            {
                token,
                user = new
                {
                    user.FullName,
                    user.Email,
                    UserTypeName = user.UserType?.UserTypeName,
                    user.PasswordHash
                }
            });
        }


        // ✅ GET: All Users
        //[HttpGet("GetAll")]
        //public async Task<ActionResult> GetAll()
        //{
        //    try
        //    {
        //        var users = await _context.Users
        //            .Include(u => u.UserType)
        //            .Select(u => new
        //            {
        //                u.UserId,
        //                u.FullName,
        //                u.Email,
        //                u.PhoneNumber,
        //                u.PasswordHash,
        //                u.Address,
        //                u.CreatedAt,
        //                u.LastLogin,
        //                u.UserTypeId,
        //                UserTypeName = u.UserType != null ? u.UserType.UserTypeName : null
        //            })
        //            .ToListAsync();

        //        return Ok(users);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error retrieving users: {ex.Message}");
        //    }
        //}

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 5;

                var query = _context.Users
                    .Include(u => u.UserType)
                    .AsQueryable();

                int totalRecords = await query.CountAsync();

                var users = await query
                .OrderBy(u => u.UserId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    PasswordHash = u.PasswordHash,
                    Address = u.Address,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    UserTypeId = u.UserTypeId,
                    UserType = u.UserType // ✅ Keep full UserType object if you want
                })
                .ToListAsync();

                var response = new PaginatedResponseModel<UserModel>
                {
                    Data = users,  // ✅ now it matches
                    Page = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
                };


                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving users: {ex.Message}");
            }
        }

        // ✅ GET: Get by ID
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserType)
                    .Where(u => u.UserId == id)
                    .Select(u => new
                    {
                        u.UserId,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.Address,
                        u.CreatedAt,
                        u.LastLogin,
                        u.UserTypeId,
                        UserTypeName = u.UserType != null ? u.UserType.UserTypeName : null
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return NotFound();

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving user: {ex.Message}");
            }
        }

        // ✅ POST: Add
        [HttpPost("Add")]
        public async Task<ActionResult> Add(UserModel model)
        {
            try
            {
                model.CreatedAt = DateTime.Now;
                _context.Users.Add(model);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = model.UserId }, model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating user: {ex.Message}");
            }
        }

        // ✅ PUT: Update
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UserModel model)
        {
            if (id != model.UserId)
                return BadRequest("ID mismatch");

            try
            {
                _context.Entry(model).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating user: {ex.Message}");
            }
        }

        // ✅ DELETE: Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return NotFound();

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting user: {ex.Message}");
            }
        }


        // ✅ GET: Dropdown UserTypes
        [HttpGet("dropdown/usertypes")]
        public async Task<ActionResult> GetUserTypes()
        {
            try
            {
                var types = await _context.UserTypes
                    .Select(t => new { t.UserTypeId, t.UserTypeName })
                    .ToListAsync();

                return Ok(types);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving user types: {ex.Message}");
            }
        }
    }
}
