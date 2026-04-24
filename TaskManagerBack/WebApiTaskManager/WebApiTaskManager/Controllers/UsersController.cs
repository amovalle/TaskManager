using WebApiTaskManager.DTOs;
using WebApiTaskManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApiTaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsersDTO>>> GetAll(CancellationToken cancellationToken)
        {
            var users = await _usersService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<UsersDTO>> GetById(long id, CancellationToken cancellationToken)
        {
            var user = await _usersService.GetByIdAsync(id);
            if (user == null)
                return NotFound($"Usuario con id {id} no encontrado.");
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UsersDTO>> Create([FromBody] UsersCreateDTO userDTO, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _usersService.CreateAsync(userDTO);
                if (user == null)
                    return NotFound($"No se pudo crear el usuario.");

                return CreatedAtAction(nameof(GetById), new { id = user.IdUser }, user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] UsersDTO userDTO, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _usersService.UpdateAsync(id, userDTO);
                if (user == null)
                    return NotFound($"Usuario con id {id} no encontrado.");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            var user = await _usersService.DeleteAsync(id);
            if (!user)
                return NotFound($"Usuario con id {id} no encontrado o ya inactivo.");

            return NoContent();
        }
    }
}
