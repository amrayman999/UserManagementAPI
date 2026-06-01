using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "First name is required.")]
        public string? FirstName { get; set; }
        
        [Required(ErrorMessage = "Last name is required.")]
        public string? LastName { get; set; }
        
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        
        [Required(ErrorMessage = "Department is required.")]
        public string? Department { get; set; }
    }
}
