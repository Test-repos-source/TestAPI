using Microsoft.AspNetCore.Mvc;
using TestApi.DTOs;
using TestApi.Models;
using TestApi.Services;

namespace TestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(_userService.GetAll());
    }

    public ActionResult<User> GetById(int id)
    {
        var user = _userService.GetById(id);
        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest("Email is required.");

        if (_userService.EmailExists(request.Email))
            return BadRequest("A user with this email already exists.");

        var user = new User { Name = request.Name, Email = request.Email };
        var created = _userService.Create(user);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public ActionResult<User> Update(int id, UpdateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Name is required.");

        var user = new User { Name = request.Name, Email = request.Email };
        var updated = _userService.Update(id, user);
        if (updated is null)
            return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!_userService.Delete(id))
            return NotFound();

        return NoContent();
    }
}
