using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Chew_Isaac_HW4.Models;

namespace Chew_Isaac_HW4.Models
{
    public class AppUser : IdentityUser
    {

        [Required(ErrorMessage = "First name is required")]
        public String FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public String LastName { get; set; }

    }
}
