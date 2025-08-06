using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class User
    {
        [DisplayName("User Id")]
        public int UserId { get; set; }
        [Required(ErrorMessage ="Please Enter First Name")]
        [MaxLength(20,ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
        public string FirstName { get; set; }
        [DisplayName("Last Name")]
        [Required(ErrorMessage = "Please Enter Last Name")]
        [MaxLength(20, ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Please Enter Email")]
        [MaxLength(30, ErrorMessage = "Maximum length is 30 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter Password")]
        [MaxLength(20, ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(8, ErrorMessage = "Minimum length is 8 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Please Confirm Password")]
        [MaxLength(20, ErrorMessage = "Maximum length is 20 characters")]
        [MinLength(8, ErrorMessage = "Minimum length is 8 characters")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage = "Password and Confirm Password Not Match")]
        [DisplayName("Confirm Password")]
        public string ConfirmPassword { get; set; }
        [ValidateNever]
        public bool isLogged {  get; set; }

    }
}
