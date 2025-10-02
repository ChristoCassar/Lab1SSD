using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Lab1SSD.Models
{
    /**
     Defines the added functionalities of the app user. 
     Extends the IdentityUser class.
     */
    public class ApplicationUser:IdentityUser
    {
        [Display (Name ="First Name")]
        [Required]
        ///First Name of the user
        public string FirstName { get; set; }
        [Display(Name = "Last Name")]
        [Required]
        ///Last name of the user
        public string LastName { get; set; }
        [Display(Name = "Phone Number")]
        ///Phone number of the user
        public string? PhoneNumber { get; set; }
        [Display(Name = "City")]
        ///The city the user currently lives in.
        public string? City { get; set; }


    }
}
