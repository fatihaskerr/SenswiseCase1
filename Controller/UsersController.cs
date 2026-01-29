using Microsoft.AspNetCore.Mvc;
using SenswiseCase1.Application.Users.Commands;
using SenswiseCase1.Application.Users.Handlers;

namespace SenswiseCase1.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromServices] CreateUserCommandHandler handler,
            [FromBody] CreateUserCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Ad) ||
               string.IsNullOrWhiteSpace(command.Soyad) ||
               string.IsNullOrWhiteSpace(command.Email))
            {
                return BadRequest("Ad Soyad ve Mail Alanı Zorunludur");
            }
            if (!IsValidEmail(command.Email))
                return BadRequest("Geçersiz email formatı.");
            try
            {
                await handler.Handle(command);
                return Ok("Kullanıcı eklendi");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllUsersQueryHandler handler)
        {
            var users = await handler.Handle();
            return Ok(users);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromServices] UpdateUserCommandHandler handler,
            [FromBody] UpdateUserCommand command)
        {
            if (id != command.Id)
                return BadRequest("Id uyuşmuyor. Id değiştirmek mümkün değil.");

            if (string.IsNullOrWhiteSpace(command.Ad) ||
                string.IsNullOrWhiteSpace(command.Soyad) ||
                string.IsNullOrWhiteSpace(command.Email))
            {
                return BadRequest("Ad, Soyad ve Email alanları zorunludur.");
            }
            if (!IsValidEmail(command.Email))
                return BadRequest("Geçersiz email formatı.");


            try
            {
                var result = await handler.Handle(command);
                if (!result)
                    return NotFound($"Id={id} için kullanıcı bulunamadı."); // db’de yoksa

                return Ok("Kullanıcı güncellendi.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id,
            [FromServices] DeleteUserCommandHandler handler)
        {
            var command = new DeleteUserCommand { Id = id };
            var result = await handler.Handle(command); // bool döner
            if (!result)
                return NotFound($"Id={id} için kullanıcı bulunamadı.");
            return Ok("Kullanıcı Silindi");
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return System.Text.RegularExpressions.Regex.IsMatch(email, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    }
}
