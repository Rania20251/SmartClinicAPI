using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinicAPI.Data;
using SmartClinicAPI.Models;
using BCryptNet = BCrypt.Net.BCrypt;

namespace SmartClinicAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            return user;
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            var email = user.Email.Trim().ToLower();

            var emailExists = await _context.Users.AnyAsync(u =>
                u.Email.ToLower() == email
            );

            if (emailExists)
                return BadRequest("Email already exists");

            user.Email = email;
            user.Password = BCryptNet.HashPassword(
                user.Password.Trim()
            );

            user.FullName = user.FullName.Trim();

            user.PhoneNumber ??= "";
            user.Address ??= "";
            user.Gender ??= "";
            user.DateOfBirth ??= "";
            user.ProfileImage ??= "";

            user.Role = "Patient";

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.UserId },
                user
            );
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var email = request.Email.Trim().ToLower();
            var password = request.Password.Trim();

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == email
            );

            if (user == null)
                return Unauthorized("Invalid email or password");

            bool validPassword;

            if (user.Password.StartsWith("$2a$") ||
                user.Password.StartsWith("$2b$") ||
                user.Password.StartsWith("$2y$"))
            {
                validPassword = BCryptNet.Verify(password, user.Password);
            }
            else
            {
                validPassword = user.Password == password;

                if (validPassword)
                {
                    user.Password = BCryptNet.HashPassword(password);
                    await _context.SaveChangesAsync();
                }
            }

            if (!validPassword)
                return Unauthorized("Invalid email or password");

            return Ok(user);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(
            int id,
            User updatedUser
        )
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            user.FullName = updatedUser.FullName.Trim();
            user.Email = updatedUser.Email.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(updatedUser.Password))
            {
                user.Password = BCryptNet.HashPassword(
                 updatedUser.Password.Trim()
             );
            }

            user.PhoneNumber = updatedUser.PhoneNumber ?? "";
            user.Address = updatedUser.Address ?? "";
            user.Gender = updatedUser.Gender ?? "";
            user.DateOfBirth = updatedUser.DateOfBirth ?? "";
            user.ProfileImage = updatedUser.ProfileImage ?? "";

            if (!string.IsNullOrWhiteSpace(updatedUser.Role))
            {
                user.Role = updatedUser.Role.Trim();
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("change-password/{id}")]
        public async Task<IActionResult> ChangePassword(
            int id,
            ChangePasswordRequest request
        )
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found");

            if (string.IsNullOrWhiteSpace(request.OldPassword))
                return BadRequest("Old password is required");

            if (string.IsNullOrWhiteSpace(request.NewPassword))
                return BadRequest("New password is required");
            bool validOldPassword = BCryptNet.Verify(
     request.OldPassword.Trim(),
     user.Password
 );

            if (!validOldPassword)
                return BadRequest("Old password is incorrect");

            user.Password = BCryptNet.HashPassword(
     request.NewPassword.Trim()
 );

            await _context.SaveChangesAsync();

            return Ok("Password changed successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}