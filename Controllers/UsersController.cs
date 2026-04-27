using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> _users = new List<User>();

        [cite_start][HttpGet] // Activity 1: Retrieve all users [cite: 15]
        public ActionResult<IEnumerable<User>> GetUsers() => Ok(_users);

        [cite_start][HttpGet("{id}")] // Activity 2: Handle non-existent users [cite: 30]
        public ActionResult<User> GetUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound(new { error = "User not found" }) : Ok(user);
        }

        [cite_start][HttpPost] // Activity 1: Add new user [cite: 16]
        public ActionResult<User> CreateUser(User user)
        {
            user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(user);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [cite_start][HttpPut("{id}")] // Activity 1: Update user [cite: 16]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return NoContent();
        }

        [cite_start][HttpDelete("{id}")] // Activity 1: Remove user [cite: 16]
        public IActionResult DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            _users.Remove(user);
            return NoContent();
        }
    }
}