using System.ComponentModel.DataAnnotations;

namespace Dotmvc.ViewModel
{
    public class LoginUser
    {
        [Required(ErrorMessage = "*")]
        public string Name { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Rememberme !!")]
        public bool Rememberme {  get; set; }


    }
}
