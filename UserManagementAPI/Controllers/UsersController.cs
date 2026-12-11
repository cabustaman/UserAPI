using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<User>> GetAll()
    {
        return Ok(userService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = userService.GetById(id);

        return user is null
            ? NotFound()
            : Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create(User user)
    {
        var createdUser = userService.Create(user);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdUser.Id },
            createdUser);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, User user)
    {
        var updatedUser = userService.Update(id, user);

        return updatedUser is null
            ? NotFound()
            : Ok(updatedUser);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return userService.Delete(id)
            ? NoContent()
            : NotFound();
    }
}