using System.ComponentModel.DataAnnotations;

namespace BookStore.Model
{
    public class UserRegister
    {
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "First Name must be 3 or more characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Last Name must be 3 or more characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "User Name must be 3 or more characters")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Password must be 8 or more characters")]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }

    public static class Users
    {
        public static IList<UserRegister> UserList = new List<UserRegister>();
    }
}
