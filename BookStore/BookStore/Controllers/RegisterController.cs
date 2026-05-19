using BookStore.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [ApiController]
    [Route("api/register")]
    public class RegisterController : ControllerBase
    {
        [HttpPost]
        public IActionResult Register([FromBody] UserRegister request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => new
                    {
                        field = x.Key,
                        essage = x.Value!.Errors.First().ErrorMessage
                    }).ToList();
                return BadRequest(new ErrorResponse
                {
                    Success = false,
                    ErrorCode = "VALIDATION_ERROR",
                    Message = "Invalid request data",
                    Details = errors
                });
            }
            var exists = Users.UserList.Any(u =>
            string.Equals(u.UserName, request.UserName, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                return Conflict(new ErrorResponse
                {
                    Success = false,
                    ErrorCode = "USER_ALREADY_EXISTS",
                    Message = "User already exists"
                });
            }
            Users.UserList.Add(request);
            return Created("/api/register", new RegisterResponse
            {
                Success = true,
                Uid = Guid.NewGuid().ToString(),
                Message = "User registered successfully"
            });
        }
    }
}
