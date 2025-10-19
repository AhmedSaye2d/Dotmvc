using System.ComponentModel.DataAnnotations;

namespace Dotmvc.ViewModel
{
    public class RegisterViewModel
    {
        public string UserName {  get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

    }
}
