using System.ComponentModel.DataAnnotations;

namespace simulationbilet17.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Please enter fullname.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter surname.")]
        public string SurName { get; set; }
        [Required(ErrorMessage = "Please enter email."), EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter password.")]
        public string Password { get; set; }
    }
}
