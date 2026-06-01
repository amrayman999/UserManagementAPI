using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;

namespace UserManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;

        // In-memory list to act as a database for the purpose of this exercise
        private static readonly List<User> _users = new List<User>
        {
            new User { Id = 1, FirstName = "Alice", LastName = "Smith", Email = "alice.smith@techhive.com", Department = "HR" },
            new User { Id = 2, FirstName = "Bob", LastName = "Jones", Email = "bob.jones@techhive.com", Department = "IT" }
        };

        public UsersController(ILogger<UsersController> logger)
        {
            _logger = logger;
        }

        // GET: api/Users
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            try
            {
                // In a real application with a database, using async/await here would optimize thread usage and prevent performance bottlenecks
                var users = _users.ToList(); // Simulating a safe database fetch
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving users.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);

                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found.");
                    return NotFound(new { Message = $"User with ID {id} not found." });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving user {id}.");
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/Users
        [HttpPost]
        public ActionResult<User> PostUser(User user)
        {
            try
            {
                // Note: [ApiController] automatically validates ModelState, 
                // but having this demonstrates intent and allows for custom handling if needed.
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
                _users.Add(user);

                _logger.LogInformation($"Successfully added user {user.Id}.");
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new user.");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public IActionResult PutUser(int id, User user)
        {
            try
            {
                if (id != user.Id)
                {
                    return BadRequest(new { Message = "User ID in the URL does not match the ID in the body." });
                }

                var existingUser = _users.FirstOrDefault(u => u.Id == id);
                if (existingUser == null)
                {
                    return NotFound(new { Message = $"User with ID {id} not found." });
                }

                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;
                existingUser.Email = user.Email;
                existingUser.Department = user.Department;

                _logger.LogInformation($"Successfully updated user {id}.");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating user {id}.");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                {
                    return NotFound(new { Message = $"User with ID {id} not found." });
                }

                _users.Remove(user);
                _logger.LogInformation($"Successfully deleted user {id}.");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting user {id}.");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
